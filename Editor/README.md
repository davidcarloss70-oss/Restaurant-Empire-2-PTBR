# Editor de diálogos 2.0

O editor para Windows contém os pacotes da Steam 1.30 e da GOG 1.26. O código em C# usa Windows Forms e o .NET Framework 4.8. A versão anterior em Python fica no [histórico](../Docs/README.md#histórico) para consulta. Esta versão edita o roteiro das campanhas e eventos, sem alterar as tabelas da interface.

## Compilação e teste

Abra o PowerShell na pasta Editor e execute `.\Compilar.ps1`. O compilador do Windows gera `RE2_Editor_PTBR.exe` com os dois pacotes e os manifestos incorporados. Uma nova tradução exige atualizar os hashes no script de compilação após conferir os ZIPs.

Com o jogo fechado, execute no Windows PowerShell 5.1 para cada instalação limpa em inglês, usando o caminho correspondente.

```powershell
.\Testar.ps1 -Originais 'C:\Program Files (x86)\Steam\steamapps\common\Restaurant Empire 2'
.\Testar.ps1 -Originais 'C:\Program Files (x86)\GOG Galaxy\Games\Restaurant Empire II'
```

O teste usa cópias em uma pasta temporária e deixa os backups no perfil local. Confere os 46 arquivos traduzidos, os marcadores de 3.459 blocos, a edição e releitura de uma fala e a restauração. No final, simula uma imagem incompatível. A recusa de mainmenu.dds seguida de OK é o resultado esperado.

Para recriar os ZIPs antes de compilar, consulte o [guia de geração dos pacotes](../Traducao/README.md).
