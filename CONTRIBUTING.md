# Katkı / Contributing

## Türkçe

FiveDPI'a katkı göndermeden önce mevcut issue'ları kontrol edin. Küçük ve
odaklı pull request'ler tercih edilir.

- Değişikliğin amacını ve kullanıcıya etkisini açıklayın.
- Windows build ve release kontrollerini çalıştırın.
- Yeni üçüncü taraf kod veya binary eklemeyin; gerekiyorsa sürüm, kaynak URL,
  lisans ve SHA-256 bilgilerini `NOTICE` ve `UPSTREAM-NOTICES.md` dosyalarına ekleyin.
- Test edilmemiş sonuçları test edilmiş gibi sunmayın.
- Log, token, cookie veya özel ağ bilgilerini paylaşmayın.

```powershell
dotnet build discord-only/FiveDpi.DiscordOnly.csproj -c Release
./build-release.ps1
git diff --check
```

## English

Please check existing issues before contributing. Prefer small, focused pull
requests.

- Explain the purpose and user impact of the change.
- Run the Windows build and release checks.
- Do not add third-party code or binaries without recording their version,
  source URL, license and SHA-256 in the notice files.
- Do not present untested behavior as tested.
- Never include tokens, cookies, private network data or personal credentials.

By contributing, you agree that your work may be distributed under the license
applicable to the changed part of the repository. Third-party components keep
their own licenses.
