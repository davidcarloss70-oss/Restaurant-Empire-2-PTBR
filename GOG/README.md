# GOG 1.26 | Manutenção da tradução

O arquivo `gog.json` contém os textos em português e os hashes dos 43 arquivos usados na geração. Os índices começam em zero. Em arquivos de texto, cada índice corresponde a uma linha. No arquivo binário STD.SET, corresponde a um registro da tabela de dicas.

## Como reconstruir o pacote

Use o PowerShell 7.3 ou superior nesta pasta com uma instalação limpa em inglês da GOG. Escolha um nome de saída que ainda não exista.

```powershell
./gerar-gog.ps1 -Jogo 'C:\Program Files (x86)\GOG Galaxy\Games\Restaurant Empire II' -Saida "$PWD\teste.zip" -Conferir
```

O script lê a instalação sem gravar nela. Ele recusa originais divergentes e confere os identificadores, variáveis e marcadores. A opção `-Conferir` também compara cada resultado com o hash da tradução distribuída. Para editar, modifique os textos no JSON e omita essa opção ao gerar a versão de teste. Preserve as chaves e os marcadores. Após testar, atualize os hashes dos arquivos traduzidos antes de distribuir a nova versão.

## Validação

A build `60145190258452323` foi restaurada pelo Galaxy. Os 43 arquivos originais coincidiram com o manifesto local da GOG. Dez diferiam dos backups do patch antigo. A revisão preserva a estrutura atual de STD.SET, help.res e dos oito TXR alterados. O ZIP inclui os 43 arquivos traduzidos, sem executáveis nem backups.

O roteiro contém 3.459 blocos de quatro linhas. A verificação automática confere a posição das traduções, os separadores, os valores dinâmicos e as quebras de linha do roteiro. A revisão linguística foi direcionada a problemas identificados. As duas campanhas abriram em uma cópia de teste, com legendas e diálogos em português. Depois desses testes, houve ajustes de redação e nova validação dos arquivos.

As dicas usam apenas caracteres ASCII para evitar problemas com a fonte. O gerador grava os 177 campos de 200 bytes na tabela da GOG sem substituir outros dados. Em outras builds, confira o layout antes de adaptar o código.

## O que ainda precisa de teste

- Textos gráficos do menu, da seleção de campanha e das telas de carregamento permanecem em inglês.
- Conferir as etapas avançadas das duas campanhas, os concursos, as negociações e os tutoriais em diferentes resoluções.
- Testar salvamento e carregamento durante as campanhas e no modo livre. Verificar compatibilidade antes de usar o patch em outra build.

SHA-256 do ZIP publicado

`D7F0D0B4FC3208DCF99385339B32AB36BABDDD6A9266E7C305A5F61904F54F27`
