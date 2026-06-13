# Progress Report

Cap nhat boi Codex trong qua trinh thuc hien task.

## 2026-06-13

### Hoan thanh

- Tao folder structure `Assets/_Game` theo `task_breakdown.md`.
- Xac nhan project dang dung Unity 6, URP 2D va New Input System (`activeInputHandler: 1`).
- Khoi tao project-local skill `IfOnly/.codex/skills/ifonly-unity`.
- Them core data: `StatType`, `GameState`, `SaveData`, `GlobalStateManager`, `SaveLoadManager`.
- `ModifyStat` da clamp Energy/Stress/Affection 0-100 va phat event `OnStatChanged`.
- Them dialogue data/runtime: `DialogueNodeSO`, `ChoiceData`, `ConditionData`, `EffectData`, `ConditionEvaluator`, `EffectProcessor`, `DialogueRunner`.
- Them UI runtime: `DialogueView`, `BackgroundRenderer`, `CharacterDisplay`, `PauseMenu`, `ContentAdvisoryModal`, `ChapterTransitionPanel`.
- Them `ShipperManager` don gian voi 3 route option mau.
- Them Unity Editor tool `IfOnly/Setup/Run MVP Setup` de tao folder, settings, test nodes va scene/UI `Bootstrap`.
- Hoan thien project-local skill `ifonly-unity` voi workflow rieng cho repo.
- Cap nhat PlayerSettings: portrait, Product Name `Neu Nhu...`, Android package id `com.local.ifonly`.
- Generate va add 5 background MVP vao `Assets/_Game/Sprites/Backgrounds`.
- Generate va add 3 character base neutral alpha PNG vao `Assets/_Game/Sprites/Characters`.
- Cap nhat setup tool de import PNG thanh Sprite va tu gan danh sach background/character khi tao scene.
- Validate skill `ifonly-unity`: OK.
- Generate va add du character expression MVP:
  - Minh: neutral/tired/stressed/warm.
  - Linh: neutral/warm/concerned.
  - Ngan: neutral/tired/dry_humor.
