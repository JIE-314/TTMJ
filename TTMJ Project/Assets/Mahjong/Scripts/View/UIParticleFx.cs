// UIParticleFx.cs —— 轻量 UI 粒子：全部由 Image 粒子池驱动，不依赖 ParticleSystem 的排序层
// 用于：大厅金色尘埃、出牌涟漪、碰杠火花、胡牌金雨。对象池复用，单次爆发上限可控。
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class UIParticleFx : MonoBehaviour
    {
        public static bool GlobalEnabled = true;

        [Header("粒子资源")]
        public RectTransform particleRoot;
        public Image particlePrefab;
        public GameObject particleTemplate;
        public Sprite dotSprite;
        public Sprite starSprite;
        public int maxParticles = 90;
        public bool autoAmbient = false;

        readonly List<Image> _active = new List<Image>(90);
        readonly List<Image> _pool = new List<Image>(90);
        float _ambientTimer;

        void Awake()
        {
            if (!particleRoot) particleRoot = transform as RectTransform;
        }

        void Update()
        {
            if (!GlobalEnabled) return;
            if (autoAmbient && particleRoot)
                AmbientTick(Time.deltaTime, particleRoot);
        }

        public void Burst(Vector2 center, int count, Color color, float radius = 110f, bool star = true)
        {
            if (!GlobalEnabled) return;
            if (!particleRoot) return;
            int n = Mathf.Min(count, maxParticles - _active.Count);
            for (int i = 0; i < n; i++)
            {
                var img = Get();
                if (!img) continue;
                var rt = img.rectTransform;
                rt.DOKill();
                img.DOKill();
                img.sprite = star && starSprite ? starSprite : dotSprite;
                img.color = color;
                float size = UnityEngine.Random.Range(10f, 24f);
                rt.sizeDelta = new Vector2(size, size);
                rt.anchoredPosition = center + UnityEngine.Random.insideUnitCircle * radius * 0.25f;
                rt.localScale = Vector3.one * UnityEngine.Random.Range(0.6f, 1.1f);
                rt.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));

                Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
                Vector2 target = center + dir * UnityEngine.Random.Range(radius * 0.45f, radius);
                float dur = UnityEngine.Random.Range(0.55f, 1.15f);
                var seq = DOTween.Sequence().SetLink(img.gameObject);
                seq.Join(rt.DOAnchorPos(target, dur).SetEase(Ease.OutCubic));
                seq.Join(rt.DOScale(0f, dur).SetEase(Ease.InQuad));
                seq.Join(img.DOFade(0f, dur).SetEase(Ease.InQuad));
                seq.Join(rt.DORotate(new Vector3(0f, 0f, UnityEngine.Random.Range(-180f, 180f)), dur));
                seq.OnComplete(() => Recycle(img));
            }
        }

        public void AmbientTick(float dt, RectTransform area)
        {
            if (!particleRoot || !area) return;
            _ambientTimer += dt;
            if (_ambientTimer < 0.22f) return;
            _ambientTimer = 0f;
            if (_active.Count >= maxParticles / 2) return;

            var img = Get();
            if (!img) return;
            var rt = img.rectTransform;
            rt.DOKill();
            img.DOKill();
            img.sprite = dotSprite;
            img.color = new Color(0.92f, 0.78f, 0.42f, UnityEngine.Random.Range(0.22f, 0.55f));
            float size = UnityEngine.Random.Range(6f, 14f);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = new Vector2(UnityEngine.Random.Range(-800f, 800f), -420f);
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;

            float dur = UnityEngine.Random.Range(4.5f, 7.0f);
            var seq = DOTween.Sequence().SetLink(img.gameObject);
            seq.Join(rt.DOAnchorPosY(430f, dur).SetEase(Ease.OutSine));
            seq.Join(rt.DOAnchorPosX(rt.anchoredPosition.x + UnityEngine.Random.Range(-80f, 80f), dur).SetEase(Ease.InOutSine));
            seq.Join(img.DOFade(0f, dur).SetEase(Ease.InQuad));
            seq.OnComplete(() => Recycle(img));
        }

        Image Get()
        {
            Image img = null;
            while (_pool.Count > 0)
            {
                img = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
                if (img) break;
            }
            if (!img)
            {
                if (particlePrefab)
                {
                    img = Instantiate(particlePrefab, particleRoot);
                }
                else if (particleTemplate)
                {
                    var go = Instantiate(particleTemplate, particleRoot);
                    img = go ? go.GetComponentInChildren<Image>(true) : null;
                }
                if (!img)
                {
                    var go = new GameObject("Particle", typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(particleRoot, false);
                    img = go.GetComponent<Image>();
                    img.sprite = dotSprite;
                }
                img.raycastTarget = false;
            }
            img.gameObject.SetActive(true);
            img.transform.SetParent(particleRoot, false);
            _active.Add(img);
            return img;
        }

        void Recycle(Image img)
        {
            if (!img) return;
            _active.Remove(img);
            img.gameObject.SetActive(false);
            _pool.Add(img);
        }

        public void ClearAll()
        {
            for (int i = 0; i < _active.Count; i++)
                if (_active[i]) _active[i].gameObject.SetActive(false);
            for (int i = 0; i < _pool.Count; i++)
                if (_pool[i]) _pool[i].gameObject.SetActive(false);
            _active.Clear();
            _pool.Clear();
        }
    }
}
