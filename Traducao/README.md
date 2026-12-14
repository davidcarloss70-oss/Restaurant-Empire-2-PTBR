# Manutenção da tradução para Steam e GOG

O arquivo `gog.json` contém os textos em português e os hashes dos 43 arquivos usados na geração. Os índices começam em zero. Em arquivos de texto, cada índice corresponde a uma linha. No arquivo binário STD.SET, corresponde a um registro da tabela de dicas.

O arquivo `steam.json` substitui cinco entradas na Steam 1.30, build `27309364`. São elas `std.set`, `help.res`, `t_basic.txr`, `t_gameop.txr` e `t_tgame.txr`. As dicas preservam os dados de cada loja.

## Como reconstruir os pacotes

Use o PowerShell 7.3 ou superior nesta pasta com uma instalação limpa em inglês da loja correspondente. Escolha um nome de saída que ainda não exista.

```powershell
./Gerar-pacote.ps1 -Steam -Jogo 'C:\Program Files (x86)\Steam\steamapps\common\Restaurant Empire 2' -Saida "$PWD\teste-steam.zip" -Conferir
./Gerar-pacote.ps1 -Jogo 'C:\Program Files (x86)\GOG Galaxy\Games\Restaurant Empire II' -Saida "$PWD\teste.zip" -Conferir
```

O script lê a instalação sem gravar nela. Ele recusa originais divergentes e confere os identificadores, variáveis e marcadores. A opção `-Conferir` também compara cada resultado com o hash da tradução distribuída. Para editar, modifique os textos no JSON e omita essa opção ao gerar a versão de teste. Preserve as chaves e os marcadores. Após testar, atualize os hashes dos arquivos traduzidos antes de distribuir a nova versão.

## Validação

A build `60145190258452323` foi restaurada pelo Galaxy. Os 43 arquivos originais coincidiram com o manifesto local da GOG. Dez diferiam dos backups do patch antigo. A revisão preserva a estrutura atual de STD.SET, help.res e dos oito TXR alterados. O ZIP contém 43 arquivos traduzidos e dois arquivos para aplicar os rótulos gráficos.

O roteiro contém 3.459 blocos de quatro linhas. A verificação automática confere a posição das traduções, os separadores, os valores dinâmicos e as quebras de linha do roteiro. A revisão individual das duas campanhas e dos diálogos compartilhados alterou 2.409 blocos em relação ao primeiro pacote da GOG. Em duas falas sobre a trupe de circo, a localização da trupe ficou implícita para evitar uma contradição geográfica no roteiro. As duas campanhas abriram em uma cópia de teste, com legendas e diálogos em português. Depois desses testes, houve ajustes de redação e nova validação dos arquivos.

As dicas usam apenas caracteres ASCII para evitar problemas com a fonte. O gerador grava os 177 campos de 200 bytes na tabela da GOG sem substituir outros dados. Em outras builds, confira o layout antes de adaptar o código.

## Botões e telas de carregamento

O script `Traduzir-botoes.ps1` funciona no Windows PowerShell 5.1 e no PowerShell 7. Ele confere o SHA-256 de `rotulos.json.gz`, que contém os pixels dos 21 novos rótulos e suas posições. Ele valida as três imagens antes de gravar qualquer alteração em `int6x4`. Imagens já traduzidas são aceitas. Para gerar uma cópia de teste, acrescente `-Destino` com o caminho de uma pasta existente e gravável. O ZIP não inclui as texturas completas do jogo.

O menu principal, a seleção de campanha e o carregamento inicial foram conferidos em uma cópia do jogo.

## O que ainda precisa de teste

- Conferir as etapas avançadas das duas campanhas, os concursos, as negociações e os tutoriais em diferentes resoluções.
- Testar salvamento e carregamento durante as campanhas e no modo livre. Verificar compatibilidade antes de usar o patch em outra build.

SHA-256 do ZIP da Steam

`D7B7F1758C82B4C147EFF0734C09308C635B5D06313BDAA133631B7420E82EE6`

SHA-256 do ZIP da GOG

`7C5F9523ADFB2C883212369BFD0062ECFD741286CC5E3A3CEBFF1EC4F8CFCBEA`
