# 📱 UI Flow & Screen Design
## Nếu Cả Đời Không Rực Rỡ — Unity 6 Android

---

## 1. Tổng quan màn hình

| # | Màn hình | Scene | Loại |
|---|---|---|---|
| 1 | Splash Screen | Bootstrap | Loading |
| 2 | Main Menu | MainMenu | Navigation hub |
| 3 | Content Advisory | Game | Pre-game modal (1 lần) |
| 4 | Branch Selection (Phỏng vấn) | Game | Narrative choice |
| 5 | Gameplay / Dialogue | Game | Core loop |
| 6 | Shipper HUD | ShipperMap | Mini-game overlay |
| 7 | Route Selection | ShipperMap | Mini-game choice |
| 8 | Stats Overlay | Game | Slide-in panel |
| 9 | Pause Menu | Game | Overlay modal |
| 10 | Settings | MainMenu / Pause | Settings panel |
| 11 | Chapter Transition | Game | Cutscene panel |
| 12 | Ending Screen | Game | Narrative conclusion |
| 13 | Time Loop Prompt | Game | Post-ending modal |
| 14 | Gallery | MainMenu | Endings collection |
| 15 | Item Inventory | Game | Slide-in panel |
| 16 | Daily Mood Popup | Game | Overlay (đầu ngày) |
| 17 | Interaction Event | Game | Overlay (trong ca) |

---

## 2. Navigation Flow

```
[Splash]
    └── [Main Menu]
            ├── New Game → [Content Advisory (1 lần)] → [Branch Selection] → [Gameplay]
            ├── Continue → [Gameplay] (load save, bỏ qua Content Advisory)
            ├── Gallery  → [Gallery Screen]
            └── Settings → [Settings Panel]

[Gameplay]
    ├── Mỗi đầu ngày game  → [Daily Mood Popup] → dismiss → tiếp tục gameplay
    ├── Stats tap           → [Stats Overlay] (slide in/out)
    ├── Item bag tap        → [Item Inventory] (slide in/out)
    ├── Pause button        → [Pause Menu]
    │       ├── Resume   → [Gameplay]
    │       ├── Settings → [Settings Panel]
    │       └── Main Menu → [Main Menu] (confirm dialog)
    ├── Shipper phase       → [ShipperMap Scene]
    │       ├── [Shipper HUD]
    │       ├── Tap map node    → [Route Selection] → back to [Shipper HUD]
    │       └── Delivery event  → [Interaction Event Popup] → dismiss → back to [Shipper HUD]
    ├── Work event trigger  → [Interaction Event Popup] → dismiss → back to [Gameplay]
    ├── Chapter end         → [Chapter Transition]
    └── Ending reached      → [Ending Screen]
                                  └── [Time Loop Prompt]
                                          ├── Yes → [Branch Selection]
                                          └── No  → [Main Menu]
```

---

## 3. Chi tiết từng màn hình

---

### Screen 1: Splash Screen

**Mục đích:** Loading, branding

**Thành phần:**
- Logo game (fade in, 2s)
- Loading bar hoặc spinner
- Tên studio (nhỏ, phía dưới)

**Behavior:**
- Hiện tối thiểu 2 giây
- Tự động chuyển sang Main Menu khi load xong

---

### Screen 2: Main Menu

**Layout (Portrait):**
```
┌─────────────────────────┐
│                         │
│    [Logo / Title Art]   │
│                         │
│  ┌───────────────────┐  │
│  │    NEW GAME       │  │
│  ├───────────────────┤  │
│  │    CONTINUE       │  │  ← disabled nếu không có save
│  ├───────────────────┤  │
│  │    GALLERY        │  │  ← disabled nếu 0 endings
│  ├───────────────────┤  │
│  │    SETTINGS       │  │
│  └───────────────────┘  │
│                         │
│  v1.0.0  |  © Dev Name  │
└─────────────────────────┘
```

**Thành phần:**
- Background: artwork mô tả thành phố đêm (mờ, parallax nhẹ)
- Ambient: nhạc menu nhẹ
- Buttons: tap để navigate

---

### Screen 3: Content Advisory

**Trigger:** Chỉ 1 lần duy nhất — sau New Game, trước Branch Selection. Không hiện lại khi Continue hoặc Time Loop.

**Layout:**
```
┌─────────────────────────┐
│                         │
│  Lưu ý nội dung         │
│                         │
│  Game này có những      │
│  khoảnh khắc nặng nề    │
│  về cảm xúc — burnout,  │
│  mất mát, tuyệt vọng.   │
│                         │
│  Nếu bạn cần hỗ trợ:   │
│  1800 599 920 (24/7)    │
│                         │
│  [TÔI ĐÃ HIỂU]         │
│  [QUAY LẠI]             │
│                         │
└─────────────────────────┘
```

