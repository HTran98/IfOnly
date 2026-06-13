# 🗓️ Development Plan
## Nếu Cả Đời Không Rực Rỡ — Unity 6 Android

---

## 1. MVP Definition

**MVP = Bản chạy được để test toàn bộ gameplay loop**

### Có trong MVP:
- ✅ Branch 1 đầy đủ (Startup → Rơi Tự Do → Shipper → Gục ngã)
- ✅ 2 endings: Ending 4 (Được cứu) và Ending 5 (Vào viện một mình)
- ✅ Dialogue system với conditions và effects
- ✅ Stats: Energy, Stress, Money (Affection đơn giản hóa)
- ✅ Shipper loop cơ bản (nhận đơn, chọn route, nhận tiền)
- ✅ Save / Load
- ✅ Content Warning screen

### Không có trong MVP:
- ❌ Branch 2
- ❌ Time Loop / New Game+
- ❌ Hidden ending
- ❌ Monetization / IAP
- ❌ Full art (dùng placeholder)
- ❌ Dijkstra mini-game đầy đủ (dùng version đơn giản hóa)
- ❌ Gallery screen

---

## 2. Lộ trình tổng thể

| Phase | Nội dung | Thời gian ước tính |
|---|---|---|
| **Phase 1** | Core Systems | 2 tuần |
| **Phase 2** | Branch 1 Content | 3 tuần |
| **Phase 3** | Shipper Mini-game | 1 tuần |
| **Phase 4** | Branch 2 Content | 3 tuần |
| **Phase 5** | Time Loop + Endings | 1 tuần |
| **Phase 6** | Art Integration | 2 tuần |
| **Phase 7** | Audio + Polish | 1 tuần |
| **Phase 8** | Monetization + QA | 2 tuần |
| **Tổng** | | **~15 tuần** |

---

## 3. Chi tiết từng Phase

---

### PHASE 1 — Core Systems (Tuần 1–2)

**Mục tiêu:** Tạo khung kỹ thuật chạy được, hiện dialogue đầu tiên.

#### Tuần 1: Setup + State
- [ ] Tạo Unity 6 project, cấu hình URP 2D Renderer
- [ ] Cài package: TextMeshPro, DOTween, Newtonsoft.Json
- [ ] Lock orientation Portrait, setup Safe Area
- [ ] Tạo `GameManager` singleton (Bootstrap scene)
- [ ] Tạo `GlobalStateManager` với 4 stats + flags + `convenienceVisits` + `routeMemory`
- [ ] Viết unit test đơn giản cho `ConditionEvaluator`
- [ ] Tạo `EventBus` (OnStatChanged, OnFlagChanged, OnItemUsed, OnMoodEventTriggered)
- [ ] Tạo `SaveLoadManager` — serialize/deserialize `SaveData` JSON với `saveVersion = 1`
- [ ] Tạo `ItemManager` skeleton — UseItem, CanUseItem, UpdateActiveEffects
- [ ] Tạo `DailyMoodSystem` — pool 8 MoodEventSO, RollAndApply mỗi đầu ngày
- [ ] Tạo `InteractionEventSystem` — pool delivery events + work events, cooldown tracking

#### Tuần 2: Dialogue System + Basic UI
- [ ] Tạo `DialogueNodeSO` ScriptableObject schema
- [ ] Tạo `DialogueRunner` — load node, play lines, show choices
- [ ] Tạo `ConditionEvaluator` — evaluate StatComparison + FlagCheck + ItemOwned
- [ ] Tạo `EffectProcessor` — handle ModifyStat, SetFlag, UseItem, IncrementCounter
- [ ] Tạo `DialoguePanel` UI — typewriter effect, advance on tap
- [ ] Tạo `ChoicePanel` UI — show/hide choices, disabled state
- [ ] Tạo `StatsOverlay` — slide-in panel với 4 stat bars
- [ ] Tạo `ItemPanel` UI — hiển thị inventory, sử dụng item
- [ ] Tạo `DailyMoodPanel` UI — popup nhỏ đầu ngày, hiện sự kiện + effect
- [ ] Tạo Scene cơ bản: Bootstrap → MainMenu → Game
- [ ] Test: chạy được 5 nodes liên tiếp với choice + stat change + item use

