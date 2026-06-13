# 🗺️ Level Elements
## Nếu Cả Đời Không Rực Rỡ

---

## Khái niệm "Level" trong game này

Game không có level theo nghĩa truyền thống. Mỗi **môi trường / giai đoạn** là một "level" — một không gian có art riêng, interactive objects riêng, ambient sound riêng, và mechanic phù hợp với giai đoạn đó trong câu chuyện.

---

## Danh sách môi trường

| # | Môi trường | Xuất hiện trong | Mechanic chính |
|---|---|---|---|
| 1 | Màn hình phỏng vấn | Đầu game + mỗi Time Loop | Lựa chọn nhánh |
| 2 | Văn phòng Startup | Nhánh 1 — Giai đoạn 1 | Dialogue + stat decay |
| 3 | Phòng trọ | Cả hai nhánh | Nghỉ ngơi, hồi stats |
| 4 | Đường phố (Job hunting) | Nhánh 1 — Giai đoạn 2 | Nộp CV, bị từ chối |
| 5 | Đường phố (Shipper) | Nhánh 1 — Giai đoạn 3, Nhánh 2 — Lựa chọn 2 | Core loop shipper |
| 6 | Tiệm hoa | Cả hai nhánh | Relationship building |
| 7 | Cửa hàng tiện lợi | Nhánh 1 — Giai đoạn 3, Nhánh 2 — Lựa chọn 2 (Shipper) | Hệ thống Quen (convenience_visits) |
| 8 | Bờ sông | Nhánh 2 — Giai đoạn 4 | Cutscene (không tương tác) |
| 9 | Bệnh viện | Nhánh 1 — Ngã rẽ 1 | Dialogue, hóa đơn |
| 10 | Văn phòng Corporate Tower | Nhánh 2 — Giai đoạn 6 | Stat decay nhanh |
| 11 | Bàn cơm gia đình | Unlock ẩn | Ending đặc biệt |

---

## Chi tiết từng môi trường

---

### 1. Màn hình phỏng vấn

**Mô tả:**
Phòng chờ một công ty. Ghế nhựa cứng, tường trắng, số thứ tự. Minh ngồi chờ với CV trên tay.

**Art:**
- Tone: Trắng xám, trung tính
- Ánh sáng: Đèn huỳnh quang trắng lạnh
- Chi tiết: Đồng hồ trên tường, poster nội quy, cốc nước nhựa

**Interactive Objects:**
- CV trên tay → tap để xem thông tin nhân vật
- Đồng hồ → tap để xem thời gian chờ (flavor text)
- Không xuất hiện lựa chọn "Về nhà" tại màn phỏng vấn.
- Flow "Về nhà" chỉ mở sau khi đã hoàn thành cả hai nhánh và đi qua kết cục/time loop đặc biệt.

**Lựa chọn chính:**
```
[Nhận offer Startup]   [Nhận offer Công ty bình thường]
```

**Audio:** Tiếng đồng hồ, tiếng người nói chuyện xa xa

---

### 2. Văn phòng Startup

**Mô tả:**
Open-space hiện đại, bàn đứng, màn hình đôi. Logo công ty trên tường kính. Trông đẹp từ xa nhưng áp lực từ bên trong.

**Art:**
- Tone: Xanh lạnh, xám thép
- Ánh sáng: Gắt, ánh màn hình tràn vào
- Chi tiết: Post-it đầy màu nhưng nội dung task dày đặc, ly cà phê nguội lạnh, cửa sổ nhìn ra thành phố đêm

**Interactive Objects:**
- Màn hình máy tính → xem task backlog (hiện Stress tăng khi scroll)
- Điện thoại → nhận tin nhắn OT, khách hàng phàn nàn
- Cửa sổ → tap để nhìn ra ngoài — dialogue nội tâm về sự cô lập
- Ly cà phê → dùng để hồi +5 Energy, nhưng tăng +5 Stress nếu dùng quá 3 lần/ngày

