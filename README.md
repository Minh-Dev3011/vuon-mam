# Vườn Mầm

Demo Unity 2D cho bài test Intern Tech Art. Người chơi thu hoạch rau củ và trái cây bằng cách gom ba tile giống nhau vào khay. Mục tiêu của demo là thể hiện phong cách hình ảnh nhất quán và phản hồi rõ khi chạm tile, bay vào khay, ghép bộ ba và kết thúc ván.

## Mở dự án

1. Mở thư mục dự án bằng Unity Hub với Unity **6000.6.8f1**. Project đã có URP với 2D Renderer.
2. Mở [scene Main](Assets/Scenes/Main.unity), chọn 9:16 trong Game View rồi bấm **Play** trong Unity.
3. Trong demo, bấm **Bắt đầu** và chạm hoặc click vào tile sáng. Ba tile cùng loại trong khay tạo một lượt ghép. Bấm **Cài đặt** để điều chỉnh âm thanh.

Demo dùng chuột và cảm ứng qua Unity Input System. Scene đã có đầy đủ tham chiếu cho gameplay, UI, ảnh, chuyển động và âm thanh.

## Phạm vi demo

| Màn hình | Yêu cầu |
| --- | --- |
| Home | Nút **Play** mở Game và nút **Settings**. |
| Game | Một level với 24 tile thuộc 8 loại, 2 lớp, khay 7 ô và nút **Settings**. Tile bị che hiển thị tối hơn và khóa thao tác. |
| Result | Dùng chung cho thắng và thua. Hiển thị tiêu đề tương ứng, **Replay** tạo ván mới và **Home** về màn hình chính. |
| Settings | Popup dùng từ Home và Game, có bật/tắt **Sound**, **Music** và nút **Đóng**. |

**Hướng hình ảnh.** Khu vườn ấm với nền kem, khay gỗ và các icon rau củ có silhouette khác nhau. Giao diện dùng chung kiểu bo góc, bảng màu và chất liệu. Khi match, hạt màu văng từ khay lúc bộ ba thu nhỏ. Minh họa, sprite, font và giấy phép được ghi trong [tài liệu hình ảnh](Docs/Art.md). Nhạc nền và bảy hiệu ứng âm thanh được tổng hợp riêng cho demo.

**Luật xử lý.** Tile hợp lệ bay vào khay và xếp cạnh tile cùng loại. Đủ ba thì xóa bộ ba và dồn khay. Xử lý match trước khi kiểm tra khay đầy. Thắng khi bàn đã sạch và khay đã xử lý xong bộ cuối. Thua khi khay còn đủ bảy tile sau khi kiểm tra match.

## Kế hoạch 7 ngày

Tính từ ngày nhận đề. Mỗi ngày có một mốc kiểm tra để biết khi nào có thể chuyển bước.

| Ngày | Việc cần làm | Mốc kiểm tra |
| --- | --- | --- |
| 1 | Tạo project và scene Main. Chốt chủ đề, sơ đồ level và wireframe Home, Game, Result, Settings. | Mở được project. Wireframe đặt vừa bàn và khay 7 ô ở 9:16. |
| 2 | Dựng prefab tile và khay bằng placeholder. Nhập level. Xử lý lớp che, chọn tile, gom nhóm, match, dồn khay, thắng và thua. | Chạy được cả ba kịch bản level bên dưới bằng placeholder. |
| 3 | Nối Home → Game → Result, Replay và Home. Dùng chung popup Settings. Nối Sound và Music vào hai nhóm âm lượng. | Đi hết flow thắng và thua. Replay đặt lại bàn và khay. Popup chặn thao tác vào bàn khi đang mở. |
| 4 | Hoàn thiện 8 icon, tile hai trạng thái, khay, nền, nút và panel. Thay placeholder và căn lại bố cục. | Nhận ra từng loại tile khi thu nhỏ. Phân biệt được tile mở và tile bị che. |
| 5 | Làm phản hồi nhấn nút, mở/đóng popup, chuyển màn hình, chọn tile, bay vào khay, xóa bộ ba và dồn khay. Thêm VFX match và kết quả. | Người xem theo dõi được tile từ bàn đến khay. Hiệu ứng match kết thúc trước khi chuyển Result. |
| 6 | Gắn SFX cho nút, mở/đóng popup, chọn tile, match, thắng và thua. Cân âm lượng. Test bấm nhanh, mở Settings giữa ván và Replay nhiều lần. | Các toggle tác động đúng lên âm thanh. Không phát sinh tile trùng, kẹt thao tác hay lỗi Console. |
| 7 | Kiểm tra project từ bản clone sạch, rà asset và ghi hướng dẫn chạy. Quay clip rồi chuẩn bị link GitHub hoặc GitLab để nộp. | Repo mở và chạy được. Clip có Home → Game → Result thắng và cảnh mở Settings. |

