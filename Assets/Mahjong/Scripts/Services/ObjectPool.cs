// ObjectPool.cs —— 零 GC 对象池：牌 / 牌河 / 飘字 全部走这里
using System.Collections.Generic;
using UnityEngine;

namespace TTMJ.Services
{
    public class ObjectPool<T> where T : Component
    {
        readonly GameObject _prefab;
        readonly Transform _root;
        readonly Stack<T> _idle = new Stack<T>(64);
        readonly List<T> _all = new List<T>(64);

        public int Count => _all.Count;
        public int IdleCount => _idle.Count;

        public ObjectPool(GameObject prefab, Transform root, int prewarm = 0)
        {
            _prefab = prefab;
            _root = root;
            for (int i = 0; i < prewarm; i++)
            {
                var inst = Object.Instantiate(_prefab, _root);
                inst.SetActive(false);
                var c = inst.GetComponent<T>();
                _idle.Push(c);
                _all.Add(c);
            }
        }

        public T Get(Transform parent = null)
        {
            T item;
            while (_idle.Count > 0)
            {
                item = _idle.Pop();
                if (item != null) { item.gameObject.SetActive(true); Bind(item, parent); return item; }
            }
            var go = Object.Instantiate(_prefab, parent ? parent : _root);
            item = go.GetComponent<T>();
            _all.Add(item);
            return item;
        }

        public void Release(T item)
        {
            if (item == null) return;
            item.gameObject.SetActive(false);
            Bind(item, _root);
            _idle.Push(item);
        }

        /// <summary>整批回收（进下一局时用）</summary>
        public void ReleaseAll()
        {
            for (int i = 0; i < _all.Count; i++)
            {
                if (_all[i] == null || !_all[i].gameObject.activeSelf) continue;
                _all[i].gameObject.SetActive(false);
                Bind(_all[i], _root);
                _idle.Push(_all[i]);
            }
        }

        static void Bind(T item, Transform parent)
        {
            var rt = item.transform as RectTransform;
            if (rt != null) rt.SetParent(parent, false);
            else item.transform.SetParent(parent, false);
        }
    }
}
