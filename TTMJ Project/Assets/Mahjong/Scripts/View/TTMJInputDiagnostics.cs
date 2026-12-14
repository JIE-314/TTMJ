using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TTMJ.View
{
    /// <summary>临时诊断：记录鼠标坐标与实际命中的 UI 元素，用于排查高 DPI 下的点击偏移。</summary>
    public class TTMJInputDiagnostics : MonoBehaviour
    {
        readonly List<RaycastResult> hits = new List<RaycastResult>();

        void Update()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            var es = EventSystem.current;
            if (es == null)
            {
                Debug.Log("[TTMJ][Input] EventSystem.current == null");
                return;
            }

            var ped = new PointerEventData(es) { position = Input.mousePosition };
            hits.Clear();
            es.RaycastAll(ped, hits);
            string top = "none";
            if (hits.Count > 0)
            {
                var g = hits[0].gameObject;
                top = g.name + " <- " + (g.transform.parent != null ? g.transform.parent.name : "root");
            }
            Debug.Log(string.Format("[TTMJ][Input] screen={0}x{1} mouse={2} dpi={3} hits={4} top={5}",
                Screen.width, Screen.height, Input.mousePosition, Screen.dpi, hits.Count, top));
        }
    }
}
