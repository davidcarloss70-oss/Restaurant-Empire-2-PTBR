#requires -Version 7.3
# Recria o ZIP a partir dos originais locais, sem escrever na pasta do jogo.
param(
    [Parameter(Mandatory)][string]$Jogo,
    [string]$Saida = "$PSScriptRoot\..\Pacotes\RE2_PTBR_GOG_1.26.zip",
    [switch]$Steam,
    [switch]$Conferir
)
$ErrorActionPreference = 'Stop'
$cp = [Text.Encoding]::GetEncoding(1252,[Text.EncoderFallback]::ExceptionFallback,[Text.DecoderFallback]::ExceptionFallback)
$map = Get-Content -LiteralPath "$PSScriptRoot\gog.json" -Raw -Encoding utf8 | ConvertFrom-Json -AsHashtable
if ($Steam) {
    if (!$PSBoundParameters.ContainsKey("Saida")) { $Saida = "$PSScriptRoot\..\Pacotes\RE2_PTBR_Steam_27309364.zip" }
    $extras = Get-Content -LiteralPath "$PSScriptRoot\steam.json" -Raw -Encoding utf8 | ConvertFrom-Json -AsHashtable
    if ($extras.Count -ne 5) { throw "Manifesto Steam incompleto" }
    foreach ($k in $extras.Keys) { $map[$k] = $extras[$k] }
}
$root = (Resolve-Path -LiteralPath $Jogo).Path
if ($map.Count -ne 43) { throw 'Manifesto incompleto' }
function Get-Marcadores([string]$texto) {
    ([regex]::Matches($texto, '%[0-9]*(?:,[0-9]+)?[a-zA-Z?]|[|{}_*~$]|\\n|\[\w+\]').Value | Sort-Object) -join ' '
}
$itens = @{}
foreach ($arq in $map.Keys) {
    if ($arq -notmatch '^(resource\\(t_\w+\.txr|help\.res|credits\.res|std\.set)|tutorial\\tut\d\d\.res|script\\extracted\\extracted_script\.res)$') { throw $arq }
    $entrada = Join-Path $root $arq
    $dados = $map[$arq]
    if ((Get-FileHash -Algorithm MD5 -LiteralPath $entrada).Hash -ne $dados.original) {
        throw "Original incompatível em $arq. Use a versão limpa em inglês da loja selecionada."
    }
    $bytes = [IO.File]::ReadAllBytes($entrada)
    if ($arq -eq 'resource\std.set') {
        # Na tabela de dicas da build 60145190258452323, cada registro tem 611 bytes.
        # Só o campo DETAIL em inglês recebe texto. Os outros idiomas permanecem intactos.
        if ($dados.textos.Count -ne 177) { throw 'Tabela de dicas incompleta' }
        foreach ($k in $dados.textos.Keys) {
            $s = $dados.textos[$k]
            if ([int]$k -notin (0..176) -or $s -notmatch '^[ -~]{1,200}$') { throw "Dica inválida $k" }
            [Text.Encoding]::ASCII.GetBytes($s.PadRight(200)).CopyTo($bytes,1765011 + 611 * [int]$k)
        }
    } else {
        $linhas = $cp.GetString($bytes).Split([string]"`r`n")
        $creditos = $arq -eq 'resource\credits.res'
        if ($creditos) { $linhas += @('','','') }
        foreach ($k in $dados.textos.Keys) {
            $i = [int]$k
            $s = $dados.textos[$k]
            $orig = $linhas[$i]
            if ($i -lt 0 -or $i -ge $linhas.Length -or $s -match '[\r\n]') { throw "Linha inválida $arq $k" }
            if ($arq.StartsWith('script') -and $i % 4 -ne 2) { throw "Chave de diálogo $k" }
            if ($arq.EndsWith('.txr') -and (($orig -split '\|',4)[0..2] -join '|') -cne (($s -split '\|',4)[0..2] -join '|')) { throw "ID alterado $arq $k" }
            if (!$creditos -and (Get-Marcadores $orig) -cne (Get-Marcadores $s)) { throw "Marcadores $arq $k" }
            $linhas[$i] = $s
        }
        if ($arq.StartsWith('script')) {
            if ($linhas.Length -ne 13837) { throw 'Tamanho do roteiro' }
            for ($i=2; $i -lt $linhas.Length; $i+=4) {
                if (!$linhas[$i] -or $linhas[$i+1] -ne '~' -or (Get-Marcadores $linhas[$i-1]) -cne (Get-Marcadores $linhas[$i])) { throw "Bloco de roteiro $i" }
            }
        }
        $bytes = $cp.GetBytes(($linhas -join "`r`n"))
    }
    if ($Conferir -and [Convert]::ToHexString([Security.Cryptography.MD5]::HashData($bytes)) -ne $dados.traduzido) { throw "Resultado inesperado em $arq" }
    $itens[$arq] = $bytes
}
foreach ($nome in "Traduzir-botoes.ps1","rotulos.json.gz") { $itens[$nome] = [IO.File]::ReadAllBytes("$PSScriptRoot\$nome") }
$saidaAbs = [IO.Path]::GetFullPath($Saida)
if (!$saidaAbs.EndsWith('.zip') -or $saidaAbs.StartsWith($root.TrimEnd('\') + '\',[StringComparison]::OrdinalIgnoreCase)) { throw 'Escolha um ZIP fora da pasta do jogo.' }
$zip = [IO.Compression.ZipFile]::Open($saidaAbs,[IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($arq in ($itens.Keys | Sort-Object)) {
        $item = $zip.CreateEntry($arq.Replace('\','/'))
        $item.LastWriteTime = [DateTimeOffset]'2026-12-13T00:00:00Z'
        $stream = $item.Open()
        try { $stream.Write($itens[$arq],0,$itens[$arq].Length) } finally { $stream.Dispose() }
    }
} finally { $zip.Dispose() }
Write-Output "Pacote gerado com $($itens.Count) arquivos em $saidaAbs"
