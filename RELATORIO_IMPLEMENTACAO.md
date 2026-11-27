# RELATÓRIO DE IMPLEMENTAÇÃO — UNDERTALE UI TOOLKIT (1920 × 1080)

## 1. Resumo e Ambiente

- **Objetivo:** Reprodução funcional das três telas inspiradas em **Undertale** (**Combate**, **Inventário** e **Status**, além da aba extra **CELL** e painel de ajuda **F1**) usando exclusivamente **Unity UI Toolkit (runtime)** via `UXML` + `USS` + `C#`, preservando área ativa `1440 × 1080` (aspecto 4:3 em escala `2,25×` sobre `640 × 480`) centralizada em `1920 × 1080` com barras laterais pretas de `240 px`.
- **Versão do Unity utilizada:** `6000.3.6f1 (bbb010bdb8a3)` com **Universal Render Pipeline (URP) `17.3.0`** e **`com.unity.pipeline@1.0.1`**.
  - *Nota de integração:* O projeto foi inicialmente gerado em `6000.0.35f1`, porém o pacote `com.unity.pipeline@1.0.1` falhou ao compilar nessa versão por exigir APIs de `BuildProfile` (`GetScenesForBuild` e `overrideGlobalScenes`). O projeto foi então atualizado para a versão instalada `6000.3.6f1`, mantendo compatibilidade integral com Unity 6.
- **Input Handling:** `activeInputHandler: 2` (`Both` — Input Manager legado + Input System `1.18.0`).
- **Cena principal:** [UndertaleUIDemo.unity](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Scenes/UndertaleUIDemo.unity) (registrada como cena índice `0` em [EditorBuildSettings.asset](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/ProjectSettings/EditorBuildSettings.asset)).

---

## 2. Arquivos Adicionados e Modificados

| Arquivo | Origem / Alteração |
|---|---|
| [UndertaleUIDemo.unity](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Scenes/UndertaleUIDemo.unity) | Cena gerada via `UndertaleUIDemoSetup.CreateDemoSceneSilent()` com `Main Camera` preta e `UIDocument` + `UndertaleUIController`. |
| [UndertalePanelSettings.asset](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Settings/UndertalePanelSettings.asset) | `ScaleWithScreenSize`, `ReferenceResolution = (1920, 1080)`, `MatchWidthOrHeight = 0.5`. |
| [UndertaleScreens.uxml](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/UI/UndertaleScreens.uxml) | Reutilizado integralmente do ZIP (`app-root`, `game-viewport`, `battle-screen`, `overworld-screen`, `demo-help`). |
| [UndertaleScreens.uss](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/UI/UndertaleScreens.uss) | Fonte `PressStart2P-Regular.asset` via `-unity-font-definition`, `.app-root` preto puro `rgb(0,0,0)`, `background-size: 100% 100%`, overrides transparentes de `:hover`/`:active`/`:focus` nos botões, `padding-left: 52px` em `.choice-button` e calibração tipográfica. |
| [UndertaleUIController.cs](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Scripts/UndertaleUIController.cs) | Preservada a arquitetura original e corrigidos foco dos botões, leitura unificada de teclado no `Update()`, alinhamento vertical dos corações e exibição dinâmica de `AT`/`DF` no Status. |
| [UndertaleUIDemoSetup.cs](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Editor/UndertaleUIDemoSetup.cs) | Adicionados `CreateDemoSceneSilent()`, registro automático em `EditorBuildSettings`, proteção `!Application.isBatchMode` para `DisplayDialog` e reforço de `TextureImporterSettings` + `ImportAssetOptions.ForceUpdate` em `SetPixelArtTextureImport()`. |
| [PressStart2P-Regular.ttf](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Fonts/PressStart2P-Regular.ttf) | Fonte pixelada gratuita (SIL OFL 1.1) baixada do repositório oficial do Google Fonts. |
| [OFL.txt](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Fonts/OFL.txt) | Texto integral da licença SIL Open Font License 1.1 da fonte Press Start 2P. |
| [PressStart2P-Regular.asset](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Fonts/PressStart2P-Regular.asset) | `FontAsset` TextCore criado com `GlyphRenderMode.RASTER_HINTED`, atlas `FilterMode.Point` e conjunto ASCII pré-populado. |
| `Assets/UndertaleUIToolkit/Resources/UndertaleUI/**` | 13 PNGs originais de estudo importados com `FilterMode.Point`, `mipmapEnabled = false` e `Uncompressed`. |
| `DOCUMENTACAO/` e `PREVIAS_1920x1080/` | Documentação de referência e 3 mockups extraídos do ZIP para comparação. |
| `Screenshots/` | 4 capturas reais em Play Mode (`3` telas em `1920×1080` + `1` teste de escala em `1280×720`). |
| [.gitignore](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/.gitignore) | Criado para ignorar `Library/`, `Temp/`, `Builds/`, `Logs/`, `UserSettings/`, `*.sln`, `*.slnx`, `*.csproj`. |

