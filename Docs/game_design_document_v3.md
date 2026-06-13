# 🎮 Game Design Document
## Nếu Cả Đời Không Rực Rỡ

---

## 1. 🎯 Tổng quan

**Thể loại:** Narrative / Simulation / Indie  
**Chủ đề:** Cuộc đời không rực rỡ liệu có đáng sống?  
**Platform:** Android Mobile  
**Engine:** Unity 6 (Universal Render Pipeline)

Game tập trung vào:
- Lựa chọn cá nhân
- Hệ quả thực tế
- Sự đánh đổi giữa tham vọng và bình yên

---

## 2. 🧠 Core Design

Core loop cảm xúc:

```
Lựa chọn → Hệ quả → Sụp đổ → Nhận thức → Làm lại
```

Không có đúng sai. Chỉ có cái giá phải trả.

---

## 3. 👤 Nhân vật

### Nhân vật chính — Minh
- **Tuổi:** 27
- **Nghề:** Lập trình viên IT (Backend / Web)
- **Tính cách:** Thực dụng, ít nói, chịu đựng giỏi — nhưng dễ bị cuốn theo kỳ vọng xã hội
- **Động lực:** Muốn chứng minh bản thân, gánh vác trách nhiệm gia đình
- **Tên:** Mặc định là "Minh", có thể tùy chỉnh

### Arc của Minh

| Giai đoạn | Trạng thái nội tâm | Trigger |
|---|---|---|
| Điểm xuất phát | "Mình cần chứng minh. Mình gánh được." | Màn phỏng vấn đầu game |
| Dấu hiệu đầu tiên | "Có gì đó không ổn — nhưng chịu thêm được." | OT liên tục / nợ gia đình đổ lên |
| Điểm vỡ | "Không còn sức nữa." | Ngã xe (Nhánh 1) / Bờ sông (Nhánh 2) |
| Nhận thức | "Người ta cũng mệt. Nhưng người ta chọn khác." | Cảnh quan sát — gia đình shipper ban đêm / hai mẹ con |
| Kết | Khác nhau theo ending — từ "cô đơn no tiền" đến "không rực rỡ nhưng ấm" | — |

---

### Cô gái tiệm hoa — Linh
- **Tuổi:** 25
- **Nghề:** Chủ tiệm hoa nhỏ, thừa kế từ gia đình
- **Tính cách:** Điềm tĩnh, ấm áp, quan sát nhiều, không phán xét
- **Vai trò:** Điểm neo cảm xúc — không phải "người cứu rỗi" mà là người nhắc nhở Minh rằng anh không đơn độc

### Cô gái cửa hàng tiện lợi — Ngân
- **Tuổi:** 24
- **Nghề:** Ca đêm tại cửa hàng tiện lợi 24/7 — ban ngày đi học thêm hoặc làm thêm việc khác
- **Tính cách:** Mệt mỏi nhưng không cay đắng, hài hước kiểu khô, đồng cảm từ trải nghiệm thực tế — không phải từ lý thuyết
- **Vai trò:** Gương phản chiếu — không phải lãng mạn, không phải người cứu rỗi. Người duy nhất trong game hiểu áp lực mưu sinh từ góc độ gần giống Minh: nhìn lên từ bên dưới, không phán xét, không tô hồng
- **Đối lập với Linh:** Linh là bình yên ban ngày — ánh chiều và hoa. Ngân là sự tỉnh táo ban đêm — đèn huỳnh quang và mì cúp. Hai hình tượng bổ sung nhau, không cạnh tranh nhau

---

## 4. 🌳 Cấu trúc tổng thể

Người chơi chọn nhánh từ **màn hình phỏng vấn** ngay đầu game:

- **Nhánh 1:** Hào quang ảo — nhận offer từ startup lương cao
- **Nhánh 2:** Bình yên mong manh — nhận offer từ công ty bình thường, ổn định

---

# 🌑 NHÁNH 1: HÀO QUANG ẢO & SỰ GỤC NGÃ
## (Startup "Bánh Vẽ")

### 1. Giai đoạn Corporate

- Gia nhập startup hào nhoáng
- Những ngày đầu ổn định
- Dần biến chất:
  - OT liên tục
  - Khách hàng phàn nàn
  - Sếp gây áp lực
  - Môi trường toxic

→ Quyết định nghỉ việc

---

### 2. Giai đoạn Rơi Tự Do

- Nộp CV hàng loạt → bị từ chối
- Áp lực tuổi tác / thị trường
- Tiền tiết kiệm cạn kiệt

→ Buộc phải làm Shipper

---

### 3. Giai đoạn Shipper

Core loop:
```
Chờ đơn → Nhận → Lấy hàng → Giao hàng
```

Đặc điểm:
- Áp dụng tư duy IT (Dijkstra tối ưu đường)
- Trải nghiệm đời sống thực tế

Sự kiện:
- Gặp Linh — cô gái tiệm hoa (ấm áp, ban ngày)
- Gặp Ngân — cô gái cửa hàng tiện lợi (đồng cảm, đêm muộn sau ca shipper)

→ Khám phá niềm vui bình dị

---

### 4. Cú chốt: Gục ngã

Nhân vật kiệt sức trên đường — ngã xe, bất tỉnh.

#### Ngã rẽ 1: Vào viện
- Tỉnh lại trong bệnh viện
- Gánh thêm hóa đơn viện phí
- Một mình, không ai bên cạnh

#### Ngã rẽ 2: Được cứu (nếu đã gặp Linh, Affection ≥ 30)
- Nghe giọng Linh
- Tỉnh lại tại tiệm hoa
- Lời hứa:
> "Đứng lên bằng chính thứ mình giỏi nhất."

---

### 5. Giai đoạn Phục hồi (Nhánh 1 — sau khi được Linh cứu)

