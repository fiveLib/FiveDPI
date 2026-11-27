# <img src="assets/FiveDPI.png" alt="FiveDPI" width="44" align="top"> FiveDPI

[![License](https://img.shields.io/badge/License-Apache%202.0-blue)](LICENSE)
[![Windows](https://img.shields.io/badge/Windows-Discord--only-0078D4)](discord-only/README.md)
[![macOS](https://img.shields.io/badge/macOS-universal-111111)](docs/platform-support.md)
[![Linux](https://img.shields.io/badge/Linux-AppImage-FCC624)](docs/platform-support.md)
[![Build](https://github.com/fiveLib/FiveDPI/actions/workflows/build.yml/badge.svg)](https://github.com/fiveLib/FiveDPI/actions)

## Türkçe

FiveDPI, DPI kaynaklı erişim sorunlarını platforma uygun yerel geçiş motorları
ve dar kapsamlı varsayılanlarla çözmek için geliştirdiğimiz açık kaynaklı
uygulamadır.

### Platform özeti

| Platform | İndirilecek paket | Varsayılan kapsam |
| --- | --- | --- |
| Windows 10/11 x64 | `FiveDPI-Setup-*-win-x64.exe` | **Yalnızca Discord**; tarayıcılar ve diğer uygulamalar doğrudan ağda kalır |
| macOS 11+ Intel/Apple Silicon | `FiveDPI-macos.zip` | Sistem proxy'sini kullanan uygulamalar; per-process filtre yok |
| Linux x86_64 | `fivedpi-*-x86_64.AppImage` | Native NFQUEUE/raw-socket portu; dağıtım bağımlılıkları gerekir |

> FiveDPI VPN değildir; anonimlik, güvenlik veya belirli bir servisin her ağda
> çalışacağı konusunda garanti vermez.

### İndir ve kur

Güncel paketler [GitHub Releases](https://github.com/fiveLib/FiveDPI/releases)
sayfasında bulunur.

#### Windows

1. `FiveDPI-Setup-...exe` dosyasını indirin ve çalıştırın.
2. Windows ile başlatma seçeneğini tercihinize göre seçin.
3. Masaüstü veya Başlat menüsü kısayolundan FiveDPI'ı açın.
4. Sistem tepsisinden Discord-only veya isteğe bağlı global TCP modunu yönetin.

Installer, uygulamayı self-contained kurar. ByeDPI payload içindedir; ProxiFyre
ve Windows Packet Filter eksikse resmi ProxiFyre kurulumu SHA-256 doğrulamasıyla
indirilip çalıştırılır. Windows sistemi DNS'i, `hosts` dosyası veya sistem
proxy'si değiştirilmez.

#### macOS

1. `FiveDPI-macos.zip` dosyasını indirin ve açın.
2. Terminal'de açılan klasöre girip `./install.sh --open` çalıştırın.
3. Uygulama `~/Applications/FiveDPI.app` içine kurulur; simge menü çubuğunda görünür.
4. Menüden **Turn On** ile başlatın, **Turn Off** ile kapatın; **Exit** seçeneği
   önceki DNS/proxy ayarlarını geri yükler.

macOS paketi ad-hoc imzalıdır, Apple tarafından notarize edilmemiştir. İlk
açılışta macOS engellerse uygulamaya sağ tıklayıp **Open** seçin. macOS sürümü
yerel SOCKS5/HTTP proxy'yi sistem proxy'sine bağlar; bu nedenle Firefox gibi
uygulamalarda sistem proxy kullanımı ayrıca etkin olmalıdır. Windows'taki gibi
sadece Discord'u süreç seviyesinde ayırmaz.

#### Linux

1. `fivedpi-...-x86_64.AppImage` dosyasını indirin.
2. Çalıştırma izni verin: `chmod +x fivedpi-...-x86_64.AppImage`.
3. Kurulum ve otomatik başlatma için `./fivedpi-...AppImage --install` çalıştırın.
   Geçici kullanım için `--portable` seçeneğini kullanabilirsiniz.
4. İlk çalıştırmada sistem paketleri ve yönetici izni istenebilir; tepsi
   simgesinden durdurma/çıkış yapılır.

Linux AppImage, NFQUEUE/raw-socket kütüphanelerini, nftables/iptables ve masaüstü
tepsi bağımlılıklarını tamamen içine almaz. Desteklenen dağıtım paketleri ve
kontrol komutları [docs/platform-support.md](docs/platform-support.md) içinde
listelenir.

### Nasıl çalışır?

Windows varsayılanı:

```text
Discord -> ProxiFyre/NDISRD -> yerel SOCKS relay -> ByeDPI
Tarayıcılar ve diğer uygulamalar ---------------------> doğrudan ağ
```

macOS, ByeDPI tabanlı yerel proxy'yi sistem ağ servisine uygular. Linux ise
GoodbyeDPI algoritmalarının NFQUEUE/raw-socket portunu ve süreç filtrelerini
kullanır. Bu üç yol aynı marka altında dağıtılsa da işletim sistemi kısıtları
nedeniyle davranışları aynı değildir.

### Kaynaktan geliştirme

Windows:

```powershell
dotnet build discord-only/FiveDpi.DiscordOnly.csproj -c Release
./build-release.ps1
```

macOS (Command Line Tools/Xcode ve Swift gerekir):

```bash
make -C macos test
make -C macos dist
```

Linux (NFQUEUE geliştirme paketleri gerekir):

```bash
make -C linux test
linux/packaging/appimage/build-appimage.sh dist
```

Platform test sınırları ve gerçek kullanıcı kurulum notları
[docs/platform-support.md](docs/platform-support.md) içindedir.

### Katkı ve lisanslar

FiveDPI'ın uygulama/installer orkestrasyonu ve platform entegrasyonları bu
repository için düzenlenmiştir. Linux ve macOS motorlarının önemli bölümleri
GoodbyeDPI/ByeDPI tabanlı türevlerdir; bu kodları sahiplenmiyor, upstream
lisanslarını ve kaynak bildirimlerini koruyoruz.

- [GoodbyeDPI](https://github.com/ValdikSS/GoodbyeDPI) — Apache-2.0 taban
- [ByeDPI](https://github.com/hufrea/byedpi) — MIT
- [ProxiFyre](https://github.com/wiresock/proxifyre) — AGPL-3.0
- [WinDivert](https://github.com/basil00/Divert) — LGPL/MIT bileşenleri

Detaylı bildirimler [NOTICE](NOTICE), [LICENSE](LICENSE) ve
[discord-only/UPSTREAM-NOTICES.md](discord-only/UPSTREAM-NOTICES.md) içindedir.
Katkı kuralları için [CONTRIBUTING.md](CONTRIBUTING.md) dosyasını okuyun.

## English

FiveDPI is our open-source application for DPI-related connectivity issues,
using platform-appropriate local bypass engines with narrow defaults.

### Platform summary

| Platform | Download | Default scope |
| --- | --- | --- |
| Windows 10/11 x64 | `FiveDPI-Setup-*-win-x64.exe` | **Discord only**; browsers and other apps stay on the normal path |
| macOS 11+ Intel/Apple Silicon | `FiveDPI-macos.zip` | System-proxy-aware applications; no per-process filter |
| Linux x86_64 | `fivedpi-*-x86_64.AppImage` | Native NFQUEUE/raw-socket port; distro dependencies required |

Windows is installed with the self-contained EXE installer. macOS is installed
from the ZIP with `./install.sh --open` and runs as a menu-bar app. Linux uses
the AppImage with `--install` or `--portable`. See the Turkish installation
section above for the complete commands and platform limitations.

The Windows orchestration and installer are FiveDPI work. The macOS/Linux
engines include GoodbyeDPI/ByeDPI-derived and separately licensed components;
their notices and source links are preserved in [NOTICE](NOTICE) and
[discord-only/UPSTREAM-NOTICES.md](discord-only/UPSTREAM-NOTICES.md).

## License

FiveDPI-owned code is licensed under Apache License 2.0. Bundled or ported
third-party components retain their own licenses. See [LICENSE](LICENSE) and
[NOTICE](NOTICE).