**Mechanic đặc trưng:**
- Mỗi "ngày làm việc" là một vòng dialogue + lựa chọn
- Stress tăng +5–15 mỗi sự kiện
- Energy giảm -10 mỗi ngày OT
- Sau 7–10 ngày game (tùy lựa chọn): trigger quyết định nghỉ việc
- **Tâm trạng ngày:** sự kiện nhỏ ngẫu nhiên đầu mỗi ngày trước khi bắt đầu ca (xem Gameplay Systems)
- **Sự kiện tương tác 1 lần/2–3 ngày:** OT, đồng nghiệp nhờ vả, meeting, sếp gây áp lực (xem Gameplay Systems)

**Audio:** Lo-fi corporate, tiếng bàn phím dày đặc, notification ping liên tục

---

### 3. Phòng trọ

**Mô tả:**
Phòng nhỏ, đủ dùng. Giường đơn, bàn máy tính, cây nhỏ trên cửa sổ, con mèo nằm cuộn tròn.

**Art:**
- Tone: Vàng nhạt, ấm hơn văn phòng
- Ánh sáng: Đèn bàn vàng, ánh đèn đường qua cửa sổ vào ban đêm
- Chi tiết: Sách kỹ thuật, máy tính cũ, ảnh gia đình nhỏ trên tường

**Interactive Objects:**
- Giường → Ngủ: hồi +30 Energy, -10 Stress (nhưng không thể ngủ nếu Stress > 80)
- Con mèo → Vuốt ve: hồi +15 Affection, -10 Stress
- Cây nhỏ → Tưới: flavor text về sự chăm chút những điều nhỏ bé
- Máy tính → Lướt mạng: xem tin tức, đọc comment — có thể tăng hoặc giảm Stress tùy nội dung

**Mechanic đặc trưng:**
- Là điểm duy nhất người chơi có thể chủ động hồi Stats
- Số lần "nghỉ ngơi" bị giới hạn (mỗi ngày game)

**Audio:** Im lặng, tiếng xe ngoài đường xa, tiếng mèo kêu nhẹ

---

### 4. Đường phố (Job hunting)

**Mô tả:**
Con đường quen thuộc của Minh — cafe góc phố, trung tâm thương mại, tòa nhà văn phòng hàng loạt. Anh đi bộ với CV in ra, ngồi cafe gõ laptop.

**Art:**
- Tone: Trung tính, xám nhẹ — không ấm, không lạnh
- Ánh sáng: Ban ngày nắng nhạt, ban chiều vàng buồn
- Chi tiết: Hàng người xếp hàng phỏng vấn, bảng hiệu "Tuyển dụng", màn hình laptop với hàng chục tab mở

**Interactive Objects:**
- Laptop → Gửi CV: xem phản hồi (phần lớn là tự động từ chối, một số là im lặng)
- Điện thoại → Kiểm tra email: nhận notification từ chối
- Quán cafe → Gọi đồ uống: hồi nhỏ Energy, tiêu Money
- Bảng hiệu văn phòng → tap để xem yêu cầu tuyển dụng (nhiều yêu cầu vô lý → tăng Stress)

**Mechanic đặc trưng:**
- Mỗi lần nộp CV tiêu tốn Energy và Money nhỏ
- Kết quả phỏng vấn phụ thuộc vào Stress: Stress > 70 → xác suất từ chối cao hơn
- Sau N lần từ chối: Money về ngưỡng thấp → trigger quyết định làm Shipper

**Audio:** Ồn ào đường phố, tiếng xe, nhạc nền quán cafe

---

### 5. Đường phố (Shipper)

**Mô tả:**
Cùng con đường — nhưng bây giờ nhìn từ trên xe máy. Minh mặc áo đồng phục shipper, tai nghe một bên, điện thoại gắn trên ghi đông.

**Art:**
- Tone: Trung tính, sống động hơn — thời tiết thay đổi theo ngày
- Ánh sáng: Nắng sáng / mưa chiều / đèn đường đêm
- Chi tiết: Bản đồ trên điện thoại, túi giao hàng đằng sau, đèn giao thông, hẻm nhỏ

