# Execute na pasta Editor com o .NET Framework 4.8 do Windows.
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$zip='..\Pacotes\RE2_PTBR_GOG_1.26.zip'
if ((Get-FileHash $zip).Hash -ne '7C5F9523ADFB2C883212369BFD0062ECFD741286CC5E3A3CEBFF1EC4F8CFCBEA') { throw 'Pacote inesperado' }
if ((Get-FileHash ..\Pacotes\RE2_PTBR_Steam_27309364.zip).Hash -ne 'D7B7F1758C82B4C147EFF0734C09308C635B5D06313BDAA133631B7420E82EE6') { throw 'Pacote Steam inesperado' }
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /out:RE2_Editor_PTBR.exe /r:System.IO.Compression.dll /r:System.Web.Extensions.dll "/resource:$zip,patch" /resource:..\Traducao\gog.json,map /resource:..\Traducao\steam.json,steamMap /resource:..\Pacotes\RE2_PTBR_Steam_27309364.zip,steamPatch Editor.cs
if ($LASTEXITCODE) { throw 'Erro de compilação' }
