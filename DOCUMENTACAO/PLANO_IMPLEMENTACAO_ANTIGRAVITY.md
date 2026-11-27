# PLANO DE IMPLEMENTAÇÃO — UNDERTALE / UI TOOLKIT / 1920 × 1080

**Objetivo:** implementar e validar no Unity três telas de um jogo publicado, inspiradas nas interfaces de **Undertale**: **(1) combate, (2) inventário, (3) status**. Priorizar a reprodução fiel de diagramação e interação em uma entrega acadêmica feita com **Unity UI Toolkit (runtime)**, sem Unity UI Canvas para os menus. **Não** criar o RPG completo.

## A. Arquivos já fornecidos (reutilizar; NÃO recriar do zero)

- `Assets/UndertaleUIToolkit/UI/UndertaleScreens.uxml`: árvore UI Toolkit de todas as telas.
- `Assets/UndertaleUIToolkit/UI/UndertaleScreens.uss`: posicionamento, cores, painéis, botões e estilos.
- `Assets/UndertaleUIToolkit/Scripts/UndertaleUIController.cs`: lógica C# demonstrativa de interatividade, teclado/mouse, itens, HP, combate e status.
- `Assets/UndertaleUIToolkit/Editor/UndertaleUIDemoSetup.cs`: ferramentas para criar cena e configurar importação pixel art.
- `Assets/UndertaleUIToolkit/Resources/UndertaleUI/`: PNGs *originais para este estudo* (feitos para a atividade, NÃO extraídos do jogo): botões FIGHT/ACT/ITEM/MERCY, variações selecionadas, coração, sprite de personagem genérico, dummy e sala.
- `PREVIAS_1920x1080/`: três imagens-alvo ilustrativas com o layout 16:9 de apresentação.
- `DOCUMENTACAO/MAPA_DIMENSOES_640_1920.json`: mapa de dimensões de referência. A geometria é um ponto inicial e **deve ser conferida contra capturas do jogo real**; não é um levantamento pixel-perfect certificado.

## B. Dimensões — REGRA INEGOCIÁVEL

1. **Resolução da Game View:** **1920 × 1080**.
2. **Layout original de referência:** **640 × 480**, aspecto 4:3.
3. **Escala:** 2,25×. Área ativa: **1440 × 1080**, começando em **X = 240, Y = 0**. Laterais pretas de **240 px** cada. Não esticar 4:3 para 16:9.
4. Conversão para coordenadas da tela: `x_tela = 240 + 2,25*x_base`, `y_tela = 2,25*y_base`; `largura_tela = 2,25*largura_base`; `altura_tela = 2,25*altura_base`.
5. Em `PanelSettings`, usar `ScaleWithScreenSize`, `ReferenceResolution = (1920,1080)` e `MatchWidthOrHeight = 0.5`. A `game-viewport` (já no USS) deve ter `left=240`, `width=1440`, `height=1080`.
6. Os filhos de `game-viewport` usam **coordenadas LOCAIS**; não somar 240 px novamente. Valores fracionados podem ser arredondados para CSS inteiro e verificados no Game View. Preservar `filterMode = Point` e sem mipmaps para PNGs.
7. Regiões-alvo iniciais (**base 640×480**; valores em `[x,y,w,h]`):

| Tela | Elemento | Base 640×480 | Full HD absoluta (aprox.) |
|---|---|---|---|
| Combate | Caixa de diálogo | `[32,250,576,141]` | `[312,563,1296,317]` |
| Combate | FIGHT | `[32,432,120,42]` | `[312,972,270,95]` |
| Combate | ACT | `[185,432,120,42]` | `[656,972,270,95]` |
| Combate | ITEM | `[338,432,120,42]` | `[1001,972,270,95]` |
| Combate | MERCY | `[491,432,120,42]` | `[1345,972,270,95]` |
| Inventário/Status | Menu lateral | `[23,171,134,139]` | `[292,385,302,313]` |
| Inventário/Status | Bloco de dados | `[23,317,134,129]` | `[292,713,302,290]` |
| Inventário/Status | Painel maior | `[174,62,444,381]` | `[632,140,999,857]` |

**Observação:** os PNGs de prévia mostram um **mockup adaptado**, não uma captura do jogo original; ao conseguir screenshots legítimas do jogo na mesma situação, medir diferenças usando overlays de transparência e atualizar mapa/USS.

## C. Fases — executar nesta ordem e fazer commits separados

### Fase 1 — integração segura

- Detectar a versão exata do projeto e Unity (preferência: 2022.3 LTS ou Unity 6) e inspecionar conflitos em `Assets/UndertaleUIToolkit`.
- Copiar/importar o diretório `Assets/UndertaleUIToolkit` diretamente para o `Assets` do projeto. Não sobrescrever cenas/configurações existentes.
- Aguardar importação, resolver **todos** erros do Console primeiro; não fazer refactor geral.
- Usar **Tools → Undertale UI Study → 2 - Set Pixel Art Texture Import**.
- Usar **Tools → Undertale UI Study → 1 - Create Demo Scene (1920x1080)**. Abrir `Assets/UndertaleUIToolkit/Scenes/UndertaleUIDemo.unity`.
- Conferir `UIDocument`, `PanelSettings`, `UXML`, `USS` e script no mesmo GameObject; `Camera` preta.
- Executar em **Play Mode**. Testar rendering em Game View 1920×1080.
- Commit sugerido: `feat/ui-undertale-01-import-and-scene`.

### Fase 2 — fidelidade visual e tipografia

