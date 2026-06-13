# 🗺️ Node Map
## Nếu Cả Đời Không Rực Rỡ

Tài liệu này map toàn bộ node trong game — ID, loại, mô tả, kết nối và điều kiện. Dùng làm blueprint khi tạo `DialogueNodeSO` trong Unity.

**Ký hiệu:**
- `[D]` = Dialogue node (có typewriter, tap để advance)
- `[C]` = Choice node (player chọn một trong nhiều options)
- `[A]` = AutoTransition (tự động chuyển, không cần tap)
- `[E]` = Ending node
- `[S]` = Shipper mini-game (chuyển sang ShipperMap scene)
- `*` = Node trigger flag hoặc stat change đáng chú ý

---

## META NODES (dùng chung cả hai nhánh)

| Node ID | Loại | Mô tả | Next |
|---|---|---|---|
| `meta_interview_start` | [D] | Phòng chờ phỏng vấn. Intro Minh. | `meta_interview_choice` |
| `meta_interview_choice` | [C] | **"Hai offer đang chờ..."** Lựa chọn nhánh | Branch 1: `b1_intro` / Branch 2: `b2_intro` |
| `meta_loop_prompt` | [C] | **"Nếu được chọn lại..."** | Yes → `meta_interview_start` / No → Main Menu |
| `meta_home_d1` | [D] | *[Sau khi hoàn thành cả 2 nhánh]* Minh không quay lại vòng phỏng vấn nữa. Đi bộ về nhà. | `meta_home_arrive` |
| `meta_home_arrive` | [D] | Về đến nhà. Mùi cơm. Tiếng TV. | `meta_home_meal` |
| `meta_home_meal` | [D] | Ngồi ăn cơm cùng gia đình. Không có biến cố. | `meta_ending_family` |
| `meta_ending_family` | [E] | **Ending 6 — Ngồi lại với gia đình** | `meta_loop_prompt` |

---

## NHÁNH 1 — HÀO QUANG ẢO

### Phase 1: Corporate (Startup)

```
b1_intro → b1_corp_d1 → b1_corp_d2 → b1_corp_ot_01 ─[Accept]→ b1_corp_d3
                                                      ─[Refuse]→ b1_corp_d3_alt
           → b1_corp_d3/alt → b1_corp_client → b1_corp_toxic → b1_corp_d10 → b1_corp_quit
```

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b1_intro` | [D] | Minh ký hợp đồng startup. Hào hứng. | `b1_corp_d1` | `selected_branch = startup` |
| `b1_corp_d1` | [D] | Ngày đầu — open space đẹp, đồng nghiệp trẻ. Stress +5 | `b1_corp_d2` | |
| `b1_corp_d2` | [D] | Tuần 1 — task nhiều hơn dự kiến. Meeting liên tục. | `b1_corp_ot_01` | Stress +10 |
| `b1_corp_ot_01` | [C] | Sếp yêu cầu OT thứ 6. | Accept → `b1_corp_d3` / Refuse → `b1_corp_d3_alt` | Accept: Money +, Energy -15, Stress +10 |
| `b1_corp_d3` | [D] | Ca OT kéo dài đến 11 giờ. Về nhà trên xe buýt vắng. | `b1_corp_client` | Stress +5 |
| `b1_corp_d3_alt` | [D] | Sếp không vui khi Minh từ chối. Không khí căng. | `b1_corp_client` | Stress +15 |
| `b1_corp_client` | [D] | Khách hàng phàn nàn về sản phẩm. Blame đổ về team. | `b1_corp_toxic` | Stress +15 |
| `b1_corp_toxic` | [C] | Đồng nghiệp nói thật về môi trường. Minh phản ứng thế nào? | Đồng ý → `b1_corp_d10` (+Stress -10) / Bác bỏ → `b1_corp_d10` (+Stress +5) | |
| `b1_corp_d10` | [D] | Đêm OT cuối — Minh nhìn thành phố qua cửa kính. Quyết định. | `b1_corp_quit` | |
| `b1_corp_quit` | [C] | **"Nghỉ việc?"** | Nghỉ → `b1_freefall_start` / Cố thêm → `b1_corp_d10` (loop) | |

---

### Phase 2: Rơi Tự Do

```
b1_freefall_start → b1_freefall_cv01 → b1_freefall_reject01 → b1_freefall_cv02
→ b1_freefall_reject02 → b1_freefall_money_warn → b1_freefall_decision → b1_shipper_start
```

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b1_freefall_start` | [D] | Ngày đầu thất nghiệp. Mở laptop nộp CV. | `b1_freefall_cv01` | |
| `b1_freefall_cv01` | [D] | Gửi 15 CV. Phần lớn tự động từ chối. Một số im lặng. | `b1_freefall_reject01` | Money -100k |
| `b1_freefall_reject01` | [D] | Email từ chối đầu tiên. Rồi thêm. | `b1_freefall_cv02` | Stress +10 |
| `b1_freefall_cv02` | [D] | Nộp thêm, vào phỏng vấn một chỗ. Bị từ chối vì "không fit culture". | `b1_freefall_reject02` | Stress +15 |
| `b1_freefall_reject02` | [D] | Tiền tiết kiệm giảm. Mỗi buổi sáng mở email với cảm giác nặng hơn. | `b1_freefall_money_warn` | Money -1,500k |
| `b1_freefall_money_warn` | [A] | *[Trigger nếu Money < 2,000k]* Cảnh báo tài chính trong dialogue. | `b1_freefall_decision` | |
| `b1_freefall_decision` | [C] | Tháng 3 thất nghiệp. Tiền gần hết. | Làm Shipper → `b1_shipper_start` | `decided_shipper = true` |

