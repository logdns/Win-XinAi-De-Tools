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
| Windows 11 24H2 / 25H2 / 26H2 | KB5135566 | KB5143579 or KB5143587 depending on channel |
| Windows 11 26H1 | KB5135564 | KB5143578 |

## Application and host coverage

Exit both applications before upgrading each installed edition. Use a fresh directory for each portable copy. Confirm v1.13.0 under About. The application bundles .NET and ASP.NET Core 10.0.16. Windows Update services the OS, including Hyper-V, SMB, Windows PowerShell and the network stack. Open it from About or Settings & about. Check for applicable updates, follow any restart prompts and recheck. Update WSL separately through WSL Manager or `wsl --update`, then check `wsl --version`. The WSL fix for CVE-2026-105730 ships in 3.0.5. Update installed Linux distributions through their own package managers.

The previous five portable packages contained .NET and ASP.NET Core 8.0.31. .NET 8 support ended on 2026-11-10. This release uses .NET 10 LTS, Windows App SDK 2.7.2, SkiaSharp 4.159.0 and Community Toolkit 8.3.261208. MyGo moves to 0.11.1 and Go 1.27.5. Binary scans of both v1.12.2 Go frontends matched the same eight Go standard library advisories. Symbol matches identify code present in the binary. Exploitability depends on the actual call path and inputs.

- GO-2026-6809, GO-2026-6859, GO-2026-7037, GO-2026-7038, GO-2026-7039, GO-2026-7049, GO-2026-7051, GO-2026-7052. [Go releases](https://go.dev/doc/devel/release) · [Go vulnerability database](https://pkg.go.dev/vuln/)
- Runtime and build tool advisories include ASP.NET Core CVE-2026-133288 and NuGet CVE-2026-136567. [Microsoft .NET 10 release metadata](https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/10.0/releases.json) · [.NET support policy](https://dotnet.microsoft.com/platform/support/policy/dotnet-core)
- Windows servicing examples include Hyper-V CVE-2026-116709, TCP/IP CVE-2026-130297, Defender Firewall CVE-2026-128253 and Windows PowerShell CVE-2026-135347. [MSRC December update data](https://api.msrc.microsoft.com/cvrf/v3.0/cvrf/2026-Dec) · [Security Update Guide](https://msrc.microsoft.com/update-guide/) · [WSL 3.0.5](https://github.com/microsoft/WSL/releases/tag/3.0.5)

## 权限与兼容性 / Permissions and compatibility

启用 Guest 会改变整机 SMB 身份验证并授予 Everyone 修改权限。两版均要求确认。请选择可信隔离网络中的专用本地子目录，避开链接、联接点和磁盘根目录。移除共享后检查文件夹现有 NTFS 权限。可选 WSL 助手使用完整 EXE 路径。USB 设备功能使用 usbipd-win 安装器登记的位置。

Guest sharing changes host authentication and grants Everyone modify access. Confirm the exact dedicated local folder and review NTFS permissions after ending a share. Both editions require confirmation. Use an absolute EXE path for an optional WSL helper. USB device management uses the usbipd-win machine installation record. VS Code lookup uses standard system and per-user installation directories.
