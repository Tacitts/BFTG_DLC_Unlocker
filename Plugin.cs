using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace DlcUnlocker
{
    [BepInPlugin("com.you.bftg.dlcunlocker", "DlcUnlocker", "1.0.0")]
    public class Plugin : BasePlugin
    {
        private static readonly string[] TargetMethods =
        {
            "BIsDlcInstalled",
            "BIsSubscribedApp",
            "BIsSubscribed"
        };

        public override void Load()
        {
            var harmony = new Harmony("com.you.bftg.dlcunlocker");
            var prefix = new HarmonyMethod(typeof(Plugin).GetMethod(
                nameof(ReturnTruePrefix),
                BindingFlags.Static | BindingFlags.NonPublic));

            int patched = 0;

            foreach (var asm in GetCandidateAssemblies())
            {
                Type[] types;
                try
                {
                    types = asm.GetTypes();
                }
                catch (ReflectionTypeLoadException e)
                {
                    types = e.Types.Where(t => t != null).ToArray();
                }
                catch
                {
                    continue;
                }

                foreach (var type in types)
                {
                    if (type == null) continue;

                    MethodInfo[] methods;
                    try
                    {
                        methods = type.GetMethods(
                            BindingFlags.Public | BindingFlags.NonPublic |
                            BindingFlags.Static | BindingFlags.Instance |
                            BindingFlags.DeclaredOnly);
                    }
                    catch
                    {
                        continue;
                    }

                    foreach (var method in methods)
                    {
                        if (!TargetMethods.Contains(method.Name)) continue;
                        if (method.ReturnType != typeof(bool)) continue;

                        try
                        {
                            harmony.Patch(method, prefix: prefix);
                            patched++;
                            Log.LogInfo($"Patched {type.FullName}.{method.Name}");
                        }
                        catch (Exception ex)
                        {
                            Log.LogWarning($"Failed to patch {type.FullName}.{method.Name}: {ex.Message}");
                        }
                    }
                }
            }

            Log.LogInfo($"DlcUnlocker loaded. Patched {patched} method(s).");
        }

        private static bool ReturnTruePrefix(ref bool __result)
        {
            __result = true;
            return false;
        }

        private static IEnumerable<Assembly> GetCandidateAssemblies()
        {
            var seen = new HashSet<string>();

            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (asm != null && seen.Add(asm.FullName))
                    yield return asm;
            }

            var interopDir = Path.Combine(Paths.BepInExRootPath, "interop");
            if (!Directory.Exists(interopDir))
                yield break;

            var preferred = new[]
            {
                "Assembly-CSharp",
                "Assembly-CSharp-firstpass",
                "Steamworks.NET",
                "com.rlabrecque.steamworks.net"
            };

            foreach (var name in preferred)
            {
                var path = Path.Combine(interopDir, name + ".dll");
                if (!File.Exists(path)) continue;

                Assembly asm = null;
                try { asm = Assembly.Load(name); } catch { }
                if (asm != null && seen.Add(asm.FullName))
                    yield return asm;
            }

            foreach (var dll in Directory.GetFiles(interopDir, "*.dll"))
            {
                var name = Path.GetFileNameWithoutExtension(dll);
                Assembly asm = null;
                try { asm = Assembly.Load(name); } catch { }
                if (asm != null && seen.Add(asm.FullName))
                    yield return asm;
            }
        }
    }
}