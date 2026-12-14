param([Parameter(Mandatory)][string]$Originais)
$ErrorActionPreference='Stop'
[void][Reflection.Assembly]::LoadFrom("$PSScriptRoot\RE2_Editor_PTBR.exe")
$p=[Patch]::new($false)
$test=Join-Path $env:TEMP ("RE2-Test-"+[guid]::NewGuid())
foreach ($k in $p.map.Keys){
    [void][IO.Directory]::CreateDirectory((Split-Path "$test\$k"))
    [IO.File]::Copy("$Originais\$k","$test\$k")
}
[IO.File]::WriteAllBytes("$test\re2.exe",[byte[]]@())
if($p.Inspect($test) -ne 'Inglês'){throw 'Idioma'}
$p.Apply($test,$false,$false)
if($p.Inspect($test) -ne 'PT-BR'){throw 'Tradução'}
foreach($k in $p.map.Keys){if((Get-FileHash "$test\$k" -Algorithm $(if($k.EndsWith(".dds")){"SHA256"}else{"MD5"})).Hash -ne $p.map[$k].traduzido){throw $k}}
for($i=2;$i -lt $p.lines.Length;$i+=4){$p.Validate($i,$p.lines[$i])}
$rejected=$false
try{$p.Validate(2,'sem marcadores')}catch{$rejected=$true}
if(!$rejected){throw 'Marcadores'}
$p.lines[2]='Teste _'
$p.Apply($test,$false,$true)
$q=[Patch]::new($false)
if($q.Inspect($test) -ne 'PT-BR' -or $q.lines[2] -ne 'Teste _'){throw 'Edição'}
$q.Apply($test,$true,$false)
if($p.Inspect($test) -ne 'Inglês'){throw 'Restauração'}
[IO.File]::WriteAllText("$test\int6x4\mainmenu.dds",'incompatível')
$rejected=$false
try{$q.Apply($test,$false,$false)}catch{$rejected=$true;Write-Output $_.Exception.Message}
if(!$rejected){throw 'Aceitou incompatibilidade'}
Write-Output "OK: $test"