**Interactive Objects:**
- Điện thoại app shipper → nhận đơn, xem bản đồ
- Bản đồ → tối ưu tuyến đường (mini-game tìm đường ngắn nhất)
- Khách hàng giao hàng → dialogue ngắn — một số ấm áp, một số khó chịu
- Tiệm hoa (trên tuyến đường) → ghé vào: trigger sự kiện gặp Linh

**Mechanic đặc trưng — Shipper Loop:**
```
[Xem đơn mới] → [Chấp nhận / Bỏ qua] → [Tối ưu đường đi] → [Giao hàng] → [Sự kiện tương tác] → [Nhận tiền]
```
- Đơn hàng có thời hạn — giao trễ giảm tiền thưởng
- Dijkstra mini-game: chọn tuyến đường từ 2–3 lựa chọn, tính quãng đường và thời gian
- Giao nhiều đơn liên tục: +Money nhưng -Energy
- Nghỉ giữa ca: +Energy nhưng -Money
- **Tâm trạng ngày:** sự kiện nhỏ ngẫu nhiên xuất hiện trước khi bắt đầu ca (xem Gameplay Systems)
- **Sự kiện tương tác giao hàng:** 1–2 sự kiện/ca — khách cáu, tip, không có nhà, hẻm tối... (xem Gameplay Systems)
- **Bộ nhớ đường:** giao cùng khu vực 3+ lần → Energy cost giảm 20% cho route đó
- **Hidden trigger Nhánh 1** *[Loop 2+ only]*: Một ca tối muộn, Minh giao đồ ăn — qua cửa mở thấy cả gia đình ngồi chờ cơm. Khoảnh khắc quan sát kích hoạt lựa chọn gọi về nhà → nếu chọn, dẫn đến Ending 6

**Thời tiết ảnh hưởng gameplay:**
- Nắng: Bình thường
- Mưa: Energy giảm 1.5×, nhưng một số dialogue đặc biệt với Linh chỉ xuất hiện khi mưa

**Audio:** Tiếng xe máy, tiếng thành phố, thông báo app, tiếng mưa khi trời mưa

---

### 6. Tiệm hoa — Linh's Corner

**Mô tả:**
Tiệm hoa nhỏ cuối con hẻm, rộng vừa đủ cho một người. Hoa để la liệt theo mùa. Mùi hương thật, không phải nước hoa. Linh thường ngồi đọc sách hoặc cắm hoa khi không có khách.

**Art:**
- Tone: Vàng ấm, xanh lá nhạt — đối lập rõ với văn phòng
- Ánh sáng: Chiều tà qua cửa sổ, đèn sợi đốt nhỏ buổi tối
- Chi tiết: Hoa theo mùa (thay đổi theo thời gian trong game), lọ thủy tinh, bảng giá viết tay, mèo ngủ trên quầy

**Interactive Objects:**
- Linh → Nói chuyện: trigger dialogue chính, tăng Affection
- Hoa trên quầy → tap để xem tên hoa và ý nghĩa (flavor lore)
- Lọ nước → Linh pha trà mời Minh nếu Affection ≥ 40 (dialogue đặc biệt)
- Cửa sổ nhìn ra hẻm → Ngồi im: hồi +10 Energy, không mất gì
- Nhật ký của Linh (chỉ mở khóa khi Affection ≥ 70) → hé lộ backstory Linh

**Mechanic đặc trưng:**
- Mỗi lần ghé: hồi +10 Energy, -10 Stress (nếu Affection ≥ 50)
- Dialogue với Linh thay đổi theo số lần ghé và Affection
- Affection > 60: mở dialogue đặc biệt về gia đình, ước mơ
- Affection ≥ 30 + Nhánh 1: Linh cứu Minh khi anh ngã xe

**Audio:** Piano acoustic nhẹ, tiếng gió, mùa hè có tiếng ve xa

---

### 7. Cửa hàng tiện lợi — Ngân's Counter

