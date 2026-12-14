# Restaurant Empire II em português do Brasil

## GOG Galaxy 1.26

**[Baixar a tradução para GOG 1.26](https://github.com/davidcarloss70-oss/Restaurant-Empire-2-PTBR/raw/refs/heads/main/GOG/RE2_PTBR_GOG_1.26.zip)** · [Arquivos de manutenção e testes](GOG/)

Este pacote foi preparado com a edição em inglês da GOG, build `60145190258452323`. Ele já inclui a tradução das duas campanhas. Não precisa instalar o patch antigo primeiro.

### Instalação

1. Feche o jogo. Se você tiver mods, faça uma cópia deles. Se já usou o pacote antigo, use **Gerenciar instalação → Verificar / Reparar** no Galaxy para recuperar os arquivos da GOG antes de aplicar a nova tradução.
2. Em **Gerenciar instalação → Exibir pasta**, localize a pasta que contém `re2.exe`.
3. Extraia o ZIP em uma pasta separada. Copie as pastas `resource`, `script` e `tutorial` para a pasta de `re2.exe`, mescle as pastas e confirme a substituição dos arquivos.
4. Para traduzir os botões, mantenha `Traduzir-botoes.ps1` e `rotulos.json.gz` juntos na pasta extraída. Abra o PowerShell nessa pasta e execute o comando abaixo, ajustando o caminho se necessário.

```powershell
.\Traduzir-botoes.ps1 -Jogo 'C:\Program Files (x86)\GOG Galaxy\Games\Restaurant Empire II'
```

5. Abra o jogo pelo Galaxy e clique em **Novo jogo**. Passe o mouse sobre as campanhas para conferir as sinopses em português.

Para voltar ao inglês, use **Verificar / Reparar**. O reparo também pode substituir outros mods. Os arquivos `.bak` do pacote antigo pertencem à versão anterior. Evite usar o aplicativo de tradução da Steam sobre a GOG.

### Cobertura da revisão

- Os 3.459 blocos de diálogo foram revisados individualmente. Esta edição altera 2.409 blocos em relação ao primeiro pacote da GOG, com ajustes de nomes, vocabulário de cozinha, objetivos e valores de negociação.
- As 177 dicas estão em português. A base conserva os dados da GOG fora dos campos de dica em inglês.
- A interface inclui os comandos novos de sugestão de preço, seleção de chef e exclusão de receita, além da ajuda de vídeo e dos atalhos atualizados.
- Foram testadas as aberturas das duas campanhas até os primeiros diálogos. Também foram verificados no jogo o menu principal, a seleção de campanha e o carregamento inicial em português. Os testes não cobrem todas as missões, resoluções e partidas salvas.

Para relatar um problema, informe a versão, o cenário e a fala ou tela em que ocorreu. Se possível, inclua uma captura de tela.

## Steam | versão anterior

O [patch original para Steam](https://github.com/davidcarloss70-oss/Restaurant-Empire-2-PTBR/raw/refs/heads/main/RE2_PTBR_Patch.zip) continua disponível. Consulte o [guia da Steam](https://steamcommunity.com/sharedfiles/filedetails/?id=3740389404) e a [documentação anterior](STEAM.md). As ferramentas antigas ficam em [App](App/). A atualização para GOG não foi validada na edição atual da Steam.
