# Compilazione di iSINAPSi PCXX1

Requisiti: .NET SDK 8 (o Visual Studio 2022) e targeting pack .NET Framework 4.8.

```text
dotnet build src/PCXX1/PCXX1.csproj -c Release
dotnet build src/PCXX1/PCXX1.csproj -c Release -p:Flavor=Lite
dotnet test tests/PCXX1.Tests/PCXX1.Tests.csproj -c Release
```

L'eseguibile Pro è `src/PCXX1/bin/Release/iSINAPSi-PCXX1-Pro-Portable.exe`.
L'eseguibile Lite è `src/PCXX1/bin/Release/iSINAPSi-PCXX1-Lite-Portable.exe`.

Le prove di Pronto Soccorso Live, BitLocker, DISM offline, `bcdboot` e WinPE vanno eseguite su un PC Windows o in Windows PE reale.

Firma: iSINAPSi · powered by Manuele overnext