**Mô tả:**
Cửa hàng tiện lợi 24/7, ánh đèn trắng chói vào đêm muộn. Ngân đứng ca đêm, mắt vẫn mở — không hẳn là tỉnh táo, nhưng không cho phép mình ngủ gật. Minh hay ghé sau những ca shipper dài để lấy đơn còn sót hoặc ngồi ăn mì cho lại sức trước khi về phòng.

**Thời điểm xuất hiện:** Cuối ca Shipper — sau 21:00 giờ game. Không xuất hiện ban ngày.

**Art:**
- Tone: Trắng xanh lạnh — nhưng khu hàng ăn có điểm vàng ấm từ đèn hộp thực phẩm
- Ánh sáng: Đèn huỳnh quang tràn ngập, phản chiếu trên sàn nhựa — đối lập trực tiếp với ánh chiều tà tiệm hoa
- Chi tiết: Kệ hàng đầy, màn hình TV phát tin tức tắt tiếng, ghế nhựa góc cửa hàng, máy pha cà phê tự động, kệ mì ngay lối vào

**Interactive Objects:**
- **Kệ mì** → Chọn mì ăn ngay: +15 Energy, -15,000–30,000đ Money. Trigger dialogue với Ngân nếu `convenience_visits` ≥ 1
- **Ngân (quầy thu ngân)** → Nói chuyện: Dialogue thay đổi theo `convenience_visits` (xem Hệ thống Quen bên dưới)
- **Ghế góc** → Ngồi nghỉ: +5 Energy, không mất tiền — dialogue nội tâm Minh, thoáng so sánh cái im lặng ở đây với tiệm hoa Linh
- **Tủ lạnh đồ uống** → Mua nước / cà phê lon: +5 Energy, -10,000đ. Cà phê lon có thêm: -5 Stress (nhưng nếu dùng sau 23:00 giờ game: Stress -5, nhưng Energy giảm 1.2× ca hôm sau)

**Hệ thống Quen (convenience_visits counter):**

Thay vì Affection, cửa hàng tiện lợi dùng counter `convenience_visits` — đếm số lần Minh ghé. Không có thanh hiển thị trên HUD — chỉ thể hiện qua sự thay đổi trong dialogue.

| Tier | Visits | Tone Ngân | Ví dụ dialogue |
|---|---|---|---|
| Lạ mặt | 0 | Lịch sự, chuyên nghiệp | "Anh cần gì không?" / "54 nghìn anh ơi." |
| Quen mặt | 1–2 | Nhận ra, thêm một câu | "Shipper hả? Tối nay mệt không?" / "Hay ghé lắm đó anh." |
| Khách quen | 3–4 | Hỏi thêm, tâm sự ngắn | "Hôm nay nhiều đơn không? Em vừa có khách khó tính suốt tiếng..." |
| Người hiểu nhau | 5+ | Tự nhiên, ít lời hơn | "Mì như mọi khi không anh?" / "Ngồi đây chút đi, vắng rồi." |

**Sự kiện đặc biệt:**

*Đêm mưa (Rain weather + `convenience_visits` ≥ 2):*
> Ngân không nói gì, chỉ để thêm một gói gia vị vào túi mì. Minh nhìn lại. Cô nhún vai: *"Bán ế tối nay. Anh cầm luôn đi."*
> Effect: +5 Energy bonus, +1 Affection (Linh) — mưa khiến Minh nhớ đến tiệm hoa.

*Đêm vắng (sau 23:00 giờ game, không có khách, `convenience_visits` ≥ 3):*
> Ngân tháo headphone một bên, nhìn ra ngoài cửa kính. Không ai cả.
> *"Anh làm mệt chưa? Em còn phải đi học sáng mai mà ngủ không được. Kiểu vậy hoài rồi cũng quen."*
> Không phải than vãn. Chỉ là... nói thật. Minh nhận ra mình không phải người duy nhất đang gánh nhiều thứ cùng lúc.
> Effect: -10 Stress (hiểu nhau mà không cần giải thích)

**Điểm đối lập với Linh:**

