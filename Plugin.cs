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
    [BepInPlugin("com.you.bftg.dlcunlocker", "DlcUnlocker", "1.0.3")]
    public class Plugin : BasePlugin
    {
        private static readonly string[] TargetMethods =
        {
            "BIsDlcInstalled",
            "BIsSubscribedApp"
        };

        public override void Load()
        {
            var harmony = new Harmony("com.you.bftg.dlcunlocker");
            var postfix = new HarmonyMethod(typeof(Plugin).GetMethod(
                nameof(ForceTruePostfix),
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
                            harmony.Patch(method, postfix: postfix);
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

        [HarmonyPriority(Priority.Last)]
        private static void ForceTruePostfix(ref bool __result)
        {
            __result = true;
        }

        private static IEnumerable<Assembly> GetCandidateAssemblies()
        {
            var seen = new HashSet<string>();

            // 1. Already-loaded assemblies
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (asm != null && seen.Add(asm.FullName))
                    yield return asm;
            }

            // 2. Only Steam-related interop assemblies.
            //    This loads Facepunch.Steamworks.Win64.dll (needed to find
            //    BIsDlcInstalled) but skips UnityEngine.* DLLs such as
            //    UnityEngine.UIElementsModule.dll, which would crash
            //    GrimbaHack's UniverseLib.
            var interopDir = Path.Combine(Paths.BepInExRootPath, "interop");
            if (!Directory.Exists(interopDir))
                yield break;

            foreach (var dll in Directory.GetFiles(interopDir, "*.dll"))
            {
                var fileName = Path.GetFileNameWithoutExtension(dll);
                if (fileName.IndexOf("steam", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                Assembly asm = null;
                try { asm = Assembly.Load(fileName); } catch { }
                if (asm == null)
                {
                    try { asm = Assembly.LoadFrom(dll); } catch { }
                }

                if (asm != null && seen.Add(asm.FullName))
                    yield return asm;
            }
        }
    }
}