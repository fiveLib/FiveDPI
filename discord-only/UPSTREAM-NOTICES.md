# FiveDPI Discord-only motor notları

Bu klasördeki iki çalışma zamanı motoru dış açık kaynak projelerinden alınan,
sürümü sabitlenmiş Windows x64 derlemeleridir:

- `engines/byedpi/ciadpi.exe`: ByeDPI 0.17.3, MIT. Lisans kopyası aynı klasördedir.
- `engines/proxifyre/`: ProxiFyre 2.6.4 ve bağımlılıkları, AGPL-3.0. Lisans kopyası aynı klasördedir.

FiveDPI uygulama kodu bu motorları yalnızca yerel, Discord-klasörü kuralıyla
orchestrate eder. Uygulama sistem DNS’ini, hosts dosyasını veya sistem proxy’sini
değiştirmez. Motorların ayrı dağıtım koşulları korunmalıdır.

Kurulum exe'si ProxiFyre'ın resmi x64 setup paketini ağ üzerinden indirir;
kurulumdan önce sabitlenmiş SHA-256 özeti doğrulanır. Bu setup dosyası FiveDPI
tarafından değiştirilmez. ProxiFyre kaynak kodu ve lisansı:
https://github.com/wiresock/proxifyre/tree/v2.6.4

Kaynaklar:

- https://github.com/hufrea/byedpi/tree/v0.17.3
- https://github.com/wiresock/proxifyre/tree/v2.6.4