| | Linh (Tiệm hoa) | Ngân (Cửa hàng tiện lợi) |
|---|---|---|
| Thời điểm | Chiều tà — ban ngày | Đêm muộn — sau ca shipper |
| Ánh sáng | Vàng ấm, đèn sợi đốt | Trắng xanh, đèn huỳnh quang |
| Không khí | Bình yên, hoa, mùi đất | Nhựa, mì, cà phê lon |
| Cách đồng cảm | Dịu dàng, lắng nghe, ổn định | Thực tế, chia sẻ từ trải nghiệm sống |
| Năng lượng truyền đi | Hy vọng — "vẫn có điều đẹp" | Đoàn kết — "mình không cô đơn trong mệt mỏi" |
| Hệ thống stat | Affection riêng, ảnh hưởng ending | `convenience_visits` — flavor + small stats, không ảnh hưởng ending |
| Chi phí ghé thăm | Miễn phí (nếu có Affection) | Tốn tiền (mua đồ) nhưng luôn mở — 24/7 |

**Effect stats mỗi lần ghé:**
- Mua đồ ăn + ngồi ăn: +15 Energy, -Money nhỏ
- Nói chuyện với Ngân (Tier Quen mặt trở lên): -8 Stress
- Chỉ ngồi ghế góc: +5 Energy

**Time Loop (Loop 2+):**
Ngân không nhớ Minh — nhưng thoáng có gì đó quen. Dialogue meta nhẹ:
> *"Anh trông quen quen... Hay anh hay ghé lắm nhỉ? Mà thôi — 54 nghìn anh ơi."*

**Audio:**
- Nhạc nền: Lo-fi nhẹ từ loa cửa hàng, âm lượng thấp — lấp đầy im lặng chứ không áp đặt
- Ambient: Tiếng tủ lạnh vo ve, chuông cửa khi Minh bước vào, tiếng TV tắt tiếng xa xa

---

### 8. Bờ sông — Điểm gãy

> **Môi trường chỉ xuất hiện 1 lần duy nhất — không thể quay lại**

**Mô tả:**
Đêm muộn. Bờ sông vắng. Đèn đường vàng phản chiếu trên mặt nước yên tĩnh. Bãi cỏ ẩm bên bờ. Minh say xỉn, ngồi bệt xuống — không có kế hoạch, chỉ là không còn chỗ nào khác để đi.

**Art:**
- Tone: Xanh đậm, đen — không có màu ấm
- Ánh sáng: Chỉ từ đèn đường xa và ánh phản chiếu trên nước
- Chi tiết: Lan can thấp, bãi cỏ bên bờ, mặt nước tối và yên, bóng Minh phản chiếu xuống
- Camera: Cố định từ xa, góc sau lưng — không bao giờ nhìn thẳng vào mặt nhân vật

**Interactive Objects:**
- Không có — môi trường này là cutscene hoàn toàn
- Người chơi chỉ tap để tiến narrative

**Flow:**
```
Minh lửng thửng đến bờ (say) → Đứng nhìn xuống nước → Ngồi bệt xuống cỏ → Khóc lặng → Nằm xuống → Thiếp ngủ → Fade out → Fade in: Linh gọi, đỡ Minh dậy đưa về
```

**Sau cảnh:** Chuyển trực tiếp sang cảnh Linh đưa Minh về — không cần màn hình cảnh báo riêng (content advisory đã hiển thị đầu game).

**Hidden trigger Nhánh 2** *[Loop 2+ only, trước khi đến bờ sông]*: Trên đường đi, Minh vô tình thấy công nhân vệ sinh thu dọn cuối ca — người con vừa tan ca chạy ra giúp đẩy xe. Im lặng quen thuộc. Minh khựng lại. Lựa chọn ẩn xuất hiện: quay đầu về nhà (→ Ending 6) hoặc tiếp tục đi (→ cảnh bờ sông như cũ). Nếu không có `completed_branch_1 = true`, không render cảnh này — Minh đi thẳng đến bờ sông.

**Audio:** Tiếng nước sông chảy nhẹ, tiếng côn trùng đêm — không có nhạc nền. Im lặng khi Minh thiếp ngủ.

---

### 9. Bệnh viện