- Chuan hoa character sprites ve `1024x1536` RGBA alpha PNG.
- Mo rong setup tool de tao Branch 1 vertical slice nodes: startup, freefall, shipper, Linh affection gate, 2 endings.
- Sua setup tool de parse expression co dau `_` nhu `dry_humor`.
- Them `AudioManager` voi music crossfade, ambience loop va volume setter.
- Ket noi `DialogueRunner` voi `musicId`/`ambienceId` tren `DialogueNodeSO`; setup tool tao san AudioSources.
- Them `ShipperRoutePopup` de hien 2-3 route option va apply Money/Energy/Stress.
- Cap nhat setup tool de tao san Shipper route popup UI panel/template.
- Them `VerticalLayoutGroup` cho choice panel va shipper route list de button khong chong len nhau.
- Static sanity check: skill validate OK, khong con marker viec do dang trong code/skill/report, du 10 character PNG.
- Generate 5 music placeholder, 6 ambience placeholder, 3 SFX placeholder WAV.
- Tao `Docs/audio_sources.md` ghi ro audio duoc procedural-generated locally, dung tam cho prototype.
- Cap nhat setup tool de import WAV, map music/ambience clips vao `AudioManager`, va gan audio ID theo background/node.
- Them autosave/load/save vao `DialogueRunner`; pause menu setup co nut `Luu` va `Tai lai`.
- Them `SafeAreaFitter` va setup tool tao root `SafeArea` cho UI tren mobile co notch.
- Them music/ambience volume sliders vao pause menu va bind voi `AudioManager`.
- Them SFX one-shot support trong `AudioManager`; `DialogueView` phat `sfx_ui_tap` va `sfx_choice_select`.
- Noi `ShipperRoutePopup` vao node `b1_shipper_start`: chon route apply stat roi chuyen sang `b1_shipper_meet_ngan`.
- Fix Safe Mode compile error: bo API orientation/autorotate khong ton tai trong Unity 6 khoi `IfOnlySetupTool`; portrait settings van duoc luu trong `ProjectSettings.asset`.
- Sau khi chay `Run MVP Setup`, xac nhan Unity da sinh `Bootstrap.unity` va 25 dialogue node assets.
- Sua setup tool de narration line khong hien character sprite mac dinh.
- Them `IfOnly/QA/Validate MVP Setup` de kiem tra scene, asset MVP, audio va dialogue graph trong Unity.
- Them `IfOnly/QA/Run Core Self Tests` cho stat clamp, money non-negative, affection gate va save data roundtrip ma khong can package test rieng.
- Them auto-load save khi start, `NewGame` reset state/delete save, va pause menu co nut `Choi lai`.
- Nut `Tai lai`/`Choi lai` trong pause menu se tu dong dong pause de game tiep tuc chay.
- Them `PrototypeDebugPanel` va setup UI debug trong pause menu: jump start, shipper popup, saved ending gate, hospital ending, reset advisory.
- Debug jump/reset advisory se dong pause menu va tra `Time.timeScale` ve 1 de tiep tuc test.
- Cap nhat `task_breakdown.md` de tick cac task da implement.
- Tao `Docs/playtest_guide.md` cho smoke test, fast branch test, 2 endings, save/load va mobile UI check.
- Fix `GlobalStateManager.ResetState` de giu nguyen instance `GameState`, tranh `ConditionEvaluator` doc stale state sau New Game/debug jump.
- Test pass lan 2: QA validator va core self tests da pass trong Unity.
- Them `RuntimeAppSettings` vao Managers de dat `Application.targetFrameRate = 30`, tat vSync runtime va giu man hinh khong sleep khi playtest.
- `SaveLoadManager` autosave khi app pause/quit de ho tro force quit resume.
- Mo rong `IfOnly/QA/Validate MVP Setup` de kiem tra Build Settings, product/package id, Ads/IAP package, va component can co trong `Bootstrap`.
- Tao `Docs/qa_checklist.md` tach automated/tool-assisted QA va manual playtest QA.
- Cap nhat `task_breakdown.md` tick cac muc QA da co runtime/tool support.
- Them `IfOnly/Build/Build Android Development APK` de build `Builds/Android/IfOnly_MVP.apk`.
- Them `MainMenuView` va setup tool tao Main Menu voi `Bat dau moi`, `Tiep tuc`, `Cai dat`.
- Content advisory khong tu che Main Menu nua; chi hien khi bam New Game/Continue khong co save va nguoi choi chua accept.
- `DialogueRunner` trong Bootstrap moi khong auto-start sau Main Menu; autosave lifecycle chi bat sau khi mot node gameplay duoc start de tranh tao save gia.
- Mo rong `IfOnly/QA/Validate MVP Setup` de yeu cau `MainMenuView` trong Bootstrap.
- Cap nhat `Docs/playtest_guide.md` cho flow Main Menu va Continue save.
- Fix loi bam `Bat dau moi` bi man hinh trang do `DialogueRunner.nodes` trong Bootstrap bi null refs.
- `DialogueRunner`/`MainMenuView` giu Main Menu lai va log ro neu start node that bai.
- Them `IfOnly/Setup/Repair Bootstrap Dialogue Nodes` de bind lai node assets vao Bootstrap hien tai.
- Mo rong QA validator de bat loi Bootstrap `DialogueRunner` khong co node refs hop le hoac thieu `meta_interview_start`.
- Tao `Docs/intro_interview_script.md` de luu kich ban mo dau phong van dang cho duyet.
- Dong bo design: bo lua chon `Ve nha` khoi man phong van; flow nay chi mo sau khi hoan thanh ca 2 nhanh va qua ket cuc/time loop dac biet.
- Generate va add `bg_interview_waiting_room.png`, `bg_interview_room_pov.png` vao `Sprites/Backgrounds`.
- Cap nhat `Create Test Nodes` theo `intro_interview_script.md`: phong cho co noi tam Minh, le tan goi vao, phong PV POV va 2 offer.
- Them `SubtleBackgroundMotion` va setup tool gan vao `BackgroundRoot` de nen drift/scale rat nhe.
- Fix setup tool de `Create Bootstrap Scene`/`Repair Bootstrap Dialogue Nodes` tu refresh tao node assets truoc khi bind, va fail som neu `DialogueRunner.nodes` van bind null.
- Khoa orientation portrait co dinh: `RuntimeAppSettings` set `Screen.orientation = Portrait`, `ProjectSettings.asset` tat OS autorotation, QA validator kiem tra portrait settings.
- Sua loi thoai PV: nguoi phong van nam dung "Ben anh", bo cau "khong to nao noi phan gia phai tra", thay bang noi tam Minh dang dan do giua tien/gui ve nha va nhip song on dinh.
- `CharacterDisplay` dat Minh lech trai khi hien sprite; cac line noi tam dau cua phong cho gan sprite Minh de anh xuat hien som.
- Fix lai `ProjectSettings.asset` khi Unity ghi `useOSAutorotation` ve `1`; can chay `IfOnly/Setup/Apply Player Settings` truoc QA neu gap lai loi orientation.
- Them `DialogueNodeRegistry` trong `Resources` lam fallback runtime neu scene `DialogueRunner.nodes` bi null refs; QA chap nhan registry hop le thay vi chan gameplay.
- Them `flipPortraitForSimulator` vao `RuntimeAppSettings` va setup scene bat mac dinh de xu ly Simulator dang bi dao nguoc 180 do.
- Tang log/guard cho `MainMenuView.NewGame`: neu thieu `DialogueRunner` hoac start node fail se bao ro tren Console; neu gameplay da start nhung `ContentAdvisory` dang che man hinh cung co log rieng.
- `ContentAdvisoryModal.ShowIfNeeded` tra ve trang thai dang hien modal de phan biet gameplay loi voi gameplay bi modal che.
- Sua setup tool de nut `Choi lai` trong pause menu dung chung flow `MainMenuView.NewGame`, tranh goi truc tiep `DialogueRunner.NewGame` ma khong dong UI dung cach.
- Tao Git repo moi cho project `IfOnly`, them `.gitignore` Unity va stage cac file can version: `Assets`, `Packages`, `ProjectSettings`, `Docs`, `.codex`, `.vsconfig`.