**Behavior:**
- Không thể tắt bằng tap ngoài vùng
- "Tôi đã hiểu" → Branch Selection
- "Quay lại" → Main Menu
- Flag `shown_content_advisory = true` → không hiện lại lần sau

---

### Screen 4: Branch Selection (Phỏng vấn)

**Mô tả:** Cảnh phòng chờ phỏng vấn. Dialogue intro, sau đó xuất hiện lựa chọn.

**Layout:**
```
┌─────────────────────────┐
│  [Background: waiting   │
│   room illustration]    │
│                         │
│  ┌─────────────────┐    │
│  │ [Character art] │    │
│  │ Minh            │    │
│  └─────────────────┘    │
│                         │
│  ┌─────────────────────┐│
│  │ "Hai offer đang chờ │ │
│  │  anh quyết định..."  ││
│  └─────────────────────┘│
│                         │
│  [STARTUP HÀO NHOÁNG]   │
│  [CÔNG TY ỔN ĐỊNH]      │
└─────────────────────────┘
```

Ghi chú: màn phỏng vấn không hiển thị lựa chọn `Về nhà`. Flow `Về nhà` chỉ mở sau khi người chơi đã hoàn thành cả hai nhánh và đi qua kết cục/time loop đặc biệt.

---

### Screen 5: Gameplay / Dialogue (Core Screen)

**Đây là màn hình người chơi nhìn 90% thời gian.**

**Layout:**
```
┌─────────────────────────┐
│ [Stats bar: E|S|M|A]  ⏸ │  ← header, luôn hiển thị
│─────────────────────────│
│                         │
│  [Background Art        │
│   thay đổi theo môi    │
│   trường hiện tại]      │
│                         │
│  [Character Sprite      │
│   (nếu có speaker)]     │
│                         │
│─────────────────────────│
│ ┌───────────────────────┐│
│ │ [Tên nhân vật]        ││  ← dialogue box
│ │                       ││
│ │ "[Nội dung đối thoại  ││
│ │  typewriter effect]"  ││
│ │                    ▼  ││  ← tap để tiến
│ └───────────────────────┘│
│                         │
│  [Lựa chọn 1]           │  ← chỉ hiện khi có choices
│  [Lựa chọn 2]           │
│  [Lựa chọn 3]           │
└─────────────────────────┘
```

**Behavior:**
- Tap vào dialogue box: tiến dòng tiếp theo
- Tap ngoài dialogue box: không có action (tránh misclick)
- Lựa chọn bị disabled (grayed out) khi không thỏa condition
- Stats bar: tap vào icon stat → mở Stats Overlay
- ⏸ button: mở Pause Menu

**Dialogue box states:**
- **Narrator:** không có tên, background dark semi-transparent
- **Minh:** tên "Minh", avatar nhỏ góc trái
- **Linh:** tên "Linh", avatar nhỏ góc phải
- **Nội tâm:** in nghiêng, background khác màu

---

### Screen 6: Shipper HUD

**Layout:**
```
┌─────────────────────────┐
│ Energy: ████░░  💰 2.5M │
│─────────────────────────│
│                         │
│  [Map View — top-down   │
│   city grid]            │
│                         │
│  [Minh icon di chuyển]  │
│  [Delivery markers]     │
│  [Traffic indicators]   │
│                         │
│─────────────────────────│
│ 📦 3 đơn đang chờ       │
│ [XEM ĐƠN]  [BẢN ĐỒ]   │
└─────────────────────────┘
```

**Thành phần:**
- Mini-map thành phố (simplified, không cần chi tiết)
- Icon Minh di chuyển theo route đã chọn (tween animation)
- Delivery markers (màu theo loại đơn: hoa = xanh, đồ ăn = cam...)
- Energy bar nổi bật — giảm realtime theo ca

---

### Screen 7: Route Selection

**Trigger:** Khi nhận đơn mới trong giai đoạn Shipper

**Layout:**
```
┌─────────────────────────┐
│  Chọn tuyến đường       │
│─────────────────────────│
│                         │
│  [Mini route map        │
│   highlight từng path]  │
│                         │
│  ┌────────────────────┐ │
│  │ 🟢 Đường ngắn nhất │ │  ← optimal (highlight khi Stress < 50)
│  │ 40 giây · -12 ⚡   │ │
│  └────────────────────┘ │
│  ┌────────────────────┐ │
│  │ Đường quen         │ │
│  │ 55 giây · -10 ⚡   │ │
│  └────────────────────┘ │
│  ┌────────────────────┐ │
│  │ Đường tắt hẻm      │ │
│  │ 35 giây · -15 ⚡   │ │
│  └────────────────────┘ │
│                         │
└─────────────────────────┘
```

