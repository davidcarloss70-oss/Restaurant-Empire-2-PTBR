#requires -Version 5.1
param([string]$Jogo = $PSScriptRoot, [string]$Destino = $Jogo)
$ErrorActionPreference = 'Stop'
$arquivo = Join-Path $PSScriptRoot 'rotulos.json.gz'
if ((Get-FileHash -LiteralPath $arquivo).Hash -ne '354d8b40d3d0c147b37520c899e50096483de8598b1d69146a898763e20172d9') {
    throw 'Arquivo de rotulos incorreto.'
}
$fonte = [IO.File]::OpenRead($arquivo)
try {
    $gzip = [IO.Compression.GZipStream]::new($fonte,[IO.Compression.CompressionMode]::Decompress)
    $reader = [IO.StreamReader]::new($gzip)
    $lista = $reader.ReadToEnd() | ConvertFrom-Json
} finally {
    if ($reader) { $reader.Dispose() }
    $fonte.Dispose()
}
function Get-ResumoDDS([byte[]]$bytes) {
    $sha = [Security.Cryptography.SHA256]::Create()
    try { [BitConverter]::ToString($sha.ComputeHash($bytes)).Replace('-','') }
    finally { $sha.Dispose() }
}
$prontos = @{}
foreach ($item in $lista) {
    if ($item.name -notin 'mainmenu','SelCmp','Progress') { throw 'Nome inesperado' }
    $nome = $item.name + '.dds'
    $dados = [IO.File]::ReadAllBytes((Join-Path (Resolve-Path -LiteralPath $Jogo).Path "int6x4\$nome"))
    $hash = Get-ResumoDDS $dados
    if ($hash -eq $item.original) {
        $passo = [BitConverter]::ToInt32($dados,16) * 4
        foreach ($area in $item.tiles) {
            $pixels = [Convert]::FromBase64String($area.data)
            $pos = [int]$area.offset
            for ($i=0; $i -lt $pixels.Length; $i+=$area.row) {
                [Array]::Copy($pixels,$i,$dados,$pos,[int]$area.row)
                $pos += $passo
            }
        }
    }
    if ((Get-ResumoDDS $dados) -ne $item.pt) { throw "Imagem incompativel em $nome. Use a GOG 1.26 em ingles." }
    $prontos[$nome] = $dados
}
# So grava depois de validar todas as imagens.
$pasta = Join-Path (Resolve-Path -LiteralPath $Destino).Path 'int6x4'
[void][IO.Directory]::CreateDirectory($pasta)
foreach ($nome in $prontos.Keys) {
    $caminho = Join-Path $pasta $nome
    if ((Test-Path -LiteralPath $caminho) -and (Get-FileHash -LiteralPath $caminho).Hash -eq (Get-ResumoDDS $prontos[$nome])) { continue }
    [IO.File]::WriteAllBytes($caminho,$prontos[$nome])
}
Write-Output 'Menu, campanhas e carregamento em portugues.'