---

### Phase 3: Shipper

```
b1_shipper_start → [Shipper loop] → b1_shipper_meet_ngan* → [loop] → b1_shipper_meet_linh*
→ [loop] → b1_shipper_linh_02 → b1_shipper_linh_03 → b1_shipper_tired → b1_collapse_trigger
```

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b1_shipper_start` | [D] | Minh mặc đồng phục shipper lần đầu. | `b1_shipper_route_01` | |
| `b1_shipper_route_01` | [S] | **Ca đầu tiên.** Dijkstra mini-game cơ bản. | `b1_shipper_d1` | Money +600k, Energy -20 |
| `b1_shipper_d1` | [D] | Kết thúc ca. Ngồi trên xe máy, nhìn thành phố. | `b1_shipper_meet_ngan` | |
| `b1_shipper_meet_ngan` | [D] | Ghé cửa hàng tiện lợi lúc 22h. Gặp Ngân lần đầu. | `b1_shipper_route_02` | `met_ngan = true`, convenience_visits +1 |
| `b1_shipper_route_02` | [S] | Ca tiếp theo. Route phức tạp hơn. | `b1_shipper_week1` | Money +700k, Energy -20 |
| `b1_shipper_week1` | [D] | Tuần đầu qua. Người ta gọi anh bằng tên thay vì "shipper". | `b1_shipper_meet_linh` | |
| `b1_shipper_meet_linh` | [D] | Giao đơn hoa — ghé tiệm Linh lần đầu. Dialogue ngắn, ấm áp. | `b1_shipper_route_03` | `met_linh = true`, Affection +10 |
| `b1_shipper_route_03` | [S] | Ca bình thường. Có thể random encounter sự kiện tương tác. | `b1_shipper_linh_02` | Money +650k, Energy -20 |
| `b1_shipper_linh_02` | [C] | Ghé tiệm hoa lần 2. Linh mời uống trà. | Ở lại → Affection +15, Energy +10 / Vội đi → Affection +5 | |
| `b1_shipper_route_04` | [S] | Ca dài, trời mưa. Energy -30. | `b1_shipper_linh_03` | |
| `b1_shipper_linh_03` | [D] | Ghé tiệm hoa lần 3. Nói chuyện thật hơn. | `b1_shipper_tired` | Affection +15 |
| `b1_shipper_family_witness` | [D] | *[Loop 2+ only]* Giao đồ ăn đến nhà nhỏ — thấy cả gia đình ngồi chờ cơm qua cửa mở. Khựng lại. | `b1_shipper_hidden_choice` | Chỉ trigger khi `completed_branch_2 = true` |
| `b1_shipper_hidden_choice` | [C] | *"Nhà mình hồi nhỏ cũng vậy."* | A: `b1_hidden_call` / B: `b1_shipper_tired` (+5 Stress) | |
| `b1_hidden_call` | [D] | Minh ngồi ven đường, gọi về. *"Mẹ ơi... tối nay nhà ăn gì?"* Im lặng sau khi cúp máy. | `b1_hidden_morning` | `hidden_trigger_b1 = true` |
| `b1_hidden_morning` | [D] | Sáng hôm sau. Minh quay đầu xe về nhà thay vì nhận đơn. | `meta_home_arrive` | → Joins Hidden Ending flow |
| `b1_shipper_tired` | [A] | Energy < 20. Minh giao đơn cuối, cảm thấy mọi thứ quay mòng. | `b1_collapse_trigger` | Energy = 5 |
| `b1_collapse_trigger` | [A] | Ngã xe trên đường giao đơn. Fade to black. | **Condition gate** | |

**Condition gate tại `b1_collapse_trigger`:**
```
IF Affection >= 30 AND met_linh = true  →  b1_collapse_saved
ELSE                                    →  b1_collapse_hospital
```

**Vị trí `b1_shipper_family_witness` trong flow:**
Chèn vào sau `b1_shipper_linh_03`, trước `b1_shipper_tired`. Chỉ xuất hiện khi `completed_branch_2 = true` và chưa trigger (`hidden_trigger_b1 = false`).

---

### Phase 4: Collapse & Endings

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b1_collapse_hospital` | [D] | Tỉnh dậy trong bệnh viện. Một mình. Hóa đơn trên bàn. | `b1_ending_alone` | Money -5,000k |
| `b1_ending_alone` | [E] | **Ending 5 — Vào viện một mình.** Màn hình kết. | `meta_loop_prompt` | `unlocked_ending_5 = true` |
| `b1_collapse_saved` | [D] | Nghe tiếng Linh gọi. Tỉnh dậy tại tiệm hoa. Hoa xung quanh. | `b1_ending_rise_d1` | `saved_by_linh = true` |
| `b1_ending_rise_d1` | [D] | Linh: *"Đứng lên bằng chính thứ mình giỏi nhất."* | `b1_ending_rise` | Affection +20 |
| `b1_ending_rise` | [E] | **Ending 4 — Gục ngã & Đứng lên.** | `meta_loop_prompt` | `unlocked_ending_4 = true` |

