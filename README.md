# Valheim Bigger Inventory

Mod BepInEx 5 para Valheim que expande o inventário do jogador com linhas e colunas configuráveis.

## Funcionalidades

- **Linhas extras** — adiciona linhas ao inventário (padrão: +4, totalizando 8x8)
- **Colunas extras** — adiciona colunas ao inventário (padrão: 0)
- **Redimensionamento visual automático** — a moldura, o fundo e os elementos da UI são redimensionados junto com a grade
- **Validação multiplayer** — servidor loga a configuração no início; cliente verifica as dimensões ao spawnar e avisa se houver不一致
- **Compatível com baús** — o container também expande visualmente junto com o inventário do jogador

## Instalação

1. Tenha o **BepInEx 5** instalado no seu Valheim
2. Baixe o `ValheimBiggerInventory.dll` da [página de releases](https://github.com/paulojamel22/ValheimBiggerInventory/releases)
3. Copie para `BepInEx/plugins/ValheimBiggerInventory/`
4. Inicie o jogo — o arquivo de configuração será gerado em `BepInEx/config/com.github.valheimbiggerinventory.cfg`

## Configuração

Edite `BepInEx/config/com.github.valheimbiggerinventory.cfg`:

| Parâmetro | Tipo | Padrão | Descrição |
|---|---|---|---|
| `ExtraRows` | int | 4 | Linhas adicionais (o vanilla tem 8x4) |
| `ExtraColumns` | int | 0 | Colunas adicionais |
| `Debug` | bool | false | Habilita logs detalhados no console do BepInEx |

Exemplo para 10x6:
```ini
[General]
ExtraRows = 6
ExtraColumns = 2
Debug = false
```

## Multiplayer

**Todos os jogadores (servidor e clientes) precisam ter o mod instalado com os mesmos valores de `ExtraRows` e `ExtraColumns`.**

- O servidor loga a configuração ao iniciar (`Game.Start`)
- O cliente verifica as dimensões do inventário ao spawnar (`Game.SpawnPlayer`) e exibe um aviso se houver divergência
- Não há sincronização automática via RPC — a configuração deve ser combinada manualmente

## Build

```powershell
.\build.ps1
```

Requer:
- Visual Studio 2022 (ou `dotnet build` com MSBuild)
- Valheim instalado em `C:\Program Files (x86)\Steam\steamapps\common\Valheim`

O script compila em `Release` e copia a DLL para `BepInEx/plugins/ValheimBiggerInventory/`.

## Limitações conhecidas

- O patch `InventoryGrid.Awake` roda para todas as grades (jogador + barra de atalhos). A barra de atalhos também é redimensionada — inofensivo.
- Transformos ancestrais compartilhados (`Inventory_screen`, `LoadingGUI`, `_GameMain`) são redimensionados apenas uma vez via `HashSet<int>` (prevenção de double-resize).

## Licença

MIT
