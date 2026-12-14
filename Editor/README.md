# Editor de diálogos 2.0

O editor para Windows contém os pacotes da Steam 1.30 e da GOG 1.26. O código em C# usa Windows Forms e o .NET Framework 4.8. A versão anterior em Python fica em `App` para consulta. Esta versão edita o roteiro das campanhas e eventos, sem alterar as tabelas da interface.

## Compilação e teste

Abra o PowerShell na pasta Editor e execute `.\Compilar.ps1`. O compilador do Windows gera `RE2_Editor_PTBR.exe` com os dois pacotes e os manifestos incorporados. Uma nova tradução exige atualizar os hashes no script de compilação após conferir os ZIPs.

Com o jogo fechado, execute no Windows PowerShell 5.1 para cada instalação limpa em inglês, usando o caminho correspondente.

```powershell
.\Testar.ps1 -Originais 'C:\Program Files (x86)\Steam\steamapps\common\Restaurant Empire 2'
.\Testar.ps1 -Originais 'C:\Program Files (x86)\GOG Galaxy\Games\Restaurant Empire II'
```

O teste usa cópias em uma pasta temporária e deixa os backups no perfil local. Confere os 46 arquivos traduzidos, os marcadores de 3.459 blocos, a edição e releitura de uma fala e a restauração. No final, simula uma imagem incompatível. A recusa de mainmenu.dds seguida de OK é o resultado esperado.

## Pacote da Steam

Para reconstruir o ZIP da Steam, use o PowerShell 7.3 ou superior a partir da raiz do repositório e escolha uma saída nova.

```powershell
.\GOG\gerar-gog.ps1 -Steam -Conferir -Jogo 'C:\Program Files (x86)\Steam\steamapps\common\Restaurant Empire 2' -Saida "$PWD\teste-steam.zip"
```

A base STD.SET mantém os dados da Steam fora dos campos de dicas. A edição da Steam também tem ajustes de ajuda e textos próprios em t_basic, t_gameop e t_tgame, incluindo a escala da interface.