- Confirmar **cada painel**, alinhamento, escala, espessura das bordas, botão, textos e selecionadores nas prévias `PREVIAS_1920x1080`.
- Fonte: **não existe arquivo de fonte no pacote**. Buscar uma fonte pixelada **gratuita e legalmente redistribuível** (ex.: Press Start 2P, licença OFL, verificar condições antes de importar), atribuir aos textos do USS/Panel e calibrar o tamanho real. **Não** usar fontes pagas, extraídas ou licenciadas de Undertale sem autorização.
- Ajustar `-unity-background-scale-mode`/Sprites com `Point` para não borrar os PNGs.
- Conferir os valores contra screenshots de referência de Undertale à resolução base 640×480 e criar quadro de diferenças — sem prometer equivalência perfeita com os assets substitutos.
- Garantir o brilho/seleção amarelo, coração vermelho, espaçamentos e painéis brancos/pretos.
- Evitar efeitos visuais incompatíveis com o original; não usar DOTween/Feel aqui, pois não são necessários para o trabalho.
- Commit: `feat/ui-undertale-02-visual-match`.

### Fase 3 — tela 1, combate

- Preservar o controller fornecido, corrigindo problemas descobertos no Console e no Play Mode, **não substituir por telas estáticas**.
- FIGHT: subtrai vida do dummy e mostra resultado; ACT: Check/Talk/Compliment; ITEM: abre inventário de batalha e usa item, afetando HP/estoque; MERCY: Spare/Flee.
- Atualizar HP, barra amarela/vermelha, lista de itens, feedback de ações e fim de combate. FIGHT não requer sistema de ataque em tempo real: é uma simulação coerente para trabalho de UI.
- Mouse e setas + Z/Enter + X/Esc devem produzir os mesmos resultados.
- Corrigir interceptação de teclado, foco e callbacks se botões dispararem duas ações.
- Commit: `feat/ui-undertale-03-battle-functional`.

### Fase 4 — tela 2, inventário

- Listar os 4 itens de teste e permitir selecionar até 8 slots (vazios inativos).
- USE: comida recupera HP e desaparece, equipamento atualiza defesa/arma; INFO: abre descrição; DROP: remove item com confirmação visual.
- Coração acompanha seleção; valores são compartilhados com combate e status, **sem reset ao trocar de tela**.
- Teclas Up/Down escolhem item; Left/Right escolhem USE/INFO/DROP; Z confirma; X volta.
- Commit: `feat/ui-undertale-04-inventory-functional`.

### Fase 5 — tela 3, status e navegação

- Status deve mostrar nome, LV, HP, AT, DF, WEAPON, ARMOR, EXP/NEXT e GOLD. Dados atualizados pelo mesmo estado do inventário/combate.
- Implementar cliques ITEM, STAT e CELL (CELL é **extra**, não uma das 3 telas obrigatórias).
- F2 = combate; F3 = inventário; F4 = status; F1 = ajuda/atalhos; X/Esc = voltar. Testar ida e volta sem perda de estado.
- Commit: `feat/ui-undertale-05-status-navigation`.

### Fase 6 — QA, apresentação e documentação

- Testar no Editor e em **build Windows** se viável. Conferir logs sem warnings repetidos, NullReference, erros de UXML/USS ou assets ausentes.
- Testar tamanhos **1920×1080** (obrigatório) e opcionalmente **1280×720**/**2560×1440** para provar responsividade proporcional; layout 4:3 deve permanecer centralizado.
- Capturar uma imagem de **cada tela em execução** (não usar mockup como evidência de execução). Comparar com `PREVIAS_1920x1080` e registrar diffs.
- Entregar prints, cena funcional, código UXML/USS/C#, lista de assets/licenças e vídeo curto mostrando as três telas funcionando.
- Commit: `test/ui-undertale-06-validation`.

## D. Critérios de aceite (obrigatórios)

- [ ] Game View de referência 1920×1080, viewport 1440×1080 central, barras laterais 240 px.
- [ ] Três telas distinguíveis: batalha, inventário, status.
- [ ] Interface principal **100% UI Toolkit** via UXML+USS; um único UIDocument ou estrutura compatível.
- [ ] Botões, foco e teclado funcionais no Play Mode (F1/F2/F3/F4, arrows, Z, X/Esc, mouse).
- [ ] Ações FIGHT, ACT, ITEM, MERCY com feedback; sem botão morto.
- [ ] USE/INFO/DROP funcionam; dados de HP e equipamentos refletem no status.
- [ ] Sem distorcer sprites / painéis; sem erros no Console.
- [ ] `Pixel Art` com `FilterMode.Point`; fonte pixel alinhada.
- [ ] Layout confrontado com capturas legítimas do jogo original, diferenças e substituições documentadas.
- [ ] Evidência de execução de 3 telas, com resolução visível.

## E. Restrições e transparência acadêmica

- O pacote **não contém sprites ou fonte originais extraídos de Undertale**; imagens são substitutos originais do exercício. Por isso, **não afirmar pixel-perfect** em relação ao jogo publicado sem uma etapa separada de comparação de screenshots e, quando apropriado, obtenção autorizada de assets.
- Não incluir builds, sprites, trilhas ou fontes proprietárias de Undertale em entregas públicas sem autorização.
- O código foi elaborado como **base de integração**, porém **não foi compilado/testado no Editor Unity neste ambiente**. O Antigravity deve verificar API/compilação antes de usar como entrega final.
- Evitar implementar sistemas não pedidos (movimento real em mundo, batalha bullet hell completa, saves, multiplayer).

## F. Resultado que o Antigravity deve devolver

1. Cena abrindo diretamente em 1920×1080 no Play Mode, com 3 telas funcionais.
2. Relatório `RELATORIO_IMPLEMENTACAO.md` com arquivos mexidos, versão Unity, bugs resolvidos, validações e prints reais.
3. Lista das diferenças remanescentes entre referência e reprodução (se existirem).
4. Commits curtos por fase; sem alterações desnecessárias em outros módulos do projeto.