**Deliverable:** Demo 5 phút — chọn nhánh → dialogue → lựa chọn → stat thay đổi hiển thị

---

### PHASE 2 — Branch 1 Content (Tuần 3–5)

**Mục tiêu:** Branch 1 hoàn chỉnh từ đầu đến 2 endings.

#### Tuần 3: Corporate Stage
- [ ] Viết tất cả `DialogueNodeSO` cho Giai đoạn Corporate (b1_corp_*)
- [ ] ~15–20 nodes: các ngày làm việc, sự kiện OT, quyết định nghỉ việc
- [ ] Implement `ChangeBackground` effect trong EffectProcessor
- [ ] Thêm `Chapter Transition` screen
- [ ] Test toàn bộ Corporate stage chạy đúng stat thresholds

#### Tuần 4: Free Fall + Shipper Intro
- [ ] Viết nodes cho Giai đoạn Rơi Tự Do (b1_freefall_*)
- [ ] ~10 nodes: nộp CV, từ chối, tiền cạn
- [ ] Viết nodes cho Giai đoạn Shipper — phần đầu (b1_shipper_*)
- [ ] Gặp Linh: dialogue + Affection system
- [ ] Implement Shipper loop cơ bản: nhận đơn → chọn route (2 options, non-Dijkstra) → nhận tiền
- [ ] Tạo `ShipperManager` cơ bản

#### Tuần 5: Collapse + Endings
- [ ] Viết nodes cảnh Gục ngã (b1_collapse_*)
- [ ] Implement condition check: `Affection >= 30 && met_linh` → route 2, else → route 1
- [ ] Viết nodes Ending 4 (Được cứu — tại tiệm hoa)
- [ ] Viết nodes Ending 5 (Vào viện một mình)
- [ ] Implement `UnlockEnding` effect + lưu vào SaveData
- [ ] Tạo Ending Screen UI
- [ ] Tạo Time Loop Prompt UI (chỉ loop về đầu, chưa có meta dialogue)
- [ ] Autosave trước mỗi chapter transition

**Deliverable:** Branch 1 chạy end-to-end, 2 endings hoạt động, save/load đúng

---

### PHASE 3 — Shipper Mini-game (Tuần 6)

**Mục tiêu:** Route optimization thực sự với Dijkstra, thời tiết.

- [ ] Tạo `RouteOptimizer` — graph với edges (time, energy cost)
- [ ] Implement Dijkstra tìm đường ngắn nhất theo energy
- [ ] Generate 3 route options, highlight optimal khi Stress < 50
- [ ] `ShipperMap` scene với top-down map grid
- [ ] Implement weather system: rain = Energy cost 1.5×
- [ ] Sự kiện ngẫu nhiên: khách tốt (+tip), khách khó (+Stress), tiệm hoa (+Affection)
- [ ] Tạo 6 `InteractionEventSO` cho delivery pool (cooldown 2 ngày/event)
- [ ] Tạo 5 `InteractionEventSO` cho work pool
- [ ] Tạo 8 `MoodEventSO` cho Daily Mood pool
- [ ] Tạo `ItemSO` cho tất cả 12 items (5 earnable + 4 IAP standard + 3 IAP premium)
- [ ] Implement Route Memory: giao 3+ lần → Energy -20% cho khu vực đó
- [ ] Implement convenience_visits tracking + dialogue tier check
- [ ] Transition: Game scene ↔ ShipperMap scene
- [ ] Balance test: 1 ca shipper đủ sống không bị cạn Energy, event không lặp liên tiếp

**Deliverable:** Shipper mini-game chơi được, Dijkstra hoạt động đúng

---

### PHASE 4 — Branch 2 Content (Tuần 7–9)

**Mục tiêu:** Branch 2 hoàn chỉnh với tất cả sub-paths.

#### Tuần 7: Stable + Debt + Betrayal
- [ ] Viết nodes Giai đoạn Bình ổn (b2_stable_*)
- [ ] ~10 nodes: nuôi mèo, tưới cây, cuộc sống chill
- [ ] Viết nodes Biến cố gia đình (b2_debt_*)
- [ ] Viết nodes Cú lừa bạn thân (b2_betrayal_*)
- [ ] Implement trigger: Money=0 + Stress>=90 → Điểm gãy