**Behavior:**
- Tap route để preview trên map
- Tap lần 2 (hoặc nút "Chọn") để confirm
- Optimal route glow xanh nếu `Stress < 50`
- Nếu `Stress >= 50`: tất cả route hiện bình thường, không có gợi ý

---

### Screen 8: Stats Overlay

**Trigger:** Tap icon stat trên header của Gameplay screen

**Layout (slide in từ phải):**
```
┌──────────────────┐
│  Trạng thái      │
│──────────────────│
│  Thể lực         │
│  ████████░░ 80   │
│                  │
│  Áp lực          │
│  ██░░░░░░░░ 20   │
│                  │
│  Tiền tiết kiệm  │
│  5,000,000 VNĐ   │
│                  │
│  Gắn kết (Linh)  │
│  ░░░░░░░░░░ 0    │
│                  │
│  [ĐÓNG]          │
└──────────────────┘
```

**Behavior:**
- Slide in từ phải, dim background
- Tap ngoài hoặc swipe right → đóng
- Màu bar theo ngưỡng: xanh (an toàn) → vàng (cảnh báo) → đỏ (nguy hiểm)

**Lưu ý thiết kế:** `convenience_visits` (Ngân) không hiển thị trong Stats Overlay — cố tình không có bar. Thay đổi chỉ thể hiện qua dialogue khi ghé cửa hàng.

**Threshold color coding:**
| Stat | Xanh | Vàng | Đỏ |
|---|---|---|---|
| Energy | > 50 | 20–50 | < 20 |
| Stress | < 50 | 50–75 | > 75 |
| Affection | > 50 | 20–50 | < 20 |

---

### Screen 9: Pause Menu

**Layout (overlay modal, center):**
```
┌──────────────────┐
│  ⏸ Tạm dừng     │
│──────────────────│
│  [TIẾP TỤC]      │
│  [CÀI ĐẶT]       │
│  [MÀN HÌNH CHÍNH]│
└──────────────────┘
```

"Màn hình chính" → confirm dialog: *"Tiến trình sẽ được lưu. Tiếp tục?"*

---

### Screen 10: Settings

**Thành phần:**
- Âm lượng nhạc nền (slider)
- Âm lượng SFX (slider)
- Tốc độ typewriter text (Chậm / Bình thường / Nhanh)
- Auto-advance text (toggle)
- Ngôn ngữ (nếu sau này có thêm)

Lưu bằng **PlayerPrefs** (không cần JSON, settings không critical).

---

### Screen 11: Chapter Transition

**Mục đích:** Đánh dấu sự chuyển giai đoạn, cho người chơi "thở"

**Layout:**
```
┌─────────────────────────┐
│                         │
│     [Background mới     │
│      fade in]           │
│                         │
│   ── Giai đoạn 2 ──     │
│   Rơi Tự Do             │
│                         │
│   [Quote / mô tả ngắn]  │
│                         │
│   [Tap để tiếp tục]     │
│                         │
└─────────────────────────┘
```

**Behavior:** Autosave ngay trước khi hiện màn hình này.

---

### Screen 12: Ending Screen

**Layout:**
```
┌─────────────────────────┐
│                         │
│  [Ending illustration]  │
│                         │
│  [Tên Ending]           │
│  "Bình yên chữa lành"   │
│                         │
│  [2-3 câu kết luận      │
│   về lựa chọn của Minh] │
│                         │
│  [Xem câu chuyện]       │
│  → Time Loop Prompt     │
│                         │
└─────────────────────────┘
```

---

### Screen 13: Time Loop Prompt

```
┌─────────────────────────┐
│                         │
│  "Nếu được chọn lại,    │
│   bạn có thay đổi       │
│   quyết định không?"    │
│                         │
│  [CÓ — Bắt đầu lại]     │
│  [KHÔNG — Kết thúc]     │
│                         │
└─────────────────────────┘
```

---

### Screen 14: Gallery

**Mục đích:** Xem lại các endings đã đạt

**Layout:**
```
┌─────────────────────────┐
│  Bộ sưu tập kết thúc    │
│─────────────────────────│
│  ┌──────┐ ┌──────┐      │
│  │ E1   │ │ E2   │      │
│  │ ✅   │ │ 🔒   │      │
│  └──────┘ └──────┘      │
│  ┌──────┐ ┌──────┐      │
│  │ E3   │ │ E4   │      │
│  │ ✅   │ │ 🔒   │      │
│  └──────┘ └──────┘      │
│  ...                    │
│  [QUAY LẠI]             │
└─────────────────────────┘
```

Tap ending đã unlock → xem lại Ending Screen của ending đó.

---

### Screen 15: Item Inventory

**Trigger:** Tap icon túi đồ (góc phải header) trong Gameplay screen.

