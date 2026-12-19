# v1.13.0 安全更新 / Security update

2026-12-19 · WinUI x86, x64, ARM64 · MyGo x64, ARM64

## 安装与核对

1. 退出程序，包括托盘中的实例。两版分别安装相应架构的新安装包。便携版解压到新目录，更新快捷方式，核对“关于”中的版本。每份旧安装或便携副本均需升级。旧版本用户统一升级到 v1.13.0。
2. 在 WinUI“关于”或 MyGo“设置与关于”点击“打开 Windows 更新”，检查更新并安装适用于本机的安全更新。按 Windows 提示重启，再检查一次。企业设备遵循所在组织的更新策略。
3. 使用 WSL 的设备在“WSL 管理”选择“更新 WSL”，或运行 `wsl --update`。用 `wsl --version` 核对版本。微软列出的 CVE-2026-105730 修复版本为 3.0.5。各发行版的软件包需在该发行版内更新。
4. 用 `winver` 和 Windows 更新历史核对系统内部版本。下表列出 12 月更新示例。系统版本、服务通道、LTSC 或 ESU 资格决定适用性。Windows 更新会选择匹配的累积更新。

| System | December security release | Later December servicing references |
|---|---|---|
| Windows 10 1809 LTSC | KB5134640 | KB5143582 |
| Windows 10 21H2 LTSC / 22H2 ESU | KB5134642 | KB5143583 |
| Windows 11 24H2 / 25H2 / 26H2 | KB5135566 or KB5135659 depending on channel | KB5143579 or KB5143587 depending on channel |
| Windows 11 26H1 | KB5135564 | KB5143578 |

表中最后一列是针对 IIS 的 CVE-2026-105519 带外更新示例。临时 HTTP 功能使用 Kestrel，不要求安装 IIS。请按设备实际适用性检查更新。

## Application and host coverage

Exit both applications before upgrading each installed edition. Use a fresh directory for each portable copy. Confirm v1.13.0 under About. The application bundles .NET and ASP.NET Core 10.0.16. Windows Update services the OS, including Hyper-V, SMB, Windows PowerShell and the network stack. Open it from About or Settings & about. Check for applicable updates, follow any restart prompts and recheck. Update WSL separately through WSL Manager or `wsl --update`, then check `wsl --version`. The WSL fix for CVE-2026-105730 ships in 3.0.5. Update installed Linux distributions through their own package managers.

The previous five portable packages contained .NET and ASP.NET Core 8.0.31. .NET 8 support ended on 2026-11-10. This release uses .NET 10 LTS, Windows App SDK 2.7.2, SkiaSharp 4.159.0 and Community Toolkit 8.3.261208. MyGo moves to 0.11.1 and Go 1.27.5. Binary scans of both v1.12.2 Go frontends matched the same eight Go standard library advisories. Symbol matches identify code present in the binary. Exploitability depends on the actual call path and inputs.

