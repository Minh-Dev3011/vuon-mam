# Hình ảnh Vườn Mầm

Minh họa và bộ sprite được tạo bằng ImageGen tích hợp. Hai ảnh nguồn được lưu trong [Assets/_Garden/Art](../Assets/_Garden/Art). Unity cắt atlas thành tám sprite có tên theo loại tile và dùng lại cùng bộ ảnh trong gameplay.

## Prompt tạo minh họa

> Use case: illustration-story. Create a landscape 4:3 cover illustration for an original cozy 2D gardening puzzle called Vườn Mầm, with no text of any kind. A single pale wicker harvest basket full of big strawberry, carrot, blueberry, pumpkin and broccoli silhouettes sits in the central foreground on a small patch of warm terracotta earth. A gentle patchwork vegetable garden, low sage-green hills, scattered cream flowers and soft morning sunlight behind it. Premium contemporary hand-painted gouache storybook art, velvety visible paper-grain texture, bold simplified readable shapes, rounded forms with shaded depth and just a little joyful motion in the leaves. Warm ivory sky, dark pine green leaf accents, maize yellow and apricot. Clear basket silhouette, quiet corners, composition safely inside the middle 85% of the canvas. Beautiful cohesive illustration, full bleed landscape, no lettering, UI, border, symbols or watermarks.

## Prompt tạo atlas

> Use case: stylized-concept. Transparent sprite atlas for an original cozy gardening puzzle. Make exactly eight separate small game icons on a truly transparent canvas, arranged in a strictly regular landscape 4-column by 2-row grid of equal-sized square cells, each object centered independently within its cell. Row 1 left to right: one large red strawberry with leaves, one orange carrot diagonally pointing lower-left, one red-cap cream-stem woodland mushroom, one purple bunch of grapes. Row 2 left to right: three blue blueberries as one icon, one yellow corn cob partially wrapped in pale husks, one dark green broccoli head, one wide orange pumpkin with a bent stem. Keep clear margins of at least 18 percent of each cell around every object, no overlap or floating marks between cells. Bold silhouette, rich saturated produce colors, soft hand-painted gouache volume and subtle paper grain, strong dark edges, contemporary cozy storybook look readable at 48 pixels. Exactly those eight objects, evenly sized, no lettering or labels, no grid lines, no tile squares, no shadows outside the objects, no watermark. Alpha transparency in all margins and corners.

## Font và giao diện

- Tiêu đề dùng Fraunces, trích instance tĩnh từ font biến thiên. [Mã nguồn font](https://github.com/undercasetype/Fraunces) · [SIL Open Font License](../Assets/_Garden/Art/Fonts/Fraunces-OFL.txt)
- Giao diện dùng Be Vietnam Pro Medium. [Mã nguồn font](https://github.com/bettergui/BeVietnamPro) · [SIL Open Font License](../Assets/_Garden/Art/Fonts/Be-Vietnam-Pro-OFL.txt)
- Nút, khe khay, panel và viền ảnh dùng chung sprite bo góc 9-slice do project tạo.