#### Tuần 8: Điểm gãy + Recovery
- [ ] Thiết kế cảnh Bờ sông — cutscene không tương tác
- [ ] Implement fade to black, transition sang cảnh Linh cứu
- [ ] Hiển thị Content Warning trước cảnh này
- [ ] Hiển thị lại hotline sau cảnh kết thúc
- [ ] Viết nodes Hành trình hồi sinh (b2_recovery_*)
- [ ] 3 lựa chọn: Web tiệm hoa / Shipper / Corporate Tower
- [ ] Endings 1, 2 (Web tiệm hoa và Shipper)

#### Tuần 9: Corporate Tower path
- [ ] Viết nodes Corporate Tower (b2_corp_tower_*)
- [ ] OT tăng dần, Affection giảm dần
- [ ] Ending 3: Cô đơn no tiền
- [ ] Test toàn bộ Branch 2 — tất cả 3 paths
- [ ] Balance: Money/Stress/Affection đi đúng hướng theo từng path

**Deliverable:** Branch 2 chạy end-to-end, 3 endings mới hoạt động

---

### PHASE 5 — Time Loop + Hidden Ending (Tuần 10)

- [ ] Implement LoopCount increment khi chọn "Có" tại Time Loop Prompt
- [ ] Load meta flags sau mỗi loop (kept_flags persistence)
- [ ] Thêm meta dialogue variants (Loop 2+) cho Linh và một số NPC
- [ ] Implement 3 điều kiện unlock cho Ending 6:
  - Flow "Về nhà" sau kết cục/time loop đặc biệt (điều kiện: cả 2 nhánh done), không hiện tại màn hình phỏng vấn
  - Hidden trigger Nhánh 1: node `b1_shipper_family_witness` (điều kiện: `completed_branch_2 = true`)
  - Hidden trigger Nhánh 2: node `b2_hidden_witness` (điều kiện: `completed_branch_1 = true`)
- [ ] Viết nodes Nhánh 1: `b1_shipper_family_witness` → `b1_shipper_hidden_choice` → `b1_hidden_call` → `b1_hidden_morning`
- [ ] Viết nodes Nhánh 2: `b2_hidden_witness` → `b2_hidden_choice` → `b2_hidden_turnback`
- [ ] Viết nodes Hidden Ending chung: `meta_home_arrive` → `meta_home_meal` → `meta_ending_family`
- [ ] Đảm bảo các path hidden/final loop đều merge vào `meta_home_arrive`
- [ ] Ending 6 và Ending Screen
- [ ] Gallery screen: hiển thị 6 ô, unlock dựa trên `unlockedEndings`
- [ ] Test: hidden trigger không xuất hiện ở Loop 1, chỉ xuất hiện đúng điều kiện

**Deliverable:** Toàn bộ 6 endings chạy được, Time Loop hoạt động đúng

---

### PHASE 6 — Art Integration (Tuần 11–12)

**Mục tiêu:** Thay thế placeholder bằng art thực.

- [ ] Import và setup Character sprites (Minh variants, Linh variants)
- [ ] Implement `CharacterDisplay` system — swap sprite theo speaker + emotion
- [ ] Import và setup tất cả Background art
- [ ] Implement `BackgroundRenderer` — crossfade khi đổi background
- [ ] Import và setup UI art: dialogue box, buttons, stat icons
- [ ] Import Ending illustrations
- [ ] Import map assets cho ShipperMap
- [ ] Typography: setup TextMeshPro Font Assets cho 3 fonts
- [ ] QA: check toàn bộ dialogue xem đúng sprite/background chưa

---

### PHASE 7 — Audio + Polish (Tuần 13)

