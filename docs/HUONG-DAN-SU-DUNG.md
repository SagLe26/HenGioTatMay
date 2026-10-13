# Hướng dẫn sử dụng – Hẹn giờ tắt máy

Ứng dụng giúp máy tính **tự tắt (hoặc khởi động lại, ngủ, khóa…) sau một khoảng thời gian hoặc vào một giờ nhất định**, và **báo trước 5 phút** để bạn kịp lưu công việc.

> Bản Việt hóa by SangLe của phần mềm mã nguồn mở *Shutdown Timer Classic* (tác giả gốc Lukas Langrock, giấy phép MIT), có bổ sung tính năng cảnh báo trước khi hết giờ.

---

## 1. Cài đặt và gỡ cài đặt

**Yêu cầu:** Windows 10 hoặc Windows 11. Không cần cài thêm gì (ứng dụng dùng .NET Framework 4.8, có sẵn trong Windows).

**Cài đặt:**
1. Bấm đúp vào file **`CaiDat-HenGioTatMay.exe`**.
2. Windows hỏi *"Do you want to allow this app to make changes to your device?"* → bấm **Yes** (cần quyền quản trị vì ứng dụng được cài vào `C:\Program Files`).
3. Bấm **Cài đặt**. Xong!

Sau khi cài:
- Ứng dụng nằm ở `C:\Program Files\HenGioTatMay`.
- Có biểu tượng **"Hẹn giờ tắt máy"** ngoài màn hình **Desktop** và trong **Start Menu**.

**Lần đầu chạy file cài đặt, Windows có thể hiện màn hình xanh "Windows protected your PC" (SmartScreen).** Điều này là bình thường vì ứng dụng không có chữ ký số của công ty. Bấm **More info** → **Run anyway**.

**Cập nhật lên bản mới:** chạy file cài đặt mới, nút sẽ đổi thành **Cập nhật**. Cài đặt bạn đã chọn trong ứng dụng được giữ nguyên.

**Gỡ cài đặt:** *Settings → Apps → Installed apps* (Windows 11) hoặc *Settings → Apps → Apps & features* (Windows 10) → tìm **"Hẹn giờ tắt máy"** → **Uninstall**. Có thể chọn xóa luôn hoặc giữ lại các cài đặt cá nhân.

---

## 2. Bắt đầu nhanh (3 bước)

![Cửa sổ chính](anh/1-cua-so-chinh.png)

1. **Hành động:** chọn **Tắt máy** (hoặc hành động khác).
2. **Khi nào thực hiện?**
   - *Sau một khoảng thời gian* → nhập số **Giờ / Phút / Giây**. Ví dụ `1 giờ 30 phút` = máy tắt sau 1 tiếng rưỡi nữa.
   - *Vào lúc (giờ cụ thể trong ngày)* → nhập giờ theo đồng hồ 24 giờ. Ví dụ `23 giờ 0 phút` = máy tắt lúc 11 giờ đêm. Nếu giờ đó đã qua trong hôm nay, ứng dụng tự hiểu là ngày mai.
3. Bấm **Bắt đầu**.

Xong! Một cửa sổ đếm ngược sẽ hiện lên. **Còn 5 phút**, ứng dụng sẽ hiện hộp cảnh báo đỏ kèm âm thanh.

> 💡 Rê chuột lên bất kỳ lựa chọn nào trong cửa sổ chính để xem giải thích chi tiết.

---

## 3. Giải thích từng chức năng

### 3.1. Cửa sổ chính

| Mục | Ý nghĩa |
|---|---|
| **Hành động** | Việc máy sẽ làm khi hết giờ (xem bảng 3.2). |
| **Nhẹ nhàng (không ép đóng ứng dụng)** | *Không tích (mặc định):* ứng dụng nào không chịu đóng sẽ bị ép đóng → máy chắc chắn tắt, nhưng **công việc chưa lưu sẽ mất**. *Có tích:* Windows chờ các ứng dụng tự đóng → an toàn hơn, nhưng máy **có thể không tắt** nếu một ứng dụng đang hỏi "Bạn có muốn lưu không?". Chỉ áp dụng cho Tắt máy / Khởi động lại / Đăng xuất. |
| **Không cho máy tự ngủ trong lúc chờ** | Nên để **bật**. Nếu máy tự ngủ trước khi hết giờ thì bộ hẹn giờ sẽ không chạy được. |
| **Chạy ẩn dưới khay hệ thống** | Không hiện cửa sổ đếm ngược, chỉ hiện biểu tượng nhỏ ở **góc phải thanh Taskbar** (cạnh đồng hồ; có thể nằm trong mũi tên `^`). |
| **⚙ (bánh răng)** | Mở phần **Cài đặt**. |
| **Bắt đầu** | Bắt đầu đếm ngược. |

