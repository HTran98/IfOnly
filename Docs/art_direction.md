# Art Direction

## Core Mood

**Neu Nhu...** can co cam giac doi thuong, lang, co anh sang nho. Hinh anh khong can ruc ro. Moi canh nen nhu mot khoanh khac quen thuoc ma nguoi choi co the da tung thay ngoai doi.

Tu khoa:

- quiet
- ordinary
- Vietnamese urban life
- soft melancholy
- warm small hope
- grounded, not fantasy

Tranh:

- qua anime mau me
- qua dark horror
- cyberpunk/neon qua lo
- anh stock bong bay
- background qua nhieu chi tiet lam roi dialogue

## Style Chinh

2D visual novel semi-realistic:

- Background: painted semi-realistic, soft brush, cinematic light.
- Character: anime-lite, ti le nguoi gan that, subtle shading.
- UI: toi gian, de doc tren mobile, khong trang tri qua nhieu.

## Camera & Composition

Game portrait 1080x1920.

Background nen co 3 vung:

- Top 40%: khong gian, anh sang, mood.
- Middle 35%: character sprite.
- Bottom 25%: dialogue box.

Khong dat chi tiet quan trong o day man hinh vi bi UI che.

## Color Language

| Environment | Palette | Cam giac |
|---|---|---|
| Interview room | off-white, pale gray, fluorescent green tint | doi, lanh, chua biet di dau |
| Startup office | cold blue-gray, monitor cyan | sang nhung ngot |
| Apartment | muted warm yellow, dusty brown | nho, that, rieng |
| Job hunting street | gray daylight, beige concrete | mong lung |
| Shipper street | sodium yellow, asphalt blue, rain reflection | chuyen dong, met |
| Flower shop | warm amber, leaf green, soft cream | nghi tho, duoc nhin thay |
| Convenience store | white-blue fluorescent, plastic yellow | thuc te, tinh tao |
| Hospital | pale mint, white, desaturated blue | sach nhung lanh |
| Riverside | deep blue, black, distant yellow | nang, im |
| Family home | warm orange, wood brown, rice white | binh thuong ma am |

## Character Design

### Minh

- 27 tuoi, lap trinh vien, dang nguoi binh thuong.
- Khong qua dep trai, khong anh hung.
- Mat co net met nhung khong bi kich hoa.
- Trang phuc:
  - office: ao so mi don gian, tui laptop.
  - casual: ao thun/cardigan don.
  - shipper: ao khoac shipper generic, khong dung logo brand that.

Expressions MVP:

- neutral
- tired
- stressed
- warm

### Linh

- 25 tuoi, chu tiem hoa nho.
- Diem tinh, am, khong "angelic" qua muc.
- Mau sac gan voi kem, xanh la nhat, vang am.
- Bieu cam nho: mim cuoi nhe, lo lang nhe.

Expressions MVP:

- neutral
- warm
- concerned

### Ngan

- 24 tuoi, ca dem cua hang tien loi.
- Mat met, noi kho, nhung khong cay dang.
- Uniform cua hang generic.
- Anh sang trang xanh lam mat hoi thieu ngu.

Expressions MVP:

- neutral
- tired
- dry_humor

## Background MVP

1. `bg_interview_room`
   - phong cho, ghe nhua, den huynh quang, dong ho.
2. `bg_startup_night`
   - open office dem, man hinh sang, ly ca phe nguoi.
3. `bg_street_night`
   - duong pho shipper, den vang, mua nhe hoac mat duong phan chieu.
4. `bg_flower_shop_day`
   - tiem hoa nho, anh chieu ta, khong qua ruc ro.
5. `bg_hospital`
   - giuong benh, hoa don tren ban, cua so hanh lang.

## UI Visual Rules

- Text la vua; de doc hon dep.
- Dialogue box nen toi/giam opacity de doc tren moi background.
- Choice buttons phai ro trang thai normal/pressed/disabled.
- Khong dung icon qua cute trong canh nang.
- Stat colors:
  - Energy: muted green.
  - Stress: muted red/orange.
  - Money: warm yellow.
  - Affection: soft flower pink, dung tiet che.

## Asset Acceptance Criteria

Mot asset duoc chap nhan khi:

- Hop palette cua environment.
- Khong lech style voi asset da co.
- Khong co text/logos that co ban quyen.
- De doc dialogue khi dat UI len.
- Character co dung khuon mat va trang phuc giua cac expression.
- File dat ten khong dau, lowercase snake_case.
