# Checklist objetivo de testes — Unity Editor / Windows

| ID | Passos | Resultado esperado |
|---|---|---|
| T01 | Game View 1920×1080, Play | UI em 1440×1080 central, barras de 240 px laterais, sem overflow |
| T02 | F2 / F3 / F4 | Abre Combate / Inventário / Status |
| T03 | F1 | Exibe e esconde painel de ajuda |
| T04 | Clique FIGHT várias vezes | Mensagem atualiza; HP do inimigo diminui; combate termina |
| T05 | ACT → Talk → ACT → Compliment → MERCY → Spare | Feedback adequado; combate termina sem luta |
| T06 | ITEM em combate → selecionar comida | HP se altera e item sai do inventário compartilhado |
| T07 | No inventário selecione comida → USE | HP recupera até no máximo 20; item é consumido |
| T08 | No inventário INFO → BACK | Mostra descrição e retorna sem alterar estado |
| T09 | No inventário DROP → BACK | Remove item e atualiza índice/contagem |
| T10 | Equipar Faded Ribbon → F4 | Status mostra ARMOR: Faded Ribbon e DF alterada |
| T11 | Setas + Z/Enter + X/Esc | Navegação e confirmação/cancelamento consistentes; não dispara duas ações |
| T12 | F4 depois de usar comida → F2 | HP permanece sincronizado entre telas |
| T13 | Executar gameplay 3 minutos | Sem NullReferenceException, UXML/USS inválido ou imagens faltando |
| T14 | Build Windows (se necessário) | Abre 3 telas como no Editor |
| T15 | Comparação das 3 capturas | 1920×1080; registrar divergências visuais dos mockups e capturas reais |

**Observação:** os testes estão especificados, **não foram executados em Unity neste ambiente**.