---

## NHÁNH 2 — BÌNH YÊN MONG MANH

### Phase 1: Bình ổn

```
b2_intro → b2_stable_d1 → b2_stable_cat → b2_stable_plant → b2_stable_y1 → b2_stable_y2 → b2_debt_news
```

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b2_intro` | [D] | Minh ký hợp đồng công ty bình thường. Nhẹ nhõm. | `b2_stable_d1` | `selected_branch = stable` |
| `b2_stable_d1` | [D] | 8 tiếng/ngày, xong việc là về. Lạ lẫm theo cách tốt. | `b2_stable_cat` | |
| `b2_stable_cat` | [C] | Nhặt mèo hoang về nuôi. | Nuôi → `b2_stable_plant` (+Affection gia đình) / Không → `b2_stable_plant` | |
| `b2_stable_plant` | [D] | Tưới cây. Xem phim. Chơi game tối. Đơn giản. | `b2_stable_y1` | Stress -10 |
| `b2_stable_y1` | [D] | Năm 1 trôi qua. Không giàu, không nghèo. Ổn. | `b2_stable_y2` | |
| `b2_stable_y2` | [D] | Năm 2. Cuộc sống đứng yên. Vừa bình yên, vừa nhàm. | `b2_debt_news` | |

---

### Phase 2: Biến cố gia đình

```
b2_debt_news → b2_debt_brother → b2_debt_parents → b2_debt_total → b2_debt_decision → b2_betrayal_friend
```

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b2_debt_news` | [D] | Điện thoại từ mẹ. Giọng run. "Con ơi, có chuyện..." | `b2_debt_brother` | Stress +20 |
| `b2_debt_brother` | [D] | Em trai nợ cờ bạc. Số tiền không nhỏ. | `b2_debt_parents` | |
| `b2_debt_parents` | [D] | Bố mẹ bị lừa đảo đất đai. Mất sạch tiền tích lũy. | `b2_debt_total` | Stress +20 |
| `b2_debt_total` | [D] | Tổng nợ đổ lên Minh. Con số khổng lồ với mức lương hiện tại. | `b2_debt_decision` | Money -target |
| `b2_debt_decision` | [C] | Phải làm gì? | Tự lo từng bước → `b2_betrayal_friend` / Hỏi ý kiến bạn thân → `b2_betrayal_friend` | |