### 3.2. Các hành động

| Hành động | Máy sẽ làm gì |
|---|---|
| **Tắt máy** | Tắt hẳn máy tính. |
| **Khởi động lại** | Tắt rồi tự bật lại. |
| **Ngủ đông** | Lưu toàn bộ trạng thái vào ổ cứng rồi tắt; lần bật sau mọi cửa sổ vẫn còn nguyên. *(Một số máy tắt sẵn chế độ này – khi đó hãy chọn hành động khác.)* |
| **Ngủ (Sleep)** | Máy tạm nghỉ, tốn rất ít điện, bật lại rất nhanh. |
| **Đăng xuất** | Thoát khỏi tài khoản Windows hiện tại (máy vẫn bật). |
| **Khóa máy** | Về màn hình khóa, cần mật khẩu/PIN để vào lại. |
| **Lệnh tùy chỉnh** | Chạy một chương trình hay lệnh do bạn nhập (dành cho người rành máy tính). |

### 3.3. Cửa sổ đếm ngược

![Cửa sổ đếm ngược](anh/2-dem-nguoc.png)

Màu nền cho biết thời gian còn lại:

| Màu | Thời gian còn lại |
|---|---|
| 🟩 Xanh lá | từ 30 phút trở lên |
| 🟧 Cam | 10 – 30 phút |
| 🟥 Đỏ cam | 1 – 10 phút |
| 🟥⬛ Nhấp nháy đỏ/đen | dưới 1 phút |

**Bấm chuột phải** vào cửa sổ đếm ngược (hoặc vào biểu tượng ở khay hệ thống) để mở menu:

| Mục menu | Tác dụng |
|---|---|
| **Tạm dừng / Tiếp tục** | Dừng đồng hồ lại; bấm lần nữa để chạy tiếp. |
| **Hoãn thêm 10 phút** | Cộng thêm thời gian (số phút chỉnh được trong Cài đặt). |
| **Hủy hẹn giờ và thoát** | Hủy hoàn toàn, máy sẽ **không** tắt. |
| **Đếm lại từ đầu** | Quay đồng hồ về thời gian ban đầu. |
| **Khởi động lại ứng dụng** | Đóng và mở lại ứng dụng (hẹn giờ hiện tại bị hủy). |
| **Ẩn xuống khay hệ thống / Hiện cửa sổ đếm ngược** | Ẩn hoặc hiện lại cửa sổ đếm ngược. |
| *(ô hiển thị giờ)* | Thời gian còn lại. |
| **Đặt thời gian đếm ngược mới** | Nhập thời gian mới, ví dụ `1:30` (1 giờ 30 phút) hoặc `0:45:00` (45 phút). |

> ⚠️ **Bấm dấu X đóng cửa sổ đếm ngược = hủy hẹn giờ** (ứng dụng sẽ hỏi lại cho chắc).

### 3.4. ⭐ Cảnh báo trước khi hết giờ (tính năng mới)

![Hộp cảnh báo](anh/3-canh-bao.png)

Khi thời gian còn lại chạm **5 phút** (chỉnh được), ứng dụng sẽ:

- hiện **hộp cảnh báo màu đỏ nổi trên mọi cửa sổ**, có đồng hồ đếm ngược chạy trực tiếp;
- hiện **thông báo của Windows** ở góc màn hình;
- phát **âm thanh** cảnh báo.

Hộp cảnh báo **không giành bàn phím** – nếu bạn đang gõ dở, chữ vẫn vào đúng chỗ đang gõ. Trong hộp có 3 nút:

| Nút | Tác dụng |
|---|---|
| **Đã hiểu** | Đóng hộp cảnh báo, máy vẫn tắt đúng giờ. |
| **Hoãn thêm 10 phút** | Cộng thêm thời gian. Khi lại còn 5 phút, cảnh báo sẽ hiện lần nữa. |
| **Hủy hẹn giờ** | Hủy hoàn toàn, máy không tắt. |

