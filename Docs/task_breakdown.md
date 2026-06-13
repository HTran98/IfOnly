# Task Breakdown

Tai lieu nay chia viec thanh task nho, de co the lam dan trong Unity ma khong bi ngop.

## 0. Project Hygiene

- [x] Tao folder `Assets/_Game`.
- [x] Tao subfolders:
  - `Scripts/Core`
  - `Scripts/Dialogue`
  - `Scripts/UI`
  - `Scripts/Shipper`
  - `Data/Nodes`
  - `Data/Config`
  - `Prefabs/UI`
  - `Sprites/Characters`
  - `Sprites/Backgrounds`
  - `Audio/Music`
  - `Audio/Ambience`
  - `Audio/SFX`
  - `Scenes`
- [x] Doi SampleScene thanh `Bootstrap` hoac tao scene moi.
- [x] Set orientation portrait trong Player Settings.
- [x] Set Product Name: `Neu Nhu...`.
- [x] Set package id tam: `com.local.ifonly`.

## 1. Core Data

- [x] Tao enum `StatType`: Energy, Stress, Money, Affection.
- [x] Tao enum `NodeType`: Dialogue, Choice, AutoTransition, Ending.
- [x] Tao class `GameState`.
- [x] Tao class `SaveData`.
- [x] Tao `GlobalStateManager`.
- [x] Tao `SaveLoadManager`.
- [x] Tao event OnStatChanged.
- [x] Tao method ModifyStat co clamp Energy/Stress/Affection 0-100.

Acceptance:

- Co the modify stat tu Inspector/debug button.
- UI nhan event va cap nhat stat.

## 2. Dialogue System

- [x] Tao `DialogueNodeSO`.
- [x] Tao `ChoiceData`.
- [x] Tao `ConditionData`.
- [x] Tao `EffectData`.
- [x] Tao `ConditionEvaluator`.
- [x] Tao `EffectProcessor`.
- [x] Tao `DialogueRunner`.
- [x] Tao 5 node test:
  - `meta_interview_start`
  - `meta_interview_choice`
  - `b1_intro`
  - `b1_corp_d1`
  - `b1_corp_ot_01`

Acceptance:

- Chay node theo ID.
- Tap de next line.
- Choice hien/disable theo condition.
- Choice apply effect va load next node.

## 3. UI MVP

- [x] Main menu.
- [x] Dialogue panel.
- [x] Choice panel.
- [x] Stats header.
- [x] Pause button.
- [x] Content advisory modal.
- [x] Chapter transition panel.
- [x] Ending screen.

Acceptance:

- Mobile portrait doc duoc text.
- Button touch target >= 48dp.
- Dialogue box khong che het character face.
- New Game/Continue vao dung flow va khong bi content advisory che sai luc.

## 4. Branch 1 Content

### Startup

- [x] Viet node `b1_intro`.
- [x] Viet node `b1_corp_d1`.
- [x] Viet node `b1_corp_d2`.
- [x] Viet node `b1_corp_ot_01`.
- [x] Viet node `b1_corp_client`.
- [x] Viet node `b1_corp_toxic`.
- [x] Viet node `b1_corp_quit`.

### Free Fall

- [x] Viet node `b1_freefall_start`.
- [x] Viet node `b1_freefall_cv01`.
- [x] Viet node `b1_freefall_reject01`.
- [x] Viet node `b1_freefall_money_warn`.
- [x] Viet node `b1_freefall_decision`.

### Shipper

- [x] Tao `ShipperManager` ban don gian.
- [x] Tao route choice popup 2-3 options.
- [x] Route choice apply Money/Energy/Stress.
- [x] Viet node `b1_shipper_start`.
- [x] Viet node `b1_shipper_meet_ngan`.
- [x] Viet node `b1_shipper_meet_linh`.
- [x] Viet node `b1_shipper_linh_02`.
- [x] Viet node `b1_shipper_linh_03`.

### Collapse & Endings

- [x] Viet node `b1_shipper_tired`.
- [x] Viet node `b1_collapse_trigger`.
- [x] Implement condition gate Affection >= 30 && met_linh.
- [x] Viet node `b1_collapse_saved`.
- [x] Viet node `b1_ending_rise`.
- [x] Viet node `b1_collapse_hospital`.
- [x] Viet node `b1_ending_alone`.

Acceptance:

- Co the complete Branch 1 trong 20-40 phut prototype.
- Co the unlock 2 endings bang 2 cach choi.

## 5. Art MVP

- [x] Tao placeholder background mau cho moi environment.
- [x] Tao background tam `bg_interview_room`.
- [x] Tao background mo dau `bg_interview_waiting_room`.
- [x] Tao background phong van POV `bg_interview_room_pov`.
- [x] Tao background tam `bg_startup_night`.
- [x] Tao background tam `bg_street_night`.
- [x] Tao background tam `bg_flower_shop_day`.
- [x] Tao background tam `bg_hospital`.
- [x] Tao sprite Minh neutral/tired.
- [x] Tao sprite Linh neutral/warm/concerned.
- [x] Tao sprite Ngan neutral/tired.
- [x] Import vao Unity dung folder.
- [x] Tao `BackgroundRenderer` crossfade.
- [x] Tao `SubtleBackgroundMotion` cho chuyen dong nen nhe.
- [x] Tao `CharacterDisplay` swap sprite.

Acceptance:

- Cung mot character khong bi doi mat/toc/trang phuc giua cac expression.
- Background khong qua chi tiet lam kho doc text.
- Anh sang moi environment khac nhau ro.

## 6. Audio MVP

- [x] Tim/generate placeholder `music_main_menu`.
- [x] Tim/generate placeholder `music_startup`.
- [x] Tim/generate placeholder `music_street_night`.
- [x] Tim/generate placeholder `music_flower_shop`.
- [x] Tim/generate placeholder `music_ending_hollow`.
- [x] Tim/generate ambience office/street/rain/flower/hospital.
- [x] Tao `AudioManager`.
- [x] Music crossfade.
- [x] Ambient layer loop.
- [x] Volume sliders.

Acceptance:

- Moi environment co it nhat 1 music hoac ambience.
- Canh nang khong co music day cam xuc qua lo.
- Audio loop khong click/pop ro.

## 7. QA Checklist

- [ ] Text khong tran box tren 1080x1920.
- [ ] Text khong tran box tren 720x1280.
- [x] Back button mo pause.
- [x] Save/load dung current node.
- [x] Affection threshold 30 dat duoc bang 3 lan gap Linh.
- [x] Ending hospital xay ra khi bo qua Linh.
- [x] Khong co ad/IAP trong MVP.
- [x] Content advisory hien sau khi bam New Game va truoc gameplay.
- [ ] Build Android chay 30 FPS tren may tam trung.