---

### Phase 3: Cú lừa

```
b2_betrayal_friend → b2_betrayal_pitch → [invest] → b2_betrayal_gone → b2_betrayal_aftermath
                                        → [không invest] → b2_betrayal_safe → b2_breaking_pressure
```

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b2_betrayal_friend` | [D] | Bạn thân cũ xuất hiện. Nói về "cơ hội đầu tư sinh lời cao". | `b2_betrayal_pitch` | |
| `b2_betrayal_pitch` | [C] | *"Anh tin tao không?"* | Đầu tư → `b2_betrayal_invest` / Từ chối → `b2_betrayal_safe` | |
| `b2_betrayal_invest` | [D] | Dồn toàn bộ tiền tiết kiệm vào. Bạn thân cảm ơn rối rít. | `b2_betrayal_gone` | Money = 0 |
| `b2_betrayal_gone` | [D] | Tuần sau. Số điện thoại không liên lạc được. Tài khoản âm. | `b2_betrayal_aftermath` | Stress +30 |
| `b2_betrayal_aftermath` | [A] | Money = 0, Stress ≥ 90 → trigger breaking point. | `b2_breaking_trigger` | |
| `b2_betrayal_safe` | [D] | Minh từ chối. Bạn thân vẫn đầu tư một mình và mất. Áp lực nợ vẫn còn đó. | `b2_breaking_pressure` | |
| `b2_breaking_pressure` | [A] | Áp lực nợ tích tụ dần. Không có lối thoát rõ ràng. | `b2_breaking_trigger` | |

---

### Phase 4: Điểm gãy — Bờ sông

```
b2_breaking_trigger → b2_riverside_walk → b2_riverside_stand → b2_riverside_sit
→ b2_riverside_cry → b2_riverside_sleep → b2_riverside_linh → b2_recovery_wake
```

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b2_breaking_trigger` | [A] | *[Auto nếu Money = 0 AND Stress ≥ 90]* Đêm muộn. Minh say xỉn bước ra ngoài. | `b2_riverside_walk` | |
| `b2_riverside_walk` | [D] | Lững thững về phía bờ sông. Không có điểm đến. | `b2_hidden_witness` | |
| `b2_hidden_witness` | [D] | *[Loop 2+ only]* Ven đường: công nhân vệ sinh thu dọn cuối ca, người con vừa tan ca chạy ra giúp đẩy xe. Im lặng quen thuộc. Minh khựng lại. | `b2_hidden_choice` | Chỉ khi `completed_branch_1 = true` |
| `b2_hidden_choice` | [C] | *"Người ta cũng mệt. Nhưng người ta có chỗ để về."* | A: `b2_hidden_turnback` / B: `b2_riverside_stand` | Lựa chọn A không có nhạc — silence hoàn toàn |
| `b2_hidden_turnback` | [D] | Minh quay người. Bước đi ngược chiều trong đêm. Gọi cho mẹ trên đường về. | `meta_home_arrive` | `hidden_trigger_b2 = true` → Joins Hidden Ending flow |
| `b2_riverside_stand` | [D] | *[Nếu không chọn hidden / Loop 1]* Đứng nhìn xuống nước. Thấy bóng mình phản chiếu. *"Mệt quá rồi..."* | `b2_riverside_sit` | |
| `b2_riverside_stand` | [D] | Đứng nhìn xuống nước. Thấy bóng mình phản chiếu. *"Mệt quá rồi..."* | `b2_riverside_sit` | |
| `b2_riverside_sit` | [D] | Ngồi bệt xuống cỏ. Nhìn dòng nước chảy. | `b2_riverside_cry` | |
| `b2_riverside_cry` | [D] | Hai hàng nước mắt cứ thế chảy ra. Không nấc. Không gào. | `b2_riverside_sleep` | |
| `b2_riverside_sleep` | [A] | Nằm xuống bãi cỏ. Nhìn bầu trời đêm. Thiếp ngủ. Fade out. | `b2_riverside_linh` | |
| `b2_riverside_linh` | [D] | Fade in. Linh đang gọi. Đỡ Minh dậy, đưa về. | `b2_recovery_wake` | `saved_by_linh = true` |
| `b2_recovery_wake` | [D] | Sáng hôm sau. Ánh sáng. Mùi trà. | `b2_recovery_choice` | Energy +30, Stress -20 |