**Mô tả:**
Phòng bệnh viện nhỏ, tường xanh nhạt. Minh tỉnh dậy một mình. Tiếng máy đo nhịp tim, cửa sổ nhìn ra hành lang.

**Art:**
- Tone: Xanh nhạt, trắng — sạch nhưng lạnh
- Ánh sáng: Đèn bệnh viện trắng, ánh sáng ban ngày qua rèm mỏng
- Chi tiết: Giường bệnh, túi truyền dịch, hóa đơn trên bàn

**Interactive Objects:**
- Hóa đơn → tap để xem: Money giảm đáng kể, Stress tăng
- Cửa sổ → nhìn ra: người thân bệnh nhân khác — dialogue nội tâm về sự cô độc
- Điện thoại (hỏng màn hình) → cố gọi: không ai bắt máy

**Mechanic đặc trưng:**
- Môi trường này dẫn đến Ending 5 (Vào viện một mình)
- Không có lựa chọn để "thoát ra tốt hơn" — chỉ có hệ quả tiếp tục

**Audio:** Tiếng máy theo dõi nhịp tim, bước chân hành lang

---

### 10. Văn phòng Corporate Tower

**Mô tả:**
Tầng 20 của tòa nhà kính. Rộng rãi, hiện đại, lạnh lùng. View đẹp nhưng Minh không còn nhìn ra cửa sổ nữa.

**Art:**
- Tone: Xám thép, trắng lạnh — sang hơn Startup nhưng ngột ngạt hơn
- Ánh sáng: Trắng lạnh đèn huỳnh quang, ánh sáng thành phố ban đêm qua kính
- Chi tiết: Bàn họp lớn, màn hình chiếu, cà phê đã nguội, stack tài liệu cao

**Interactive Objects:**
- Màn hình máy tính → xem backlog: mỗi task có deadline, Stress tăng theo số task còn lại
- Điện thoại → cuộc gọi từ sếp: dialogue ép làm giải pháp sai
- Cửa sổ → nhìn xuống thành phố: đã không còn thấy tiệm hoa phía dưới nữa
- Lịch làm việc → xem schedule: OT đến 22h, cuối tuần cũng có họp

**Mechanic đặc trưng:**
- Stress tăng nhanh nhất ở môi trường này: +10–20/ngày
- Energy giảm gấp đôi so với Startup
- Affection với Linh tự giảm dần (-5/tuần game) do ít ghé tiệm hoa
- **Tâm trạng ngày:** sự kiện nhỏ ngẫu nhiên đầu mỗi ngày (xem Gameplay Systems)
- **Sự kiện tương tác 1 lần/2–3 ngày:** cùng bảng với Startup nhưng stakes cao hơn — OT nặng hơn, áp lực kỹ thuật sai rõ hơn (xem Gameplay Systems)

**Audio:** Low drone căng thẳng, tiếng điều hòa, tiếng elevator, nhạc hold điện thoại

---

### 11. Bàn cơm gia đình — Ending ẩn

**Mô tả:**
Phòng ăn nhà Minh. Bình thường đến mức không đặc biệt. Bố mẹ, em trai, tiếng TV buổi chiều, cơm còn nóng.

**Art:**
- Tone: Vàng cam ấm — ấm nhất trong tất cả môi trường
- Ánh sáng: Đèn ăn vàng, ánh chiều qua cửa sổ
- Chi tiết: Bàn ăn đơn giản, chén bát quen thuộc, tivi cũ, mèo nằm dưới ghế

**Interactive Objects:**
- Bố / Mẹ / Em trai → dialogue ngắn, bình thường — không có biến cố
- Bát cơm → ăn: hồi +20 Energy, -20 Stress
- TV → xem: tin tức ngày thường, game show cũ

**Mechanic đặc trưng:**
- Không có stats nguy hiểm
- Không có lựa chọn dẫn đến hậu quả lớn
- Chỉ có sự hiện diện — là ending duy nhất không cần "đứng dậy sau sụp đổ"

**Audio:** Nhạc ballad nhẹ, tiếng TV, tiếng bát đũa, bước chân trong nhà