---

## 3. Bugs Encontrados e Resolvidos

1. **Bloqueio de diálogo em batchmode (`UndertaleUIDemoSetup`):** `CreateDemoScene()` chamava `EditorUtility.DisplayDialog(...)` diretamente; adicionado `CreateDemoSceneSilent()`, guarda `!Application.isBatchMode` e registro automático de `UndertaleUIDemo.unity` em `EditorBuildSettings.scenes`.
2. **Texturas com `FilterMode.Bilinear` em runtime apesar de `.meta` em `Point`:** 8 das 13 texturas retornavam `FilterMode.Bilinear` em `Resources.Load<Texture2D>` antes da reimportação forçada. Atualizado `SetPixelArtTextureImport()` com `TextureImporterSettings` + `AssetDatabase.ImportAsset(..., ImportAssetOptions.ForceUpdate)` e validado `ALL_13_RUNTIME_POINT` em Play Mode.
3. **Ausência de fonte pixelada:** Baixada a fonte `Press Start 2P` (`PressStart2P-Regular.ttf`, SIL OFL 1.1) e criado `PressStart2P-Regular.asset` em modo bitmap `RASTER_HINTED` com `FilterMode.Point`, calibrando `font-size` (`24px`–`32px` nos painéis e `11px` no painel de ajuda `F1`) para evitar quebras indevidas de linha.
4. **Sobreposição entre coração vermelho e texto no submenu de combate:** `.battle-heart` ocupava `left: 5px; width: 35px;` (`40px`) enquanto `.choice-button` tinha `padding-left: 14px`. Ajustado `.choice-button` para `padding-left: 52px`.
5. **Estilos padrão de `Button` e barras laterais:** Adicionados overrides explícitos `:hover`, `:active` e `:focus` com fundo transparente/borda zero para impedir cinza padrão do Unity UI Toolkit ao passar o mouse/clicar; atualizado `-unity-background-scale-mode` para `background-size: 100% 100%`; ajustado `.app-root` para preto puro `rgb(0, 0, 0)` (regra B.3 do plano).
6. **Perda de foco e risco de duplo disparo teclado/mouse (`UndertaleUIController.cs`):** Desabilitado `focusable = false` em todos os botões da interface, suprimidos eventos de navegação do UI Toolkit (`NavigationMoveEvent`, `NavigationSubmitEvent`, `NavigationCancelEvent`) em `_root`, e migrada a leitura de teclado (`F1`–`F4`, setas, `Z`/`Enter`/`Space`, `X`/`Esc`/`Backspace`) para uma única rotina `HandleKey(KeyCode)` chamada em `Update()` via `Input.GetKeyDown`.
7. **Alinhamento vertical dos corações nos menus de Inventário e Lateral:** Ajustado `_inventoryHeart.style.top` de `62` para `71 + _selectedItem * 67` e `_menuHeart.style.top` de `24/99/174` para `34/109/184`.
8. **Bônus de equipamento estático no Status:** Corrigido `_statAtDf.text` de `"AT " + _attack + " (0)    DF " + _defense + " (0)"` para `"AT 0 (" + _attack + ")    DF 0 (" + _defense + ")"`, exibindo corretamente `DF 0 (3)` ao equipar `Faded Ribbon`.

