# Hẹn giờ tắt máy

Ứng dụng Windows giúp máy tính **tự tắt, khởi động lại, ngủ, khóa…** sau một khoảng thời gian hoặc vào một giờ nhất định, và **cảnh báo trước 5 phút** để bạn kịp lưu công việc.

Bản Việt hóa **by SangLe** dựa trên [Shutdown Timer Classic](https://github.com/lukaslangrock/ShutdownTimerClassic) của Lukas Langrock (giấy phép MIT).

![Cửa sổ chính](docs/anh/1-cua-so-chinh.png) ![Hộp cảnh báo](docs/anh/3-canh-bao.png)

## Tải về và cài đặt

1. Vào mục **[Releases](../../releases)** và tải file **`CaiDat-HenGioTatMay.exe`**.
2. Bấm đúp vào file đã tải → bấm **Yes** khi Windows hỏi quyền → bấm **Cài đặt**.
3. Mở ứng dụng bằng biểu tượng **"Hẹn giờ tắt máy"** ngoài Desktop.

Gỡ cài đặt: *Settings → Apps → "Hẹn giờ tắt máy" → Uninstall*.

Yêu cầu: Windows 10 hoặc Windows 11 (không cần cài thêm gì).

📖 **[Hướng dẫn sử dụng chi tiết](docs/HUONG-DAN-SU-DUNG.md)**

## Có gì khác so với bản gốc

- Toàn bộ giao diện bằng **tiếng Việt**, có giải thích khi rê chuột lên các lựa chọn.
- **Cảnh báo trước khi hết giờ** (mặc định 5 phút, chỉnh được): hộp cảnh báo nổi trên mọi cửa sổ, có âm thanh và thông báo Windows, với các nút *Đã hiểu / Hoãn thêm 10 phút / Hủy hẹn giờ*. Hoạt động cả khi ứng dụng chạy ẩn.
- Thêm mục **"Hoãn thêm"** trong menu chuột phải và tab **"Cảnh báo"** trong Cài đặt.
- **Bộ cài đặt một file**: cài vào `Program Files`, tạo lối tắt Desktop + Start Menu, gỡ được trong Settings → Apps.
- Build bằng **.NET SDK** miễn phí, không cần Visual Studio.

## Build từ mã nguồn

Cần [.NET SDK](https://dotnet.microsoft.com/download) 8 trở lên:

```powershell
.\build-installer.ps1
```

Kết quả: `dist\CaiDat-HenGioTatMay.exe`.

| Thư mục | Nội dung |
|---|---|
| `src/ShutdownTimer` | Mã nguồn ứng dụng (C#, WinForms, .NET Framework 4.8) |
| `src/Installer` | Bộ cài đặt / gỡ cài đặt |
| `docs` | Hướng dẫn sử dụng, ảnh chụp màn hình, README gốc (tiếng Anh) |

## Giấy phép

[MIT](LICENSE). Ứng dụng gốc © Lukas Langrock. Biểu tượng từ [Font Awesome](https://fontawesome.com/license/free) (CC BY 4.0).