### Can lam tiep

- Chay lai `IfOnly/Setup/Configure Sprite Imports` de import 2 background moi thanh Sprite neu Unity chua tu import.
- Chay lai `IfOnly/Setup/Create Bootstrap Scene`; menu nay bay gio tu refresh dialogue nodes truoc khi tao scene va cap nhat binding UI moi.
- Chay `IfOnly/Setup/Repair Bootstrap Dialogue Nodes` neu chi can sua scene hien tai dang bi null node refs.
- Hoac chay lai `IfOnly/Setup/Create Bootstrap Scene` de tao Bootstrap moi day du.
- Chay `IfOnly/QA/Validate MVP Setup` sau khi tao Bootstrap moi.
- Chay `IfOnly/QA/Run Core Self Tests` neu can kiem tra core logic.
- Lam theo `Docs/playtest_guide.md`, test full Branch 1 va chinh text/spacing theo mobile portrait.
- Lam theo `Docs/qa_checklist.md` cho cac muc manual con lai: text overflow, audio loop, Android FPS.
- Nghe lai audio placeholder trong Unity va thay track nao qua generic/qua gat.

### Ghi chu

- UI se duoc tao qua Unity Editor menu/tool de tranh sua scene YAML thu cong.
- Unity batchmode bi chan boi licensing client nen chua compile duoc trong terminal; xem `Logs/codex_mvp_setup.log`.
