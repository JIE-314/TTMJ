using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEngine;

namespace TTMJ.Editor
{
    public static class TTMJPlatformProbe
    {
        static Type Find(string n)
        {
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
            { try { var t = a.GetType(n, false); if (t != null) return t; } catch { } }
            return null;
        }

        public static void Probe()
        {
            Debug.Log("=== SDK TYPES ===");
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] ts; try { ts = a.GetTypes(); } catch { continue; }
                foreach (var t in ts)
                {
                    string fn = t.FullName ?? "";
                    if (fn.IndexOf("DouYin", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        fn.IndexOf("Stark", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        fn.IndexOf("TTSDK", StringComparison.OrdinalIgnoreCase) >= 0)
                        if (fn.IndexOf("UnityEditor", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            fn.IndexOf("TTEditor", StringComparison.OrdinalIgnoreCase) >= 0)
                            Debug.Log("TYPE " + fn + " asm=" + a.GetName().Name);
                }
            }

            Debug.Log("=== CREATE PROFILE ===");
            var bpType = Find("UnityEditor.Build.Profile.BuildProfile");
            if (bpType != null)
            {
                foreach (var m in bpType.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                    if (m.Name == "CreateInstance")
                        Debug.Log("CREATE " + m + " params=" + string.Join(",", m.GetParameters().Select(p => p.ParameterType.Name)));
                var create = bpType.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                    .FirstOrDefault(m => m.Name == "CreateInstance" && m.GetParameters().Length == 2 &&
                                         m.GetParameters()[1].ParameterType.Name == "MiniGameBuildSubtarget");
                if (create != null)
                {
                    object p = create.Invoke(null, new object[] { (BuildTarget)47, 3 });
                    Debug.Log("PROFILE TYPE=" + p.GetType().FullName);
                    foreach (var f in p.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                        Debug.Log("PF " + f.Name + "=" + (f.GetValue(p) == null ? "null" : f.GetValue(p).ToString()) + " type=" + f.FieldType.Name);
                    var mgsProp = p.GetType().GetProperty("miniGameSettings");
                    object mgs = mgsProp != null ? mgsProp.GetValue(p) : null;
                    Debug.Log("MGS=" + (mgs == null ? "null" : mgs.GetType().FullName));
                    if (mgs != null)
                        foreach (var f in mgs.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                            Debug.Log("MGS.F " + f.Name + "=" + (f.GetValue(mgs) == null ? "null" : f.GetValue(mgs).ToString()));
                }
            }

            Debug.Log("=== HELPER SETTINGS ===");
            var helperType = Find("UnityEditor.ExternalMiniGame.DefaultDouYinBuildProfileHelper");
            if (helperType != null)
            {
                object helper = Activator.CreateInstance(helperType, true);
                var gm = helperType.GetMethod("GetMiniGameSettings", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                object mgs = gm.Invoke(helper, null);
                Debug.Log("HELPER MGS=" + (mgs == null ? "null" : mgs.GetType().FullName));
                if (mgs != null)
                    foreach (var f in mgs.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                        Debug.Log("H.F " + f.Name + "=" + (f.GetValue(mgs) == null ? "null" : f.GetValue(mgs).ToString()));
            }
        }
    }
}
