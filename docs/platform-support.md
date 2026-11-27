# Platform support

FiveDPI has three platform-specific implementations. The Windows application
is the narrowest by default; macOS and Linux need different operating-system
hooks and therefore do not provide identical routing behavior.

| Platform | Package | Routing model | Current validation |
| --- | --- | --- | --- |
| Windows 10/11 x64 | `FiveDPI-Setup-*-win-x64.exe` | Discord-only by default; optional global TCP tray mode | Windows build and installer release job pass |
| macOS 11+ Intel/Apple Silicon | `FiveDPI-macos.zip` | Universal menu-bar app; ByeDPI local SOCKS5/HTTP proxy on the active system network service | Universal build, unit/isolated tests and package job run on macOS CI |
| Linux x86_64 | `fivedpi-*-x86_64.AppImage` or source installer | Native NFQUEUE/raw-socket engine with program filters | Linux dependency matrix, native tests and AppImage job run in CI |

## macOS installation and behavior

The release ZIP contains `FiveDPI.app`, `install.sh` and `uninstall.sh`:

```sh
unzip FiveDPI-macos.zip
cd FiveDPI-macos
./install.sh --open
```

The app is installed under `~/Applications/FiveDPI.app` and appears in the
menu bar. It is ad-hoc signed and not notarized. The first launch may require
right-clicking the app and choosing **Open** in Finder.

macOS changes the active network service's DNS and HTTP/HTTPS/SOCKS proxy
settings while running, then restores the saved settings on **Turn Off** or
**Exit**. It can affect every application that honors the system proxy. Firefox
may need **Use system proxy settings** enabled. This is intentionally different
from Windows Discord-only process filtering.

The first start can request an administrator password to flush DNS and modify
the active network service. If Wi-Fi/Ethernet changes while the app is running,
turn FiveDPI off and on again.

## Linux installation and behavior

The AppImage is x86_64 and needs runtime support from the host. Install mode
can install the required runtime/tray packages and configure an autostart entry:

```sh
chmod +x fivedpi-*-x86_64.AppImage
./fivedpi-*-x86_64.AppImage --install
```

For a temporary session without installing the payload:

```sh
./fivedpi-*-x86_64.AppImage --portable
```

The Linux path needs NFQUEUE, `libnetfilter_queue`, `libnfnetlink`, `libmnl`,
firewall tooling and a graphical tray stack. The exact package names differ by
distribution. The CI checks Debian, Ubuntu, Fedora, Rocky, Alpine, openSUSE and
Arch families; a real target-machine test is still recommended.

## Scope and licensing

The Windows Discord-only controller and installer are FiveDPI integration work.
The macOS proxy is based on ByeDPI, while the Linux packet engine is a native
GoodbyeDPI-derived port. These upstream licenses and source references remain
in the repository's `NOTICE` and upstream notice files.
