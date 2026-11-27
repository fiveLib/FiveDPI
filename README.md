# <img src="assets/FiveDPI.png" alt="FiveDPI" width="44" align="top"> FiveDPI

[![License](https://img.shields.io/badge/License-Apache%202.0-blue)](LICENSE)
[![Windows](https://img.shields.io/badge/Windows-10%2B%20x64-0078D4)](discord-only/README.md)
[![Build](https://github.com/fiveLib/FiveDPI/actions/workflows/build.yml/badge.svg)](https://github.com/fiveLib/FiveDPI/actions)

## Türkçe

FiveDPI, Türkiye gibi DPI tabanlı erişim kısıtlarının görüldüğü ağlarda seçili
uygulamaların bağlantılarını yerel bir DPI geçiş akışından geçirmek için
geliştirdiğimiz açık kaynaklı Windows uygulamasıdır.

Windows sürümünün varsayılanı **Discord-only** modudur. Discord bağlantıları
yerel ProxiFyre/ByeDPI akışına yönlendirilir; tarayıcılar ve diğer uygulamalar
doğrudan ağ bağlantısını kullanmaya devam eder. Uygulama sistem DNS'ini,
`hosts` dosyasını veya Windows sistem proxy'sini değiştirmez.

Sistem tepsisindeki isteğe bağlı **Tüm TCP trafiğini yönlendir** seçeneği,
kullanıcı açıkça etkinleştirirse global TCP modunu açar. Bu seçenek varsayılan
olarak kapalıdır.

> FiveDPI VPN değildir; anonimlik, güvenlik veya belirli bir servisin her ağda
> çalışacağı konusunda garanti vermez.

### İndir

Güncel kurulum dosyaları [Releases](https://github.com/fiveLib/FiveDPI/releases)
sayfasında yayınlanır. Windows kullanıcılarının yalnızca
`FiveDPI-Setup-*-win-x64.exe` dosyasını indirmesi yeterlidir.

Kurulum EXE'si:

- FiveDPI uygulamasını self-contained olarak kurar.
- ByeDPI motorunu payload içinde taşır.
- ProxiFyre/NDISRD eksikse resmi ProxiFyre kurulumunu SHA-256 doğrulamasıyla indirip çalıştırır.
- Masaüstü ve Başlat menüsü kısayolu oluşturur.
- İsteğe bağlı Windows başlangıcı ayarını yapılandırır.

### Kullanım

1. `FiveDPI-Setup-...exe` dosyasını çalıştırın.
2. Kurulumda Windows ile başlatma tercihinizi belirleyin.
3. FiveDPI'ı masaüstü veya Başlat menüsünden açın.
4. Sistem tepsisindeki simge üzerinden Discord-only, global TCP, başlangıç ve
   çıkış ayarlarını yönetin.

Varsayılan akış:

```text
Discord -> ProxiFyre/NDISRD -> yerel SOCKS relay -> ByeDPI
Tarayıcılar ve diğer uygulamalar ---------------------> doğrudan ağ
```

### Nasıl geliştirildi?

Uygulama kodu .NET 10 WinForms ile yazılmıştır:

- `discord-only/`: sistem tepsisi, süreç takibi, Discord-only/global mod ve
  ByeDPI relay yönetimi.
- `installer/`: tek EXE kurulum sihirbazı, bağımlılık kontrolü, kısayollar ve
  başlangıç ayarı.
- `build-release.ps1`: self-contained uygulama ve tek installer üretimi.
- `assets/`: FiveDPI logo ve Windows ikonları.

Mimari ve Windows sınırları [discord-only/README.md](discord-only/README.md)
dosyasında açıklanır. Bu temiz repository özellikle Windows x64 için
oluşturulmuştur; örnek alınan eski DPIGate repository'sinin macOS/Linux kaynak
portları buraya taşınmamıştır.

### Katkı ve üçüncü taraflar

Katkı göndermek için [CONTRIBUTING.md](CONTRIBUTING.md) dosyasını okuyun.

FiveDPI uygulama ve installer orkestrasyon kodu bu repository'ye özgün
çalışmadır. Çalışma zamanında kullanılan ByeDPI ve ProxiFyre bağımsız açık
kaynak projeleridir; lisansları, sürümleri ve kaynak bağlantıları
[discord-only/UPSTREAM-NOTICES.md](discord-only/UPSTREAM-NOTICES.md) içinde
ayrıca belirtilmiştir. Bu projeler GitHub Contributors grafiğine FiveDPI
katkıcısıymış gibi eklenmemiştir.

### Lisans

FiveDPI'a ait kodlar Apache License 2.0 ile lisanslanır. ByeDPI, ProxiFyre ve
diğer dağıtılan bileşenler kendi lisanslarını korur. Ayrıntılar için
[LICENSE](LICENSE), [NOTICE](NOTICE) ve upstream bildirimlerine bakın.

## English

FiveDPI is our open-source Windows application for routing selected application
connections through a local DPI-bypass path on networks where DPI-based access
restrictions are present.

The Windows default is **Discord-only**. Discord connections use the local
ProxiFyre/ByeDPI path while browsers and other applications keep using their
normal network path. FiveDPI does not modify the Windows system DNS, `hosts`
file or system proxy.

The tray menu includes an explicit **Route all TCP traffic** option for users
who want a global TCP mode. It is disabled by default.

The Windows installer is self-contained, bundles the ByeDPI engine, verifies the
official ProxiFyre setup before installing the missing prerequisite, creates
shortcuts and optionally configures Windows startup.

The application and installer orchestration are original FiveDPI work. ByeDPI
and ProxiFyre remain independent upstream projects with their own licenses;
see [discord-only/UPSTREAM-NOTICES.md](discord-only/UPSTREAM-NOTICES.md).
The old DPIGate example repository's macOS/Linux ports are intentionally not
part of this clean Windows repository.

See [CONTRIBUTING.md](CONTRIBUTING.md), [LICENSE](LICENSE) and
[NOTICE](NOTICE) before redistributing or modifying the project.
