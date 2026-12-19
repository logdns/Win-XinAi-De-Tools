# Win-XinAi-De-Tools

**English** | [简体中文](README.zh-CN.md)

A native Windows utility for firewall rules, network settings, SMB, WSL, Hyper-V, and temporary HTTP serving. Built with WinUI 3 and Skia dashboard graphics, with English/Chinese, light/dark themes, responsive layouts, and Back navigation.

## Download

**v1.13.0** · [GitHub Releases](https://github.com/logdns/Win-XinAi-De-Tools/releases/latest) · [Actions](https://github.com/logdns/Win-XinAi-De-Tools/actions/workflows/build.yml)

Requires Windows 10 1809 or later. Extract the portable ZIP or run the installer, then launch the app as administrator. Packages include the .NET and Windows App SDK runtimes.

The installer offers **desktop** and **Start Menu** shortcuts as independent options, both selected by default. They work even if you uncheck launching the app after installation. Search for `Win-XinAi-De-Tools` in Start or open its Start Menu folder. ZIP packages do not create shortcuts. See [installation and shortcuts](docs/INSTALLATION.md).

| Architecture | Portable | Installer |
|---|---|---|
| x64 | [ZIP](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-win-x64.zip) | [EXE](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-Setup-x64.exe) |
| x86 | [ZIP](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-win-x86.zip) | [EXE](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-Setup-x86.exe) |
| ARM64 | [ZIP](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-win-arm64.zip) | [EXE](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-Setup-arm64.exe) |

[SHA256SUMS.txt](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/SHA256SUMS.txt) provides download checksums.

## Parallel Editions

| Edition | Interface / architectures | x64 portable / installer | ARM64 portable / installer |
|---|---|---|---|
| Original WinUI | WinUI 3 + Skia; x86/x64/ARM64 | See above | See above |
| **Win-XinAi-De-Tools-MyGo** | **Built with MyGo**, native Go GPU UI; x64/ARM64 | [ZIP](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-MyGo-win-x64.zip) / [EXE](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-MyGo-Setup-x64.exe) | [ZIP](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-MyGo-win-arm64.zip) / [EXE](https://github.com/logdns/Win-XinAi-De-Tools/releases/download/v1.13.0/Win-XinAi-De-Tools-MyGo-Setup-arm64.exe) |

Install identities, shortcuts and UI preferences are independent. Inspired by [Pulse](https://pulse.egoist.dev/), MyGo uses native Go controls, not a WebView. It includes a self-contained .NET system engine: no tiny standalone-binary claim. Dedicated feature pages automatically load real state and show searchable rule/connection lists, populated adapter settings, Hyper-V/SMB/WSL controls and individual HTTP URL actions. Advanced WSL tools have grouped forms; application login startup is not offered. **Both editions manage the same Windows configuration; avoid conflicting simultaneous changes.** See the [MyGo guide and differences](docs/MYGO.md).

## v1.13.0 security update

- Install the complete update for each edition you use. Both include .NET and ASP.NET Core 10.0.16. WinUI upgrades Windows App SDK and SkiaSharp. MyGo uses Go 1.27.5 and MyGo 0.11.1.
- WinUI asks for confirmation before enabling passwordless SMB sharing. Both editions handle folder and switch names as data and use explicit Windows tool paths.
- Open Windows Update from About (WinUI) or Settings & about (MyGo). Use the WSL page to update WSL. See the [security bulletin and upgrade steps](docs/SECURITY-UPDATES.md).

## Features

- **Local network reset**: DNS cache, selected-adapter DHCP/automatic DNS, or system Winsock/TCP/IP. Snapshot first, Cancel by default, no automatic reboot; see [reset and recovery](docs/NETWORK-RESET.md).
- **Temporary HTTP**: configurable port (8980 by default), folder selection/opening, Start/Stop/Restart, individual URL copy/open actions, and local HTTP detection with port/process details. Supports external access; see the [HTTP guide](docs/TEMPORARY-HTTP.md).
- **Firewall and networking**: manage rules, query ports, configure adapters/DNS/routes, inspect connections and processes, import/export rules, and review operation logs.
- **SMB**: manage SMB Direct, SMB 1.0/CIFS, and folder sharing.
- **WSL**: install and manage distributions, open terminals, import/export/migrate, and manage storage, proxies, port forwarding, and USB devices.
- **Hyper-V**: feature-only or complete platform/boot disable, virtual adapter controls, internal/private/external switches and host NIC sharing. See the [Hyper-V/network guide](docs/HYPER-V.md).
- **Desktop**: saved appearance/language, history-based Back, notification-area support, WinUI logon startup, and `/silent`.

System configuration changes require administrator privileges. Enable the legacy SMB 1.0 protocol only when needed. One-command WSL installation requires Windows 10 2004 or later.

## Interface

Actual Windows x64 screenshots from the [v1.13.0 candidate UI verification](https://github.com/logdns/Win-XinAi-De-Tools/actions/runs/50432378228). System status and available controls depend on the host configuration. MyGo now shows dedicated feature pages, not an operation-selector/JSON console. The adapter settings screenshot is an unsubmitted Static draft populated from a DHCP adapter; no network configuration was changed.

### Dashboard

![v1.13.0 dashboard with Hyper-V navigation](docs/screenshots/dashboard.png)

### Hyper-V features and boot configuration

![Hyper-V feature status, enable and disable controls](docs/screenshots/hyper-v.png)

### Hyper-V virtual adapters and switches

![Hyper-V virtual adapter controls and virtual switch configuration](docs/screenshots/hyper-v-switches.png)

### Local HTTP discovery

![v1.13.0 local HTTP service discovery](docs/screenshots/temporary-http-discovery.png)

### Local network reset (WinUI)

![v1.13.0 DNS, adapter and Winsock/TCP/IP reset with dark safety notice](docs/screenshots/network-reset.png)

### Built with MyGo: native overview

![v1.13.0 MyGo native dashboard](docs/screenshots/mygo-dashboard.png)

### Built with MyGo: compact window and close choices

The initial window fits the display work area. Only the standard Windows title bar provides window controls; native X opens Hide to tray / Exit / Cancel instead of showing those buttons permanently. These are actual native content captures, not full-desktop screenshots; the OS title bar is outside the captured content. Alt+Left navigates back.

![v1.13.0 MyGo compact layout without duplicate chrome](docs/screenshots/mygo-compact.png)

![MyGo close choice shown only after native X](docs/screenshots/mygo-close-choice.png)

### Built with MyGo: rules and direct actions

![v1.13.0 MyGo searchable rule list with edit and delete buttons](docs/screenshots/mygo-firewall.png)

### Built with MyGo: populated IP/DNS settings

![v1.13.0 MyGo selected-adapter settings, unsubmitted Static draft](docs/screenshots/mygo-network-settings.png)

### Built with MyGo: Hyper-V platform and networking

![v1.13.0 MyGo Hyper-V feature and boot state with dedicated controls](docs/screenshots/mygo-hyperv.png)

<details>
<summary>Virtual switch settings and connection monitor</summary>

![v1.13.0 MyGo real switch inventory and unsubmitted creation form](docs/screenshots/mygo-hyperv-network.png)

![v1.13.0 MyGo connection list with process-bound actions](docs/screenshots/mygo-connections.png)

</details>

### Built with MyGo: network reset

![v1.13.0 MyGo network reset and safety scope](docs/screenshots/mygo-reset.png)

### Built with MyGo: check for Windows updates

![v1.13.0 MyGo Settings and about with Open Windows Update](docs/screenshots/mygo-settings.png)

## Documentation and development

- [Local network reset, snapshots and recovery](docs/NETWORK-RESET.md)
- [MyGo edition, differences and build](docs/MYGO.md)
- [Hyper-V settings, network risks and recovery](docs/HYPER-V.md)
- [HTTP usage and internet access](docs/TEMPORARY-HTTP.md)
- [UI behavior and validation](docs/UI-AND-VALIDATION.md)
- [Build, test, and contribute](CONTRIBUTING.md)
- [Current audit and verification](docs/AUDIT.md)
- [Recent changes](CHANGELOG.md) · [Previous releases](https://github.com/logdns/Win-XinAi-De-Tools/releases)

Released under the [MIT License](LICENSE). See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for third-party licenses.
