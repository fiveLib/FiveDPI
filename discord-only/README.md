# FiveDPI — Discord-only

## Kullanıcı kurulumu

GitHub Releases sayfasından `FiveDPI-Setup-*-win-x64.exe` dosyasını indirip
çalıştır. Kurulum yöneticidir; uygulama dosyalarını Program Files'a koyar ve
Windows Packet Filter eksikse resmi ProxiFyre x64 kurulumunu internetten indirip
SHA-256 ile doğrulayarak sessizce kurar. Uygulama self-contained paketlendiği
için ayrıca .NET Runtime kurulması gerekmez.

Kurulumdaki **Windows açıldığında FiveDPI otomatik başlasın** seçeneği,
UAC penceresini her açılışta tekrar göstermemek için yükseltilmiş bir Windows
Görev Zamanlayıcı görevi oluşturur. Bu ayar daha sonra sistem tepsisi menüsünden
değiştirilebilir. Kaldırmak için sistem tepsisindeki **FiveDPI'ı kaldır**
seçeneğini kullanabilir veya Windows'un **Uygulamalar ve özellikler** ekranındaki
FiveDPI kaydını açabilirsin. Tepsi seçeneği onay ister ve silme sırasında durum
penceresi gösterir.

Kurulum varsayılan olarak masaüstüne ve Başlat menüsüne FiveDPI kısayolu ekler.
Otomatik başlangıç seçeneği kapatılırsa uygulamayı bu kısayollardan yalnızca
gerektiğinde yönetici izniyle açabilirsin.

Bu küçük Windows uygulaması yalnızca `%LOCALAPPDATA%\Discord\` klasöründen
çıkan TCP/UDP trafiğini yerel ByeDPI rölesine yönlendirir. Discord’un TLS
ClientHello içindeki SNI bilgisi üzerinden yalnızca Discord alan adları için
Cloudflare DoH kullanır. Windows DNS ayarları, hosts dosyası, sistem proxy’si
ve tarayıcı süreçleri değiştirilmez.

## Gereksinim

- Windows 10/11 x64
- .NET 10 Desktop Runtime veya SDK
- ProxiFyre’ın Windows Packet Filter (`NDISRD`) sürücüsü ve x64 Visual C++ runtime’ı

ProxiFyre sürücüsü bu repoya dahil değildir. Resmi ProxiFyre **x64 setup**
paketinden kurulmalıdır; ZIP dosyası sürücü kurmaz. ProxiFyre hizmetini ayrıca
çalıştırmadan yalnızca sürücünün kurulu olması yeterlidir. Uygulama açılışta
`NDISRD` eksikliğini kontrol eder ve motorları başlatmadan açık hata verir.

## Derleme

```powershell
dotnet build .\discord-only\FiveDpi.DiscordOnly.csproj -c Release
```

Release kurulumu üretmek için (Windows x64):

```powershell
powershell -ExecutionPolicy Bypass -File .\build-release.ps1
```

Çıktı `release\FiveDPI-Setup-0.4.1-win-x64.exe` ve yanında SHA-256 dosyasıdır.
Kurulum paketi ProxiFyre'ın resmi 2.6.4 x64 setup dosyasını kurulum sırasında
indirir; bu dosya FiveDPI tarafından değiştirilmez.

Çıktı:

`discord-only\bin\Release\net10.0-windows\FiveDpi.DiscordOnly.exe`

Derleyip yönetici izniyle başlatmak için:

```powershell
powershell -ExecutionPolicy Bypass -File .\discord-only\Run.ps1
```

Uygulama yönetici izni ister. Açıldığında otomatik başlar, tepsiye iner ve
**Durdur ve çık** ile ByeDPI/ProxiFyre süreçlerini kapatır. Discord zaten
açıksa, başlatma tamamlandıktan sonra Discord’u tamamen kapatıp yeniden açmak
gerekir.

Tepsi menüsündeki **Tüm interneti yönlendir (geçici)** seçeneği, ProxiFyre'ın
resmi catch-all kuralını (`appNames: [""]`) kullanarak internet TCP trafiğini
de ByeDPI üzerinden geçirir. Yerel ağ trafiği doğrudan bırakılır ve seçenek
varsayılan olarak kapalıdır. Bu sürümde relay UDP/QUIC taşımadığı için global
mod web/TCP erişimi içindir; işin bitince anahtarı kapatmak bağlantı gecikmesini
ve diğer uygulamalara etkisini azaltır. Sistem DNS'i, hosts dosyası ve sistem
proxy'si değiştirilmez.

## Kapsam ve sınırlar

- Tarayıcı, oyunlar ve diğer uygulamalar ProxiFyre kuralına dahil değildir.
- Bu bir VPN değildir; uzak sunucu veya IP değişimi yapmaz.
- Başlatma sırasında uygulama, oturum açmadan Discord gateway uç noktasına
  anonim bir HTTPS probe göndererek stratejiyi doğrular.
- Sağlayıcıya ve bağlantıya göre hiçbir strateji çalışmayabilir; ses/video
  doğrulaması ayrıca yapılmalıdır.
- Başka bir DPI uygulaması veya ProxiFyre süreci aynı anda çalışmamalıdır.

Motor lisansları ve kaynak bilgileri için [UPSTREAM-NOTICES.md](UPSTREAM-NOTICES.md)
dosyasına bakın.