---

## 4. Checklist de Aceitação (`T01`–`T15`)

| ID | Descrição | Resultado | Evidência / Observação |
|---|---|---|---|
| **T01** | Game View `1920×1080`, viewport `1440×1080` central, barras de `240 px` | **Passou** | Confirmado via `Screen.width x Screen.height = 1920x1080` e inspeção visual das 3 capturas reais. |
| **T02** | `F2` / `F3` / `F4` abrem Combate / Inventário / Status | **Passou** | Validado em Play Mode (`HandleKey(F2/F3/F4)` e cliques nos botões de aba/atalho). |
| **T03** | `F1` exibe e esconde painel de ajuda | **Passou** | Confirmado `HELP_INIT=None -> F1=Flex -> F1=None` em Play Mode. |
| **T04** | `FIGHT` múltiplas vezes derrota o dummy | **Passou** | 3 ataques reduziram HP do inimigo até `* The training dummy was defeated! * You won!`; `Z` reiniciou a demo. |
| **T05** | `ACT` (Check/Talk/Compliment) + `MERCY` → `Spare` | **Passou** | `Check` exibiu stats sem dano; `Talk` + `Compliment` habilitaram `Spare` (`* You spared the training dummy.`). `Flee` também validado. |
| **T06** | `ITEM` em combate usa comida e remove do inventário | **Passou** | `* Monster Candy` recuperou HP (`16 -> 20`, depois `-2` de resposta para `18 / 20`, barra em `90%`) e atualizou a lista compartilhada. |
| **T07** | No inventário `USE` em comida recupera até 20 e consome item | **Passou** | `Monster Candy` alterou HP para `20/20` (tanto no mini-bloco quanto no combate) e removeu o item. |
| **T08** | No inventário `INFO` → `BACK`/`X` sem alterar estado | **Passou** | Exibiu `* Spider Donut / * Restores 12 HP.` e retornou mantendo lista e HP intactos. |
| **T09** | No inventário `DROP` → `BACK`/`X` remove e reajusta seleção | **Passou** | Exibiu `* Dropped Bandage.` e desabilitou o slot vazio seguinte. |
| **T10** | Equipar `Faded Ribbon` → `F4` mostra `ARMOR` e `DF` | **Passou** | Status exibiu `ARMOR: Faded Ribbon` e `AT 0 (0)    DF 0 (3)`. |
| **T11** | Setas + `Z`/`Enter` + `X`/`Esc` consistentes e sem duplo disparo | **Passou** | Botões com `focusable = false`, navegação UI Toolkit suprimida e fluxo testado sem duplo acionamento; cliques `Button.clicked` também validados. |
| **T12** | Troca `F4` ↔ `F2` mantém HP e dados sincronizados | **Passou** | HP `20 / 20` preservado ao alternar entre Combate, Inventário e Status. |
| **T13** | Execução contínua sem erros, `NullReference`, UXML/USS inválidos ou imagens faltando | **Parcial / Passou no escopo** | Zero erros/warnings no Console durante todos os ciclos automatizados de Play Mode e `ALL_13_RUNTIME_POINT`; não foi feito teste manual cronometrado de 3 minutos contínuos no Editor gráfico. |
| **T14** | Build Windows (`StandaloneWindows64`) | **Passou (compilação)** | Build gerado com sucesso via `unity build` (`Exit code 0`, [UndertaleUI.exe](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Builds/UndertaleUI_Win64/UndertaleUI.exe) em `Builds/` ignorado pelo Git); execução interativa do `.exe` fora do Editor não automatizada. |
| **T15** | Comparação das 3 capturas `1920×1080` + teste `1280×720` | **Passou** | Todas as capturas inspecionadas visualmente e divergências registradas na Seção 6. |