Minh tỉnh lại tại tiệm hoa. Linh không hỏi nhiều. Anh nằm trên tấm nệm nhỏ sau quầy, nghe tiếng lá và tiếng Linh dọn dẹp.

Vài ngày sau — khi anh đã ngồi được, ăn được — anh hỏi mình sẽ làm gì tiếp theo.

Không phải "làm gì để thành công". Chỉ là làm gì tiếp theo.

**Lựa chọn hướng đi:**

| | Lựa chọn | Hệ quả |
|---|---|---|
| A | Freelance IT — bắt đầu từ web cho tiệm hoa, rồi nhận thêm khách ngoài | Thu nhập nhỏ dần ổn định. Gần Linh. Affection tăng. → **Ending 4a: Bắt đầu lại, chậm** |
| B | Quay lại thị trường IT — nộp CV, nhưng lần này biết mình cần gì | Đi phỏng vấn lại với góc nhìn khác — không chạy theo lương, chạy theo môi trường phù hợp. → **Ending 4b: Bắt đầu lại, đứng thẳng** |

Minh không trở lại startup. Anh đã biết thứ đó rồi.

**Ending 4a — Bắt đầu lại, chậm:**
Minh làm web cho tiệm hoa. Không hoành tráng. Nhưng mỗi sáng anh có chỗ để ngồi làm việc, có người ngồi cạnh. Thu nhập đủ sống. Linh không hỏi kế hoạch dài hạn. Anh cũng không.

**Ending 4b — Bắt đầu lại, đứng thẳng:**
Minh đi phỏng vấn lại. Lần này anh từ chối một offer lương cao vì môi trường giống startup cũ. Nhận offer thấp hơn tại một công ty nhỏ ổn định. Gọi cho Linh báo tin. Không biết sau này sẽ ra sao. Nhưng biết mình đang đứng thẳng.

---

# 🌿 NHÁNH 2: BÌNH YÊN MONG MANH
## (Công ty bình dân)

### 1. Giai đoạn Bình ổn

- Làm việc 8 tiếng/ngày
- Cuộc sống chill:
  - Tưới cây
  - Nuôi mèo
  - Chơi game buổi tối

→ Duy trì trong 2 năm

**Gặp Linh lần đầu (trong Giai đoạn Bình ổn)**

Tiệm hoa Linh gần khu Minh ở — anh đi ngang hàng ngày trên đường đi làm. Một buổi chiều tạt vào không có lý do đặc biệt. Mua một bó nhỏ về để trên bàn.

Từ đó Linh hay thấy anh đi ngang — sáng đi, chiều về, đôi khi tối muộn. Không phải khách thân, chỉ là bóng dáng quen thuộc của khu phố.

→ Foreshadow nằm ở đây: Linh nhớ mặt anh không phải vì đặc biệt, mà vì quen. Khi cô đi ngang bờ sông đêm hôm đó và thấy bóng người nằm trên cỏ — cô nhận ra ngay. Không cần setup lý do cô ở đó. Cô sống gần đó, đi ngang là chuyện thường.

---

### 2. Biến cố gia đình

- Em trai nợ cờ bạc
- Bố mẹ bị lừa đảo đất đai
- Khoản nợ lớn đổ lên Minh

→ Nhân vật bắt đầu tìm cách giải quyết

---

### 3. Cú lừa (Hùng — bạn thân)

**Cảnh thiết lập — Hùng gọi điện (sau Biến cố gia đình)**

Hùng nghe tin qua grapevine, gọi điện hỏi thăm. Không hỏi nhiều — chỉ hỏi đủ để biết đang có chuyện.

Hai người quen nhau từ năm nhất đại học. Từng chia nhau gói mì qua mùa thi cuối kỳ, từng chở nhau đi kiếm việc làm thêm bằng xe đạp. Hùng là kiểu người không cần hỏi nhiều mới hiểu tình huống.

Minh cúp máy. Thấy nhẹ hơn một chút — không phải vì có giải pháp, mà vì có người biết.

**Cảnh đề nghị đầu tư**

Vài tuần sau, Hùng nhắn tin rủ ăn uống. Gặp nhau, Hùng đưa cho xem một số liệu — không hứa hẹn lớn, chỉ giới thiệu "một người quen đang làm trong quỹ, đang mở vòng nhỏ cho người thân quen".

Hùng không nói đại. Anh biết vậy. Đó là lý do anh nghe.

**Lựa chọn:**

| | Lựa chọn | Hệ quả |
|---|---|---|
| A | Dồn toàn bộ tiền tiết kiệm vào | → Mất sạch. Hùng mất liên lạc |
| B | Đầu tư một nửa, giữ lại phần còn | → Vẫn mất phần đầu tư. Stress tăng mạnh nhưng không kích hoạt Điểm gãy ngay |

Dù chọn A hay B, Hùng đều không bắt máy sau đó.

→ Stress +30, Money giảm mạnh tương ứng lựa chọn

---

### 4. ⚠️ Điểm gãy: Bờ sông

> **Cảnh báo nội dung — xem Section 11 để biết hướng dẫn thiết kế chi tiết**

**Trạng thái kích hoạt:** Money = 0, Stress ≥ 90, Energy < 10

**Bối cảnh:**
Đêm muộn. Minh say xỉn, lững thững bước ra ngoài — không có điểm đến, chỉ là không thể nằm im trong phòng trọ thêm nữa. Anh đi bộ đến bờ sông gần nhất.

**Thiết kế hình ảnh:**
- Camera cố định từ xa, góc sau lưng nhân vật — không bao giờ nhìn thẳng vào mặt
- Ánh đèn đường phản chiếu vàng trên mặt nước đêm
- Bãi cỏ ẩm bên bờ, lan can thấp, mặt nước tối và yên
- Không có UI, không có lựa chọn — đây là điểm chạm đáy, không phải điểm lựa chọn

