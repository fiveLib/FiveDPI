# <img src="assets/FiveDPI.png" alt="FiveDPI" width="44" align="top"> FiveDPI

[![License](https://img.shields.io/badge/License-Apache%202.0-blue)](LICENSE)
[![Windows](https://img.shields.io/badge/Windows-10%2F11-0078D4)](discord-only/README.md)
[![Build](https://github.com/fiveLib/FiveDPI/actions/workflows/build.yml/badge.svg)](https://github.com/fiveLib/FiveDPI/actions)

## Türkçe

FiveDPI, Türkiye'de DPI kaynaklı erişim sorunları yaşayan Windows kullanıcıları
için geliştirilmiş açık kaynaklı, Windows özelinde çalışan bir Discord geçiş
uygulamasıdır.

FiveDPI bir VPN veya anonimlik aracı değildir. Varsayılan çalışma biçimi yalnızca
Discord trafiğini yönlendirir; tarayıcılar, oyunlar ve diğer uygulamalar normal
ağ bağlantısını kullanmaya devam eder.

### İndir ve kur

Güncel paketler [GitHub Releases](https://github.com/fiveLib/FiveDPI/releases)
sayfasındadır.

1. `FiveDPI-Setup-...-win-x64.exe` dosyasını indirin ve çalıştırın.
2. Kurulum sırasında Windows ile başlatma seçeneğini tercihinize göre belirleyin.
3. Kurulum tamamlanınca masaüstü veya Başlat menüsü kısayolundan FiveDPI'ı açın.
4. Sistem tepsisindeki FiveDPI simgesinden Discord-only modu yönetin.

FiveDPI'ı kaldırmak için sistem tepsisinden **FiveDPI'ı kaldır** seçeneğine
tıklayın, onay verin ve kaldırma penceresinin tamamlanmasını bekleyin. Windows
Packet Filter/ProxiFyre sürücüsü ayrı bir sistem bileşeni olduğu için kaldırma
sonrasında sistemde kalabilir.

Kurulum paketi self-contained'dır. ByeDPI çalışma zamanı pakete dahildir.
Windows Packet Filter bileşeni eksikse resmi ProxiFyre kurulumu SHA-256
doğrulamasıyla indirilip çalıştırılır. FiveDPI Windows DNS'ini, `hosts` dosyasını
ve sistem proxy ayarlarını değiştirmez.

### Nasıl çalışır?

```text
Discord -> ProxiFyre/NDISRD -> yerel SOCKS relay -> ByeDPI
Tarayıcılar ve diğer uygulamalar ---------------------> doğrudan ağ
```

FiveDPI bir çatı uygulamadır: sistem tepsisi arayüzü, Discord süreç filtresi,
motorların yaşam döngüsü, kurulum, otomatik başlatma ve hata yönetimi bu
repository'de geliştirilmiştir. DPI motorları ve Windows Packet Filter bileşeni
ilgili upstream projelerin lisansları korunarak pakete dahil edilir veya kurulum
sırasında resmi kaynaktan yüklenir.

### İsteğe bağlı global mod

Sistem tepsisindeki global TCP modu, Discord-only modundan farklı olarak TCP
trafiğini genel olarak ByeDPI üzerinden geçirir. Bu mod tarayıcıları ve diğer
uygulamaları etkileyebilir; yalnızca gerektiğinde açılmalıdır. Discord-only moduna
geri dönmek için global modu kapatmak yeterlidir.

### Kaynaktan geliştirme

Gereksinimler: Windows 10/11 x64 ve .NET 10 SDK.

```powershell
dotnet build discord-only/FiveDpi.DiscordOnly.csproj -c Release
.\build-release.ps1
```

Test ve paketleme ayrıntıları [CONTRIBUTING.md](CONTRIBUTING.md) ve
[discord-only/README.md](discord-only/README.md) içinde açıklanmıştır.

### Katkı ve lisanslar

FiveDPI'ın Windows arayüzü, Discord-only yönlendirme katmanı, installer ve release
otomasyonu bu repository için geliştirilmiştir.

- [ByeDPI](https://github.com/hufrea/byedpi) — MIT
- [ProxiFyre](https://github.com/wiresock/proxifyre) — AGPL-3.0
- [WinDivert](https://github.com/basil00/Divert) — LGPL/MIT bileşenleri

Detaylı bildirimler [NOTICE](NOTICE), [LICENSE](LICENSE) ve
[discord-only/UPSTREAM-NOTICES.md](discord-only/UPSTREAM-NOTICES.md) içindedir.

## English

FiveDPI is an open-source Windows application for DPI-related connectivity
issues. Its default mode routes Discord traffic only; browsers, games and other
applications remain on the normal network path.

FiveDPI is not a VPN or an anonymity tool. It is a tray application and
orchestration layer for the Discord process filter, bundled bypass engine,
ProxiFyre integration, installer and lifecycle management.

Download the latest Windows x64 installer from
[GitHub Releases](https://github.com/fiveLib/FiveDPI/releases). The installer is
self-contained for the application payload and downloads the official,
SHA-256-verified ProxiFyre setup only when the required Windows Packet Filter
component is missing.

The optional global TCP mode affects more applications and should only be
enabled when that behavior is intended.

## License

FiveDPI-owned code is licensed under the Apache License 2.0. Bundled third-party
components retain their own licenses. See [LICENSE](LICENSE) and [NOTICE](NOTICE).