---

### Phase 5: Hành trình hồi sinh

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b2_recovery_choice` | [C] | Linh hỏi: *"Anh định làm gì tiếp?"* | Web tiệm hoa → `b2_web_start` / Shipper → `b2_shipper2_start` / Tập đoàn → `b2_corp_tower_start` | |

**Nhánh Web tiệm hoa:**

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b2_web_start` | [D] | Minh đề nghị làm website cho tiệm hoa. Linh ngạc nhiên, rồi đồng ý. | `b2_web_work` | Affection +10 |
| `b2_web_work` | [D] | Làm việc cùng nhau mỗi chiều. Thu nhập thấp nhưng đủ sống. | `b2_web_launch` | Money +nhỏ/ngày |
| `b2_web_launch` | [D] | Website ra mắt. Đơn hoa online đầu tiên. Linh cười. | `b2_ending_healing` | Affection +20 |
| `b2_ending_healing` | [E] | **Ending 1 — Bình yên chữa lành.** | `meta_loop_prompt` | `unlocked_ending_1 = true` |

**Nhánh Tiếp tục Shipper:**

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b2_shipper2_start` | [D] | Quay lại làm shipper. Lần này hiểu rõ mình đang làm gì và tại sao. | `b2_shipper2_route` | |
| `b2_shipper2_route` | [S] | Ca shipper — Route Memory đã tích lũy, quen đường hơn. | `b2_shipper2_progress` | Money +, Energy tiêu ít hơn |
| `b2_shipper2_progress` | [D] | Từng khoản nợ được trả. Chậm nhưng chắc. | `b2_ending_acceptance` | |
| `b2_ending_acceptance` | [E] | **Ending 2 — Chấp nhận thực tại.** | `meta_loop_prompt` | `unlocked_ending_2 = true` |

---

### Phase 6: Corporate Tower

```
b2_corp_tower_start → b2_corp_tower_d1 → b2_corp_tower_ot → b2_corp_tower_linh_fade
→ b2_corp_tower_ot_heavy → b2_corp_tower_wrong → b2_corp_tower_bonus
→ b2_corp_tower_visit_late → b2_corp_tower_drunk → b2_corp_tower_return → b2_ending_hollow
```

| Node ID | Loại | Mô tả | Next | Flags / Effects |
|---|---|---|---|---|
| `b2_corp_tower_start` | [D] | Tham gia tập đoàn lớn. Lương cao. Bàn rộng. View đẹp. | `b2_corp_tower_d1` | |
| `b2_corp_tower_d1` | [D] | Tuần đầu — ấn tượng. Quy trình rõ ràng. Dự án lớn. | `b2_corp_tower_ot` | Money +large |
| `b2_corp_tower_ot` | [C] | OT bắt đầu tăng dần. | Chấp nhận → `b2_corp_tower_linh_fade` (+Money, -Energy) / Đặt giới hạn → `b2_corp_tower_linh_fade` (+Stress) | |
| `b2_corp_tower_linh_fade` | [D] | Ít ghé tiệm hoa hơn. Linh nhắn tin hỏi thăm một lần. | `b2_corp_tower_ot_heavy` | Affection -10 (auto) |
| `b2_corp_tower_ot_heavy` | [D] | Thứ 7 họp. Chủ nhật cũng họp. Email lúc 11 giờ đêm. | `b2_corp_tower_wrong` | Stress +20, Energy -20 |
| `b2_corp_tower_wrong` | [C] | Sếp ép implement giải pháp sai về mặt kỹ thuật. | Chấp nhận → `b2_corp_tower_fail` (+Stress +15) / Phản đối → `b2_corp_tower_fail` (+Stress +25) | |
| `b2_corp_tower_fail` | [D] | Dự án lỗi. Bị chỉ trích. Không nhận được đãi ngộ xứng đáng. | `b2_corp_tower_bonus` | |
| `b2_corp_tower_bonus` | [D] | Thưởng cuối năm về. Vừa đủ để trả hết nợ. | `b2_corp_tower_visit_late` | Money = 0 (trả nợ xong) |
| `b2_corp_tower_visit_late` | [D] | Đến tiệm hoa lần đầu sau nhiều tháng. Đèn tắt. Biển hiệu vẫn còn. | `b2_corp_tower_drunk` | |
| `b2_corp_tower_drunk` | [D] | Uống một mình. Nhìn điện thoại. Không gọi cho ai. | `b2_corp_tower_return` | |
| `b2_corp_tower_return` | [D] | Nghỉ việc. Ôm thùng tài liệu bước ra. Quay lại tiệm hoa — đèn sáng. | `b2_corp_tower_confess` | |
| `b2_corp_tower_confess` | [D] | Tâm sự thật sự lần đầu. *"Gánh một mình mệt lắm đúng không?"* | `b2_ending_hollow` | Affection +15 |
| `b2_ending_hollow` | [E] | **Ending 3 — Cô đơn no tiền.** | `meta_loop_prompt` | `unlocked_ending_3 = true` |

---

## Tổng số nodes ước tính

| Phần | Nodes | Ghi chú |
|---|---|---|
| Meta nodes | 7 | Dùng chung, kể cả Hidden Ending |
| Branch 1 | ~32 | Gồm 4 nodes hidden trigger mới |
| Branch 2 | ~45 | Gồm 3 nodes hidden trigger mới + witness scene |
| Interaction Events (pool) | 11 | 6 delivery + 5 work (dùng lại nhiều lần) |
| Daily Mood Events (pool) | 8 | Random mỗi ngày |
| **Tổng** | **~103** | Chưa kể dialogue tiers của Ngân |

---

## Key Condition Gates

| Gate | Condition | Kết quả |
|---|---|---|
| Ending 4 vs 5 | `Affection >= 30 AND met_linh = true` | Ending 4 (được cứu) |
| Ending 4 vs 5 | Ngược lại | Ending 5 (vào viện một mình) |
| Breaking point trigger | `Money = 0 AND Stress >= 90` | Phase 4 Nhánh 2 |
| Hidden trigger B1 | `completed_branch_2 = true AND hidden_trigger_b1 = false` | `b1_shipper_family_witness` xuất hiện |
| Hidden trigger B2 | `completed_branch_1 = true AND hidden_trigger_b2 = false` | `b2_hidden_witness` xuất hiện |
| Hidden Ending final loop | `completed_branch_1 = true AND completed_branch_2 = true` | Mở flow `meta_home_d1` sau kết cục/time loop đặc biệt, không xuất hiện ở màn hình phỏng vấn |
| Route Memory bonus | `route_memory[area_id] >= 3` | Energy cost -20% |
| Ngân Tier 2 dialogue | `convenience_visits >= 1` | Nhận ra Minh |
| Linh Trà item | `Affection >= 50` | Unlock mua được |
| Optimal route highlight | `Stress < 50` | Gợi ý route tốt nhất |