**Monologue nội tâm:**
> "Mệt quá rồi. Không phải buồn. Chỉ là... không còn sức nữa."

**Hành động (sequence):**
1. Minh đứng bên bờ một lúc, nhìn xuống mặt nước — thấy bóng mình phản chiếu bên dưới
2. Anh ngồi bệt xuống cạnh bờ, thẩn thơ nhìn dòng nước chảy
3. Hai hàng nước mắt cứ thế chảy ra — không nấc, không gào — chỉ là chảy
4. Anh ngửa người nằm xuống bãi cỏ, nhìn lên bầu trời đêm, rồi thiếp đi

**Chuyển cảnh:**
Fade in nhẹ → Linh đang đi ngang bờ sông — nhìn thấy bóng người nằm trên cỏ → khựng lại → nhận ra bóng dáng quen thuộc hay đi ngang tiệm → Cúi xuống gọi → Đỡ anh dậy, đưa về.

---

### 5. Hành trình hồi sinh

Sau khi được Linh cứu giúp, người chơi phải chọn 1 trong 3 hướng:

#### Lựa chọn 1: Làm web cho tiệm hoa (Khởi nghiệp chữa lành)
- Dùng kỹ năng IT để giúp tiệm hoa online
- Cuộc sống chậm lại
- Thu nhập thấp nhưng ổn định
- Affection tăng mạnh
- Gameplay thiên về chill / xây dựng

#### Lựa chọn 2: Tiếp tục chạy Shipper (Chấp nhận thực tại)
- Giữ core loop shipper
- Tối ưu thu nhập dần
- Trải nghiệm đời sống thực tế sâu hơn
- Có thể phát triển tình cảm với Linh

#### Lựa chọn 3: Vào tập đoàn lớn (Bán mạng trả nợ)

---

### 6. Nhánh Corporate Tower (từ lựa chọn 3)

- Ban đầu ổn định, thu nhập cao
- Sau đó dần xấu đi:
  - OT tăng dần
  - Ít ghé tiệm hoa
  - Áp lực nội bộ leo thang

Đỉnh điểm:
- Bị ép thực hiện giải pháp sai về mặt kỹ thuật
- Dự án lỗi → bị chỉ trích công khai
- Không nhận được đãi ngộ xứng đáng với công sức bỏ ra

→ Nhận tiền thưởng cuối năm, vừa đủ trả nợ

---

### 7. Cái giá

- Đến tiệm hoa quá muộn
- Tiệm đã đóng cửa — biển hiệu vẫn còn, nhưng đèn tắt

---

### 8. Cú chốt: Lời bộc bạch

- Nhân vật nghỉ việc
- Ôm thùng tài liệu bước ra từ tòa nhà chọc trời, ngước nhìn lên một lần rồi bước đi — thể hiện sự giải thoát, không phải thất bại
- Uống say một mình
- Quay lại tiệm hoa — đèn sáng, Linh vẫn ở đó
- Tâm sự lần đầu thật sự

Hội thoại:
> "Gánh vác một mình mệt mỏi lắm đúng không?"
> "Anh còn gia đình… và cả tôi nữa."

---

## 5. 🔁 Time Loop (New Game+)

### Màn hình Nhận thức (Ending Screen)

Sau mỗi cảnh kết thúc, trước khi hỏi Time Loop:

1. **Fade out** — cảnh cuối mờ dần, không có UI
2. **Internal monologue** — 2–3 dòng ngắn của Minh, không giải thích gì thêm về những gì đã xảy ra
3. **Thống kê hành trình** — hiện nhẹ: số ngày, số lần từ chối OT, số lần ghé tiệm hoa, số ca shipper
4. **Câu hỏi Time Loop**

Monologue nhận thức theo từng ending:

| Ending | Monologue |
|---|---|
| 1 — Bình yên chữa lành | *"Không phải thứ mình tưởng tượng. Nhưng mình không tưởng tượng được thứ này."* |
| 2 — Chấp nhận thực tại | *"Vẫn đang giao hàng. Vẫn đang ổn. Không biết đến bao giờ — nhưng hôm nay thì ổn."* |
| 3 — Cô đơn no tiền | *"Trả xong rồi. Tất cả. Chỉ là không còn gì để về."* |
| 4a — Bắt đầu lại, chậm | *"Không nhanh. Không rực rỡ. Nhưng sáng nào cũng có việc để làm và người để thấy."* |
| 4b — Bắt đầu lại, đứng thẳng | *"Lần này không chạy theo. Biết mình muốn gì — và biết mình không muốn gì."* |
| 5 — Vào viện một mình | *"Tỉnh lại. Không có ai. Hóa đơn nằm trên bàn."* |
| 6 — Ngồi lại với gia đình | *"Không rực rỡ. Nhưng ấm."* |

---

Khi kết thúc mỗi nhánh, hiển thị:

> "Nếu được chọn lại, bạn có thay đổi quyết định không?"

### Lựa chọn:
- **Yes** → Quay lại màn hình phỏng vấn (đầu game)
- **No** → Kết thúc, hiển thị tóm tắt hành trình

### Dữ liệu giữ lại qua Time Loop:

| Dữ liệu | Giữ lại | Ghi chú |
|---|---|---|
| LoopCount | ✅ | Tăng sau mỗi lần chơi lại |
| Ending đã đạt | ✅ | Mở gallery và achievement |
| Flag nhân vật đã gặp | ✅ | Có thể mở dialogue meta mới |
| Stats (Energy/Stress/Money) | ❌ | Reset về giá trị ban đầu |
| Lựa chọn đã thực hiện | ❌ | Người chơi tự do chọn khác |

