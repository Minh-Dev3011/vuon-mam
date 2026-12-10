# Sprout Garden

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

**Hướng hình ảnh.** Home và Game cùng dùng chủ đề Vườn sau mưa. Home có logo chữ, giỏ thu hoạch trên nền minh họa toàn màn hình, nút Bắt đầu và bánh răng Cài đặt. Trong Game, tile giấy màu ngà nổi trên nền xanh teal, bên dưới là khay xanh bạc hà. Khi match, hạt màu văng từ khay lúc bộ ba thu nhỏ. Minh họa, sprite, font và giấy phép được ghi trong [tài liệu hình ảnh](Docs/Art.md). Nhạc nền và bảy hiệu ứng âm thanh được tổng hợp riêng cho demo.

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

Có tám loại tile, mỗi loại xuất hiện ba lần. Lớp trên có 16 tile xếp sát thành ba cụm, cụm giữa thấp hơn hai bên. Tám tile lớp dưới đặt lệch để lộ một phần icon. Một tile ở lớp dưới chỉ sáng và nhận thao tác khi mọi tile lớp trên đang che nó đã được lấy.

### Kiểm thử level

Dùng số ID trên tên đối tượng `Tile NN` trong Hierarchy khi chạy Play Mode. Các chuỗi này cũng có trong [bài kiểm tra level](Assets/_Garden/Editor/GardenChecks.cs).

- **Thắng.** Chọn `08 10 14 09 13 00 15 19 03 12 22 02 11 18 01 16 20 05 17 21 04 23 06 07`. Bàn và khay rỗng sau bộ cuối.
- **Thua.** Chọn `08 09 15 11 16 12 17`. Khay có bảy loại khác nhau và chuyển sang Result thua.
- **Match ở ô thứ 7.** Chọn `08 09 15 11 16 10 14`. Ba tile dâu biến mất, khay còn bốn loại và ván tiếp tục.
- **Tile bị che.** Đầu ván, tile `01` bị khóa. Lấy `09 10 11 12` để mở khóa.

## Cấu trúc và kiểm thử

- `Assets/Scenes/Main.unity` chứa Canvas và ba màn hình. Các phần tử UI có thể chỉnh trực tiếp trong Unity.
- `Assets/_Garden/Data/Harvest.asset` lưu loại, vị trí và lớp của từng tile. `GardenRound` xử lý luật và trạng thái khay. `GardenGame` điều phối input, UI và animation.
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