**Layout (slide in từ trái):**
```
┌──────────────────┐
│  🎒 Vật phẩm     │
│──────────────────│
│  Mì gói      x2  │
│  [DÙNG]          │
│──────────────────│
│  Cà phê lon  x1  │
│  [DÙNG]          │
│──────────────────│
│  Trà Linh    x1  │  ← grayed out nếu không phải ca Shipper
│  [DÙNG]          │
│──────────────────│
│  [MUA THÊM]      │  ← link đến IAP store
│  [ĐÓNG]          │
└──────────────────┘
```

**Behavior:**
- Item grayed out nếu không thỏa điều kiện sử dụng (vd: Trà Linh chỉ dùng được trong ca Shipper)
- Tap "Dùng" → effect áp dụng ngay, quantity -1, panel đóng
- "Gọi điện cho mẹ" chỉ hiển thị nếu chưa dùng trong ngày game hiện tại
- Tap "Mua thêm" → mở Unity IAP store overlay

---

### Screen 16: Daily Mood Popup

**Trigger:** Tự động mỗi đầu ngày game, trước khi player tương tác.

**Layout (overlay nhỏ, center):**
```
┌──────────────────────┐
│                      │
│  Sáng nay...         │
│                      │
│  [Icon sự kiện]      │
│                      │
│  "Bài hát yêu thích  │
│  phát trên loa hẻm." │
│                      │
│  Stress  -5  ↓       │
│                      │
│  [OK]                │
│                      │
└──────────────────────┘
```

**Behavior:**
- Hiện sau Chapter Transition hoặc khi bắt đầu ngày mới
- Tap "OK" hoặc tap ngoài → dismiss, effect đã được apply
- Duration hiển thị: tối thiểu 1.5 giây trước khi "OK" active (tránh misclick)
- Không có lựa chọn — chỉ là thông báo

---

### Screen 17: Interaction Event

**Trigger:** Ngẫu nhiên trong ca Shipper (sau khi giao hàng) hoặc đầu ngày làm việc.

**Layout (overlay modal):**
```
┌──────────────────────┐
│                      │
│  [Character sprite   │
│   nếu có]            │
│                      │
│  "Khách hàng nhìn    │
│  anh, vẻ mặt khó    │
│  chịu. 'Sao trễ thế  │
│  này?'"              │
│                      │
│  [Xin lỗi]          │
│  [Giải thích]        │
│  [Im lặng]           │
│                      │
└──────────────────────┘
```

**Behavior:**
- Xuất hiện như dialogue node nhưng ở dạng overlay (không thay thế background)
- Lựa chọn tap → effect apply, popup đóng, trở về gameplay/shipper HUD
- Nếu không có lựa chọn (sự kiện một chiều): chỉ có "OK"
- Không thể skip hoặc thoát bằng back button trong khi popup đang mở

---

## 4. Canvas Layer Setup (Unity)

```
Canvas (Screen Space - Overlay)
├── Layer 0: Background       ← Background art, thay đổi theo môi trường
├── Layer 1: Characters       ← Character sprites
├── Layer 2: Dialogue         ← DialoguePanel, ChoicePanel
├── Layer 3: HUD              ← Stats bar, pause button (luôn trên cùng)
├── Layer 4: Overlays         ← Stats panel, pause menu, modals
└── Layer 5: Transitions      ← Fade to black, chapter transition
```

**Sorting order:** Layer 0 (bottom) → Layer 5 (top)

---

## 5. Touch Interaction Zones

```
┌─────────────────────────┐
│ [Stats]         [Pause] │  ← HUD buttons (top 60px)
│                         │
│                         │
│   [Background / Char]   │  ← Không tương tác (tránh misclick)
│                         │
│                         │
│─────────────────────────│
│ [Dialogue Box]          │  ← Tap để advance text (bottom 40% màn hình)
│                         │
│─────────────────────────│
│ [Choice 1]              │  ← Choices (dynamic height)
│ [Choice 2]              │
│ [Choice 3]              │
└─────────────────────────┘
```

**Minimum touch target size:** 48×48dp (theo Android guidelines)

---

## 6. Transition Effects

| Transition | Từ | Đến | Effect |
|---|---|---|---|
| New Game | Main Menu | Content Warning | Fade to black |
| Branch chọn | Interview | Gameplay | Crossfade |
| Đổi môi trường | Gameplay | Gameplay | Background crossfade (0.5s) |
| Shipper vào ca | Gameplay | ShipperMap | Slide up |
| Shipper xong ca | ShipperMap | Gameplay | Slide down |
| Chapter transition | Gameplay | Gameplay | Full fade + title card |
| Cảnh bờ sông | Gameplay | Gameplay | Fade to black (2s, không skip được) |
| Ending | Gameplay | Ending Screen | Slow fade (3s) |
| Time Loop | Ending | Branch Selection | Fade + loop count increment |