### Dialogue thay đổi theo LoopCount:
- Loop 1: Dialogue mặc định
- Loop 2+: Các nhân vật có phản ứng meta nhẹ:

| Nhân vật | Meta dialogue (Loop 2+) |
|---|---|
| Linh | *"Anh trông quen quen… Hay anh hay ghé lắm nhỉ?"* |
| Ngân | *"Anh trông quen quen… Mà thôi — 54 nghìn anh ơi."* |
| Sếp Startup | Giọng nhẹ hơn một chút đầu tiên — như thể anh ta đã nhìn thấy kết quả trước |
| Bạn thân (kẻ lừa) | Nhìn Minh lâu hơn trước khi nói — một beat im lặng không giải thích |

Loop 3+: Minh có thêm internal monologue "Mình đã từng đứng ở đây rồi…" tại các node chuyển nhánh quan trọng.

---

## 6. 🔓 Unlock ẩn — Ending 6: Ngồi lại với gia đình

### Điều kiện chung

Chỉ xuất hiện khi **Loop 2+** — đã hoàn thành ít nhất 1 ending từ Nhánh 1 **và** 1 ending từ Nhánh 2.

Không thể đến ở lần chơi đầu tiên. Player cần đã trải qua hai con đường sụp đổ — khi đó một khoảnh khắc nhỏ về gia đình mới có đủ trọng lượng để thay đổi hành động của Minh.

---

### Cách unlock — Trong Nhánh 1, Giai đoạn Shipper

**Trigger:** Một ca giao hàng buổi tối muộn, sau khi Minh đã mệt và đang giao những đơn cuối.

**Cảnh quan sát:**
Minh giao đồ ăn đến một căn nhà nhỏ. Đứa trẻ chạy ra cửa trước khi bố kịp mở. Qua ô cửa mở, cả nhà đang ngồi chờ cơm — mẹ dọn bát, đứa bé em khoanh tay ngồi yên. Bình thường đến mức không đáng chú ý.

Nhưng Minh khựng lại.

*"Nhà mình hồi nhỏ cũng vậy."*

**Lựa chọn:**

| | Lựa chọn | Hệ quả |
|---|---|---|
| A | Nhấc điện thoại gọi về | → Gọi điện → Sáng hôm sau về nhà → **Ending 6** |
| B | Nhét điện thoại vào túi, tiếp tục giao | Story tiếp tục bình thường, Stress +5 |

**Cảnh gọi điện (nếu chọn A):**
Minh ngồi trên xe máy ven đường, gọi.
> *"Mẹ ơi... tối nay nhà ăn gì?"*

Không có gì đặc biệt trong cuộc gọi. Mẹ hỏi anh có về không. Anh nói để xem. Cúp máy, ngồi yên một lúc. Rồi quay đầu xe.

---

### Cách 3 — Trong Nhánh 2, Trên đường đến bờ sông

**Trigger:** Giữa đoạn `b2_riverside_walk` — Minh đang lững thững say xỉn đi về phía bờ sông.

**Cảnh quan sát:**
Ven đường, dưới ánh đèn vàng, một người phụ nữ trung niên mặc đồng phục công nhân vệ sinh đang thu dọn xe rác cuối ca. Một thanh niên — vừa tan ca làm thêm, vẫn còn mặc tạp dề — chạy ra, không nói gì, cúi xuống giúp đẩy xe. Hai mẹ con làm việc im lặng, quen thuộc.

Người mẹ nói gì đó nhỏ. Người con cười. Không to. Không quan trọng.

Minh khựng lại giữa đường.

*"Người ta cũng mệt. Nhưng người ta có chỗ để về."*

**Lựa chọn ẩn** (chỉ xuất hiện một lần duy nhất tại đây — không có lần thứ hai):

| | Lựa chọn | Hệ quả |
|---|---|---|
| A | Quay đầu. Về nhà. | → Minh quay lại → Gọi cho mẹ trên đường về → **Ending 6** |
| B | Tiếp tục đi. | → Chuỗi cảnh bờ sông tiếp tục như cũ |

Lựa chọn A không có nhạc nền. Không có hiệu ứng lớn. Chỉ là Minh quay người, bước đi ngược chiều trong đêm.

---

### Ending 6 — Nội dung chung

Dù đến từ cách nào, các path đều hội tụ về cùng một cảnh:

- Minh về đến nhà. Bữa cơm còn đó, hoặc bố mẹ đang chuẩn bị
- Không có biến cố. Không có lời giải thích lớn. Không có hòa giải kịch tính
- Chỉ là ngồi ăn cơm cùng nhau — tivi cũ, tiếng bát đũa, mèo dưới ghế

**Câu kết thúc — nội tâm Minh:**
> *"Không rực rỡ. Nhưng ấm."*

---

### Ý nghĩa thiết kế

Ending 6 không thể đến ngay từ đầu vì nó không phải lựa chọn của người chưa từng mất gì. Nó là lựa chọn của người đã biết cả hai con đường kia dẫn đến đâu — và chọn không đi tiếp.

Không phải vì bỏ cuộc. Mà vì hiểu rằng có thứ quan trọng hơn đang chờ ở đây.

---

## 7. 📋 Danh sách Endings

| # | Tên Ending | Nhánh | Điều kiện | Cảm xúc muốn truyền tải |
|---|---|---|---|---|
| 1 | Bình yên chữa lành | Nhánh 2 | Chọn làm web tiệm hoa | Ấm áp, chậm rãi |
| 2 | Chấp nhận thực tại | Nhánh 2 | Chọn tiếp tục shipper | Bình thản, thực tế |
| 3 | Cô đơn no tiền | Nhánh 2 → Corporate Tower | Trả xong nợ, tiệm hoa đóng | Trống rỗng, đắng cay |
| 4 | Gục ngã & Đứng lên | Nhánh 1 | Affection ≥ 30, được Linh cứu | Hy vọng, bắt đầu lại |
| 5 | Vào viện một mình | Nhánh 1 | Affection < 30, ngã xe | Cô độc |
| 6 | Ngồi lại với gia đình | Unlock ẩn — 2 cách tiếp cận | Loop 2+: trigger trong Nhánh 1 (giai đoạn Shipper) hoặc trong Nhánh 2 (trên đường đến bờ sông) | Giản dị, đủ đầy |

