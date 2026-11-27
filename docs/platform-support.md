# Platform support

FiveDPI currently supports Windows 10/11 x64 only.

| Platform | Package | Routing model | Validation |
| --- | --- | --- | --- |
| Windows 10/11 x64 | `FiveDPI-Setup-*-win-x64.exe` | Discord-only by default; optional global TCP tray mode | Local build and Windows release CI |

## Windows installation

Download the latest installer from [GitHub Releases](https://github.com/fiveLib/FiveDPI/releases),
run it, and choose whether FiveDPI should start with Windows. The installer
creates the application files, shortcuts and bundled engine payload.

If the Windows Packet Filter component is missing, the installer downloads the
official ProxiFyre x64 setup and verifies its SHA-256 digest before running it.
The ProxiFyre setup may require a Windows restart.

## Routing behavior

The default Discord-only mode uses the Discord process filter and a local SOCKS
relay:

```text
Discord -> ProxiFyre/NDISRD -> local SOCKS relay -> ByeDPI
Other applications -> normal network path
```

The optional global TCP mode intentionally broadens the scope and may affect
browsers and other applications. FiveDPI does not modify Windows DNS, the
`hosts` file or the system proxy settings.

## Support boundary

macOS and Linux ports are not part of the current product or release pipeline.
The repository does not publish packages for those platforms. Contributions for
another platform should be proposed separately and must not change the Windows
Discord-only default without a documented design and regression tests.
