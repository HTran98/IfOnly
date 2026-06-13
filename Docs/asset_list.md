# 🎨 Asset List
## Nếu Cả Đời Không Rực Rỡ — Unity 6 Android

---

## Quy ước đặt tên file

```
[type]_[subject]_[variant].[ext]

Ví dụ:
  char_minh_neutral.png
  bg_startup_day.png
  sfx_notification_ping.wav
  music_flower_shop.mp3
  ui_btn_choice_normal.png
```

---

## 1. Character Sprites

**Spec chung:**
- Kích thước: **512×768px** (portrait, half-body từ hông trở lên)
- Format: PNG, transparent background
- Style: 2D Anime-lite, flat color với subtle shading

---

### 1.1 Minh (Nhân vật chính)

| File | Biểu cảm | Dùng khi |
|---|---|---|
| `char_minh_neutral.png` | Bình thường | Default |
| `char_minh_tired.png` | Mệt mỏi | Energy < 40 |
| `char_minh_stressed.png` | Căng thẳng | Stress > 70 |
| `char_minh_determined.png` | Quyết tâm | Lựa chọn quan trọng |
| `char_minh_sad.png` | Buồn | Sự kiện tiêu cực |
| `char_minh_desperate.png` | Tuyệt vọng | Trước cảnh bờ sông |
| `char_minh_warm.png` | Ấm áp nhẹ | Khi ở tiệm hoa |
| **Tổng:** | **7 sprites** | |

**Variants theo giai đoạn (trang phục):**
- `char_minh_*_casual.png` — Thường ngày (Nhánh 2)
- `char_minh_*_office.png` — Áo công sở (Startup / Corporate)
- `char_minh_*_shipper.png` — Đồng phục shipper

→ **Tổng Minh: 7 biểu cảm × 3 trang phục = 21 sprites**

---

### 1.2 Linh (Cô gái tiệm hoa)

| File | Biểu cảm | Dùng khi |
|---|---|---|
| `char_linh_neutral.png` | Điềm tĩnh | Default |
| `char_linh_warm.png` | Mỉm cười nhẹ | Affection tăng |
| `char_linh_concerned.png` | Lo lắng nhẹ | Dialogue quan tâm |
| `char_linh_surprised.png` | Ngạc nhiên | Sự kiện bất ngờ |
| `char_linh_gentle.png` | Dịu dàng | Sau cảnh bờ sông |
| **Tổng:** | **5 sprites** | |

---

### 1.3 Nhân vật phụ

| File | Nhân vật | Số biểu cảm |
|---|---|---|
| `char_boss_*` | Sếp startup | 2 (stern, angry) |
| `char_colleague_*` | Đồng nghiệp cũ | 2 (friendly, awkward) |
| `char_customer_good_*` | Khách hàng tốt | 1 |
| `char_customer_bad_*` | Khách hàng khó | 1 |
| `char_friend_*` | Bạn thân (kẻ lừa) | 2 (friendly, guilty) |
| `char_mom_*` | Mẹ | 2 |
| `char_ngan_*` | Ngân — cô gái tiện lợi | 4 (neutral, tired, warm, dry_humor) |
| **Tổng:** | **7 nhân vật** | **~15 sprites** |

---

## 2. Background Art

**Spec chung:**
- Kích thước: **1080×1920px** (full portrait)
- Format: PNG hoặc JPG (JPG cho background không có transparency)
- Style: Semi-realistic, painted look

---

### 2.1 Danh sách backgrounds

| File | Môi trường | Variants |
|---|---|---|
| `bg_interview_room.png` | Phòng chờ phỏng vấn | — |
| `bg_startup_day.png` | Văn phòng Startup | Day |
| `bg_startup_night.png` | Văn phòng Startup | Night (OT) |
| `bg_apartment_day.png` | Phòng trọ | Day |
| `bg_apartment_night.png` | Phòng trọ | Night |
| `bg_street_day.png` | Đường phố | Day / Job hunting |
| `bg_street_rain.png` | Đường phố | Rain |
| `bg_street_night.png` | Đường phố | Night / Shipper |
| `bg_flower_shop_day.png` | Tiệm hoa | Afternoon |
| `bg_flower_shop_night.png` | Tiệm hoa | Night (đèn on) |
| `bg_flower_shop_closed.png` | Tiệm hoa đóng cửa | Ending |
| `bg_convenience_store.png` | Cửa hàng tiện lợi | Night |
| `bg_riverside_night.png` | Bờ sông | Night, rain |
| `bg_hospital.png` | Bệnh viện | Day |
| `bg_corporate_tower_day.png` | Corporate Tower | Day |
| `bg_corporate_tower_night.png` | Corporate Tower | Night (OT) |
| `bg_family_home.png` | Nhà / Bàn cơm | Afternoon |
| **Tổng:** | **11 môi trường** | **17 backgrounds** |

---

### 2.1.1 Opening interview additions

| File | Environment | Variants |
|---|---|---|
| `bg_interview_waiting_room.png` | Phong cho / hanh lang phong van | Opening |
| `bg_interview_room_pov.png` | Phong phong van goc nhin thu nhat | Opening choice |