Ghi chú:
- Cảnh báo hoạt động **cả khi chạy ẩn** dưới khay hệ thống, và **cả khi bạn đã tắt các thông báo khác**.
- Nếu bạn đặt hẹn giờ **ngắn hơn** mốc cảnh báo (ví dụ hẹn 3 phút trong khi cảnh báo trước 5 phút), cảnh báo sẽ **không** hiện – vì bạn vừa mới đặt nên đã biết rồi. (Riêng hẹn giờ tự động khi mở máy thì cảnh báo **luôn** hiện.)
- Nếu bộ hẹn giờ được khóa bằng mật khẩu, nút *Hoãn* và *Hủy* sẽ hỏi mật khẩu trước.
- Khi đang chơi game toàn màn hình, hộp cảnh báo có thể bị game che, nhưng **âm thanh** và **thông báo Windows** vẫn có.

### 3.5. Cài đặt (nút ⚙)

**Tab "Chung"**
- **Giá trị mặc định của hẹn giờ:** những gì cửa sổ chính tự điền sẵn khi mở.
  - *Nhớ lựa chọn lần trước*: tự nhớ lần dùng gần nhất.
  - Hoặc bỏ tích để tự chọn giá trị mặc định cố định ở bên dưới.
- **Hoạt động của ứng dụng:** nhớ vị trí các cửa sổ; cho phép mở nhiều bộ hẹn giờ cùng lúc.
- **Màu biểu tượng:** màu biểu tượng ở khay hệ thống (Tự động / Sáng / Tối).
- **Khôi phục mặc định:** đưa mọi cài đặt về như ban đầu.

**Tab "Cảnh báo"** *(mới)*

![Cài đặt cảnh báo](anh/4-cai-dat-canh-bao.png)

- **Bật cảnh báo trước khi hết giờ** – bật/tắt tính năng cảnh báo.
- **Cảnh báo trước:** bao nhiêu phút (1–120, mặc định **5**).
- **Phát âm thanh khi cảnh báo.**
- **Mỗi lần hoãn thêm:** số phút cộng thêm khi bấm *Hoãn* (mặc định **10**).
- **Tự hẹn giờ mỗi khi mở máy** *(mới ở v1.3.4)*: tích ô *Ngày nào cũng tự tắt máy theo giờ* và chọn giờ (ví dụ 23:30). Từ đó, mỗi lần đăng nhập Windows, ứng dụng tự chạy ngầm dưới khay hệ thống và đếm tới giờ đó, **vẫn có cảnh báo trước** như bình thường. Bỏ tích là tắt. Nếu mở máy khi đã qua giờ hẹn, ứng dụng hẹn sang ngày hôm sau.

**Tab "Nâng cao"**
- **Cách ép đóng ứng dụng** *(khi không chọn "Nhẹ nhàng")*: `EWX_FORCE` ép đóng tất cả ứng dụng; `EWX_FORCEIFHUNG` chỉ ép đóng ứng dụng bị treo. Không rõ thì để mặc định.
- **Cửa sổ đếm ngược:** không luôn nổi trên cùng; tắt hiệu ứng đổi màu (khi đó có thể chọn màu nền cố định hoặc nền trong suốt); tắt thông báo và hộp xác nhận; chữ đồng hồ to theo cỡ cửa sổ; ẩn biểu tượng khay (**không khuyến khích** – khi chạy ẩn bạn sẽ không điều khiển được ứng dụng).
- **Bảo vệ bằng mật khẩu:** mỗi lần bấm *Bắt đầu* sẽ hỏi đặt mật khẩu; ai muốn hủy/đổi/hoãn hẹn giờ phải nhập đúng mật khẩu. Hữu ích khi hẹn giờ tắt máy cho con.
- **Tùy chọn cho nhà phát triển:** lưu nhật ký hoạt động, mở thư mục dữ liệu.

**Tab "Giới thiệu"** – thông tin bản quyền, nút *Tạo file log* khi cần tìm lỗi.

---

## 4. Một vài tình huống thường gặp