## Thiết kế level

Có tám loại tile, mỗi loại xuất hiện đúng ba lần. Dùng một tile phía trên để che đúng hai tile cạnh nhau ở lớp dưới trên cùng hàng. Cột T1 che cột L1 và L2. Cột T2 che cột L3 và L4. Định danh như `R1T2` nghĩa là hàng R1, cột T2. Khi triển khai, đặt các tile trên lệch theo chiều dọc vừa đủ để người chơi thấy một phần tile dưới.

| Hàng | L1 | L2 | L3 | L4 | T1 | T2 |
| --- | --- | --- | --- | --- | --- | --- |
| R1 | B | G | H | C | A | A |
| R2 | B | C | D | H | A | B |
| R3 | D | E | G | F | C | D |
| R4 | E | F | G | H | E | F |

| Ký hiệu | A | B | C | D | E | F | G | H |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Tile | Dâu | Cà rốt | Nấm | Nho | Việt quất | Bắp | Súp lơ | Bí đỏ |

### Kiểm thử level

- **Thắng.** Chọn theo từng bộ từ trái sang phải. A `R1T1 R1T2 R2T1`, B `R2T2 R1L1 R2L1`, C `R3T1 R1L4 R2L2`, D `R3T2 R2L3 R3L1`, E `R4T1 R3L2 R4L1`, F `R4T2 R3L4 R4L2`, G `R1L2 R3L3 R4L3`, H `R1L3 R2L4 R4L4`. Bàn và khay rỗng sau bộ cuối.
- **Thua.** Chọn `R1T1 R2T2 R3T1 R3T2 R4T1 R4T2 R1L2`. Khay có bảy loại khác nhau và chuyển sang Result thua.
- **Match ở ô thứ 7.** Chọn `R1T1 R2T2 R3T1 R3T2 R4T1 R1T2 R2T1`. Ba tile A được gom rồi xóa. Khay còn bốn tile B, C, D, E và ván tiếp tục.
- **Tile bị che.** Đầu ván chạm `R1L2`. Tile và khay giữ nguyên. Chọn `R1T1` để mở `R1L1` và `R1L2`.

## Cấu trúc và kiểm thử

- `Assets/Scenes/Main.unity` chứa Canvas và ba màn hình. Các phần tử UI có thể chỉnh trực tiếp trong Unity.
- `Assets/_Garden/Data/Harvest.asset` lưu bốn hàng của level. `GardenRound` xử lý luật và trạng thái khay. `GardenGame` điều phối input, UI và animation.
- `Assets/_Garden/Prefabs/CropTile.prefab` dùng chung cho cả tám loại tile. `Art` và `Audio` chứa asset nguồn tương ứng.
- Chạy bài kiểm tra tích hợp bằng Unity Editor ở chế độ batch. Bài kiểm tra mở scene đã lưu, dùng raycast UI, chạy thắng và thua, kiểm tra Replay, Settings, VFX và số lần phát từng hiệu ứng âm thanh. Editor trả mã thoát khác 0 nếu một kiểm tra thất bại.

```powershell
& $editorPath -batchmode -nographics -projectPath (Get-Location).Path `
  -executeMethod VuonMam.Editor.GardenPlayCheck.RunExisting -logFile "$env:TEMP/VuonMam-check.log"
```

`$editorPath` là đường dẫn tới `Unity.exe` phiên bản 6000.6.8f1. Chạy lệnh từ thư mục gốc của project.

## Tiêu chí bản nộp

- Project trên GitHub hoặc GitLab mở được từ bản clone sạch. Repository giữ `Assets`, `Packages` và `ProjectSettings` cùng các file `.meta`.
- Clip quay liên tục từ Home, mở và đóng Settings, chơi đến Result thắng.