### 2.2 Shipper Map (top-down)

| File | Mô tả |
|---|---|
| `bg_map_district_overview.png` | Full map view |
| `bg_map_tile_road.png` | Tile: đường thẳng |
| `bg_map_tile_intersection.png` | Tile: ngã tư |
| `bg_map_tile_alley.png` | Tile: hẻm |

---

## 3. UI Assets

**Spec chung:**
- Format: PNG, transparent background
- Resolution: 1x, 2x (cho high-DPI)

---

### 3.1 Dialogue System

| File | Mô tả |
|---|---|
| `ui_dialogue_box.png` | Khung dialogue (9-slice) |
| `ui_dialogue_box_narrator.png` | Khung narrator (darker) |
| `ui_dialogue_box_thought.png` | Khung nội tâm (italic style) |
| `ui_avatar_frame.png` | Frame tròn cho avatar nhân vật |
| `ui_advance_indicator.png` | Icon ▼ để tap |

---

### 3.2 Choice Buttons

| File | Mô tả |
|---|---|
| `ui_choice_btn_normal.png` | Nút lựa chọn — trạng thái bình thường |
| `ui_choice_btn_hover.png` | Trạng thái pressed |
| `ui_choice_btn_disabled.png` | Bị grayed out (không thỏa điều kiện) |

---

### 3.3 Stats HUD

| File | Mô tả |
|---|---|
| `ui_stat_bar_fill.png` | Thanh fill (cho stat bar) |
| `ui_stat_bar_bg.png` | Background thanh |
| `ui_icon_energy.png` | Icon ⚡ Energy |
| `ui_icon_stress.png` | Icon 💢 Stress |
| `ui_icon_money.png` | Icon 💰 Money |
| `ui_icon_affection.png` | Icon 🌸 Affection |

---

### 3.4 Buttons & Icons

| File | Mô tả |
|---|---|
| `ui_btn_primary.png` | Nút chính (New Game, Confirm...) |
| `ui_btn_secondary.png` | Nút phụ (Cancel, Back...) |
| `ui_btn_pause.png` | Icon ⏸ |
| `ui_btn_settings.png` | Icon ⚙️ |
| `ui_btn_close.png` | Icon ✕ |
| `ui_icon_lock.png` | 🔒 Ending locked |
| `ui_icon_check.png` | ✅ Ending unlocked |
| `ui_content_warning.png` | Icon ⚠️ |

---

### 3.5 Map UI (Shipper)

| File | Mô tả |
|---|---|
| `ui_map_marker_start.png` | Điểm xuất phát |
| `ui_map_marker_pickup.png` | Điểm lấy hàng |
| `ui_map_marker_deliver.png` | Điểm giao hàng |
| `ui_map_marker_flower.png` | Tiệm hoa |
| `ui_map_player.png` | Icon Minh trên map |
| `ui_map_traffic_light.png` | Đèn giao thông |
| `ui_route_highlight.png` | Path highlight (per option) |

---

### 3.6 Chapter Transition & Endings

| File | Mô tả |
|---|---|
| `ui_chapter_divider.png` | Divider line cho chapter title |
| `ui_ending_frame_*.png` | Frame cho 6 ending illustrations |
| `ui_time_loop_bg.png` | Background Time Loop Prompt |

---

### 3.7 Item Icons

**Spec:** 128×128px, PNG, transparent background

**Tầng 1 — Earnable:**

| File | Vật phẩm |
|---|---|
| `item_noodle.png` | Mì gói |
| `item_canned_coffee.png` | Cà phê lon |
| `item_phone_call.png` | Gọi điện cho mẹ |
| `item_playlist.png` | Playlist yêu thích |
| `item_vitamin.png` | Vitamin |

**Tầng 2 — IAP thông thường:**

| File | Vật phẩm |
|---|---|
| `item_specialty_coffee.png` | Ly Cà phê Specialty |
| `item_cat_pack.png` | Gói Mèo Cứu Trợ |
| `item_home_meal.png` | Bữa cơm nhà |
| `item_vitamin_pro.png` | Vitamin tổng hợp |

**Tầng 3 — IAP đặc biệt:**

| File | Vật phẩm |
|---|---|
| `item_flower_tea.png` | Trà từ tiệm hoa |
| `item_full_rest.png` | Đêm nghỉ ngơi trọn vẹn |
| `item_diary.png` | Nhật ký Minh |

---

### 3.8 Illustrations (Endings)

| File | Ending |
|---|---|
| `illust_ending_1_healing.png` | Bình yên chữa lành |
| `illust_ending_2_acceptance.png` | Chấp nhận thực tại |
| `illust_ending_3_hollow.png` | Cô đơn no tiền |
| `illust_ending_4_rise.png` | Gục ngã & Đứng lên |
| `illust_ending_5_alone.png` | Vào viện một mình |
| `illust_ending_6_family.png` | Ngồi lại với gia đình |

**Spec:** 1080×1080px, square format, PNG

---

## 4. Audio Assets

---

### 4.1 Music Tracks

**Spec:** MP3, 128–192kbps, loop-friendly (seamless loop point)