- [ ] Import và setup tất cả music tracks trong AudioManager
- [ ] Music transition: fade out/in khi đổi môi trường
- [ ] Import ambient sounds, layer với music
- [ ] Import và wire tất cả SFX với UI actions
- [ ] Cảnh bờ sông: mute music, chỉ ambient + khoảnh khắc im lặng
- [ ] Settings screen: volume sliders hoạt động
- [ ] `prefers-reduced-motion` equivalent: option tắt animations
- [ ] Polish: particle effects nhỏ cho tiệm hoa, typewriter speed options
- [ ] Review tất cả transition animations

---

### PHASE 8 — Monetization + QA (Tuần 14–15)

#### Monetization
- [ ] Setup Unity IAP package
- [ ] Implement Ad-Free pack (Non-consumable)
- [ ] Implement Soundtrack unlock (Non-consumable)
- [ ] Implement "Ly cà phê" consumable (+20 Energy, -30 Stress)
- [ ] Implement "Gói mèo" consumable (+25 Affection, -20 Stress)
- [ ] Integrate Unity Ads (reward ad tùy chọn)
- [ ] Rule: không hiện ad trong cảnh bờ sông + dialogue
- [ ] Test restore purchases (iOS nếu port sau)

#### QA & Testing
- [ ] Test trên ít nhất 3 thiết bị Android: low-end, mid, high-end
- [ ] Test Android API 28, 31, 34
- [ ] Test save/load: force quit → resume đúng chỗ
- [ ] Test save migration: saveVersion cũ load được không lỗi
- [ ] Test Time Loop: tất cả combinations nhánh
- [ ] Test tất cả 6 endings và điều kiện mở
- [ ] Test Content Advisory flow (hiện đúng 1 lần đầu game)
- [ ] Test Affection threshold: ghé tiệm hoa 3 lần → đạt ≥ 30 tự nhiên
- [ ] Test item unlock conditions (Trà Linh cần Affection ≥ 50)
- [ ] Test event cooldown: không có event nào lặp trong 2 ngày liên tiếp
- [ ] Test Daily Mood: không xuất hiện cùng 1 event 2 ngày liên tiếp
- [ ] Test Route Memory: energy cost giảm sau lần giao thứ 3
- [ ] Kiểm tra hotline số 1800 599 920 còn hoạt động
- [ ] Performance test: giữ 30 FPS trên thiết bị Snapdragon 660 (low target)
- [ ] Memory leak check (dùng Unity Profiler)

#### Deployment
- [ ] Chuẩn bị Google Play listing: icon, screenshots, mô tả
- [ ] Content rating declaration trong Google Play Console
- [ ] Build signed APK / AAB
- [ ] Internal testing track → Closed testing → Production

**Deliverable:** Build sẵn sàng submit Google Play

---

## 4. Nguyên tắc phát triển

### Build order ưu tiên
```
Core Systems → Branch 1 → Shipper Game → Branch 2 → Time Loop → Art → Audio → IAP
```
Luôn có build playable ở cuối mỗi phase. Không chờ art để code content.

### Dialogue workflow
1. Viết nội dung dialogue trong file text riêng (`.txt` hoặc `.md`)
2. Review nội dung trước khi tạo ScriptableObjects
3. Tạo `DialogueNodeSO` theo batch cho từng stage
4. Test trong Unity với placeholder art

### Scope control
- Nếu trễ hơn 2 tuần: cắt Gallery screen, đẩy sang update sau
- Nếu trễ hơn 4 tuần: cắt Shipper Dijkstra, dùng simple route selection
- Không cắt: Content Warning, Save/Load, tất cả 6 endings

---

## 5. Tracking tiến độ

### Chỉ số kiểm tra cuối mỗi Phase

| Phase | Checklist kiểm tra |
|---|---|
| 1 | Dialogue node chạy được, stat thay đổi đúng, save/load không lỗi |
| 2 | Branch 1 end-to-end, đúng 2 endings theo condition |
| 3 | Shipper route đề xuất đường ngắn nhất, weather hoạt động |
| 4 | Branch 2 end-to-end, bờ sông fade đúng, content warning hiện |
| 5 | 6 endings unlock đúng, Time Loop giữ đúng flags |
| 6 | Không có placeholder còn sót trong build |
| 7 | Không có cảnh nào thiếu nhạc, sfx tap hoạt động |
| 8 | Build không crash trên thiết bị low-end, IAP restore hoạt động |
