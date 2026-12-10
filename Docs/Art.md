# Hình ảnh Sprout Garden

Minh họa và bộ sprite được tạo bằng ImageGen tích hợp. Ảnh nguồn nằm trong [Assets/_Garden/Art](../Assets/_Garden/Art). Unity cắt atlas hiện tại thành tám sprite có tên theo loại tile.

## Vườn sau mưa

- [Rain-Garden.png](../Assets/_Garden/Art/Rain-Garden.png) là nền 9:16 riêng cho màn Game. Prompt yêu cầu nền giấy cắt xanh teal, lá và hoa ở góc trên, lá đọng nước và vũng nước ở góc dưới, với vùng giữa ít chi tiết để đặt bàn tile. Ảnh không chứa giao diện, tile, khay hay chữ.
- [Rain-Crops.png](../Assets/_Garden/Art/Rain-Crops.png) là atlas gameplay hiện tại. Prompt yêu cầu tám hình rau củ kiểu in trên gói hạt giống, nền alpha, lưới 4 × 2 với thứ tự dâu, cà rốt, nấm, nho, việt quất, bắp, súp lơ, bí đỏ. Mỗi icon cần có hình dáng dễ phân biệt khi thu nhỏ, ít nét khắc và bề mặt lì.
- Nút bánh răng, mặt giấy của tile và khay là các lớp UI riêng được dựng trong Unity.
- [Rain-Home.png](../Assets/_Garden/Art/Rain-Home.png) là nền Home tạo bằng ImageGen. Prompt giữ giỏ rau củ trên phiến đá, lá đọng mưa và hoa màu san hô trong mockup, rồi làm sạch vùng dành cho logo và nút để Unity đặt UI lên trên.
- [Sprout-Garden-Wordmark.png](../Assets/_Garden/Art/Sprout-Garden-Wordmark.png) là logo hai dòng tạo bằng ImageGen tích hợp. Nút Bắt đầu và bánh răng Cài đặt là các điều khiển Unity riêng.

### Prompt tạo logo tiếng Anh

> Use case: logo-brand. Create a transparent title wordmark for a cozy indie Unity game called Sprout Garden. The attached original Vietnamese wordmark is a close graphical/style reference. Replace the lettering completely with exactly two stacked title-case English words, first line “Sprout”, second line “Garden”. No other text and no quote marks. Preserve the same approximate proportion and placement of the words as the provided title graphic, with a gentle optical offset, generous readable English spacing, and compact two-line composition. Keep the same thick, friendly editorial serif letterforms with clear bowls and confident curves, slightly cut-paper organic edges, warm soft ivory, restrained lightly printed paper grain, and a tiny muted sage-green two-leaf sprout at the right in a space where it cannot be mistaken for part of a character. Match the existing handcrafted leaf, tabletop-garden, rain-paper identity. Spell it exactly S-p-r-o-u-t G-a-r-d-e-n. Aim for clear legibility at a mobile UI width of 320 pixels. Approximate 2:1 landscape canvas, lettering centered and filling about 84 percent of width and 82 percent of height, with safe transparent padding. Genuine alpha behind and between all lettering. No shadow outside the lettering, no rectangular plate, no extra icons, no background texture, no border, no scene art. This is a production graphic for overlay in Unity, so isolate the title and its tiny stem cleanly.

## Prompt tạo minh họa

> Use case: illustration-story. Create a landscape 4:3 cover illustration for an original cozy 2D gardening puzzle called Vườn Mầm, with no text of any kind. A single pale wicker harvest basket full of big strawberry, carrot, blueberry, pumpkin and broccoli silhouettes sits in the central foreground on a small patch of warm terracotta earth. A gentle patchwork vegetable garden, low sage-green hills, scattered cream flowers and soft morning sunlight behind it. Premium contemporary hand-painted gouache storybook art, velvety visible paper-grain texture, bold simplified readable shapes, rounded forms with shaded depth and just a little joyful motion in the leaves. Warm ivory sky, dark pine green leaf accents, maize yellow and apricot. Clear basket silhouette, quiet corners, composition safely inside the middle 85% of the canvas. Beautiful cohesive illustration, full bleed landscape, no lettering, UI, border, symbols or watermarks.

## Prompt tạo atlas nguyên mẫu

> Use case: stylized-concept. Transparent sprite atlas for an original cozy gardening puzzle. Make exactly eight separate small game icons on a truly transparent canvas, arranged in a strictly regular landscape 4-column by 2-row grid of equal-sized square cells, each object centered independently within its cell. Row 1 left to right: one large red strawberry with leaves, one orange carrot diagonally pointing lower-left, one red-cap cream-stem woodland mushroom, one purple bunch of grapes. Row 2 left to right: three blue blueberries as one icon, one yellow corn cob partially wrapped in pale husks, one dark green broccoli head, one wide orange pumpkin with a bent stem. Keep clear margins of at least 18 percent of each cell around every object, no overlap or floating marks between cells. Bold silhouette, rich saturated produce colors, soft hand-painted gouache volume and subtle paper grain, strong dark edges, contemporary cozy storybook look readable at 48 pixels. Exactly those eight objects, evenly sized, no lettering or labels, no grid lines, no tile squares, no shadows outside the objects, no watermark. Alpha transparency in all margins and corners.

## Font và giao diện

- Tiêu đề dùng Fraunces, trích instance tĩnh từ font biến thiên. [Mã nguồn font](https://github.com/undercasetype/Fraunces) · [SIL Open Font License](../Assets/_Garden/Art/Fonts/Fraunces-OFL.txt)
- Giao diện dùng Be Vietnam Pro Medium. [Mã nguồn font](https://github.com/bettergui/BeVietnamPro) · [SIL Open Font License](../Assets/_Garden/Art/Fonts/Be-Vietnam-Pro-OFL.txt)
- Nút, khe khay, panel và viền ảnh dùng chung sprite bo góc 9-slice do project tạo.
