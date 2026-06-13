#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using IfOnly.Core;
using IfOnly.Dialogue;
using IfOnly.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IfOnly.EditorTools
{
    public static class IfOnlyQaTool
    {
        private const string GameRoot = "Assets/_Game";
        private const string NodeRoot = GameRoot + "/Data/Nodes";
        private const string DialogueRegistryPath = GameRoot + "/Resources/DialogueNodeRegistry.asset";
        private const string BootstrapScenePath = GameRoot + "/Scenes/Bootstrap.unity";

        [MenuItem("IfOnly/QA/Validate MVP Setup")]
        public static void ValidateMvpSetup()
        {
            var errors = new List<string>();
            var warnings = new List<string>();

            RequireFolder(errors, GameRoot);
            RequireFolder(errors, NodeRoot);
            RequireFile(errors, BootstrapScenePath);

            ValidateAssets(errors, warnings);
            ValidateDialogueGraph(errors, warnings);
            ValidateBuildSettings(errors);
            ValidatePortraitSettings(errors);
            ValidatePackageManifest(errors);
            ValidateBootstrapScene(errors, warnings);

            foreach (var warning in warnings)
            {
                Debug.LogWarning("[IfOnly QA] " + warning);
            }

            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    Debug.LogError("[IfOnly QA] " + error);
                }

                Debug.LogError($"[IfOnly QA] Failed with {errors.Count} error(s), {warnings.Count} warning(s).");
                return;
            }

            Debug.Log($"[IfOnly QA] MVP setup valid. {warnings.Count} warning(s).");
        }

        private static void ValidateAssets(List<string> errors, List<string> warnings)
        {
            string[] backgrounds =
            {
                "bg_interview_room", "bg_startup_night", "bg_street_night", "bg_flower_shop_day", "bg_hospital"
            };

            string[] characters =
            {
                "minh_neutral", "minh_tired", "minh_stressed", "minh_warm",
                "linh_neutral", "linh_warm", "linh_concerned",
                "ngan_neutral", "ngan_tired", "ngan_dry_humor"
            };

            string[] music =
            {
                "music_main_menu", "music_startup", "music_street_night", "music_flower_shop", "music_ending_hollow"
            };

            string[] ambience =
            {
                "amb_office_ac", "amb_street_night", "amb_rain_light", "amb_flower_shop", "amb_hospital", "amb_convenience_store"
            };

            foreach (var id in backgrounds)
            {
                RequireFile(errors, $"{GameRoot}/Sprites/Backgrounds/{id}.png");
            }

            foreach (var id in characters)
            {
                RequireFile(errors, $"{GameRoot}/Sprites/Characters/{id}.png");
            }

            foreach (var id in music)
            {
                RequireFile(errors, $"{GameRoot}/Audio/Music/{id}.wav");
            }

            foreach (var id in ambience)
            {
                RequireFile(errors, $"{GameRoot}/Audio/Ambience/{id}.wav");
            }

            if (!File.Exists($"{GameRoot}/Audio/SFX/sfx_ui_tap.wav"))
            {
                warnings.Add("Missing optional SFX sfx_ui_tap.wav.");
            }
        }

        private static void ValidateDialogueGraph(List<string> errors, List<string> warnings)
        {
            var guids = AssetDatabase.FindAssets("t:DialogueNodeSO", new[] { NodeRoot });
            var nodes = new Dictionary<string, DialogueNodeSO>();

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var node = AssetDatabase.LoadAssetAtPath<DialogueNodeSO>(path);
                if (node == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(node.nodeId))
                {
                    errors.Add($"{path} has empty nodeId.");
                    continue;
                }

                if (nodes.ContainsKey(node.nodeId))
                {
                    errors.Add($"Duplicate nodeId: {node.nodeId}");
                    continue;
                }

                nodes[node.nodeId] = node;
            }

            string[] requiredNodes =
            {
                "meta_interview_start", "meta_interview_choice", "b1_intro", "b1_corp_d1",
                "b1_shipper_start", "b1_collapse_trigger", "b1_ending_rise", "b1_ending_alone"
            };

            foreach (var id in requiredNodes)
            {
                if (!nodes.ContainsKey(id))
                {
                    errors.Add($"Missing required node: {id}");
                }
            }

            foreach (var node in nodes.Values)
            {
                if (!string.IsNullOrWhiteSpace(node.backgroundId) && !File.Exists($"{GameRoot}/Sprites/Backgrounds/{node.backgroundId}.png"))
                {
                    errors.Add($"{node.nodeId} uses missing background {node.backgroundId}.png.");
                }

                if (!string.IsNullOrWhiteSpace(node.autoNextNodeId) && !nodes.ContainsKey(node.autoNextNodeId))
                {
                    errors.Add($"{node.nodeId} autoNextNodeId points to missing node {node.autoNextNodeId}.");
                }

                if (node.showShipperRoutePopup && string.IsNullOrWhiteSpace(node.shipperRouteNextNodeId))
                {
                    errors.Add($"{node.nodeId} shows shipper route popup but has no shipperRouteNextNodeId.");
                }

                if (!string.IsNullOrWhiteSpace(node.shipperRouteNextNodeId) && !nodes.ContainsKey(node.shipperRouteNextNodeId))
                {
                    errors.Add($"{node.nodeId} shipperRouteNextNodeId points to missing node {node.shipperRouteNextNodeId}.");
                }

                foreach (var choice in node.choices)
                {
                    if (string.IsNullOrWhiteSpace(choice.nextNodeId))
                    {
                        warnings.Add($"{node.nodeId} has a choice with empty nextNodeId.");
                        continue;
                    }

                    if (!nodes.ContainsKey(choice.nextNodeId))
                    {
                        errors.Add($"{node.nodeId} choice points to missing node {choice.nextNodeId}.");
                    }
                }
            }
        }

        private static void ValidateBuildSettings(List<string> errors)
        {
            if (PlayerSettings.productName != "Neu Nhu...")
            {
                errors.Add($"Product name should be 'Neu Nhu...' but is '{PlayerSettings.productName}'.");
            }

            var androidId = PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android);
            if (androidId != "com.local.ifonly")
            {
                errors.Add($"Android package id should be com.local.ifonly but is {androidId}.");
            }

            var bootstrapEnabled = false;
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled && scene.path == BootstrapScenePath)
                {
                    bootstrapEnabled = true;
                    break;
                }
            }

            if (!bootstrapEnabled)
            {
                errors.Add("Bootstrap scene is not enabled in Build Settings.");
            }
        }

        private static void ValidatePackageManifest(List<string> errors)
        {
            var manifestPath = "Packages/manifest.json";
            if (!File.Exists(manifestPath))
            {
                errors.Add("Missing Packages/manifest.json.");
                return;
            }

            var manifest = File.ReadAllText(manifestPath);
            if (manifest.Contains("com.unity.ads") || manifest.Contains("com.unity.purchasing"))
            {
                errors.Add("MVP should not include Ads or IAP packages.");
            }
        }

        private static void ValidatePortraitSettings(List<string> errors)
        {
            var settingsPath = "ProjectSettings/ProjectSettings.asset";
            if (!File.Exists(settingsPath))
            {
                errors.Add("Missing ProjectSettings/ProjectSettings.asset.");
                return;
            }

            var settings = File.ReadAllText(settingsPath);
            RequireSettingValue(settings, "allowedAutorotateToPortrait", "1", errors);
            RequireSettingValue(settings, "allowedAutorotateToPortraitUpsideDown", "0", errors);
            RequireSettingValue(settings, "allowedAutorotateToLandscapeRight", "0", errors);
            RequireSettingValue(settings, "allowedAutorotateToLandscapeLeft", "0", errors);
            RequireSettingValue(settings, "useOSAutorotation", "0", errors);
        }

        private static void RequireSettingValue(string settings, string key, string value, List<string> errors)
        {
            if (!settings.Contains($"  {key}: {value}"))
            {
                errors.Add($"ProjectSettings should have {key}: {value} for fixed portrait orientation.");
            }
        }

        private static void ValidateBootstrapScene(List<string> errors, List<string> warnings)
        {
            if (!File.Exists(BootstrapScenePath))
            {
                return;
            }

            var alreadyLoaded = false;
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).path == BootstrapScenePath)
                {
                    alreadyLoaded = true;
                    break;
                }
            }

            var scene = alreadyLoaded
                ? SceneManager.GetSceneByPath(BootstrapScenePath)
                : EditorSceneManager.OpenScene(BootstrapScenePath, OpenSceneMode.Additive);

            if (!SceneHasComponent<RuntimeAppSettings>(scene))
            {
                errors.Add("Bootstrap scene is missing RuntimeAppSettings.");
            }

            var dialogueRunner = FindSceneComponent<DialogueRunner>(scene);
            if (dialogueRunner == null)
            {
                errors.Add("Bootstrap scene is missing DialogueRunner.");
            }
            else
            {
                ValidateDialogueRunnerBindings(dialogueRunner, errors);
            }

            if (!SceneHasComponent<PauseMenu>(scene))
            {
                errors.Add("Bootstrap scene is missing PauseMenu.");
            }

            if (!SceneHasComponent<MainMenuView>(scene))
            {
                errors.Add("Bootstrap scene is missing MainMenuView. Re-run Create Bootstrap Scene.");
            }

            if (!SceneHasComponent<ContentAdvisoryModal>(scene))
            {
                errors.Add("Bootstrap scene is missing ContentAdvisoryModal.");
            }

            if (!SceneHasComponent<PrototypeDebugPanel>(scene))
            {
                warnings.Add("Bootstrap scene is missing PrototypeDebugPanel. Re-run Create Bootstrap Scene for fast playtest helpers.");
            }

            if (!alreadyLoaded)
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static void ValidateDialogueRunnerBindings(DialogueRunner runner, List<string> errors)
        {
            var serialized = new SerializedObject(runner);
            var nodes = serialized.FindProperty("nodes");
            var validCount = 0;
            var hasStartNode = false;

            for (var i = 0; i < nodes.arraySize; i++)
            {
                var node = nodes.GetArrayElementAtIndex(i).objectReferenceValue as DialogueNodeSO;
                if (node == null)
                {
                    continue;
                }

                validCount++;
                if (node.nodeId == "meta_interview_start")
                {
                    hasStartNode = true;
                }
            }

            if (validCount == 0)
            {
                if (!RegistryHasStartNode())
                {
                    errors.Add("Bootstrap DialogueRunner has no valid node references and DialogueNodeRegistry is missing/invalid. Run IfOnly/Setup/Create Bootstrap Scene.");
                }

                return;
            }

            if (!hasStartNode)
            {
                errors.Add("Bootstrap DialogueRunner is missing bound node meta_interview_start.");
            }
        }

        private static bool RegistryHasStartNode()
        {
            var registry = AssetDatabase.LoadAssetAtPath<DialogueNodeRegistry>(DialogueRegistryPath);
            if (registry == null)
            {
                return false;
            }

            foreach (var node in registry.nodes)
            {
                if (node != null && node.nodeId == "meta_interview_start")
                {
                    return true;
                }
            }

            return false;
        }

        private static T FindSceneComponent<T>(Scene scene) where T : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var component = root.GetComponentInChildren<T>(true);
                if (component != null)
                {
                    return component;
                }
            }

            return null;
        }

        private static bool SceneHasComponent<T>(Scene scene) where T : Component
        {
            return FindSceneComponent<T>(scene) != null;
        }

        private static void RequireFolder(List<string> errors, string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                errors.Add($"Missing folder: {path}");
            }
        }

        private static void RequireFile(List<string> errors, string path)
        {
            if (!File.Exists(path))
            {
                errors.Add($"Missing file: {path}");
            }
        }
    }
}
#endif
