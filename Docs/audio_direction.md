# Audio Direction

## Core Audio Philosophy

Am thanh cua **Neu Nhu...** nen tiet che. Game khong can nhac nen day cam xuc de bat nguoi choi buon. Can tao khong gian de nguoi choi tu cam thay.

Uu tien:

1. Ambience that.
2. Loop nhe, it not.
3. Im lang dung luc.
4. SFX nho, khong gay giat minh.

## Music Style

- Lo-fi / ambient piano / soft acoustic.
- Tempo cham den vua.
- It melody qua ro de khong tranh voi dialogue.
- Loop 60-180s la du cho MVP.
- Khong vocal cho gameplay.

Tranh:

- orchestral dramatic.
- beat qua vui.
- sad piano qua melodrama.
- riser/cinematic trailer.

## MVP Music Tracks

| ID | Muc dich | Mood | Loop |
|---|---|---|---|
| `music_main_menu` | main menu | lang, hoi buon, mo | yes |
| `music_startup` | office/startup | lanh, lap lai, hoi cang | yes |
| `music_street_night` | shipper | di chuyen, met nhung van song | yes |
| `music_flower_shop` | Linh/flower shop | am, cham, nhe | yes |
| `music_ending_hollow` | hospital/alone ending | thua, trong, it not | no/short loop |

## Ambience MVP

| ID | Noi dung |
|---|---|
| `amb_office_ac` | dieu hoa, keyboard xa, notification rat nho |
| `amb_street_night` | xe may xa, tieng duong dem |
| `amb_rain_light` | mua nhe, co the layer voi street |
| `amb_flower_shop` | gio nhe, la cay, cua tiem thoang |
| `amb_hospital` | may moc xa, buoc chan hanh lang |
| `amb_convenience_store` | tu lanh vo ve, chuong cua, TV muted |

## SFX MVP

| ID | Dung khi |
|---|---|
| `sfx_ui_tap` | tap UI |
| `sfx_choice_select` | chon lua chon |
| `sfx_notification` | phone/app notification |
| `sfx_money_receive` | hoan thanh don shipper |
| `sfx_stat_drop` | stat giam dang ke |
| `sfx_door_open` | vao tiem hoa/cua hang |
| `sfx_save` | autosave nhe |

## Scene Rules

### Startup

- Music co loop lap lai de tao cam giac met.
- Notification khong qua to, nhung xuat hien du de gay ap luc.

### Shipper Street

- Music nhe hon startup, co nhip di chuyen.
- Ambience quan trong hon music: xe, mua, app ping.

### Flower Shop

- Music am, it note.
- Ambience gan nhu co the nghe thay giay/la/khong khi.

### Convenience Store

- Khong can music rieng trong MVP.
- Ambience tu lanh + fluorescent hum la du.

### Hospital

- Nhac nen rat it hoac khong nhac.
- May moc xa va hanh lang lam chinh.

### Riverside

- Khong music.
- Chi river/rain/traffic xa.
- Co khoang im lang chu dong truoc fade.

## Mixing Targets

- Dialogue la uu tien so 1.
- Music volume mac dinh: 35-45%.
- Ambience volume mac dinh: 25-35%.
- SFX UI volume: ngan, mem, khong sharp.
- Notification co the cao hon UI tap mot chut, nhung khong choi tai.

## Asset Acceptance Criteria

Mot audio asset duoc chap nhan khi:

- Loop khong click ro.
- Khong co vocal/lyrics trong gameplay.
- Khong lan at dialogue.
- Dung mood cua scene.
- License ro rang neu lay tu ngoai.
- File dat ten khong dau, lowercase snake_case.

## Cach Giai Quyet Thuc Te

Giai doan dau co the dung placeholder royalty-free hoac AI-generated, nhung phai ghi lai nguon/license trong `audio_sources.md` neu sau nay tao file nay.

Khi Branch 1 da on:

- Giu lai track nao hop mood.
- Thay track nao qua generic.
- Uu tien dat/generate lai 5 track MVP truoc khi them track moi.
