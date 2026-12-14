# Restaurant Empire II em português do Brasil

**[Baixar o instalador e editor 2.0 para Windows](https://github.com/davidcarloss70-oss/Restaurant-Empire-2-PTBR/releases/download/2.0/RE2_Editor_PTBR.exe)** · [Ver todos os downloads](https://github.com/davidcarloss70-oss/Restaurant-Empire-2-PTBR/releases/tag/2.0)

A tradução funciona na **Steam 1.30** e na **GOG 1.26**. O EXE contém as duas traduções, identifica a edição pelos arquivos e funciona offline. Para a instalação manual, escolha o ZIP da sua loja. Cinco arquivos diferem entre as versões, inclusive a base de dados de receitas e itens.

| Edição em inglês | Build testada | Instalação manual |
| --- | --- | --- |
| Steam 1.30 | `27309364` | [ZIP da Steam](https://github.com/davidcarloss70-oss/Restaurant-Empire-2-PTBR/releases/download/2.0/RE2_PTBR_Steam_27309364.zip) |
| GOG Galaxy 1.26 | `60145190258452323` | [ZIP da GOG](https://github.com/davidcarloss70-oss/Restaurant-Empire-2-PTBR/releases/download/2.0/RE2_PTBR_GOG_1.26.zip) |

[Guia da comunidade Steam](https://steamcommunity.com/sharedfiles/filedetails/?id=3740389404) · [Instalação manual](#instalação-manual) · [Arquivos do projeto](#arquivos-do-projeto)

## Instalação com o EXE

1. Feche o jogo. Guarde uma cópia de outros mods. Comece com o jogo em inglês e os arquivos originais da loja.
2. Abra `RE2_Editor_PTBR.exe`, clique em **Escolher pasta** e selecione `re2.exe`. Na Steam, use **Gerenciar → Explorar arquivos locais**. No Galaxy, use **Gerenciar instalação → Exibir pasta**.
3. Confira a edição identificada e clique em **Instalar tradução e botões**. O programa só libera a instalação depois de conferir os 46 arquivos.
4. Abra o jogo pela loja e escolha **Novo jogo**. Se a tradução já estiver instalada, o editor permite consultar e alterar as falas diretamente.

O editor usa o .NET Framework 4.8 do Windows. Não precisa de Python ou do ZIP separado. O executável não tem assinatura digital. Consulte os hashes no release.

## Edição de diálogos e restauração

Pesquise pelo número do bloco, cenário ou texto em inglês ou português. Edite o campo em português e clique em **Salvar fala no jogo** antes de mudar de fala. Preserve os marcadores, inclusive `_`, `$` e `\n`. O editor rejeita marcadores incompatíveis e caracteres que o jogo não consegue ler.

Os backups ficam em `%LOCALAPPDATA%\RE2-PTBR`, separados por pasta do jogo. **Restaurar inglês** requer o backup original feito pelo editor nessa instalação. Se você instalou manualmente ou perdeu o backup, verifique a integridade dos arquivos na loja. Isso pode substituir mods e alterações pessoais.

## Instalação manual

1. Feche o jogo e faça backup de outros mods. Use o ZIP da sua loja e extraia em uma pasta separada. Copie as pastas `resource`, `script` e `tutorial` para a pasta de `re2.exe`, mescle as pastas e confirme a substituição dos arquivos.
2. Para traduzir os botões, mantenha `Traduzir-botoes.ps1` e `rotulos.json.gz` juntos na pasta extraída. Abra o PowerShell nessa pasta e execute o comando abaixo, ajustando o caminho se necessário.

```powershell
.\Traduzir-botoes.ps1 -Jogo 'C:\Program Files (x86)\GOG Galaxy\Games\Restaurant Empire II'
```

3. Abra o jogo pela loja e clique em **Novo jogo**. Passe o mouse sobre as campanhas para conferir as sinopses em português.

Na Steam, o caminho padrão é `C:\Program Files (x86)\Steam\steamapps\common\Restaurant Empire 2`. Aplique apenas o ZIP correspondente à sua loja.

### Cobertura da revisão

- Os 3.459 blocos de diálogo foram revisados individualmente. Esta edição altera 2.409 blocos em relação ao primeiro pacote da GOG, com ajustes de nomes, vocabulário de cozinha, objetivos e valores de negociação.
- As 177 dicas estão em português. A base conserva os dados de cada loja fora dos campos de dica em inglês.
- A tradução acompanha os recursos de cada edição, incluindo a escala da interface na Steam e a ajuda de sugestão de preço na GOG.
- Na Steam 1.30, conferimos o carregamento, o menu, a seleção e as sinopses das duas campanhas. Na GOG 1.26, também conferimos o começo das duas campanhas. Os testes não cobrem todas as missões, resoluções ou partidas salvas.

Para relatar um problema, informe a versão, o cenário e a fala ou tela em que ocorreu. Se possível, inclua uma captura de tela.

## Arquivos do projeto

| Pasta | Conteúdo |
| --- | --- |
| [Editor](Editor/) | Código em C#, compilação do EXE e testes de instalação e restauração |
| [Traducao](Traducao/) | Textos, dados dos botões e gerador dos pacotes da Steam e da GOG |
| [Pacotes](Pacotes/) | ZIPs de instalação manual incorporados ao editor |
| [Docs](Docs/) | Guia da Steam e referências das versões anteriores |

Para jogar, use o [release 2.0](https://github.com/davidcarloss70-oss/Restaurant-Empire-2-PTBR/releases/tag/2.0). As [versões anteriores](https://github.com/davidcarloss70-oss/Restaurant-Empire-2-PTBR/releases) continuam disponíveis para consulta.

Tradução de **davidcarloss** com auxílio de inteligência artificial.