---

## 5. Assets, Licenças e Transparência Acadêmica

- **Fonte `Press Start 2P`:** Licença **SIL Open Font License 1.1** ([OFL.txt](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Assets/UndertaleUIToolkit/Fonts/OFL.txt)), redistribuição legal e gratuita. Não foram utilizadas fontes proprietárias ou extraídas de Undertale.
- **Sprites (`Assets/UndertaleUIToolkit/Resources/UndertaleUI/`):** Todos os 13 PNGs (`training_dummy_study.png`, `room_background_study.png`, `student_study.png`, `heart_red.png`, botões `fight`/`act`/`item`/`mercy`) são **substitutos educativos originais** fornecidos no starter kit (identificados pelo sufixo `_study.png`), sem extração de assets proprietários de Toby Fox / Undertale.
- **Não há reivindicação de fidelidade pixel-perfect** em relação ao jogo publicado, tanto pela substituição artística e tipográfica quanto pela ausência de capturas oficiais licenciadas do jogo no workspace para sobreposição pixel a pixel.
- **Escopo estrito:** Não foram adicionados sistemas não solicitados (movimentação livre em mapa, minijogo de barra de ataque em tempo real, bullet hell, saves ou multiplayer).

---

## 6. Diferenças Remanescentes Observadas

1. **Barras laterais (`1920×1080`):** Nas prévias `PREVIAS_1920x1080/02_INVENTARIO_1920x1080.png` e `03_STATUS_1920x1080.png`, as laterais do mockup eram cinza escuro (`rgb(25, 25, 25)`). Na execução real, seguiu-se a regra obrigatória da Seção B.3 do plano (*"Laterais pretas de 240 px cada"*), deixando `.app-root` em preto puro `rgb(0, 0, 0)`.
2. **Mensagem inicial de combate:** Os mockups de prévia mostram `* A training dummy stands nearby.`, enquanto a lógica fornecida em `UndertaleUIController.cs` inicia com `* A training dummy blocks your path.`. Manteve-se o texto do controller para preservar a implementação base.
3. **Tipografia e arte:** Uso de `Press Start 2P` em substituição à fonte original de Undertale (*Determination Mono*), e sprites `_study.png` substitutos.
4. **Vídeo demonstrativo:** Não foi gravado vídeo `.mp4` neste ambiente headless/CLI; a evidência visual de execução está registrada nas capturas reais em `Screenshots/`.

---

## 7. Evidências Reais de Execução (Capturas do Play Mode)

- **Tela 1 — Combate (`1920×1080`):** [01_COMBATE_REAL_1920x1080.png](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Screenshots/01_COMBATE_REAL_1920x1080.png)
- **Tela 2 — Inventário (`1920×1080`):** [02_INVENTARIO_REAL_1920x1080.png](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Screenshots/02_INVENTARIO_REAL_1920x1080.png)
- **Tela 3 — Status (`1920×1080`):** [03_STATUS_REAL_1920x1080.png](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Screenshots/03_STATUS_REAL_1920x1080.png)
- **Escala Proporcional (`1280×720`):** [04_COMBATE_1280x720.png](file:///C:/Users/Rubens/Documents/GitHub/undertaleUI/Screenshots/04_COMBATE_1280x720.png)

---

## 8. Histórico de Commits por Fase

1. `chore: initial Unity project baseline`
2. `feat/ui-undertale-01-import-and-scene`
3. `feat/ui-undertale-02-visual-match`
4. `feat/ui-undertale-03-battle-functional`
5. `feat/ui-undertale-04-inventory-functional`
6. `feat/ui-undertale-05-status-navigation`
7. `test/ui-undertale-06-validation`
