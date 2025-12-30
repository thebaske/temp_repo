#if CRAZY_LABS_CLIK
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;

namespace Tabtale.TTPlugins
{
    public static class UninstallClik
    {
        [MenuItem("CLIK/Uninstall CLIK")]
        public static void Uninstall()
        {
            if (!EditorUtility.DisplayDialog("Uninstall CLIK",
                "Are you sure you want to uninstall CLIK?",
                "Yes", "No")) {
                    return;
            }

            string rootPath = Path.Combine(Application.dataPath, "..");
            var failedToDelete = new List<string>();

            using (var fileStream = File.OpenRead($"{rootPath}/Assets/Tabtale/TTPlugins/uninstall_clik.txt")) {
                using (var streamReader = new StreamReader(fileStream, Encoding.UTF8, false, 8192)) {
                    string filename;
                    while ((filename = streamReader.ReadLine()) != null) {
                        if (!filename.StartsWith("Assets"))
                            continue;

                        try {
                            File.Delete($"{rootPath}/{filename}");
                        }
                        catch (IOException) {
                            failedToDelete.Add(filename);
                        }
                    }
                }
            }

            if (failedToDelete.Count > 0) {
                string failedDeletionAsText = failedToDelete.Aggregate("", (acc, next) => $"{acc}{next}\n");
                EditorUtility.DisplayDialog("Uninstall incomplete", failedDeletionAsText, "OK");
                return;
            }

            Directory.Delete($"{rootPath}/Assets/Tabtale", true);
            EditorUtility.DisplayDialog("Uninstall complete", "Please restart the Unity editor", "OK");
        }
    }
}
#endif