| File | Môi trường | Duration | Loop |
|---|---|---|---|
| `music_main_menu.mp3` | Main Menu | 3–4 phút | ✅ |
| `music_startup.mp3` | Văn phòng Startup | 2–3 phút | ✅ |
| `music_street.mp3` | Đường phố (ngày) | 2–3 phút | ✅ |
| `music_shipper_calm.mp3` | Shipper (bình thường) | 2 phút | ✅ |
| `music_shipper_rush.mp3` | Shipper (gấp đơn) | 1.5 phút | ✅ |
| `music_flower_shop.mp3` | Tiệm hoa | 3 phút | ✅ |
| `music_apartment.mp3` | Phòng trọ tối | 2 phút | ✅ |
| `music_corporate.mp3` | Corporate Tower | 2.5 phút | ✅ |
| `music_ending_warm.mp3` | Ending ấm áp (E1, E4, E6) | 2 phút | ❌ |
| `music_ending_hollow.mp3` | Ending trống rỗng (E3, E5) | 2 phút | ❌ |
| `music_time_loop.mp3` | Time Loop prompt | 30s | ❌ |
| **Tổng:** | | | **11 tracks** |

---

### 4.2 Ambient Sounds

**Spec:** MP3/WAV, seamless loop

| File | Mô tả |
|---|---|
| `amb_office_ac.wav` | Tiếng điều hòa văn phòng |
| `amb_street_day.wav` | Đường phố ban ngày |
| `amb_street_night.wav` | Đường phố ban đêm |
| `amb_rain_light.wav` | Mưa nhẹ |
| `amb_rain_heavy.wav` | Mưa lớn |
| `amb_flower_shop.wav` | Gió nhẹ, lá cây |
| `amb_convenience_store.wav` | Tiếng tủ lạnh vo ve, chuông cửa, TV tắt tiếng |
| `amb_apartment_night.wav` | Im lặng + xe xa |
| `amb_hospital.wav` | Bệnh viện, bước chân |
| `amb_riverside_rain.wav` | Sông + mưa — cảnh bờ sông |
| `amb_family_home.wav` | Tiếng TV, chén bát |

---

### 4.3 Sound Effects (SFX)

**Spec:** WAV, 44.1kHz, short duration

| File | Mô tả |
|---|---|
| `sfx_ui_tap.wav` | Tap button |
| `sfx_ui_choice_select.wav` | Chọn lựa chọn |
| `sfx_ui_panel_open.wav` | Mở Stats panel |
| `sfx_ui_panel_close.wav` | Đóng panel |
| `sfx_notification.wav` | Thông báo app / tin nhắn |
| `sfx_keyboard.wav` | Tiếng gõ bàn phím |
| `sfx_phone_ring.wav` | Điện thoại reo |
| `sfx_money_receive.wav` | Nhận tiền Shipper |
| `sfx_delivery_complete.wav` | Giao hàng thành công |
| `sfx_heart_warm.wav` | Affection tăng nhẹ |
| `sfx_stat_drop.wav` | Energy / Money giảm đáng kể |
| `sfx_chapter_transition.wav` | Âm thanh chuyển chapter |
| `sfx_water_drop.wav` | Khoảnh khắc bờ sông |
| `sfx_cat_meow.wav` | Tiếng mèo kêu |
| `sfx_door_open.wav` | Cửa tiệm hoa mở |
| `sfx_save.wav` | Autosave indicator |

---

## 5. Fonts

| Font | Dùng cho | Nguồn |
|---|---|---|
| **SVN-Gilroy** hoặc **Be Vietnam Pro** | Tên nhân vật, title, UI buttons | Google Fonts (free) |
| **Noto Serif Vietnamese** | Nội dung dialogue (dễ đọc dài) | Google Fonts |
| **JetBrains Mono** | Monologue nội tâm (italic mono feel) | Google Fonts |

**Lưu ý:** Import font dưới dạng **TextMeshPro Font Asset** trong Unity.

---

## 6. Tổng hợp

| Category | Số lượng | Priority |
|---|---|---|
| Character sprites | ~39 sprites | Cao |
| Background art | 17 backgrounds | Cao |
| Map tiles | 4 tiles | Trung bình |
| UI elements | ~35 assets | Cao |
| Item icons | 13 icons | Trung bình |
| Ending illustrations | 6 illustrations | Trung bình |
| Music tracks | 11 tracks | Trung bình |
| Ambient sounds | 11 loops | Trung bình |
| SFX | 16 clips | Thấp |
| Fonts | 3 families | Cao |

---

## 7. MVP Asset Priority

Để bắt đầu code và test mà không cần full art:

**Placeholder có thể dùng ngay:**
- Character sprites → Unity Rectangle với màu đơn + tên
- Backgrounds → Color gradient theo mood
- UI → Unity default UI với custom màu sắc

**Cần trước khi test gameplay:**
- `char_minh_*` (3 biểu cảm cơ bản)
- `bg_startup_day`, `bg_street_day`, `bg_flower_shop_day`
- Dialogue box sprites
- `music_startup`, `music_flower_shop`

**Cần trước khi ship:**
- Toàn bộ danh sách trên