**Xem phim trước khi ngủ, muốn máy tự tắt sau 1 tiếng:**
Tắt máy → *Sau một khoảng thời gian* → 1 giờ 0 phút → Bắt đầu → chuột phải → *Ẩn xuống khay hệ thống* cho đỡ vướng.

**Đang tải file, muốn máy tắt lúc 2 giờ sáng:**
Tắt máy → *Vào lúc* → 2 giờ 0 phút → để **bật** "Không cho máy tự ngủ trong lúc chờ" → Bắt đầu.

**Hẹn giờ tắt máy cho con:**
Bật *Cài đặt → Nâng cao → Bảo vệ bằng mật khẩu*, rồi hẹn giờ như bình thường và đặt mật khẩu.

**Ngày nào cũng muốn máy tự tắt lúc 23:30:**
*Cài đặt → Cảnh báo →* tích *Ngày nào cũng tự tắt máy theo giờ* → chọn 23 : 30 → đóng Cài đặt. Hôm nào muốn thức khuya thì bấm *Hủy* hoặc *Hoãn* trên hộp cảnh báo (hoặc chuột phải biểu tượng ở khay hệ thống).

**Đang làm dở thì hộp cảnh báo hiện lên:**
Bấm **Hoãn thêm 10 phút** (bấm nhiều lần nếu cần) hoặc **Hủy hẹn giờ**.

---

## 5. Lưu ý quan trọng

- **Ứng dụng phải chạy thì hẹn giờ mới có tác dụng.** Nếu bạn tắt ứng dụng, khởi động lại máy, hoặc tắt nó bằng Task Manager thì hẹn giờ bị hủy.
- Với hành động *Tắt máy / Khởi động lại* (không chọn "Nhẹ nhàng"), **công việc chưa lưu sẽ bị mất** – hãy lưu khi thấy cảnh báo.
- Nếu không thấy thông báo dạng bong bóng của Windows, có thể chế độ *Focus assist / Do not disturb* đang bật. **Hộp cảnh báo đỏ vẫn hiện bình thường.**
- Cài đặt được lưu ở: `%AppData%\Shutdown Timer Classic\settings.json` (dán đường dẫn này vào thanh địa chỉ của File Explorer để mở).

---

## 6. (Nâng cao) Hẹn giờ bằng lối tắt / dòng lệnh

Có thể tạo lối tắt bấm một phát là hẹn giờ luôn. Chuột phải lối tắt → *Properties* → ô **Target**, thêm tham số sau đường dẫn exe:

| Tham số | Ý nghĩa |
|---|---|
| `/SetMode Launch` | Bắt đầu đếm ngược ngay, không hiện cửa sổ chính. (`Prefill` = chỉ điền sẵn; `Lock` = điền sẵn và khóa không cho sửa; `ForcedLaunch` = chạy ngay và không cho hủy) |
| `/SetAction Shutdown` | Hành động: `Shutdown`, `Restart`, `Hibernate`, `Sleep`, `Logout`, `Lock`, `"Custom Command"` (tên tiếng Anh). |
| `/SetTime 1:30` | Thời gian: số giây, `giờ:phút` hoặc `giờ:phút:giây`. |
| `/TargetTimeOfDay` | Hiểu `/SetTime` là giờ trong ngày thay vì khoảng thời gian. |
| `/Background` | Chạy ẩn dưới khay hệ thống. |
| `/Graceful` | Tắt "nhẹ nhàng". |
| `/AllowSleep` | Cho phép máy tự ngủ trong lúc chờ. |
| `/SetPassword abc` | Khóa bằng mật khẩu `abc`. |
| `/SetCommand "..."` | Lệnh chạy khi dùng hành động `"Custom Command"`. |
| `/NoSettings` | Không đọc/ghi file cài đặt. |

Ví dụ – tắt máy lúc 23:00, chạy ẩn:

```
"C:\Program Files\HenGioTatMay\HenGioTatMay.exe" /SetMode Launch /SetAction Shutdown /SetTime 23:00 /TargetTimeOfDay /Background
```

---

## 7. Build lại từ mã nguồn (nếu cần sửa ứng dụng)

Cần cài **.NET SDK** (bản 8 trở lên, miễn phí). Mở PowerShell tại thư mục gốc của dự án và chạy:

```
.\build-installer.ps1
```

File cài đặt được tạo ra ở `dist\CaiDat-HenGioTatMay.exe`.
