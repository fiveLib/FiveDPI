# FiveDPI Setup

`FiveDpi.Setup.csproj`, `build-release.ps1` tarafından üretilen uygulama
payload'ını tek bir self-contained Windows x64 kurulum exe'sine gömer.

Kurulum sırasında:

1. FiveDPI ve sabitlenmiş ByeDPI/ProxiFyre çalışma zamanı dosyaları Program
   Files altına çıkarılır.
2. NDISRD yoksa ProxiFyre 2.6.4 x64 resmi setup dosyası indirilir ve SHA-256
   özeti doğrulanır.
3. Seçime göre yükseltilmiş ONLOGON görevi oluşturulur.
4. FiveDPI başlatılır ve Windows kaldırma kaydı eklenir. Kaldırma işlemi daha
   sonra sistem tepsisindeki **FiveDPI'ı kaldır** seçeneğinden onaylı ve durum
   pencereli olarak başlatılabilir.

ProxiFyre AGPL-3.0, ByeDPI MIT lisansı ve ilgili üçüncü taraf bildirimleri
uygulama payload'ında korunur.
