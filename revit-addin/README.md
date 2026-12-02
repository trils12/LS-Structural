# HtStructural.Addin — recovered source (V9.10a / 2.8.8)

Source C# thu hồi từ `HtStructural.Addin.dll` (.NET Reactor NecroBit), dựng lại thành project build được.

## Cấu trúc

```
HtStructural.sln                     # solution (mở bằng Visual Studio / Rider)
build/                               # pipeline build + đóng gói (ModularPipelines, template Nice3point)
installer/                           # trình tạo MSI (WixSharp), nhận installer.manifest.json từ build/
source/
  HtStructural.Addin/
    HtStructural.Addin.csproj        # Nice3Point SDK, multi-config Revit 2025-2027
    LSTool.addin                     # manifest Revit, được copy ra gốc thư mục publish
    EmbeddedResources/               # file đọc qua GetManifestResourceStream; tên file = tên resource
    lib/                             # CSiAPIv1, PdfSharp (bên thứ ba, IL-only)
    HtStructural/Addin/...           # mã nguồn .cs/.xaml theo namespace
docs/type-rename-map.json            # ánh xạ tên obfuscate → tên mới
```

## Build

Cần: .NET SDK 10 (net8 + net10), Revit 2025/2026/2027 đã cài (lấy Advance Steel DLL + API theo bản).

```bash
# chọn 1 trong: Release.R25 (Revit 2025, net8) | Release.R26 / Release.R27 (net10)
dotnet build HtStructural.sln -c Release.R26
```

| Config | Revit | TFM |
|--------|-------|-----|
| `Release.R25` | 2025 | net8  |
| `Release.R26` | 2026 | net10 |
| `Release.R27` | 2027 | net10 |

> Revit 2026+ chạy runtime **.NET 10** nên R26/R27 ép TFM `net10.0-windows`.
> Revit 2022-2024 (.NET Framework 4.8) không hỗ trợ: source dùng tính năng .NET 6+ (interpolated-string handler ×7334).

## Đóng gói installer (MSI)

```bash
cd build
dotnet run                                  # chỉ compile mọi config Release.R*
dotnet run -- pack                          # clean + compile + tạo MSI (LSTool.dll để trần) vào output/
dotnet run -- pack protect                  # release: compile + .NET Reactor bảo vệ LSTool.dll + tạo MSI
dotnet run -- pack protect allow-trial      # như trên nhưng cho Reactor chưa license: bản trial, chết sau 14 ngày — chỉ smoke-test
Build__Configuration=Debug dotnet run -- pack   # MSI từ Debug.R* → output/*-Debug.msi (bỏ qua license, chỉ cho tester)
```

- Ra 2 file: `HtStructural.Addin-<version>-SingleUser.msi` (cài vào `%AppData%`) và `-MultiUser.msi` (cài cho cả máy).
  Mỗi bản Revit là một feature riêng.
- Version + UpgradeCode ở `build/appsettings.json` (mục `Build:Version`, `Installer:UpgradeCode`).
- Pipeline tự cài WiX 7 tạm thời qua `dotnet tool`.

## Bảo vệ bằng .NET Reactor

Tùy chọn `protect` chạy .NET Reactor trên **`LSTool.dll`** (assembly duy nhất build từ source trong repo, ~65MB → ~160MB sau NecroBit) cho từng config Release.R25/R26/R27, rồi ghi đè bản đã bảo vệ vào thư mục `publish` mà installer đóng gói. Cấu hình ở mục `Protect` trong `build/appsettings.json`.

- **Chỉ `LSTool.dll`.** Các DLL khác để trần: `HtStructural.Acad.dll` là companion dựng sẵn copy từ runtime assets (không build ở đây, cần AutoCAD API mới resolve được); phần còn lại (Newtonsoft, PdfSharp, SQLite, WebView2, HandyControl, Microsoft.Extensions, System.\*) là thư viện bên thứ ba công khai.
- **Switch:** bật gần hết (obfuscation, string encryption, control flow, hide calls, NecroBit, anti-tamper, anti-debug, virtualization, anti-strongname, suppress ildasm). Tắt `resourceencryption` (NecroBit + anti-tamper phá lookup resource WPF `pack://` và `GetManifestResourceStream`) và `obfuscate_public_types` (Revit tìm ribbon command + entry point theo tên, addin load companion theo tên).
- **Cần license.** Reactor chưa license sẽ dừng với exit 101; thêm `allow-trial` để chạy bản demo (đóng dấu kill-switch 14 ngày) — chỉ dùng kiểm thử, **tuyệt đối không phát hành**.
- **Yêu cầu máy build:** biến môi trường `DOTNET_REACTOR` (hoặc `DOTNETREACTORROOT`) trỏ tới thư mục .NET Reactor; Revit 2025/2026/2027 đã cài để Reactor resolve RevitAPI/UI/AdWindows + Advance Steel (bước copy tìm đệ quy trong `Revit <năm>\`).
- **`build-logs/reactor/<version>/<config>/`** (đã gitignore): giữ `reactor.log` và file `.nrmap` để dịch ngược stack trace đã obfuscate. **Không ship, không commit** — đó là bản đồ ngược của obfuscation. PDB của assembly đã bảo vệ cũng bị gỡ khỏi payload vì không còn khớp code.
- **Bắt buộc smoke-test trong Revit** sau khi bảo vệ: renaming vẫn đụng type/member non-public, mà code thu hồi có thể load một internal type theo tên ở chỗ Reactor đã đổi.

## Debug

- `Debug.R25/R26/R27`: bypass license (nút ribbon luôn enable) qua `#if DEBUG`; build xong tự deploy vào
  `%AppData%\Autodesk\Revit\Addins\<năm>` và mở Revit.
- Build tự copy runtime assets (Data/Family/Resources/Tools + HandyControl/Microsoft.Extensions/PdfSharp/Acad/config)
  từ bản đã cài `%AppData%\HtStructural\2026` ra cạnh DLL và vào thư mục publish (property `HtRuntimeAssets` để đổi nguồn).
  Không có thư mục này thì installer thiếu các file dữ liệu.

## Phụ thuộc runtime

- RevitAPI/UI/AdWindows: NuGet Nice3Point theo `$(RevitVersion)`.
- Advance Steel (ASObjectsMgd…): tham chiếu thẳng từ `Revit <năm>\AddIns\SteelConnections` (đúng TFM từng bản).
- NuGet: Newtonsoft.Json, Microsoft.Data.Sqlite, SQLitePCLRaw, WebView2, System.Management, Polyfill.

## Đổi tên từ bản obfuscate

`docs/type-rename-map.json`: ánh xạ 3.838 type bị .NET Reactor đổi tên → namespace + tên mới, dùng để đối chiếu với DLL gốc.

- `nameSource: baml-logicalname` — tên gốc thật, lấy từ `LogicalName` của BAML trong csproj cũ (354 window/control XAML).
- `nameSource: context` — tên đặt lại theo nội dung code (interface, attribute, chuỗi, nơi dùng), không phải tên gốc.
- `namespaceSource: reference-graph` — namespace suy ra từ đồ thị tham chiếu; `unresolved` → `HtStructural.Addin.Unsorted`.

Tên method/field/property bên trong class vẫn còn obfuscate. BAML giờ đặt theo đường dẫn file
(`htstructural/addin/features/...`), không còn giữ `LogicalName` gốc (`features/...`).
