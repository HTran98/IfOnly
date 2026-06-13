# 🎯 Player Abilities
## Nếu Cả Đời Không Rực Rỡ

---

## Khái niệm "Ability" trong game này

Đây không phải game combat — không có skill tree hay attack move. "Ability" ở đây là toàn bộ những gì **người chơi có thể làm, lựa chọn, và tác động đến thế giới game**.

Có 8 nhóm:
1. [Hệ thống Stats](#1-hệ-thống-stats) — trạng thái nội tâm của nhân vật
2. [Lựa chọn Dialogue](#2-lựa-chọn-dialogue) — cách nhân vật phản ứng với thế giới
3. [Shipper Mechanics](#3-shipper-mechanics) — gameplay tương tác duy nhất có điều khiển trực tiếp
4. [Relationship System](#4-relationship-system) — xây dựng mối quan hệ với Linh và Ngân
5. [Time Loop](#5-time-loop--meta-ability) — khả năng meta sau khi hoàn thành nhánh
6. [Hệ thống Vật phẩm](#6-hệ-thống-vật-phẩm) — items hỗ trợ stats và narrative
7. [Sự kiện Tương tác](#7-sự-kiện-tương-tác) — micro-decisions trong ca làm việc và giao hàng
8. [Tâm trạng ngày](#8-tâm-trạng-ngày) — biến động ngẫu nhiên đầu mỗi ngày

---

## 1. Hệ thống Stats

Stats không phải điểm số — là **biểu hiện tâm lý của nhân vật**. Người chơi quản lý stats để giữ cho Minh tiếp tục đứng vững.

### Bảng Stats

| Stat | Ý nghĩa thực | Giá trị ban đầu | Min | Max |
|---|---|---|---|---|
| **Energy** | Thể lực + tinh thần còn lại | 80 | 0 | 100 |
| **Stress** | Áp lực tích lũy | 20 | 0 | 100 |
| **Money** | Tiền tiết kiệm (đơn vị: 1.000đ) | 5.000 | 0 | — |
| **Affection** | Mức độ kết nối cảm xúc với Linh | 0 | 0 | 100 |

---

### Energy

**Tăng khi:**
- Ngủ tại phòng trọ: +30
- Ghé tiệm hoa (Affection ≥ 50): +10
- Mì gói (cửa hàng Ngân): +10
- Cà phê lon: +5
- Bữa cơm nhà (IAP): +30
- Mua "Ly Cà phê Specialty" (IAP): +20
- Đêm nghỉ ngơi trọn vẹn (IAP): reset về 100

**Giảm khi:**
- Làm việc mỗi ca: -10
- OT thêm giờ: -15
- Chạy Shipper cả ngày: -20
- Stress > 70: Energy giảm 2× nhanh hơn (passive effect)

**Hậu quả theo ngưỡng:**

| Ngưỡng | Hệ quả |
|---|---|
| Energy < 50 | Dialogue mệt mỏi xuất hiện |
| Energy < 30 | Một số lựa chọn bị ẩn (không đủ sức) |
| Energy < 10 | Không thể nhận đơn Shipper, sự kiện kiệt sức có thể trigger |
| Energy = 0 | Trigger cảnh gục ngã / ngã xe (Nhánh 1) |

---

### Stress

**Tăng khi:**
- Nhận task OT: +10–15
- Bị từ chối phỏng vấn: +8
- Nhận tin tức xấu về gia đình: +20
- Lướt mạng (tùy nội dung): +5 hoặc -5
- Uống cà phê quá liều (> 3 lần/ngày game): +5

**Giảm khi:**
- Ngủ đủ giấc: -10
- Ghé tiệm hoa: -10
- Vuốt ve mèo: -10
- Nói chuyện với Ngân (convenience_visits ≥ 2): -8
- Gọi điện cho mẹ (miễn phí, 1 lần/ngày): -20
- Vitamin tổng hợp (IAP): decay -50% trong 3 ngày
- Mua "Gói Mèo Cứu Trợ" (IAP): -20
- Tâm sự với Linh (Affection ≥ 60): -20

**Hậu quả theo ngưỡng:**

| Ngưỡng | Hệ quả |
|---|---|
| Stress > 60 | Dialogue nội tâm tiêu cực bắt đầu xuất hiện |
| Stress > 75 | Lựa chọn "lạc quan" bị ẩn, chỉ còn lựa chọn phòng thủ |
| Stress > 85 | Không thể ngủ ngon (Ngủ chỉ hồi +15 Energy thay vì +30) |
| Stress = 100 + Money = 0 | Trigger Điểm gãy (Nhánh 2) |

---

### Money

**Tăng khi:**
- Hoàn thành ca Shipper: +150–400k tùy đơn
- Nhận lương công ty: +8.000k/tháng game
- Nhận thưởng Corporate Tower: +20.000k (một lần, cuối Nhánh 2)

**Giảm khi:**
- Chi phí sinh hoạt hàng ngày: -300k/ngày game
- Nộp hồ sơ phỏng vấn (in ấn, đi lại): -100k/lần
- Hóa đơn bệnh viện: -5.000k (sự kiện)
- Mua đồ ăn, cà phê: -50–200k

**Hậu quả theo ngưỡng:**

| Ngưỡng | Hệ quả |
|---|---|
| Money < 2.000k | Cảnh báo tài chính xuất hiện trong dialogue |
| Money < 500k | Không thể mua đồ ăn, Energy không thể hồi đầy đủ |
| Money = 0 | Nhánh 2: kết hợp Stress ≥ 90 → Trigger Điểm gãy |

---

### Affection (với Linh)

**Tăng khi:**
- Ghé tiệm hoa và nói chuyện: +10–15
- Giao hàng đến tiệm hoa: +5
- Dialogue lựa chọn đồng cảm, không phòng thủ: +10
- Ở lại ngồi uống trà với Linh: +15
- Đọc nhật ký Linh (unlock khi Affection ≥ 70): +20

**Giảm khi:**
- Làm ở Corporate Tower (tự động): -5/tuần game
- Không ghé tiệm hoa trong 5 ngày game liên tiếp: -5
- Dialogue lựa chọn xa cách, bỏ qua cảm xúc: -5

**Hậu quả theo ngưỡng:**

| Ngưỡng | Hệ quả |
|---|---|
| Affection ≥ 30 | Linh cứu Minh khi ngã xe (Nhánh 1) |
| Affection ≥ 50 | Mỗi lần ghé tiệm hoa hồi thêm Energy và Stress |
| Affection ≥ 60 | Mở dialogue về gia đình và ước mơ của Linh |
| Affection ≥ 70 | Mở nhật ký Linh — hé lộ backstory |
| Affection ≥ 80 | Ending "Bình yên chữa lành" có thêm epilogue đặc biệt |

---

## 2. Lựa chọn Dialogue

Đây là mechanic cốt lõi — mọi tương tác đều qua hệ thống dialogue với lựa chọn.

### Cấu trúc lựa chọn

Mỗi lựa chọn được gắn:
- **Stat thay đổi** (ví dụ: +10 Affection, -5 Stress)
- **Flag** (ví dụ: `told_linh_about_debt = true`)
- **Condition hiển thị** (ví dụ: chỉ hiện nếu Energy > 30)

### Phân loại phong cách trả lời

| Phong cách | Mô tả | Ảnh hưởng điển hình |
|---|---|---|
| **Đồng cảm** | Cởi mở, chia sẻ thật | +Affection, -Stress |
| **Thực dụng** | Tập trung vào giải pháp, bỏ qua cảm xúc | +Money (dài hạn), +Stress ngắn hạn |
| **Phòng thủ** | Né tránh, không muốn nói | -Affection, nhưng giữ nguyên stats khác |
| **Kiệt sức** | Chỉ xuất hiện khi Energy < 30 | Tự động chọn phản ứng tối giản |

### Ví dụ dialogue node

**Tình huống:** Linh hỏi "Dạo này anh ổn không?"

```
[A] "Ổn thôi. Bình thường."
    → Affection -5, Stress không đổi (phòng thủ)

[B] "Thật ra... không ổn lắm."
    → Affection +15, Stress -10 (đồng cảm)
    → Chỉ hiện nếu Affection ≥ 30

[C] "Mệt lắm rồi. Nhưng không sao."
    → Affection +8, Stress -5 (nửa vời)
```

### Lựa chọn bị ẩn / bị khóa

- Lựa chọn **đồng cảm** có thể bị ẩn nếu Stress > 75 (nhân vật không đủ sức mở lòng)
- Lựa chọn **quyết đoán** bị ẩn nếu Energy < 20 (quá mệt để phản ứng mạnh)
- Lựa chọn **meta** (loop 2+) chỉ xuất hiện nếu đã từng chơi nhánh đó trước

---

## 3. Shipper Mechanics

Đây là gameplay có tương tác trực tiếp nhất trong game — phản ánh giai đoạn Minh làm shipper.

### Core Loop

```
[Xem danh sách đơn] → [Chọn đơn] → [Tối ưu tuyến đường] → [Giao hàng] → [Sự kiện tương tác] → [Nhận tiền + stat update]
```

### Bộ nhớ đường (Route Memory)

Sau khi giao vào cùng một khu vực 3+ lần, Minh nhớ đường — Energy cost giảm 20% cho route đó. Phản ánh tư duy IT tối ưu hóa của nhân vật.

---

### Chọn đơn

Mỗi đơn hiển thị:
- Địa điểm lấy hàng → giao hàng
- Thời gian giao tối đa
- Tiền thưởng (tăng nếu xa hoặc giao gấp)
- Loại hàng (hoa, đồ ăn, tài liệu...) — ảnh hưởng đến dialogue khi giao

**Chiến lược:**
- Đơn gần: ít tiền, ít tốn Energy
- Đơn xa: nhiều tiền, tốn nhiều Energy
- Đơn hoa (từ tiệm Linh): +5 Affection mỗi lần giao

---

### Tối ưu tuyến đường — Dijkstra Mini-game

Nhân vật áp dụng tư duy IT để tối ưu đường đi.

**Cơ chế:**
- Bản đồ hiển thị các node (điểm giao hàng) và cạnh (đường đi với khoảng cách)
- Người chơi chọn tuyến đường trong 2–3 lựa chọn được gợi ý
- Lựa chọn đường ngắn nhất: tiết kiệm Energy + giao đúng giờ
- Lựa chọn đường quen: an toàn nhưng không tối ưu

**Complexity tăng dần:**
- Giai đoạn đầu: 2–3 điểm giao, đường thẳng
- Giai đoạn sau: 4–5 điểm, có nút giao thông, đường một chiều

---

### Sự kiện trong khi giao hàng

Ngẫu nhiên trigger khi đang trên đường:

| Sự kiện | Ảnh hưởng |
|---|---|
| Khách hàng tốt bụng tip thêm | +Money, +5 Energy |
| Khách hàng khó tính | +10 Stress |
| Trời đổ mưa bất ngờ | Energy giảm 1.5×, nhưng mở dialogue mưa với Linh |
| Gặp đồng nghiệp shipper cũ | Dialogue sự kiện — nhắc về quá khứ IT |
| Đơn hàng từ tiệm hoa Linh | +5 Affection tự động |

---

### Thu nhập Shipper

| Loại ca | Số đơn | Thu nhập ước tính | Energy tiêu tốn |
|---|---|---|---|
| Ca sáng (4 tiếng) | 8–10 đơn | 600–800k | -20 |
| Ca chiều (4 tiếng) | 6–8 đơn | 500–700k | -20 |
| Ca đêm (4 tiếng) | 4–6 đơn | 700–900k (bonus đêm) | -30 |
| Cả ngày (OT) | 18–22 đơn | 1.4–2M | -50, +20 Stress |

---

## 4. Relationship System

Hệ thống mối quan hệ có hai nhân vật: **Linh** (Affection meter) và **Ngân** (convenience_visits counter). Hai hệ thống hoạt động khác nhau, phục vụ mục đích narrative khác nhau.

### Các mốc Affection quan trọng

```
0 ──── 30 ──── 50 ──── 60 ──── 70 ──── 80 ──── 100
       │        │       │       │       │
       │        │       │       │       └── Epilogue đặc biệt
       │        │       │       └────────── Mở nhật ký Linh
       │        │       └────────────────── Dialogue sâu hơn
       │        └────────────────────────── Buff hồi stats tại tiệm hoa
       └─────────────────────────────────── Linh cứu Minh (Nhánh 1)
```

### Cách xây dựng Affection

**Chủ động (player kiểm soát):**
- Ghé tiệm hoa khi có thể (ngay cả khi không giao đơn hoa)
- Chọn lựa chọn dialogue đồng cảm khi nói chuyện với Linh
- Ở lại tiệm hoa thay vì vội vã bỏ đi

**Tự động (game kiểm soát):**
- Giao đơn hoa từ tiệm Linh: +5/đơn
- Ghé qua tiệm lúc trời mưa: +5 bonus (dialogue đặc biệt)
- Làm ở Corporate Tower: -5/tuần (ít gặp)

### Affection — Ngưỡng thực tế

Mỗi lần ghé tiệm hoa và nói chuyện: +10–15 Affection. Để đạt ngưỡng 30 cần tối thiểu **3 lần ghé** (với dialogue đồng cảm). Designer nên test để đảm bảo Ending 4 là kết quả tự nhiên nếu player ghé tiệm hoa khi có cơ hội — không cần nỗ lực đặc biệt.

### Consequence của Affection thấp

Nếu hoàn thành Nhánh 1 với Affection < 30:
- Linh không xuất hiện khi Minh ngã xe
- Minh tỉnh lại trong bệnh viện một mình
- Dẫn đến Ending 5 (Vào viện một mình)

---

### Ngân — Convenience Visits

`convenience_visits` không có bar hiển thị — chỉ thể hiện qua dialogue. Không ảnh hưởng ending. Mục đích: tạo cảm giác cộng đồng và solidarity trong giai đoạn shipper đêm muộn.

| Visits | Thay đổi |
|---|---|
| 0 | Lạ mặt — giao dịch thuần túy |
| 1–2 | Quen mặt — nhận ra, hỏi thêm 1 câu |
| 3–4 | Khách quen — tâm sự ngắn khi vắng khách |
| 5+ | Hiểu nhau — ít lời, mì đã chuẩn sẵn |

---

## 5. Time Loop — Meta Ability

Sau khi kết thúc bất kỳ nhánh nào, người chơi nhận được khả năng **chơi lại với góc nhìn mới**.

### Cơ chế

```
Ending đạt được → Màn hình câu hỏi → [Yes: Chơi lại] / [No: Kết thúc]
```

### Những gì thay đổi khi Loop

**Người chơi giữ lại (meta knowledge):**
- Biết hậu quả của từng lựa chọn từ lần trước
- Gallery endings đã đạt được
- LoopCount tăng lên

**Game thay đổi theo LoopCount:**

| LoopCount | Thay đổi |
|---|---|
| 1 (lần đầu) | Dialogue hoàn toàn bình thường |
| 2 | Linh có một câu: *"Anh trông quen quen…"* |
| 3+ | Xuất hiện một số dialogue "déjà vu" — Minh cảm thấy mình đã từng đứng ở đây trước |
| Đủ 2 nhánh | Unlock flow "Về nhà" sau kết cục/time loop đặc biệt, không hiện tại màn hình phỏng vấn |

### Điều không thay đổi

- Stats reset về giá trị ban đầu
- Lựa chọn trước không bị khóa — người chơi hoàn toàn tự do chọn khác
- Không có "lựa chọn đúng tuyệt đối" — mỗi nhánh có giá trị riêng

### Ý nghĩa thiết kế

Time Loop không phải cơ chế "thử lại cho đến khi đúng". Nó là lời nhắc rằng **ngay cả khi biết trước, con người vẫn có thể chọn khác — hoặc vẫn chọn y như cũ**. Cả hai đều được chấp nhận.

---

---

## 6. Hệ thống Vật phẩm

### Tầng 1 — Earnable (kiếm được trong game)

| Vật phẩm | Hiệu ứng | Cách có |
|---|---|---|
| Mì gói | +10 Energy | Mua tại cửa hàng Ngân |
| Cà phê lon | +5 Energy, -5 Stress | Cửa hàng / tủ lạnh đường phố |
| Gọi điện cho mẹ | -20 Stress | Miễn phí, 1 lần/ngày — trigger dialogue gia đình |
| Playlist yêu thích | Stress tích lũy -30% trong ca shipper | Unlock sau 5+ ngày làm shipper |
| Vitamin | Stress decay -30% trong 1 ngày | Mua tại hiệu thuốc (sự kiện ngẫu nhiên) |

### Tầng 2 — IAP thông thường

| Vật phẩm | Hiệu ứng |
|---|---|
| Ly Cà phê Specialty | +20 Energy, -30 Stress |
| Gói Mèo Cứu Trợ | -20 Stress, +25 Affection |
| Bữa cơm nhà | +30 Energy, -25 Stress |
| Vitamin tổng hợp | Stress decay -50% trong 3 ngày |

### Tầng 3 — IAP đặc biệt

| Vật phẩm | Hiệu ứng | Điều kiện |
|---|---|---|
| Trà từ tiệm hoa | Passive -5 Stress/đơn trong 1 ca | Affection ≥ 50 với Linh |
| Đêm nghỉ ngơi trọn vẹn | Reset Energy = 100, Stress = 0 | — |
| Nhật ký Minh | Ghi 1 dòng → xuất hiện lại trong Time Loop | — |

---

## 7. Sự kiện Tương tác

Không phải tất cả interactions đều qua hệ thống dialogue node chính. Một phần là **micro-decisions** xảy ra trong ca làm — lựa chọn nhanh, hệ quả tức thì.

### Khi giao hàng (1–2 sự kiện/ca, pool 6 loại, cooldown 2 ngày/sự kiện)

| Tình huống | Lựa chọn điển hình | Hệ quả |
|---|---|---|
| Khách cáu gắt vì trễ | Xin lỗi / Giải thích / Im lặng | -5 Stress / ngẫu nhiên / +5 Stress |
| Khách tip thêm | Nhận / Từ chối lịch sự | +Money / dialogue nội tâm |
| Không có ai ở nhà | Đợi / Hủy / Gọi lại | -Energy / -Money / ngẫu nhiên |
| Khách cao tuổi nhờ lên tầng | Giúp / Từ chối | -Energy -Stress / +Energy +Stress |
| Gặp shipper quen | Nói chuyện / Gật đầu | -Stress -Energy / giữ nguyên |
| Hẻm tối muộn | Vào một mình / Gọi xác nhận | Nhanh (20% +15 Stress) / Chậm, an toàn |

### Khi đi làm (1 sự kiện/2–3 ngày, pool 5 loại)

| Tình huống | Lựa chọn điển hình | Hệ quả |
|---|---|---|
| OT đột xuất | Nhận / Từ chối | +Money -Energy / +Stress giữ Energy |
| Đồng nghiệp nhờ fix bug | Giúp / Từ chối | -Energy -Stress / +Energy +Stress |
| Meeting nhàm | Tập trung / Lướt / Ngủ gật | +Stress / ngẫu nhiên / -Stress (rủi ro) |
| Sếp ép giải pháp sai | Chấp nhận / Phản đối | +Money +Stress / +Stress mở dialogue |
| Tin đồn layoff | Hỏi thêm / Bỏ qua | +Stress biết thêm / -Stress ngắn hạn |

---

## 8. Tâm trạng ngày (Daily Mood)

Mỗi đầu ngày, một sự kiện nhỏ ngẫu nhiên xuất hiện — không thể kiểm soát, không thể skip.

| Sự kiện | Hiệu ứng |
|---|---|
| Quên sạc điện thoại | -5 Energy |
| Trời mưa không có áo mưa | +10 Stress |
| Nhặt được tờ 50k | +50,000đ, -5 Stress |
| Mèo hàng xóm kêu suốt đêm | -10 Energy |
| Hàng xóm tặng bánh | -10 Stress |
| App báo tắc đường diện rộng | +5 Stress |
| Bài hát yêu thích phát trên loa hẻm | -5 Stress |
| Tin nhắn gia đình hỏi thăm | Ngẫu nhiên: -10 Stress hoặc +8 Stress |

---

## Tóm tắt: Những gì người chơi KHÔNG thể làm

| Hành động | Lý do |
|---|---|
| Tương tác tại cảnh bờ sông | Đây là điểm chạm đáy — cutscene tự động, không có nút |
| Đạt Game Over | Không tồn tại — chỉ có hệ quả |
| Tăng vô hạn một stat | Mỗi stat có ngưỡng tự nhiên và điều kiện tăng |
| Bỏ qua hết sự kiện | Một số sự kiện là bắt buộc theo flow narrative |
| Lưu thủ công trước lựa chọn | Autosave sau mỗi lựa chọn — không có save scumming |
