#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using IfOnly.Core;
using IfOnly.Dialogue;
using IfOnly.Shipper;
using IfOnly.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace IfOnly.EditorTools
{
    public static class IfOnlySetupTool
    {
        private const string GameRoot = "Assets/_Game";
        private const string NodeRoot = GameRoot + "/Data/Nodes";
        private const string ResourceRoot = GameRoot + "/Resources";
        private const string DialogueRegistryPath = ResourceRoot + "/DialogueNodeRegistry.asset";
        private const string BootstrapScenePath = GameRoot + "/Scenes/Bootstrap.unity";

        [MenuItem("IfOnly/Setup/Run MVP Setup")]
        public static void RunMvpSetup()
        {
            CreateFolders();
            ApplyPlayerSettings();
            ConfigureSpriteImports();
            ConfigureAudioImports();
            var nodes = CreateTestNodes();
            CreateBootstrapScene(nodes);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("IfOnly MVP setup complete.");
        }

        [MenuItem("IfOnly/Setup/Create Folders")]
        public static void CreateFolders()
        {
            string[] folders =
            {
                "Scripts/Core", "Scripts/Dialogue", "Scripts/UI", "Scripts/Shipper", "Scripts/Editor",
                "Data/Nodes", "Data/Config", "Prefabs/UI",
                "Sprites/Characters", "Sprites/Backgrounds",
                "Audio/Music", "Audio/Ambience", "Audio/SFX", "Resources", "Scenes"
            };

            foreach (var folder in folders)
            {
                CreateFolderRecursive($"{GameRoot}/{folder}");
            }
        }

        [MenuItem("IfOnly/Setup/Apply Player Settings")]
        public static void ApplyPlayerSettings()
        {
            PlayerSettings.productName = "Neu Nhu...";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.local.ifonly");
            ApplyPortraitProjectSettings();
        }

        [MenuItem("IfOnly/Setup/Configure Sprite Imports")]
        public static void ConfigureSpriteImports()
        {
            string[] folders =
            {
                GameRoot + "/Sprites/Backgrounds",
                GameRoot + "/Sprites/Characters"
            };

            foreach (var folder in folders)
            {
                if (!Directory.Exists(folder))
                {
                    continue;
                }

                foreach (var path in Directory.GetFiles(folder, "*.png", SearchOption.TopDirectoryOnly))
                {
                    var unityPath = path.Replace('\\', '/');
                    var importer = AssetImporter.GetAtPath(unityPath) as TextureImporter;
                    if (importer == null)
                    {
                        continue;
                    }

                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.SaveAndReimport();
                }
            }
        }

        [MenuItem("IfOnly/Setup/Configure Audio Imports")]
        public static void ConfigureAudioImports()
        {
            string[] folders =
            {
                GameRoot + "/Audio/Music",
                GameRoot + "/Audio/Ambience",
                GameRoot + "/Audio/SFX"
            };

            foreach (var folder in folders)
            {
                if (!Directory.Exists(folder))
                {
                    continue;
                }

                foreach (var path in Directory.GetFiles(folder, "*.wav", SearchOption.TopDirectoryOnly))
                {
                    var unityPath = path.Replace('\\', '/');
                    var importer = AssetImporter.GetAtPath(unityPath) as AudioImporter;
                    if (importer == null)
                    {
                        continue;
                    }

                    importer.forceToMono = true;
                    importer.loadInBackground = true;
                    importer.defaultSampleSettings = new AudioImporterSampleSettings
                    {
                        loadType = AudioClipLoadType.CompressedInMemory,
                        compressionFormat = AudioCompressionFormat.Vorbis,
                        quality = 0.45f,
                        sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate
                    };
                    importer.SaveAndReimport();
                }
            }
        }

        [MenuItem("IfOnly/Setup/Create Test Nodes")]
        public static List<DialogueNodeSO> CreateTestNodes()
        {
            CreateFolderRecursive(NodeRoot);

            var nodes = new List<DialogueNodeSO>
            {
                CreateNode("meta_interview_start", NodeType.Dialogue, "bg_interview_waiting_room", new[]
                {
                    Line("", "Som hon muoi bay phut.", "minh", "neutral"),
                    Line("", "Cung tot. It nhat khong co ly do de do loi cho ket xe.", "minh", "neutral"),
                    Line("", "CV gui di nhieu den muc may dong gioi thieu nghe nhu cua nguoi khac.", "minh", "neutral"),
                    Line("", "\"Chiu duoc ap luc.\""),
                    Line("", "Minh viet cau do hoi de.", "minh", "tired"),
                    Line("", "Me nhan tu sang: \"Cu binh tinh.\""),
                    Line("", "Minh chua tra loi. Khong phai vi ban.", "minh", "tired"),
                    Line("Le tan", "Anh Minh?"),
                    Line("Minh", "Vang.", "minh", "neutral"),
                    Line("Le tan", "Ben trong moi anh."),
                    Line("", "Co nhung canh cua nhin binh thuong thoi.", "minh", "neutral"),
                    Line("", "Chi la sau khi buoc qua, minh phai chon mot doi khac.", "minh", "neutral")
                }, "meta_interview_choice"),
                CreateNode("meta_interview_choice", NodeType.Choice, "bg_interview_room_pov", new[]
                {
                    Line("Nguoi phong van", "Ho so cua em kha on."),
                    Line("Nguoi phong van", "Ben anh co hai huong muon trao doi truoc khi chot."),
                    Line("Nguoi phong van", "Mot ben la startup. Luong cao hon, toc do nhanh hon."),
                    Line("Nguoi phong van", "Mot ben la cong ty on dinh. It hao nhoang hon, nhung nhip lam viec de tho hon."),
                    Line("", "Luong cao hon. Minh nghi den tien nha, tien gui ve, va cai tin nhan chua tra loi cua me."),
                    Line("", "On dinh hon. Minh nghi den mot buoi toi ve nha luc troi con sang."),
                    Line("", "Mot ben nghe nhu co hoi. Mot ben nghe nhu duong lui."),
                    Line("Nguoi phong van", "Em muon mot cong viec nhu the nao?"),
                    Line("", "Minh nhin hai tap ho so tren ban."),
                    Line("", "Chon cai nao cung co ly. Va cung co thu minh se phai bo lai.")
                }, null),
                CreateNode("b1_intro", NodeType.Dialogue, "bg_startup_night", new[]
                {
                    Line("", "Ba thang sau, van phong sang nhu mot thanh pho nho khong ngu."),
                    Line("Minh", "Chi can qua dot release nay thoi.", "minh", "tired")
                }, "b1_corp_d1"),
                CreateNode("b1_corp_d1", NodeType.Choice, "bg_startup_night", new[]
                {
                    Line("Lead", "Toi nay can o lai fix gap. Em theo duoc chu?")
                }, null),
                CreateNode("b1_corp_d2", NodeType.Dialogue, "bg_startup_night", new[]
                {
                    Line("", "Ngay tiep theo den nhanh hon ca giac ngu cua Minh."),
                    Line("Minh", "Inbox chua kip tat thi ticket moi da den.", "minh", "tired")
                }, "b1_corp_ot_01"),
                CreateNode("b1_corp_ot_01", NodeType.Dialogue, "bg_startup_night", new[]
                {
                    Line("", "Dong ho qua nua dem. Tin nhan tu me van chua duoc tra loi."),
                    Line("Minh", "Ngay mai minh se nghi som hon.", "minh", "stressed")
                }, "b1_corp_client"),
                CreateNode("b1_corp_client", NodeType.Choice, "bg_startup_night", new[]
                {
                    Line("Khach hang", "Ben anh can sua ngay trong hom nay. Viec nay em xu ly duoc ma?")
                }, null),
                CreateNode("b1_corp_toxic", NodeType.Dialogue, "bg_startup_night", new[]
                {
                    Line("Lead", "O day ai cung ap luc. Em dung lam minh dac biet."),
                    Line("Minh", "Da. Em hieu.", "minh", "stressed")
                }, "b1_corp_quit"),
                CreateNode("b1_corp_quit", NodeType.Choice, "bg_startup_night", new[]
                {
                    Line("", "La don nghi viec nam trong draft. Con tro chuot nhap nhay nhu hoi cau cuoi cung.")
                }, null),
                CreateNode("b1_freefall_start", NodeType.Dialogue, "bg_interview_room", new[]
                {
                    Line("", "Khong co lich standup. Khong co tin nhan luc nua dem. Chi co tien nha sap den."),
                    Line("Minh", "Tu do nghe nhe hon khi con tien tiet kiem.", "minh", "neutral")
                }, "b1_freefall_cv01"),
                CreateNode("b1_freefall_cv01", NodeType.Dialogue, "bg_interview_room", new[]
                {
                    Line("", "Minh sua CV den lan thu muoi hai. Moi dong deu co ve dung, nhung khong co dong nao thay doi duoc ngay hom nay.")
                }, "b1_freefall_reject01"),
                CreateNode("b1_freefall_reject01", NodeType.Dialogue, "bg_interview_room", new[]
                {
                    Line("", "Email tu choi den vao buoi chieu. Lich su ung tuyen dai them mot dong im lang."),
                    Line("Minh", "Khong sao. Chua phai het.", "minh", "tired")
                }, "b1_freefall_money_warn"),
                CreateNode("b1_freefall_money_warn", NodeType.Dialogue, "bg_interview_room", new[]
                {
                    Line("", "Tai khoan con du mot thang. Co the it hon neu xe lai hu."),
                    Line("Minh", "Minh can viec gi do ngay.", "minh", "stressed")
                }, "b1_freefall_decision"),
                CreateNode("b1_freefall_decision", NodeType.Choice, "bg_street_night", new[]
                {
                    Line("", "Ung dung giao hang hien nut dang ky. Khong ai hoi Minh co san sang khong.")
                }, null),
                CreateNode("b1_shipper_start", NodeType.Dialogue, "bg_street_night", new[]
                {
                    Line("", "Dem dau tien tren duong. Dien thoai rung voi ba don moi.")
                }, null),
                CreateNode("b1_shipper_meet_ngan", NodeType.Dialogue, "bg_street_night", new[]
                {
                    Line("Ngan", "Anh lay don 23 phai khong? Nhanh len, mi sap truong no roi.", "ngan", "dry_humor"),
                    Line("Minh", "Cam on. Nghe nhu loi chuc may man vay.", "minh", "tired")
                }, "b1_shipper_meet_linh"),
                CreateNode("b1_shipper_meet_linh", NodeType.Choice, "bg_flower_shop_day", new[]
                {
                    Line("Linh", "Anh giao hoa toi dia chi nay giup em nhe. Di cham cung duoc, dung de uot.")
                }, null),
                CreateNode("b1_shipper_linh_02", NodeType.Choice, "bg_flower_shop_day", new[]
                {
                    Line("Linh", "Hom qua anh trong met. Hom nay do hon chua?", "linh", "concerned")
                }, null),
                CreateNode("b1_shipper_linh_03", NodeType.Choice, "bg_flower_shop_day", new[]
                {
                    Line("Linh", "Luc nao can nghi, ghe tiem em. Khong can mua gi dau.", "linh", "warm")
                }, null),
                CreateNode("b1_shipper_tired", NodeType.Dialogue, "bg_street_night", new[]
                {
                    Line("", "Mua nho hat, nhung nguoi Minh nhu bi dem ngan lan."),
                    Line("Minh", "Chi them mot don nua.", "minh", "stressed")
                }, "b1_collapse_trigger"),
                CreateNode("b1_collapse_trigger", NodeType.Choice, "bg_street_night", new[]
                {
                    Line("", "Man hinh dien thoai nhoe di. Ten Linh nam trong danh sach gan nhat.")
                }, null),
                CreateNode("b1_collapse_saved", NodeType.Dialogue, "bg_flower_shop_day", new[]
                {
                    Line("Linh", "Anh dung co xin loi vi da met.", "linh", "concerned"),
                    Line("Minh", "Anh khong biet minh co the goi ai.", "minh", "tired")
                }, "b1_ending_rise"),
                CreateNode("b1_ending_rise", NodeType.Ending, "bg_flower_shop_day", new DialogueLine[] { }, null),
                CreateNode("b1_collapse_hospital", NodeType.Dialogue, "bg_hospital", new[]
                {
                    Line("", "Minh tinh day trong phong benh nho. Dien thoai het pin. Khong co cuoc goi nho."),
                    Line("Minh", "Hoa ra im lang cung co tieng.", "minh", "tired")
                }, "b1_ending_alone"),
                CreateNode("b1_ending_alone", NodeType.Ending, "bg_hospital", new DialogueLine[] { }, null)
            };

            AddChoice(nodes[1], "Nhan offer startup luong cao", "b1_intro",
                new EffectData { statType = StatType.Stress, amount = 5 },
                new EffectData { statType = StatType.Energy, amount = -5 });

            var stableChoice = new ChoiceData { text = "Chon cong ty on dinh", nextNodeId = "b1_intro" };
            stableChoice.conditions.Add(new ConditionData { kind = ConditionKind.Stat, statType = StatType.Affection, comparison = ConditionOperator.GreaterOrEqual, value = 999 });
            nodes[1].choices.Add(stableChoice);
            AddChoice(FindNode(nodes, "b1_corp_d1"), "O lai lam tiep", "b1_corp_d2",
                new EffectData { statType = StatType.Energy, amount = -20 },
                new EffectData { statType = StatType.Stress, amount = 15 },
                new EffectData { statType = StatType.Money, amount = 150000 });
            AddChoice(FindNode(nodes, "b1_corp_d1"), "Tu choi nhe, ve ngu", "b1_corp_d2",
                new EffectData { statType = StatType.Energy, amount = 10 },
                new EffectData { statType = StatType.Stress, amount = -5 });
            AddChoice(FindNode(nodes, "b1_corp_client"), "Nhan viec, sua den toi", "b1_corp_toxic",
                new EffectData { statType = StatType.Energy, amount = -15 },
                new EffectData { statType = StatType.Stress, amount = 15 },
                new EffectData { statType = StatType.Money, amount = 120000 });
            AddChoice(FindNode(nodes, "b1_corp_client"), "Hoi lai deadline thuc te", "b1_corp_toxic",
                new EffectData { statType = StatType.Stress, amount = 8 });
            AddChoice(FindNode(nodes, "b1_corp_quit"), "Gui don nghi viec", "b1_freefall_start",
                new EffectData { statType = StatType.Stress, amount = -10 },
                new EffectData { statType = StatType.Money, amount = -300000 });
            AddChoice(FindNode(nodes, "b1_corp_quit"), "Xoa draft, tiep tuc chiu", "b1_freefall_start",
                new EffectData { statType = StatType.Energy, amount = -20 },
                new EffectData { statType = StatType.Stress, amount = 20 });
            AddChoice(FindNode(nodes, "b1_freefall_decision"), "Dang ky giao hang", "b1_shipper_start",
                new EffectData { statType = StatType.Money, amount = -500000 },
                new EffectData { statType = StatType.Stress, amount = 5 });
            FindNode(nodes, "b1_shipper_start").showShipperRoutePopup = true;
            FindNode(nodes, "b1_shipper_start").shipperRouteNextNodeId = "b1_shipper_meet_ngan";
            AddChoice(FindNode(nodes, "b1_shipper_meet_linh"), "Che mua cho bo hoa", "b1_shipper_linh_02",
                new EffectData { kind = EffectKind.SetMetLinh, boolValue = true },
                new EffectData { statType = StatType.Affection, amount = 10 },
                new EffectData { statType = StatType.Energy, amount = -5 });
            AddChoice(FindNode(nodes, "b1_shipper_meet_linh"), "Giao nhanh roi di", "b1_shipper_linh_02",
                new EffectData { kind = EffectKind.SetMetLinh, boolValue = true },
                new EffectData { statType = StatType.Affection, amount = 5 });
            AddChoice(FindNode(nodes, "b1_shipper_linh_02"), "Noi that la van met", "b1_shipper_linh_03",
                new EffectData { kind = EffectKind.SetMetLinh, boolValue = true },
                new EffectData { statType = StatType.Affection, amount = 10 },
                new EffectData { statType = StatType.Stress, amount = -5 });
            AddChoice(FindNode(nodes, "b1_shipper_linh_02"), "Cuoi cho qua chuyen", "b1_shipper_linh_03",
                new EffectData { kind = EffectKind.SetMetLinh, boolValue = true },
                new EffectData { statType = StatType.Affection, amount = 5 });
            AddChoice(FindNode(nodes, "b1_shipper_linh_03"), "Nhan loi ghe lai khi can", "b1_shipper_tired",
                new EffectData { kind = EffectKind.SetMetLinh, boolValue = true },
                new EffectData { statType = StatType.Affection, amount = 10 },
                new EffectData { statType = StatType.Stress, amount = -5 });
            AddChoice(FindNode(nodes, "b1_shipper_linh_03"), "Noi minh khong sao", "b1_shipper_tired",
                new EffectData { kind = EffectKind.SetMetLinh, boolValue = true },
                new EffectData { statType = StatType.Affection, amount = 5 });

            var callLinh = new ChoiceData { text = "Goi Linh", nextNodeId = "b1_collapse_saved" };
            callLinh.conditions.Add(new ConditionData { kind = ConditionKind.Stat, statType = StatType.Affection, comparison = ConditionOperator.GreaterOrEqual, value = 30 });
            callLinh.conditions.Add(new ConditionData { kind = ConditionKind.MetLinh, comparison = ConditionOperator.Equal, value = 1 });
            FindNode(nodes, "b1_collapse_trigger").choices.Add(callLinh);

            AddChoice(FindNode(nodes, "b1_collapse_trigger"), "Khong goi ai", "b1_collapse_hospital",
                new EffectData { statType = StatType.Stress, amount = 10 });

            FindNode(nodes, "b1_ending_rise").endingTitle = "Ending: Co nguoi goi lai";
            FindNode(nodes, "b1_ending_rise").endingBody = "Minh chua lap tuc on hon. Nhung lan nay, anh khong bien mat mot minh.";
            FindNode(nodes, "b1_ending_alone").endingTitle = "Ending: Mot minh trong phong trang";
            FindNode(nodes, "b1_ending_alone").endingBody = "Khong phai moi ket thuc deu on ao. Co nhung ngay chi de lai mot khoang trong rat lau.";

            SetNodeAudio(nodes);

            foreach (var node in nodes)
            {
                EditorUtility.SetDirty(node);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            UpdateDialogueNodeRegistry(nodes);
            return nodes;
        }

        [MenuItem("IfOnly/Setup/Create Bootstrap Scene")]
        public static void CreateBootstrapSceneMenu()
        {
            CreateBootstrapScene(CreateTestNodes());
        }

        [MenuItem("IfOnly/Setup/Repair Bootstrap Dialogue Nodes")]
        public static void RepairBootstrapDialogueNodes()
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.OpenScene(BootstrapScenePath, OpenSceneMode.Single);
            var runner = Object.FindFirstObjectByType<DialogueRunner>();
            if (runner == null)
            {
                throw new System.InvalidOperationException("Cannot repair Bootstrap: DialogueRunner is missing. Run Create Bootstrap Scene instead.");
            }

            var nodes = CreateTestNodes();
            EnsureRequiredNodes(nodes);
            SetNodeList(runner, nodes);
            EditorUtility.SetDirty(runner);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"Repaired Bootstrap DialogueRunner with {nodes.Count} dialogue nodes.");
        }

        private static void CreateBootstrapScene(IReadOnlyList<DialogueNodeSO> nodes)
        {
            EnsureRequiredNodes(nodes);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.08f, 0.09f);
            camera.orthographic = true;
            cameraObject.tag = "MainCamera";

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();

            var managers = new GameObject("Managers");
            managers.AddComponent<GlobalStateManager>();
            var runtimeSettings = managers.AddComponent<RuntimeAppSettings>();
            SetBool(runtimeSettings, "flipPortraitForSimulator", true);
            var saveLoadManager = managers.AddComponent<SaveLoadManager>();
            var shipperManager = managers.AddComponent<ShipperManager>();
            var audioManager = managers.AddComponent<AudioManager>();
            SetObject(audioManager, "musicA", managers.AddComponent<AudioSource>());
            SetObject(audioManager, "musicB", managers.AddComponent<AudioSource>());
            SetObject(audioManager, "ambienceSource", managers.AddComponent<AudioSource>());
            SetObject(audioManager, "oneShotSource", managers.AddComponent<AudioSource>());
            SetAudioLists(audioManager);

            var canvasObject = new GameObject("Canvas");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 1f;
            canvasObject.AddComponent<GraphicRaycaster>();

            var bgRoot = CreatePanel(canvasObject.transform, "BackgroundRoot", Stretch(), new Color(0.09f, 0.09f, 0.1f, 1f));
            var bgBack = CreateImage(bgRoot.transform, "Back", Stretch(), Color.white);
            var bgFront = CreateImage(bgRoot.transform, "Front", Stretch(), new Color(1f, 1f, 1f, 0f));
            var bgRenderer = bgRoot.AddComponent<BackgroundRenderer>();
            SetObject(bgRenderer, "frontImage", bgFront);
            SetObject(bgRenderer, "backImage", bgBack);
            SetBackgroundList(bgRenderer);
            bgRoot.AddComponent<SubtleBackgroundMotion>();

            var safeAreaRoot = CreatePanel(canvasObject.transform, "SafeArea", Stretch(), new Color(0f, 0f, 0f, 0f));
            safeAreaRoot.AddComponent<SafeAreaFitter>();

            var characterRoot = CreatePanel(safeAreaRoot.transform, "CharacterRoot", Anchored(0.5f, 0.46f, 640, 920), new Color(1f, 1f, 1f, 0f));
            var characterImage = characterRoot.GetComponent<Image>();
            var characterDisplay = characterRoot.AddComponent<CharacterDisplay>();
            SetObject(characterDisplay, "characterImage", characterImage);
            SetCharacterList(characterDisplay);

            var statsPanel = CreatePanel(safeAreaRoot.transform, "StatsHeader", TopStretch(118), new Color(0f, 0f, 0f, 0.45f));
            var energy = CreateText(statsPanel.transform, "EnergyText", "Energy: 70", LeftSlot(0), 32, TextAnchor.MiddleCenter);
            var stress = CreateText(statsPanel.transform, "StressText", "Stress: 15", LeftSlot(1), 32, TextAnchor.MiddleCenter);
            var money = CreateText(statsPanel.transform, "MoneyText", "Money: 2000000", LeftSlot(2), 32, TextAnchor.MiddleCenter);
            var affection = CreateText(statsPanel.transform, "AffectionText", "Affection: 0", LeftSlot(3), 32, TextAnchor.MiddleCenter);

            var pauseButton = CreateButton(statsPanel.transform, "PauseButton", "||", RightBox(86, 86), 30);

            var dialoguePanel = CreatePanel(safeAreaRoot.transform, "DialoguePanel", BottomStretch(430), new Color(0.04f, 0.04f, 0.05f, 0.82f));
            var speaker = CreateText(dialoguePanel.transform, "SpeakerText", "", new RectSpec(44, -34, 992, 56, Anchor.TopStretch), 34, TextAnchor.MiddleLeft);
            var body = CreateText(dialoguePanel.transform, "BodyText", "", new RectSpec(44, -106, 992, 180, Anchor.TopStretch), 40, TextAnchor.UpperLeft);
            var advance = CreateButton(dialoguePanel.transform, "AdvanceButton", "Tiep", new RectSpec(760, 310, 260, 84, Anchor.TopLeft), 34);

            var choicePanel = CreatePanel(safeAreaRoot.transform, "ChoicePanel", new RectSpec(44, -680, 992, 280, Anchor.BottomStretch), new Color(0f, 0f, 0f, 0f));
            AddVerticalLayout(choicePanel, 14, 0, 0, 0, 0);
            var choiceTemplate = CreateButton(choicePanel.transform, "ChoiceButtonTemplate", "Choice", new RectSpec(0, 0, 992, 74, Anchor.TopStretch), 30);
            choiceTemplate.gameObject.SetActive(false);

            var endingPanel = CreatePanel(safeAreaRoot.transform, "EndingPanel", Stretch(), new Color(0.02f, 0.02f, 0.025f, 0.94f));
            var endingTitle = CreateText(endingPanel.transform, "EndingTitle", "Ending", Anchored(0.5f, 0.58f, 900, 96), 54, TextAnchor.MiddleCenter);
            var endingBody = CreateText(endingPanel.transform, "EndingBody", "", Anchored(0.5f, 0.48f, 860, 300), 36, TextAnchor.UpperCenter);
            endingPanel.SetActive(false);

            var shipperPanel = CreatePanel(safeAreaRoot.transform, "ShipperRoutePanel", Stretch(), new Color(0f, 0f, 0f, 0.72f));
            CreateText(shipperPanel.transform, "Title", "Chon don giao", Anchored(0.5f, 0.64f, 760, 72), 46, TextAnchor.MiddleCenter);
            var routeContainer = CreatePanel(shipperPanel.transform, "RouteOptions", Anchored(0.5f, 0.48f, 900, 360), new Color(0f, 0f, 0f, 0f)).transform;
            AddVerticalLayout(routeContainer.gameObject, 16, 0, 0, 0, 0);
            var routeTemplate = CreateButton(routeContainer, "RouteButtonTemplate", "Route", new RectSpec(0, 0, 900, 92, Anchor.TopStretch), 30);
            routeTemplate.gameObject.SetActive(false);
            var shipperPopup = canvasObject.AddComponent<ShipperRoutePopup>();
            SetObject(shipperPopup, "shipperManager", shipperManager);
            SetObject(shipperPopup, "panel", shipperPanel);
            SetObject(shipperPopup, "optionContainer", routeContainer);
            SetObject(shipperPopup, "optionButtonPrefab", routeTemplate);

            var mainMenuPanel = CreatePanel(safeAreaRoot.transform, "MainMenuPanel", Stretch(), new Color(0.02f, 0.02f, 0.025f, 0.92f));
            CreateText(mainMenuPanel.transform, "Title", "Neu Nhu...", Anchored(0.5f, 0.64f, 760, 92), 58, TextAnchor.MiddleCenter);
            CreateText(mainMenuPanel.transform, "Subtitle", "Mot ngay, Minh dung lai va tu hoi minh con muon gi.", Anchored(0.5f, 0.56f, 820, 120), 34, TextAnchor.MiddleCenter);
            var mainNewGameButton = CreateButton(mainMenuPanel.transform, "NewGameButton", "Bat dau moi", Anchored(0.5f, 0.43f, 420, 88), 34);
            var mainContinueButton = CreateButton(mainMenuPanel.transform, "ContinueButton", "Tiep tuc", Anchored(0.5f, 0.35f, 420, 88), 34);
            var mainSettingsButton = CreateButton(mainMenuPanel.transform, "SettingsButton", "Cai dat", Anchored(0.5f, 0.27f, 420, 88), 34);
            var mainMenu = canvasObject.AddComponent<MainMenuView>();
            SetObject(mainMenu, "panel", mainMenuPanel);
            SetObject(mainMenu, "continueButton", mainContinueButton);

            var advisoryPanel = CreatePanel(safeAreaRoot.transform, "ContentAdvisoryPanel", Stretch(), new Color(0f, 0f, 0f, 0.78f));
            CreateText(advisoryPanel.transform, "Title", "Luu y noi dung", Anchored(0.5f, 0.62f, 840, 80), 48, TextAnchor.MiddleCenter);
            CreateText(advisoryPanel.transform, "Body", "Game co chu de ap luc cong viec, met moi va co don. Hay tam dung khi ban can.", Anchored(0.5f, 0.52f, 840, 180), 34, TextAnchor.MiddleCenter);
            var advisoryButton = CreateButton(advisoryPanel.transform, "AcceptButton", "Toi da hieu", Anchored(0.5f, 0.39f, 360, 84), 34);
            var advisory = canvasObject.AddComponent<ContentAdvisoryModal>();
            SetObject(advisory, "panel", advisoryPanel);
            SetBool(advisory, "showOnStart", false);
            UnityEventTools.AddPersistentListener(advisoryButton.onClick, advisory.Accept);

            var pausePanel = CreatePanel(safeAreaRoot.transform, "PausePanel", Stretch(), new Color(0f, 0f, 0f, 0.7f));
            CreateText(pausePanel.transform, "Title", "Tam dung", Anchored(0.5f, 0.56f, 600, 80), 52, TextAnchor.MiddleCenter);
            var resumeButton = CreateButton(pausePanel.transform, "ResumeButton", "Tiep tuc", Anchored(0.5f, 0.47f, 320, 84), 34);
            var saveButton = CreateButton(pausePanel.transform, "SaveButton", "Luu", Anchored(0.5f, 0.40f, 320, 84), 34);
            var loadButton = CreateButton(pausePanel.transform, "LoadButton", "Tai lai", Anchored(0.5f, 0.33f, 320, 84), 34);
            var newGameButton = CreateButton(pausePanel.transform, "NewGameButton", "Choi lai", Anchored(0.5f, 0.26f, 320, 84), 34);
            var debugButton = CreateButton(pausePanel.transform, "DebugButton", "Debug", Anchored(0.5f, 0.19f, 320, 84), 34);
            CreateText(pausePanel.transform, "MusicVolumeLabel", "Nhac nen", Anchored(0.35f, 0.11f, 260, 48), 28, TextAnchor.MiddleLeft);
            var musicSlider = CreateSlider(pausePanel.transform, "MusicVolumeSlider", Anchored(0.58f, 0.11f, 360, 48), 0.75f);
            CreateText(pausePanel.transform, "AmbienceVolumeLabel", "Am nen", Anchored(0.35f, 0.06f, 260, 48), 28, TextAnchor.MiddleLeft);
            var ambienceSlider = CreateSlider(pausePanel.transform, "AmbienceVolumeSlider", Anchored(0.58f, 0.06f, 360, 48), 0.7f);
            var pauseMenu = canvasObject.AddComponent<PauseMenu>();
            SetObject(pauseMenu, "panel", pausePanel);
            UnityEventTools.AddPersistentListener(pauseButton.onClick, pauseMenu.Toggle);
            UnityEventTools.AddPersistentListener(resumeButton.onClick, pauseMenu.Toggle);
            pausePanel.SetActive(false);
            shipperPanel.SetActive(false);
            advisoryPanel.SetActive(false);

            var debugPanel = CreatePanel(safeAreaRoot.transform, "PrototypeDebugPanel", Stretch(), new Color(0f, 0f, 0f, 0.82f));
            CreateText(debugPanel.transform, "Title", "Prototype Debug", Anchored(0.5f, 0.70f, 760, 72), 44, TextAnchor.MiddleCenter);
            var debugStartButton = CreateButton(debugPanel.transform, "JumpStartButton", "Jump: Start", Anchored(0.5f, 0.60f, 520, 78), 30);
            var debugShipperButton = CreateButton(debugPanel.transform, "JumpShipperButton", "Jump: Shipper Popup", Anchored(0.5f, 0.52f, 520, 78), 30);
            var debugSavedButton = CreateButton(debugPanel.transform, "JumpSavedEndingButton", "Test Saved Ending Gate", Anchored(0.5f, 0.44f, 520, 78), 30);
            var debugHospitalButton = CreateButton(debugPanel.transform, "JumpHospitalEndingButton", "Test Hospital Ending", Anchored(0.5f, 0.36f, 520, 78), 30);
            var resetAdvisoryButton = CreateButton(debugPanel.transform, "ResetAdvisoryButton", "Reset Advisory", Anchored(0.5f, 0.28f, 520, 78), 30);
            var closeDebugButton = CreateButton(debugPanel.transform, "CloseDebugButton", "Close", Anchored(0.5f, 0.18f, 360, 78), 30);
            var prototypeDebug = canvasObject.AddComponent<PrototypeDebugPanel>();
            SetObject(prototypeDebug, "panel", debugPanel);
            SetObject(prototypeDebug, "contentAdvisoryModal", advisory);
            SetObject(prototypeDebug, "pauseMenu", pauseMenu);
            debugPanel.SetActive(false);

            var runnerObject = new GameObject("DialogueRunner");
            var runner = runnerObject.AddComponent<DialogueRunner>();
            var view = canvasObject.AddComponent<DialogueView>();
            SetObject(view, "speakerText", speaker);
            SetObject(view, "bodyText", body);
            SetObject(view, "advanceButton", advance);
            SetObject(view, "choiceContainer", choicePanel.transform);
            SetObject(view, "choiceButtonPrefab", choiceTemplate);
            SetObject(view, "energyText", energy);
            SetObject(view, "stressText", stress);
            SetObject(view, "moneyText", money);
            SetObject(view, "affectionText", affection);
            SetObject(view, "endingPanel", endingPanel);
            SetObject(view, "endingTitleText", endingTitle);
            SetObject(view, "endingBodyText", endingBody);
            SetObject(view, "audioManager", audioManager);
            SetObject(runner, "dialogueView", view);
            SetObject(runner, "backgroundRenderer", bgRenderer);
            SetObject(runner, "characterDisplay", characterDisplay);
            SetObject(runner, "audioManager", audioManager);
            SetObject(runner, "saveLoadManager", saveLoadManager);
            SetObject(runner, "shipperRoutePopup", shipperPopup);
            SetObject(runner, "nodeRegistry", AssetDatabase.LoadAssetAtPath<DialogueNodeRegistry>(DialogueRegistryPath));
            SetBool(runner, "loadSaveOnStart", false);
            SetBool(runner, "startAutomatically", false);
            SetNodeList(runner, nodes);
            SetObject(mainMenu, "dialogueRunner", runner);
            SetObject(mainMenu, "saveLoadManager", saveLoadManager);
            SetObject(mainMenu, "contentAdvisoryModal", advisory);
            SetObject(mainMenu, "settingsMenu", pauseMenu);
            SetObject(prototypeDebug, "dialogueRunner", runner);
            UnityEventTools.AddPersistentListener(mainNewGameButton.onClick, mainMenu.NewGame);
            UnityEventTools.AddPersistentListener(mainContinueButton.onClick, mainMenu.ContinueGame);
            UnityEventTools.AddPersistentListener(mainSettingsButton.onClick, mainMenu.OpenSettings);
            UnityEventTools.AddPersistentListener(saveButton.onClick, runner.SaveGame);
            UnityEventTools.AddPersistentListener(loadButton.onClick, runner.LoadGame);
            UnityEventTools.AddPersistentListener(loadButton.onClick, pauseMenu.Toggle);
            UnityEventTools.AddPersistentListener(newGameButton.onClick, mainMenu.NewGame);
            UnityEventTools.AddPersistentListener(newGameButton.onClick, pauseMenu.Toggle);
            UnityEventTools.AddPersistentListener(debugButton.onClick, prototypeDebug.Toggle);
            UnityEventTools.AddPersistentListener(debugStartButton.onClick, prototypeDebug.JumpToStart);
            UnityEventTools.AddPersistentListener(debugShipperButton.onClick, prototypeDebug.JumpToShipper);
            UnityEventTools.AddPersistentListener(debugSavedButton.onClick, prototypeDebug.JumpToCollapseSavedTest);
            UnityEventTools.AddPersistentListener(debugHospitalButton.onClick, prototypeDebug.JumpToCollapseHospitalTest);
            UnityEventTools.AddPersistentListener(resetAdvisoryButton.onClick, prototypeDebug.ResetContentAdvisory);
            UnityEventTools.AddPersistentListener(closeDebugButton.onClick, prototypeDebug.Hide);
            UnityEventTools.AddPersistentListener(musicSlider.onValueChanged, audioManager.SetMusicVolume);
            UnityEventTools.AddPersistentListener(ambienceSlider.onValueChanged, audioManager.SetAmbienceVolume);

            EditorSceneManager.SaveScene(scene, BootstrapScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BootstrapScenePath, true) };
        }

        private static DialogueLine Line(string speaker, string text)
        {
            return new DialogueLine { speaker = speaker, text = text, characterId = "", expression = "" };
        }

        private static DialogueLine Line(string speaker, string text, string characterId, string expression)
        {
            return new DialogueLine { speaker = speaker, text = text, characterId = characterId, expression = expression };
        }

        private static DialogueNodeSO FindNode(IEnumerable<DialogueNodeSO> nodes, string id)
        {
            foreach (var node in nodes)
            {
                if (node.nodeId == id)
                {
                    return node;
                }
            }

            return null;
        }

        private static void SetNodeAudio(IEnumerable<DialogueNodeSO> nodes)
        {
            foreach (var node in nodes)
            {
                switch (node.backgroundId)
                {
                    case "bg_startup_night":
                        node.musicId = "music_startup";
                        node.ambienceId = "amb_office_ac";
                        break;
                    case "bg_street_night":
                        node.musicId = "music_street_night";
                        node.ambienceId = "amb_street_night";
                        break;
                    case "bg_flower_shop_day":
                        node.musicId = "music_flower_shop";
                        node.ambienceId = "amb_flower_shop";
                        break;
                    case "bg_hospital":
                        node.musicId = "music_ending_hollow";
                        node.ambienceId = "amb_hospital";
                        break;
                    default:
                        node.musicId = "music_main_menu";
                        node.ambienceId = "";
                        break;
                }
            }
        }

        private static DialogueNodeSO CreateNode(string id, NodeType type, string backgroundId, IEnumerable<DialogueLine> lines, string autoNext)
        {
            var path = $"{NodeRoot}/{id}.asset";
            var node = AssetDatabase.LoadAssetAtPath<DialogueNodeSO>(path);
            if (node == null)
            {
                node = ScriptableObject.CreateInstance<DialogueNodeSO>();
                AssetDatabase.CreateAsset(node, path);
            }

            node.nodeId = id;
            node.nodeType = type;
            node.backgroundId = backgroundId;
            node.lines = new List<DialogueLine>(lines);
            node.autoNextNodeId = autoNext;
            node.choices.Clear();
            return node;
        }

        private static void AddChoice(DialogueNodeSO node, string text, string nextNodeId, params EffectData[] effects)
        {
            node.choices.Add(new ChoiceData
            {
                text = text,
                nextNodeId = nextNodeId,
                effects = new List<EffectData>(effects)
            });
        }

        private static void UpdateDialogueNodeRegistry(IReadOnlyList<DialogueNodeSO> nodes)
        {
            CreateFolderRecursive(ResourceRoot);

            var registry = AssetDatabase.LoadAssetAtPath<DialogueNodeRegistry>(DialogueRegistryPath);
            if (registry == null)
            {
                registry = ScriptableObject.CreateInstance<DialogueNodeRegistry>();
                AssetDatabase.CreateAsset(registry, DialogueRegistryPath);
            }

            registry.nodes = new List<DialogueNodeSO>(nodes);
            EditorUtility.SetDirty(registry);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static List<DialogueNodeSO> LoadTestNodes()
        {
            var guids = AssetDatabase.FindAssets("t:DialogueNodeSO", new[] { NodeRoot });
            var nodes = new List<DialogueNodeSO>();
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var node = AssetDatabase.LoadAssetAtPath<DialogueNodeSO>(path);
                if (node != null)
                {
                    nodes.Add(node);
                }
                else
                {
                    Debug.LogWarning($"Dialogue node asset could not be loaded as DialogueNodeSO: {path}");
                }
            }

            return nodes;
        }

        private static void EnsureRequiredNodes(IReadOnlyList<DialogueNodeSO> nodes)
        {
            if (nodes == null || nodes.Count == 0)
            {
                throw new System.InvalidOperationException("No DialogueNodeSO assets loaded. Run IfOnly/Setup/Create Test Nodes first.");
            }

            var hasStartNode = false;
            foreach (var node in nodes)
            {
                if (node != null && node.nodeId == "meta_interview_start")
                {
                    hasStartNode = true;
                    break;
                }
            }

            if (!hasStartNode)
            {
                throw new System.InvalidOperationException("Missing required start node meta_interview_start. Run IfOnly/Setup/Create Test Nodes first.");
            }
        }

        private static void CreateFolderRecursive(string path)
        {
            var parts = path.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }

        private static GameObject CreatePanel(Transform parent, string name, RectSpec spec, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            ApplyRect(go.GetComponent<RectTransform>(), spec);
            return go;
        }

        private static Image CreateImage(Transform parent, string name, RectSpec spec, Color color)
        {
            var go = CreatePanel(parent, name, spec, color);
            return go.GetComponent<Image>();
        }

        private static Text CreateText(Transform parent, string name, string value, RectSpec spec, int size, TextAnchor anchor)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = new Color(0.94f, 0.91f, 0.86f);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            ApplyRect(go.GetComponent<RectTransform>(), spec);
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, RectSpec spec, int fontSize)
        {
            var go = CreatePanel(parent, name, spec, new Color(0.18f, 0.18f, 0.2f, 0.92f));
            var button = go.AddComponent<Button>();
            var layout = go.AddComponent<LayoutElement>();
            layout.preferredHeight = spec.size.y;
            layout.minHeight = Mathf.Min(72f, spec.size.y);
            CreateText(go.transform, "Label", label, Stretch(), fontSize, TextAnchor.MiddleCenter);
            return button;
        }

        private static Slider CreateSlider(Transform parent, string name, RectSpec spec, float value)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            ApplyRect(root.GetComponent<RectTransform>(), spec);
            var slider = root.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;

            var background = CreatePanel(root.transform, "Background", Stretch(), new Color(0.14f, 0.14f, 0.16f, 0.9f)).GetComponent<Image>();
            var fillArea = CreatePanel(root.transform, "Fill Area", Stretch(), new Color(0f, 0f, 0f, 0f));
            var fill = CreatePanel(fillArea.transform, "Fill", Stretch(), new Color(0.58f, 0.52f, 0.42f, 0.95f)).GetComponent<Image>();
            var handleArea = CreatePanel(root.transform, "Handle Slide Area", Stretch(), new Color(0f, 0f, 0f, 0f));
            var handle = CreatePanel(handleArea.transform, "Handle", Anchored(0.5f, 0.5f, 44, 44), new Color(0.93f, 0.88f, 0.78f, 1f)).GetComponent<Image>();

            slider.targetGraphic = handle;
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            background.raycastTarget = false;
            fill.raycastTarget = false;
            return slider;
        }

        private static void AddVerticalLayout(GameObject go, float spacing, int left, int right, int top, int bottom)
        {
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = new RectOffset(left, right, top, bottom);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
        }

        private static void ApplyRect(RectTransform rect, RectSpec spec)
        {
            rect.anchorMin = spec.anchorMin;
            rect.anchorMax = spec.anchorMax;
            rect.pivot = spec.pivot;
            rect.anchoredPosition = spec.position;
            rect.sizeDelta = spec.size;
        }

        private static void ApplyPortraitProjectSettings()
        {
            const string projectSettingsPath = "ProjectSettings/ProjectSettings.asset";
            if (!File.Exists(projectSettingsPath))
            {
                return;
            }

            var text = File.ReadAllText(projectSettingsPath);
            text = text.Replace("  allowedAutorotateToPortrait: 0", "  allowedAutorotateToPortrait: 1");
            text = text.Replace("  allowedAutorotateToPortraitUpsideDown: 1", "  allowedAutorotateToPortraitUpsideDown: 0");
            text = text.Replace("  allowedAutorotateToLandscapeRight: 1", "  allowedAutorotateToLandscapeRight: 0");
            text = text.Replace("  allowedAutorotateToLandscapeLeft: 1", "  allowedAutorotateToLandscapeLeft: 0");
            text = text.Replace("  useOSAutorotation: 1", "  useOSAutorotation: 0");
            File.WriteAllText(projectSettingsPath, text);
        }

        private static RectSpec Stretch() => new(Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        private static RectSpec TopStretch(float height) => new(new Vector2(0f, 1f), Vector2.one, new Vector2(0.5f, 1f), new Vector2(0f, -height / 2f), new Vector2(0f, height));
        private static RectSpec BottomStretch(float height) => new(Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, height / 2f), new Vector2(0f, height));
        private static RectSpec Anchored(float x, float y, float width, float height) => new(new Vector2(x, y), new Vector2(x, y), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
        private static RectSpec LeftSlot(int index) => new(new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(30f + index * 245f, 0f), new Vector2(230f, 86f));
        private static RectSpec RightBox(float width, float height) => new(new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-30f, 0f), new Vector2(width, height));

        private static void SetObject(Object target, string propertyName, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object target, string propertyName, bool value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).boolValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetNodeList(DialogueRunner runner, IReadOnlyList<DialogueNodeSO> nodes)
        {
            EnsureRequiredNodes(nodes);
            var serialized = new SerializedObject(runner);
            var property = serialized.FindProperty("nodes");
            property.arraySize = nodes.Count;
            for (var i = 0; i < nodes.Count; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = nodes[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(runner);

            serialized.Update();
            var validCount = 0;
            for (var i = 0; i < property.arraySize; i++)
            {
                if (property.GetArrayElementAtIndex(i).objectReferenceValue != null)
                {
                    validCount++;
                }
            }

            if (validCount != nodes.Count)
            {
                throw new System.InvalidOperationException($"DialogueRunner node bind failed: {validCount}/{nodes.Count} valid references. Check DialogueNodeSO import status, then run Create Test Nodes again.");
            }
        }

        private static void SetBackgroundList(BackgroundRenderer renderer)
        {
            var paths = Directory.Exists(GameRoot + "/Sprites/Backgrounds")
                ? Directory.GetFiles(GameRoot + "/Sprites/Backgrounds", "*.png", SearchOption.TopDirectoryOnly)
                : new string[0];

            var serialized = new SerializedObject(renderer);
            var property = serialized.FindProperty("backgrounds");
            property.arraySize = paths.Length;

            for (var i = 0; i < paths.Length; i++)
            {
                var unityPath = paths[i].Replace('\\', '/');
                var element = property.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("id").stringValue = Path.GetFileNameWithoutExtension(unityPath);
                element.FindPropertyRelative("sprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(unityPath);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetCharacterList(CharacterDisplay display)
        {
            var paths = Directory.Exists(GameRoot + "/Sprites/Characters")
                ? Directory.GetFiles(GameRoot + "/Sprites/Characters", "*.png", SearchOption.TopDirectoryOnly)
                : new string[0];

            var serialized = new SerializedObject(display);
            var property = serialized.FindProperty("sprites");
            property.arraySize = paths.Length;

            for (var i = 0; i < paths.Length; i++)
            {
                var unityPath = paths[i].Replace('\\', '/');
                var fileName = Path.GetFileNameWithoutExtension(unityPath);
                var split = fileName.Split('_');
                var expression = split.Length > 1 ? string.Join("_", split, 1, split.Length - 1) : "neutral";
                var element = property.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("characterId").stringValue = split.Length > 0 ? split[0] : fileName;
                element.FindPropertyRelative("expression").stringValue = expression;
                element.FindPropertyRelative("sprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(unityPath);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetAudioLists(AudioManager audioManager)
        {
            SetAudioList(audioManager, "music", GameRoot + "/Audio/Music");
            SetAudioList(audioManager, "ambience", GameRoot + "/Audio/Ambience");
            SetAudioList(audioManager, "sfx", GameRoot + "/Audio/SFX");
        }

        private static void SetAudioList(Object target, string propertyName, string folder)
        {
            var paths = Directory.Exists(folder)
                ? Directory.GetFiles(folder, "*.wav", SearchOption.TopDirectoryOnly)
                : new string[0];

            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(propertyName);
            property.arraySize = paths.Length;

            for (var i = 0; i < paths.Length; i++)
            {
                var unityPath = paths[i].Replace('\\', '/');
                var element = property.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("id").stringValue = Path.GetFileNameWithoutExtension(unityPath);
                element.FindPropertyRelative("clip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(unityPath);
                element.FindPropertyRelative("volume").floatValue = propertyName switch
                {
                    "music" => 0.45f,
                    "ambience" => 0.32f,
                    _ => 0.7f
                };
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private enum Anchor
        {
            TopLeft,
            TopStretch,
            BottomStretch
        }

        private readonly struct RectSpec
        {
            public readonly Vector2 anchorMin;
            public readonly Vector2 anchorMax;
            public readonly Vector2 pivot;
            public readonly Vector2 position;
            public readonly Vector2 size;

            public RectSpec(float x, float y, float width, float height, Anchor anchor)
            {
                anchorMin = anchor switch
                {
                    Anchor.TopStretch => new Vector2(0f, 1f),
                    Anchor.BottomStretch => new Vector2(0f, 0f),
                    _ => new Vector2(0f, 1f)
                };
                anchorMax = anchor switch
                {
                    Anchor.TopStretch => new Vector2(1f, 1f),
                    Anchor.BottomStretch => new Vector2(1f, 0f),
                    _ => new Vector2(0f, 1f)
                };
                pivot = anchor == Anchor.BottomStretch ? new Vector2(0f, 0f) : new Vector2(0f, 1f);
                position = new Vector2(x, y);
                size = new Vector2(width, height);
            }

            public RectSpec(Vector2 min, Vector2 max, Vector2 rectPivot, Vector2 rectPosition, Vector2 rectSize)
            {
                anchorMin = min;
                anchorMax = max;
                pivot = rectPivot;
                position = rectPosition;
                size = rectSize;
            }
        }
    }
}
#endif