---

## 8. 🎮 Gameplay Systems

### Stats

| Stat | Ban đầu | Min | Max | Ngưỡng nguy hiểm |
|---|---|---|---|---|
| Energy | 80 | 0 | 100 | < 20: Không nhận đơn, dialogue mệt mỏi |
| Stress | 20 | 0 | 100 | > 80: Thu hẹp lựa chọn, trigger sự kiện kiệt sức |
| Money | 5.000.000đ | 0 | — | = 0 + Stress MAX: Trigger Điểm gãy |
| Affection | 0 | 0 | 100 | > 60: Mở dialogue đặc biệt với Linh |

### Tương tác giữa Stats:
- Stress > 70 → Energy giảm 2× nhanh hơn bình thường; trở về rate bình thường khi Stress ≤ 70
- Affection > 50 → Mỗi lần ghé tiệm hoa hồi +10 Energy, -10 Stress
- Money = 0 + Stress ≥ 90 + Energy < 10 → Kích hoạt chuỗi sự kiện Điểm gãy (Nhánh 2)

### Tổng hợp ngưỡng Affection (Linh)

| Ngưỡng | Hiệu ứng |
|---|---|
| ≥ 30 | Kích hoạt ngã rẽ "Được cứu" — Linh cứu Minh sau cú ngã xe (Nhánh 1) |
| > 50 | Ghé tiệm hoa: +10 Energy, -10 Stress |
| ≥ 50 | Unlock IAP "Trà từ tiệm hoa" |
| > 60 | Mở dialogue đặc biệt với Linh |

### Chi phí sinh hoạt tự động (Money Drain)

Mỗi 7 ngày game, Minh tự động bị trừ **1,500,000đ** — tiền phòng trọ và sinh hoạt cơ bản. Không cần thao tác của player.

**Cảnh báo sớm:** Ngày thứ 6 trong chu kỳ, xuất hiện reminder nhỏ trong UI: *"Cuối tuần rồi. Tiền phòng sắp đến hạn."*

Nếu Money < 1,500,000đ vào ngày thứ 7: trừ hết số dư còn lại, Stress +10.

### Chi phí Energy theo hoạt động

| Hoạt động | Energy cost |
|---|---|
| Mỗi đơn giao hàng (cơ bản, ngắn) | -5 |
| Đơn xa / lên tầng cao | -8 |
| Ca shipper đầy đủ (8–10 đơn) | -40 đến -60 tổng |
| Ngủ đêm bình thường | +40 |
| Ngủ đêm khi Stress > 70 | +20 |
| Ăn mì gói | +10 |
| Cà phê lon | +5 |
| Nghỉ ngơi giữa ca (không nhận đơn) | +15 / giờ nghỉ |

### Nguyên tắc cốt lõi:
- Không có Game Over
- Chỉ có hệ quả — stats ảnh hưởng đến lựa chọn hiển thị và hướng tự động của sự kiện

---

### Sự kiện tương tác — Khi giao hàng

Mỗi ca Shipper có 1–2 sự kiện ngẫu nhiên. Người chơi chọn cách phản ứng — không có đáp án đúng, chỉ có hệ quả khác nhau.

| Tình huống | Lựa chọn | Hệ quả |
|---|---|---|
| Khách cáu gắt vì trễ | Xin lỗi | -5 Stress |
| | Giải thích (kẹt xe) | Ngẫu nhiên: khách hiểu (-5 Stress) hoặc leo thang (+10 Stress) |
| | Im lặng, gật đầu | +5 Stress ngay, tránh leo thang |
| Khách tip thêm | Nhận lời cảm ơn | +Money nhỏ, -5 Stress |
| | Từ chối lịch sự | Dialogue nội tâm về lòng tự trọng |
| Không có ai ở nhà | Đợi thêm 10 phút | -5 Energy, giữ tiền thưởng |
| | Hủy đơn | -Money (phạt), +5 Energy |
| | Gọi lại | Ngẫu nhiên: có người (-) hoặc không (+Stress) |
| Khách cao tuổi nhờ mang lên tầng | Giúp | -10 Energy, -10 Stress (ấm lòng) |
| | Từ chối vì mệt | +10 Energy, +5 Stress (áy náy) |
| Gặp shipper quen | Nói chuyện | -5 Stress, -5 Energy, +flavor dialogue |
| | Gật đầu đi tiếp | Giữ nguyên stats |
| Giao vào hẻm tối muộn | Vào một mình | Nhanh hơn, 20% chance +15 Stress |
| | Gọi xác nhận địa chỉ | Chậm hơn (-Money nhỏ), an toàn |

---

### Sự kiện tương tác — Tại cửa hàng tiện lợi (Ngân)

Tracking qua flag `convenience_visits` (int). Tăng 1 mỗi lần Minh ghé.

**Lần 1 — Khách lạ**

Sau ca shipper tối. Minh vào mua mì gói và nước. Ngân đang kiểm kê hàng, không ngước lên ngay. Khi tính tiền, không hỏi gì thêm — chỉ để lên quầy, đọc số.

→ Không có stat effect. Story beat: không bị phán xét vì đang mua mì gói lúc 11 giờ đêm.

**Lần 3 — Quen mặt**

"Vẫn mì tôm cay?" — Ngân hỏi trước khi Minh kịp mở miệng.