- GO-2026-6809, GO-2026-6859, GO-2026-7037, GO-2026-7038, GO-2026-7039, GO-2026-7049, GO-2026-7051, GO-2026-7052. [Go releases](https://go.dev/doc/devel/release) · [Go vulnerability database](https://pkg.go.dev/vuln/)
- Runtime and build tool advisories include ASP.NET Core CVE-2026-133288 and NuGet CVE-2026-136567. [Microsoft .NET 10 release metadata](https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/10.0/releases.json) · [.NET support policy](https://dotnet.microsoft.com/platform/support/policy/dotnet-core)
- Windows servicing examples include Hyper-V CVE-2026-116709, TCP/IP CVE-2026-130297, Defender Firewall CVE-2026-128253 and Windows PowerShell CVE-2026-135347. [MSRC December update data](https://api.msrc.microsoft.com/cvrf/v3.0/cvrf/2026-Dec) · [Security Update Guide](https://msrc.microsoft.com/update-guide/) · [WSL 3.0.5](https://github.com/microsoft/WSL/releases/tag/3.0.5)

## 权限与兼容性 / Permissions and compatibility

启用 Guest 会改变整机 SMB 身份验证并授予 Everyone 修改权限。两版均要求确认。请选择可信隔离网络中的专用本地子目录，避开链接、联接点和磁盘根目录。移除共享后检查文件夹现有 NTFS 权限。可选 WSL 助手使用完整 EXE 路径。USB 设备功能使用 usbipd-win 安装器登记的位置。

Guest sharing changes host authentication and grants Everyone modify access. Confirm the exact dedicated local folder and review NTFS permissions after ending a share. Both editions require confirmation. Use an absolute EXE path for an optional WSL helper. USB device management uses the usbipd-win machine installation record. VS Code lookup uses standard system and per-user installation directories.

## MSRC 公告索引 / Host advisory index

以下 188 个编号用于按组件核对主机公告，不代表某台设备或本软件存在同等数量的漏洞。查看 [MSRC](https://msrc.microsoft.com/update-guide/) 中的受影响产品与修复版本，并以本机更新检查结果为准。

Scope as of 2026-12-19: October through December MSRC CVRF records with a Windows title matching the component prefixes below and an affected Windows 10 (1809, 21H2, 22H2), Windows 11 or WSL product. Deduplicated by CVE, newest month first. Server-only records and Linux distribution packages are out of scope. These host references do not establish exposure in this application. Windows HTTP components are distinct from the bundled ASP.NET Core Kestrel server.

### [2026-Dec](https://api.msrc.microsoft.com/cvrf/v3.0/cvrf/2026-Dec) · 97 CVEs

| Component | CVE IDs |
|---|---|
| Hyper-V | CVE-2026-103566, CVE-2026-116709, CVE-2026-116711, CVE-2026-116713, CVE-2026-118121, CVE-2026-118281, CVE-2026-118284, CVE-2026-119973, CVE-2026-122200, CVE-2026-122201, CVE-2026-122203, CVE-2026-122209, CVE-2026-122212, CVE-2026-122214, CVE-2026-122216, CVE-2026-122217, CVE-2026-122218, CVE-2026-122272, CVE-2026-122275, CVE-2026-122277, CVE-2026-122278, CVE-2026-122677, CVE-2026-122689, CVE-2026-122767, CVE-2026-122805, CVE-2026-122978, CVE-2026-124150, CVE-2026-125601, CVE-2026-125605, CVE-2026-125609, CVE-2026-125610, CVE-2026-125611, CVE-2026-126507, CVE-2026-126517, CVE-2026-126520, CVE-2026-127945, CVE-2026-127969, CVE-2026-128272, CVE-2026-128280, CVE-2026-128282, CVE-2026-128290, CVE-2026-129197, CVE-2026-129199, CVE-2026-134161, CVE-2026-135327, CVE-2026-144365, CVE-2026-144366, CVE-2026-144367, CVE-2026-144368, CVE-2026-144369, CVE-2026-144370, CVE-2026-144371, CVE-2026-144372, CVE-2026-145330 |
| Subsystem for Linux | CVE-2026-105730 |
| Defender Firewall | CVE-2026-128253, CVE-2026-142678 |
| SMB | CVE-2026-127961, CVE-2026-128007, CVE-2026-128175, CVE-2026-128298, CVE-2026-135318, CVE-2026-135319, CVE-2026-135323, CVE-2026-135324, CVE-2026-135325, CVE-2026-142670, CVE-2026-142725, CVE-2026-142745, CVE-2026-145290 |
| TCP/IP | CVE-2026-122293, CVE-2026-122814, CVE-2026-122965, CVE-2026-124088, CVE-2026-125501, CVE-2026-125600, CVE-2026-127956, CVE-2026-130297 |
| DHCP Client | CVE-2026-122771 |
| Network Address Translation | CVE-2026-130298 |
| Network Setup | CVE-2026-122535, CVE-2026-124103 |
| Network Diagnostics | CVE-2026-137222 |
| Network Connection Broker | CVE-2026-124083 |
| Network Connectivity Assistant | CVE-2026-125597, CVE-2026-145701 |
| HTTP | CVE-2026-122825, CVE-2026-124162, CVE-2026-142716, CVE-2026-145705 |
| WinHTTP | CVE-2026-122834, CVE-2026-145321 |
| PowerShell | CVE-2026-125558, CVE-2026-125567, CVE-2026-131682, CVE-2026-135347 |
| Task Scheduler | CVE-2026-124193 |

### [2026-Nov](https://api.msrc.microsoft.com/cvrf/v3.0/cvrf/2026-Nov) · 51 CVEs

| Component | CVE IDs |
|---|---|
| Hyper-V | CVE-2026-113753, CVE-2026-113856, CVE-2026-113860, CVE-2026-113861, CVE-2026-113864, CVE-2026-113865, CVE-2026-119385, CVE-2026-119391, CVE-2026-119826, CVE-2026-119947, CVE-2026-119955, CVE-2026-119959, CVE-2026-119960, CVE-2026-95910, CVE-2026-95913, CVE-2026-96965 |
| Subsystem for Linux | CVE-2026-119834, CVE-2026-119846, CVE-2026-88237 |
| Defender Firewall | CVE-2026-112758 |
| SMB | CVE-2026-112812, CVE-2026-112970, CVE-2026-112971, CVE-2026-112972, CVE-2026-113825, CVE-2026-119870, CVE-2026-119988, CVE-2026-122176 |
| TCP/IP | CVE-2026-113859, CVE-2026-96077, CVE-2026-96102, CVE-2026-96969 |
| DHCP Client | CVE-2026-113863, CVE-2026-118739, CVE-2026-88240, CVE-2026-96115 |
| Network Address Translation | CVE-2026-113862, CVE-2026-88212 |
| Network Connection Broker | CVE-2026-105525, CVE-2026-108406, CVE-2026-119821 |
| HTTP | CVE-2026-119992, CVE-2026-95923 |
| WinHTTP | CVE-2026-108423 |
| PowerShell | CVE-2026-124225 |
| Task Scheduler | CVE-2026-112759, CVE-2026-122174, CVE-2026-88233, CVE-2026-95894, CVE-2026-96053, CVE-2026-96845 |

### [2026-Oct](https://api.msrc.microsoft.com/cvrf/v3.0/cvrf/2026-Oct) · 40 CVEs

| Component | CVE IDs |
|---|---|
| Hyper-V | CVE-2026-102214, CVE-2026-105733, CVE-2026-108399, CVE-2026-70023, CVE-2026-70248, CVE-2026-83636, CVE-2026-83671, CVE-2026-83716, CVE-2026-83728, CVE-2026-83766, CVE-2026-83839, CVE-2026-83931, CVE-2026-85343, CVE-2026-85369, CVE-2026-87705, CVE-2026-88071, CVE-2026-96223, CVE-2026-97813 |
| Subsystem for Linux | CVE-2026-102204, CVE-2026-70027, CVE-2026-85879, CVE-2026-96206, CVE-2026-96309 |
| Defender Firewall | CVE-2026-83679 |
| SMB | CVE-2026-70133, CVE-2026-83789, CVE-2026-84011, CVE-2026-88127, CVE-2026-96325 |
| TCP/IP | CVE-2026-69913, CVE-2026-70164, CVE-2026-83678, CVE-2026-83682, CVE-2026-83842, CVE-2026-83872, CVE-2026-85368, CVE-2026-85834, CVE-2026-96852 |
| DHCP Client | CVE-2026-83677 |
| Network List | CVE-2026-96311 |
