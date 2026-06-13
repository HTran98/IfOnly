# Intro Interview Script

Tai lieu nay luu rieng kich ban mo dau phong van de de duyet, sua va dong bo vao node `meta_interview_start` / `meta_interview_choice`.

Trang thai: Implemented in `IfOnlySetupTool.CreateTestNodes`; tiep tuc polish sau playtest.

## Nguyen tac

- Man phong van dau game chi co 2 lua chon nhanh: startup luong cao va cong ty on dinh.
- Khong hien lua chon `Ve nha` tai man phong van.
- Ending 6 / ve nha chi duoc mo sau khi nguoi choi da hoan thanh ca 2 nhanh va di qua flow ket cuc / time loop cho lan choi lai dac biet.
- Phong cho hien Minh o goc nhin ngoai, de player thay nhan vat truoc khi nhap vai.
- Phong phong van chuyen sang goc nhin thu nhat, nguoi phong van o truoc mat.

## Node `meta_interview_start`

Loai: Dialogue.

Boi canh: Phong cho / hanh lang cong ty. Den huynh quang lanh, ghe nhua, dong ho treo tuong, tieng may lanh nho.

Hinh anh:

- Background tam: `bg_interview_room`.
- Background de xuat moi: `bg_interview_waiting_room`.
- Character: Minh xuat hien, expression `neutral`, sau do `tired`.
- Music: `music_main_menu`.

### Khung 1

Hinh: Minh dung ngoai cua phong phong van, deo tui laptop, nhin dong ho.

Noi tam Minh:
> Som hon muoi bay phut.

> Cung tot. It nhat khong co ly do de do loi cho ket xe.

### Khung 2

Hinh: Minh ngoi xuong ghe cho. Dien thoai trong tay. Man hinh email lich phong van sang mo.

Noi tam Minh:
> CV gui di nhieu den muc may dong gioi thieu nghe nhu cua nguoi khac.

> "Chiu duoc ap luc."

> Minh viet cau do hoi de.

### Khung 3

Hinh: Can Minh hon. Anh sang trang lanh tren mat. Phong cho rong, hoi vang.

Noi tam Minh:
> Me nhan tu sang: "Cu binh tinh."

> Minh chua tra loi. Khong phai vi ban.

### Khung 4

Hinh: Mot nhan vien/le tan di ngang, chi can thay bong hoac nua than.

Le tan:
> Anh Minh?

Minh:
> Vang.

Le tan:
> Ben trong moi anh.

### Khung 5

Hinh: Minh dung day. Sprite Minh fade nhe khi chuyen canh.

Noi tam Minh:
> Co nhung canh cua nhin binh thuong thoi.

> Chi la sau khi buoc qua, minh phai chon mot doi khac.

Chuyen canh:

- Fade 0.5-0.8 giay.
- Neu co SFX: `sfx_door_open` nho, khong dramatic.
- Next: `meta_interview_choice`.

## Node `meta_interview_choice`

Loai: Choice.

Boi canh: Phong phong van, goc nhin thu nhat. Nguoi phong van ngoi truoc mat, ban phong van nam o foreground. Hai tap ho so/offer dat tren ban.

Hinh anh:

- Background de xuat moi: `bg_interview_room_pov`.
- Khong hien sprite Minh trong phong PV vi day la POV cua Minh.
- Nguoi phong van co the la silhouette/nhan vat trong background, chua can sprite rieng cho MVP.
- Music giam nhe, ambience may lanh/den huynh quang.

### Khung 1

Hinh: POV tu ghe Minh. Nguoi phong van truoc mat, hoi ngoai focus.

Nguoi phong van:
> Ho so cua em kha on.

> Ben anh co hai huong muon trao doi truoc khi chot.

### Khung 2

Hinh: Hai tap offer duoc dat len ban. Mot tap gon, sang; mot tap don gian hon.

Nguoi phong van:
> Mot ben la startup. Luong cao hon, toc do nhanh hon.

> Mot ben la cong ty on dinh. It hao nhoang hon, nhung nhip lam viec de tho hon.

### Khung 3

Hinh: Im lang mot nhip. Camera van la POV.

Noi tam Minh:
> Luong cao hon. Minh nghi den tien nha, tien gui ve, va cai tin nhan chua tra loi cua me.

> On dinh hon. Minh nghi den mot buoi toi ve nha luc troi con sang.

> Mot ben nghe nhu co hoi. Mot ben nghe nhu duong lui.

### Khung 4

Nguoi phong van:
> Em muon mot cong viec nhu the nao?

Noi tam Minh:
> Minh nhin hai tap ho so tren ban.

> Chon cai nao cung co ly. Va cung co thu minh se phai bo lai.

### Choices

1. `Nhan offer startup luong cao`
   - Next: `b1_intro`
   - Ghi chu tone: hop ly voi Minh o dau game vi anh can chung minh va can tien.

2. `Chon cong ty on dinh`
   - Next: `b2_intro` khi Branch 2 duoc san xuat.
   - MVP hien tai co the disabled hoac dan ve placeholder neu chua co Branch 2.

Khong co choice `Ve nha` tai node nay.

## Ending 6 / Ve nha

Flow nay khong nam o man phong van dau game.

Dieu kien de mo:

- Da hoan thanh ca Branch 1 va Branch 2.
- Nguoi choi di qua ending/time loop va bat dau lai trong trang thai da co du ky uc/meta flags.

Vi tri de xuat:

- Sau Time Loop Prompt dac biet, hien mot beat rieng truoc khi quay lai phong van.
- Hoac trong hidden witness cua Branch 1/Branch 2, dan ve `meta_home_arrive`.

Nguyen tac:

- Khong de player thay "Ve nha" nhu mot lua chon som o phong van.
- Lua chon nay phai la ket qua cua viec da song qua hai nhanh, khong phai shortcut.
