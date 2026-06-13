# Asset Production Pipeline

## Muc Tieu

Tao hinh anh va am thanh co he thong, khong bi moi asset mot style.

Pipeline nay ap dung cho:

- Character sprites.
- Backgrounds.
- UI art.
- Music.
- Ambience.
- SFX.

## Folder Naming

Trong Unity:

```text
Assets/_Game/
  Sprites/
    Characters/
    Backgrounds/
    UI/
  Audio/
    Music/
    Ambience/
    SFX/
```

Quy tac ten file:

```text
type_subject_variant.ext
```

Vi du:

- `bg_flower_shop_day.png`
- `char_minh_tired_shipper.png`
- `music_flower_shop_loop.mp3`
- `amb_street_night_loop.wav`
- `sfx_ui_tap.wav`

## Visual Asset Workflow

1. Chon asset can lam tu backlog.
2. Viet prompt trong `asset_prompts_image.md`.
3. Generate 3-6 bien the.
4. Chon 1 bien the gan art direction nhat.
5. Neu la character, generate expression dua tren reference da chon.
6. Kiem tra:
   - co dung style khong?
   - co dung palette khong?
   - co bi che boi dialogue box khong?
   - co artifact/text/logo la khong?
7. Resize/crop dung spec.
8. Import Unity.
9. Test trong scene that.
10. Ghi status vao asset backlog.

## Audio Asset Workflow

1. Xac dinh scene can audio.
2. Chon music/ambience/SFX tu nguon placeholder.
3. Kiem tra license.
4. Normalize volume vua phai.
5. Test loop.
6. Import Unity.
7. Wire vao AudioManager.
8. Test voi dialogue thuc.
9. Ghi source/license.

## MVP Visual Backlog

| ID | Type | Priority | Status | Notes |
|---|---|---:|---|---|
| `bg_interview_room` | background | P0 | todo | Branch selection |
| `bg_startup_night` | background | P0 | todo | Startup pressure |
| `bg_street_night` | background | P0 | todo | Shipper phase |
| `bg_flower_shop_day` | background | P0 | todo | Linh introduction |
| `bg_hospital` | background | P0 | todo | Ending alone |
| `char_minh_neutral_casual` | character | P0 | todo | Default |
| `char_minh_tired_shipper` | character | P0 | todo | Shipper/collapse |
| `char_linh_neutral` | character | P0 | todo | Flower shop |
| `char_linh_warm` | character | P0 | todo | Affection beats |
| `char_ngan_neutral` | character | P1 | todo | Convenience store |
| `ui_dialogue_box` | UI | P0 | todo | Readability first |
| `ui_choice_button` | UI | P0 | todo | normal/pressed/disabled |

## MVP Audio Backlog

| ID | Type | Priority | Status | Notes |
|---|---|---:|---|---|
| `music_main_menu` | music | P1 | todo | Can be placeholder later |
| `music_startup` | music | P0 | todo | Needed early |
| `music_street_night` | music | P0 | todo | Shipper |
| `music_flower_shop` | music | P0 | todo | Linh |
| `music_ending_hollow` | music | P1 | todo | Hospital ending |
| `amb_office_ac` | ambience | P0 | todo | Startup |
| `amb_street_night` | ambience | P0 | todo | Shipper |
| `amb_rain_light` | ambience | P1 | todo | Mood layer |
| `amb_flower_shop` | ambience | P0 | todo | Linh |
| `amb_hospital` | ambience | P1 | todo | Ending |
| `sfx_ui_tap` | SFX | P0 | todo | UI |
| `sfx_choice_select` | SFX | P0 | todo | UI |
| `sfx_notification` | SFX | P1 | todo | Office/app |

## Review Checklist

Truoc khi mot asset duoc danh dau `accepted`:

- [ ] Ten file dung quy tac.
- [ ] Dung kich thuoc/spec.
- [ ] Khong vi pham ban quyen.
- [ ] Dung art/audio direction.
- [ ] Da test trong Unity scene.
- [ ] Khong lam kho doc dialogue.
- [ ] Khong gay ton performance qua muc.

## Versioning

Dung suffix khi can:

- `_v01`, `_v02` cho version tam.
- Khi accepted, remove suffix hoac cap nhat reference trong Unity.

Vi du:

- `bg_flower_shop_day_v01.png`
- `bg_flower_shop_day_v02.png`
- final: `bg_flower_shop_day.png`

## Khi Nao Thue Artist/Composer

Nen thue sau khi:

- Branch 1 vertical slice da choi duoc.
- Da co style reference duoc chon.
- Da biet chinh xac can bao nhieu asset cho MVP.

Khong nen thue qua som khi narrative flow con thay doi manh.