| | Lựa chọn | Hệ quả |
|---|---|---|
| A | "Ừ." | -5 Stress |
| B | "Hôm nay thử không cay." | -5 Stress + 1 dòng dialogue |

→ Nhỏ thôi. Nhưng có nghĩa là anh được nhớ.

**Lần 5+ (và Stress > 60) — Tâm sự đêm**

**Trigger:** `convenience_visits ≥ 5` và `stress > 60`.

Khuya. Cửa hàng vắng. Ngân đang ngồi học bài sau quầy — tập giáo trình kế toán, gáy sách đã gãy vì lật nhiều.

Minh mua cà phê lon, ngồi góc tiệm vì trời bắt đầu mưa. Ngân không mời, nhưng không đuổi.

Không ai nói gì một lúc.

Rồi Ngân nói, không nhìn lên: *"Anh làm shipper bao lâu rồi?"*

Đoạn tâm sự ngắn mở ra. Ngân kể: học kế toán ban ngày, làm ca đêm hai năm nay để trang trải. Không phàn nàn — chỉ kể như điểm dữ liệu. Minh ngồi nghe. Hết mưa thì về.

→ -15 Stress, mở dialogue meta Ngân ở Loop 2+.

---

### Sự kiện tương tác — Khi đi làm

Tần suất: 1 sự kiện có ý nghĩa mỗi 2–3 ngày game. Áp dụng cho cả Startup và Corporate Tower.

| Tình huống | Lựa chọn | Hệ quả |
|---|---|---|
| Sếp yêu cầu OT đột xuất | Nhận | +Money, -20 Energy, +10 Stress |
| | Từ chối | +5 Stress, giữ Energy — sự kiện sau từ sếp có thể nặng hơn |
| Đồng nghiệp nhờ fix bug | Giúp | -10 Energy, -10 Stress (đồng đội) |
| | Từ chối | +10 Energy, +8 Stress (áy náy cả ngày) |
| Meeting nhàm 2 tiếng | Tập trung | +5 Stress, không bị hỏi bất ngờ sau |
| | Lướt điện thoại | Giữ nguyên, 30% chance bị hỏi → +15 Stress |
| | Ngủ gật | -10 Stress (nghỉ), 50% chance bị nhắc → +20 Stress |
| Sếp ép giải pháp sai kỹ thuật | Chấp nhận | +Money, +15 Stress |
| | Phản đối nhẹ | +10 Stress, mở dialogue cuối nhánh |
| Tin đồn layoff nội bộ | Hỏi thêm đồng nghiệp | Biết thêm thông tin, +10 Stress |
| | Bỏ qua | -5 Stress ngắn hạn |

---

### Hệ thống Tâm trạng ngày (Daily Mood)

Mỗi đầu ngày game, một sự kiện nhỏ ngẫu nhiên xuất hiện trước khi bắt đầu — không thể kiểm soát.

**Pity system:** Sau 3 sự kiện tiêu cực liên tiếp, sự kiện tiếp theo được đảm bảo là trung tính hoặc tích cực. Tracking qua flag `consecutive_negative_mood` (int, reset về 0 khi có sự kiện trung tính/tích cực).

| Sự kiện | Hiệu ứng |
|---|---|
| Quên sạc điện thoại | -5 Energy |
| Trời mưa bất ngờ không có áo mưa | +10 Stress |
| Nhặt được tờ 50k trên đường | +50,000đ, -5 Stress |
| Mèo hàng xóm kêu suốt đêm | -10 Energy (ngủ không ngon) |
| Hàng xóm tặng bánh | -10 Stress |
| App báo tắc đường diện rộng | +5 Stress (ca hôm nay sẽ khó hơn) |
| Bài hát yêu thích phát trên loa hẻm | -5 Stress |
| Tin nhắn gia đình hỏi thăm | Ngẫu nhiên: ấm lòng (-10 Stress) hoặc áy náy (+8 Stress) |

---

### Hệ thống Bộ nhớ đường (Route Memory)

Khi Minh giao vào cùng một khu vực từ 3 lần trở lên, anh tự nhớ đường — Energy cost cho route đó giảm 20%.

Tracking: `route_memory[area_id]` — tăng mỗi lần giao thành công vào khu vực đó.

Phản ánh tư duy IT của Minh: Dijkstra không chỉ là mini-game, mà là cách anh sống.

---

### Hệ thống Vật phẩm

**Tầng 1 — Earnable (kiếm được trong game):**

| Vật phẩm | Hiệu ứng | Cách có |
|---|---|---|
| Mì gói | +10 Energy | Mua tại cửa hàng Ngân |
| Cà phê lon | +5 Energy, -5 Stress | Mua tại cửa hàng / tủ lạnh trên đường |
| Gọi điện cho mẹ | -20 Stress | Miễn phí, 1 lần/ngày game — trigger dialogue gia đình |
| Playlist yêu thích | Stress tích lũy -30% trong ca shipper | Unlock sau 5+ ngày làm shipper |
| Vitamin | Stress decay -30% trong 1 ngày game | Mua tại hiệu thuốc (sự kiện ngẫu nhiên khi shipper) |

**Tầng 2 — IAP thông thường:**

| Vật phẩm | Hiệu ứng | Định vị |
|---|---|---|
| Ly Cà phê Specialty | +20 Energy, -30 Stress | Convenience |
| Gói Mèo Cứu Trợ | -20 Stress, +25 Affection | Emotional |
| Bữa cơm nhà | +30 Energy, -25 Stress | Ấm áp, thực tế |
| Vitamin tổng hợp | Stress decay -50% trong 3 ngày game | Chiến lược dài hơi |

**Tầng 3 — IAP đặc biệt:**

