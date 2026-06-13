# Asset Prompts Image

Dung file nay de tao prompt hinh anh nhat quan cho **Neu Nhu...**.

## Global Style Prompt

Them doan nay vao moi prompt:

```text
2D visual novel game art, portrait mobile composition, semi-realistic painted background, Vietnamese urban everyday life, grounded and quiet mood, soft cinematic lighting, muted colors, subtle melancholy, no fantasy elements, no exaggerated anime style, clean readable composition, bottom area kept simple for dialogue UI, high quality digital painting
```

Negative prompt goi y:

```text
no logo, no readable text, no watermark, no brand names, no cyberpunk neon, no fantasy, no horror, no chibi, no exaggerated expression, no fisheye, no cluttered foreground, no extra limbs, no malformed hands
```

## Background Prompts

### bg_interview_room

```text
Small Vietnamese company interview waiting room, plastic chairs, pale gray walls, fluorescent ceiling light, wall clock, a few recruitment posters without readable text, quiet anxious atmosphere, empty room with one chair slightly pulled out, portrait 1080x1920 composition, leave bottom 25 percent visually simple for dialogue box.
```

### bg_interview_waiting_room

```text
Small Vietnamese company interview waiting room and corridor, plastic chairs on one side, pale gray walls, fluorescent ceiling light, wall clock, interview room door, quiet anxious corporate atmosphere, empty middle area for Minh character sprite, portrait 1080x1920 composition, top 40 percent shows fluorescent light and room mood, bottom 25 percent visually simple for dialogue UI.
```

### bg_interview_room_pov

```text
Small Vietnamese company interview room from the applicant's first-person point of view, interviewer seated across a simple office table, two paper offer folders on the table in the foreground, pale gray walls, fluorescent ceiling light, modest corporate room, no readable text, portrait 1080x1920 composition, bottom 25 percent visually simple for dialogue UI.
```

### bg_startup_night

```text
Modern startup open office at night in Vietnam, cold blue gray palette, computer monitors glowing, messy desks, sticky notes, empty coffee cups, city lights through glass window, beautiful from far away but suffocating inside, quiet overtime mood, portrait 1080x1920 composition, bottom area simple.
```

### bg_street_night

```text
Vietnamese city street at night from a delivery rider perspective, wet asphalt reflecting warm streetlights, motorbike lane, small shops closing, distant traffic, phone mount silhouette near foreground but not blocking view, tired but alive atmosphere, muted blue and sodium yellow palette, portrait 1080x1920 composition.
```

### bg_flower_shop_day

```text
Small Vietnamese flower shop at late afternoon, warm amber sunlight, soft green leaves, simple handwritten price tags without readable text, glass jars, flowers arranged naturally not too colorful, peaceful corner at the end of a small alley, intimate and grounded mood, portrait 1080x1920 composition, bottom area simple for dialogue UI.
```

### bg_convenience_store_night

```text
Vietnamese convenience store at late night, white blue fluorescent lights, plastic floor reflections, instant noodle shelf, drink fridge, small counter, muted TV screen with no readable text, quiet tired atmosphere, practical and real, portrait 1080x1920 composition.
```

### bg_hospital

```text
Small Vietnamese hospital room in daytime, pale mint walls, white bed sheets, IV stand, a medical bill envelope on small table without readable text, corridor light through window, clean but lonely atmosphere, desaturated colors, portrait 1080x1920 composition, bottom area simple.
```

### bg_riverside_night

```text
Quiet riverside at late night in Vietnam, fixed distant camera from behind, low railing, damp grass, dark water reflecting a few yellow streetlights, deep blue and black palette, heavy silence, no dramatic pose, no self-harm depiction, portrait 1080x1920 composition.
```

### bg_family_home

```text
Modest Vietnamese family dining room in late afternoon, warm orange light, simple meal on table, old TV glow in background, rice bowls and chopsticks, ordinary home atmosphere, humble and warm, portrait 1080x1920 composition.
```

## Character Base Prompts

### Minh Base

```text
Vietnamese man, 27 years old, ordinary backend programmer, slim average build, short black hair, tired but kind eyes, practical quiet personality, half body character sprite, transparent background, 2D visual novel anime-lite semi-realistic style, subtle shading, grounded proportions, neutral expression.
```

Outfits:

```text
casual outfit: plain muted t-shirt, simple jacket, slightly worn
office outfit: simple white or pale blue shirt, dark trousers, laptop bag strap
shipper outfit: generic delivery jacket with no brand logo, dark pants, practical gloves
```

Expressions:

- neutral: calm, guarded.
- tired: lowered eyelids, slight slouch.
- stressed: tense mouth, tired eyes.
- warm: very small relieved smile.

### Linh Base

```text
Vietnamese woman, 25 years old, small flower shop owner, calm and observant, warm but not overly cute, shoulder length dark hair, simple cream cardigan or soft green apron, half body character sprite, transparent background, 2D visual novel anime-lite semi-realistic style, subtle shading, grounded proportions.
```

Expressions:

- neutral: calm, attentive.
- warm: small gentle smile.
- concerned: subtle worried eyes, not dramatic.

### Ngan Base

```text
Vietnamese woman, 24 years old, convenience store night shift worker, tired but dry humor, practical expression, simple generic store uniform with no logo, tied back dark hair, half body character sprite, transparent background, 2D visual novel anime-lite semi-realistic style, subtle shading, grounded proportions.
```

Expressions:

- neutral: professional, short on words.
- tired: sleepy eyes, still standing straight.
- dry_humor: tiny smirk, understated.

## Consistency Notes

Khi tao nhieu expression cho cung mot nhan vat:

- Dung cung base/reference image.
- Giu nguyen toc, mat, trang phuc.
- Chi doi expression va pose rat nhe.
- Khong doi age, face shape, color palette.

## Prompt Template

```text
[SUBJECT DESCRIPTION].

Style: 2D visual novel game art, semi-realistic, anime-lite, grounded Vietnamese everyday life, muted colors, soft cinematic lighting, subtle melancholy, clean mobile portrait composition.

Technical: 1080x1920 for background OR half body PNG transparent background for character sprite.

Composition: leave bottom 25 percent simple for dialogue UI if background.

Avoid: logo, readable text, watermark, brand names, fantasy, horror, cyberpunk neon, clutter, exaggerated anime style.
```