| Vật phẩm | Hiệu ứng | Điều kiện |
|---|---|---|
| Trà từ tiệm hoa | Passive -5 Stress/đơn trong 1 ca | Cần Affection ≥ 50 với Linh để unlock |
| Đêm nghỉ ngơi trọn vẹn | Reset Energy = 100, Stress = 0 | Dùng khi mắc kẹt |
| Nhật ký Minh | Ghi 1 dòng — xuất hiện lại trong Time Loop | Emotional / collectible |

---

## 9. 🏗️ Kỹ thuật đề xuất

### Platform & Engine
- **Target platform:** Android (API Level 28+, Android 9.0 trở lên)
- **Engine:** Unity 6
- **Rendering:** Universal Render Pipeline (URP) — tối ưu pin và hiệu năng mobile
- **Orientation:** Portrait (dọc)
- **Resolution target:** 1080×1920, hỗ trợ từ 720p
- **Texture compression:** ASTC cho thiết bị Android hiện đại

### Touch Input:
- Tap để tiến dialogue
- Tap để chọn lựa chọn
- Không có gesture phức tạp (swipe, pinch)
- Nút Back Android: mở pause menu, không thoát ngay

### Architecture

Game sử dụng mô hình: **Node-based Dialogue System + Global State Manager**

#### Node System
- Mỗi giai đoạn trong game là một Node
- Mỗi Node chứa:
  - Dialogue lines
  - Choices (danh sách lựa chọn)
  - Event triggers
  - Conditions (điều kiện hiển thị / chuyển node)

#### Global State
Lưu toàn bộ trạng thái game:
- Stats: Energy, Stress, Money, Affection
- Flags: met_linh, saved_by_linh, completed_branch_1, completed_branch_2, met_ngan, convenience_visits (int), route_memory[area_id] (int[]), playlist_unlocked, ...
- LoopCount

#### Save / Load
- Sử dụng JSON file (khuyến nghị hơn PlayerPrefs cho dữ liệu có cấu trúc)
- Autosave sau mỗi lựa chọn quan trọng
- Lưu: LoopCount, Unlocked Flags, Ending đã đạt, Stats hiện tại

#### Flow hoạt động

```
Player tap → Trigger Event → Update State → Check Condition → Chuyển Node
```

#### Event System
- Mỗi lựa chọn gọi một event
- Event cập nhật Stats, Flags, Unlock branch

#### Condition Layer

Mặc định, tất cả điều kiện trong object là **AND** (phải thỏa hết):

```json
{
  "condition": {
    "energy": "< 20",
    "affection_linh": ">= 50",
    "met_linh": true
  }
}
```

Dùng `"OR"` khi chỉ cần một trong các điều kiện:

```json
{
  "condition": {
    "OR": [
      {"affection_linh": ">= 30"},
      {"loop_count": ">= 2"}
    ]
  }
}
```

AND và OR có thể kết hợp:

```json
{
  "condition": {
    "met_linh": true,
    "OR": [
      {"affection_linh": ">= 30"},
      {"loop_count": ">= 2"}
    ]
  }
}
```

Ứng dụng:
- Ẩn/hiện lựa chọn dựa trên stat
- Điều hướng sang node khác
- Trigger ending đặc biệt

#### Mobile Session Design
- Autosave sau mỗi lựa chọn quan trọng
- Mỗi giai đoạn thiết kế hoàn thành trong 5–15 phút
- Có thể thoát và tiếp tục bất kỳ lúc nào

---

## 10. 🎨 Art & Audio Direction

### Art Direction theo môi trường:

| Môi trường | Tone màu | Ánh sáng | Cảm giác |
|---|---|---|---|
| Văn phòng Startup | Xanh lạnh, xám | Gắt, màn hình máy tính | Ngột ngạt |
| Đường phố Shipper | Trung tính, vàng nắng | Tự nhiên, thay đổi | Chuyển động |
| Cửa hàng tiện lợi | Trắng xanh lạnh, điểm vàng từ kệ hàng ăn | Đèn huỳnh quang, phản chiếu sàn nhựa | Tỉnh táo, thực tế |
| Tiệm hoa | Vàng ấm, xanh lá nhạt | Chiều tà, mềm | Bình yên |
| Bờ sông | Xanh đậm, đen | Đèn đường vàng phản chiếu trên mặt nước yên | Nặng nề, tĩnh lặng |
| Corporate Tower | Xám thép | Trắng lạnh, đèn huỳnh quang | Rộng nhưng ngột ngạt |
| Nhà / Bàn cơm | Vàng cam | Đèn nhà ấm | Thân quen |

### Audio Direction:

| Môi trường | Nhạc | Ambient |
|---|---|---|
| Startup | Lo-fi corporate, nhịp nhanh | Tiếng bàn phím, notification |
| Shipper | Nhẹ, trung tính | Tiếng xe, mưa/gió theo thời tiết |
| Cửa hàng tiện lợi | Lo-fi cửa hàng nhẹ từ loa nhỏ, âm lượng thấp | Tiếng tủ lạnh vo ve, chuông cửa, TV tắt tiếng |
| Tiệm hoa | Acoustic, piano nhẹ | Tiếng lá, gió nhẹ |
| Bờ sông | Không có nhạc | Tiếng nước, mưa — im lặng khi fade |
| Corporate Tower | Low drone căng thẳng | Máy lạnh, elevator |
| Nhà | Ballad nhẹ | Tiếng TV xa, tiếng chén bát |

---

## 11. 📋 Content Advisory

### Nội dung cần lưu ý (hiển thị tại màn hình đầu game, 1 lần duy nhất):

> *Game này có những khoảnh khắc nặng nề về cảm xúc — burnout, mất mát, và tuyệt vọng.*
> *Nếu bạn đang trải qua giai đoạn khó khăn, bạn không đơn độc: 1800 599 920*

### Nguyên tắc thiết kế cảnh nặng nề:

1. **Không lãng mạn hóa** — cảnh xuất phát từ kiệt sức thực sự, không phải vẻ đẹp bi thương
2. **Không có hành động tự gây hại** — Minh ngồi xuống, khóc và thiếp ngủ — sụp đổ cảm xúc, không phải hành động nguy hiểm
3. **Không trao lựa chọn** tại điểm gãy — sự kiện tự động, không có nút tương tác
4. **Chuyển trọng tâm sang sự hiện diện** — camera tập trung vào khoảnh khắc Linh tìm thấy Minh
5. **Ngôn ngữ monologue:** dùng "mệt", "không còn sức" — tránh từ "giải thoát", "tự do"

### Content Rating (Google Play):
- Rating: **Teen (T)** với nhãn "Themes of depression / mental health"
- Khai báo đầy đủ trong Google Play Console mục Content Rating
- Ghi rõ content advisory trong phần mô tả ứng dụng trên Store

---

## 12. 💰 Monetization

**Mô hình:** Free-to-play — quảng cáo tùy chọn, không bắt buộc.

### Non-consumable (Mua 1 lần)

- **Ad-Free & Dev Support Pack**
  - Loại bỏ toàn bộ quảng cáo
  - UI Theme đặc biệt: giao diện IDE, dark mode điện thoại Shipper

- **Unlock Soundtrack**
  - Nghe toàn bộ nhạc nền tại Main Menu

### Định giá tham khảo (VND — thị trường Việt Nam)

| Loại | Gợi ý giá |
|---|---|
| Ad-Free & Dev Support Pack | 49,000đ |
| Unlock Soundtrack | 29,000đ |
| Consumable Tầng 2 (1 item) | 9,000–15,000đ |
| Bundle Tầng 2 (4 items) | 39,000đ |
| Consumable Tầng 3 | 25,000–35,000đ |

### Consumable — Tầng 2 (IAP thông thường)

- **Ly Cà phê Specialty** — +20 Energy, -30 Stress
- **Gói Mèo Cứu Trợ** — -20 Stress, +25 Affection
- **Bữa cơm nhà** — +30 Energy, -25 Stress *(ấm áp hơn cà phê)*
- **Vitamin tổng hợp** — Stress decay -50% trong 3 ngày game *(chiến lược dài hơi)*

### Consumable — Tầng 3 (IAP đặc biệt / premium)

- **Trà từ tiệm hoa** — Passive -5 Stress/đơn trong 1 ca shipper *(yêu cầu Affection ≥ 50 với Linh để unlock)*
- **Đêm nghỉ ngơi trọn vẹn** — Reset Energy = 100, Stress = 0 *(dùng khi mắc kẹt)*
- **Nhật ký Minh** — Ghi 1 dòng tùy ý, xuất hiện lại trong Time Loop *(emotional / collectible)*

### Thời điểm hiển thị quảng cáo:
- Chỉ giữa các chapter / giai đoạn — không bao giờ giữa dialogue
- Reward ad tùy chọn để nhận vật phẩm nhỏ
- Tuyệt đối không hiện quảng cáo trong Section 4 Nhánh 2 (cảnh nhạy cảm)

### Nguyên tắc:
- Không phá immersion
- Không ép nạp
- Không tạo lợi thế unfair

---

## 13. 🎓 Tutorial & Onboarding

Game không có màn hướng dẫn dài. Tutorial tích hợp vào gameplay đầu tiên.

**Màn hình Stats (lần đầu mở game):**
3 card xuất hiện lần lượt trước khi vào màn phỏng vấn:
- *Energy* — "Quyết định bạn làm được bao nhiêu trong ngày."
- *Stress* — "Tích tụ theo thời gian. Ảnh hưởng đến lựa chọn bạn thấy."
- *Money* — "Hết tiền không phải Game Over. Nhưng nó thay đổi mọi thứ."

Affection không được giải thích — player tự khám phá.

**Hướng dẫn trong ca shipper đầu tiên:**
- Lần đầu nhận đơn: tooltip chỉ nút xác nhận
- Lần đầu gặp khách cáu gắt: tooltip nhắc "Không có lựa chọn đúng — chỉ có hệ quả khác nhau"
- Sau đó: không có tooltip nữa

---

## 14. 🖼️ Gallery

Mở khóa dần theo tiến trình — có thể xem từ Main Menu.

**Endings Gallery:**

| Mục | Unlock khi |
|---|---|
| Hình cảnh kết + monologue nhận thức | Đạt ending tương ứng |
| Tất cả 7 endings | Thành tích "Đã thấy tất cả" |

**Moments Gallery** — các cảnh nhỏ đáng nhớ:

| Cảnh | Unlock khi |
|---|---|
| Linh bên tiệm hoa — ánh chiều | Affection ≥ 30 |
| Ngân khuya — tập giáo trình kế toán | `convenience_visits` ≥ 5 |
| Cảnh gia đình shipper ban đêm | Trigger unlock Ending 6 (Nhánh 1) |
| Hai mẹ con ven đường | Trigger unlock Ending 6 (Nhánh 2) |
| Minh trên xe máy ven đường, gọi về | Chọn "Nhấc điện thoại gọi về" trong Ending 6 path |
| Bàn cơm gia đình | Đạt Ending 6 |

**Soundtrack Gallery** (IAP hoặc play through):
- Unlock bài nhạc theo môi trường đã đặt chân đến
- Có thể phát tự do từ Main Menu sau khi unlock

---

## 15. 🎯 Kết luận

Đây là một game về:

- Sự lựa chọn
- Sự đánh đổi
- Và việc chấp nhận hậu quả

Không phải để thắng.

Mà để hiểu chính mình.
