# Planejamento das interfaces

> Registro do planejamento original v0.7. Para a implementação atual, consulte `Implementacao.md`, os manuais revisados e o PDF v1.1.

## Identidade visual

Tema dark tecnológico, corporativo e minimalista. Fundo azul-marinho/grafite, azul primário, ciano, verde de sucesso, amarelo de alerta e vermelho de erro. Menu lateral fixo, cabeçalho de usuário, indicadores, grades modernas e formulários agrupados. Um botão principal por contexto; status com texto, não só cor. Evitar caixas decorativas, redundâncias e funcionalidades sem implementação.

| Token | Hex | Uso |
| --- | --- | --- |
| Background | #0B1220 | Fundo |
| Sidebar | #111C2E | Menu e cabeçalho |
| Surface | #172438 | Cards e campos |
| Border | #334155 | Separadores |
| Primary | #2563EB | Ação principal |
| Accent | #22D3EE | Destaques e foco |
| Success | #22C55E | Sucesso |
| Warning | #EAB308 | Alerta |
| Error | #EF4444 | Erro |
| Text | #E2E8F0 | Texto principal |
| Muted | #94A3B8 | Texto secundário |
| White | #FFFFFF | Contraste |

Segoe UI; títulos 22–26 pt; seções 14–16 pt; texto 10–11 pt e auxiliar 9 pt. Botões 36–42 px, campos 36–40 px quando suportados; espaçamentos 8/12/16/24 px; menu 220 px e cabeçalho 64 px. Janela de referência 1440 × 900; mínimo pretendido 1280 × 720 lógico. Usar Dock, Anchor e TableLayoutPanel, testar escala DPI e rolagem interna. Teclado, foco, contraste e texto de status devem ser acessíveis. Dimensões não validadas em WinForms.

## Navegação

Após login, FrmPrincipal hospeda um UserControl por módulo. Menu: Dashboard (todos); PDV/Vendas (admin/caixa); Cadastros (Clientes: admin/caixa; Produtos/Categorias/Fornecedores: admin/estoquista); Estoque (Controle/Movimentações: admin/estoquista); Compras (Pedidos/Recebimentos: admin/estoquista); Promoções, Relatórios, Administração (Usuários/Auditoria/Configurações) somente admin. Sair no rodapé. Diálogos modais para edição, seleção, pagamento, detalhes e confirmação. Ocultar menu não substitui autorização.

## Catálogo das 22 classes de interface

### 01 — FrmLogin

**Tipo:** Form · **Acesso:** Todos · **Service/coordenação:** AuthService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Dois painéis: marca à esquerda; formulário à direita. |
| Campos e dados | E-mail e senha mascarada; ambos obrigatórios. |
| Ações | Entrar (Enter), mostrar/ocultar senha, fechar. |
| Validação e comportamento | Erro genérico; bloquear login inválido/inativo. Sem recuperação pública. |

### 02 — FrmPrincipal

**Tipo:** Form · **Acesso:** Autenticados · **Service/coordenação:** NavigationService / SessionContext.

| Aspecto | Especificação |
| --- | --- |
| Layout | Menu lateral fixo, cabeçalho, conteúdo central e logout. |
| Campos e dados | Título, usuário e perfil, menu permitido. |
| Ações | Navegar e sair; iniciar dashboard após login. |
| Validação e comportamento | Confirmar descarte de alterações/carrinho; limpar sessão e controles. |

### 03 — UcDashboard

**Tipo:** UserControl · **Acesso:** Todos por perfil · **Service/coordenação:** DashboardService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Cards no topo, gráfico de sete dias, ranking de cinco produtos por faturamento. |
| Campos e dados | Admin: faturamento/vendas do dia, SKUs com saldo, alertas, pedidos pendentes, clientes ativos. Caixa: próprios indicadores e vendas recentes. Estoque: saldos, baixo, zerado, pendências, recebimentos do dia. |
| Ações | Atualizar; atalho para PDV quando permitido. |
| Validação e comportamento | Excluir vendas canceladas; dados por perfil, sem somar unidades heterogêneas. |

### 04 — UcPDV

**Tipo:** UserControl · **Acesso:** Admin, Caixa · **Service/coordenação:** VendaService / PagamentoService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Pesquisa e cliente acima; carrinho à esquerda e resumo à direita. |
| Campos e dados | Nome/SKU/código de barras; cliente ativo opcional; produto, unidade, quantidade, preço, desconto, total; subtotal bruto, desconto e total líquido. |
| Ações | Adicionar, alterar quantidade, remover, selecionar cliente, pagamento, descartar carrinho. F2/F4/F6/F8/F9. |
| Validação e comportamento | Agrupar produto, validar unidade e saldo, promoção automática, sem desconto manual. Leitor como teclado; carrinho em memória. |

### 05 — FrmPagamento

**Tipo:** Form modal · **Acesso:** Admin, Caixa · **Service/coordenação:** PagamentoService / VendaService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Total destacado, quatro formas, resumo de pagamento e troco. |
| Campos e dados | Dinheiro recebido, PIX, crédito, débito; parcela em dinheiro calculada, faltante e troco. |
| Ações | Confirmar venda ou voltar ao carrinho. |
| Validação e comportamento | Soma efetiva exata; troco só dinheiro; zero líquido dispensa pagamentos; revalidar preço/estoque; bloquear envio duplicado e resultado incerto. |

### 06 — UcVendas

**Tipo:** UserControl · **Acesso:** Admin, Caixa (próprias) · **Service/coordenação:** VendaService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Filtros, tabela e totais. |
| Campos e dados | Período, ID, cliente, status, operador (só admin); colunas ID, data, cliente, operador, subtotal, desconto, total, status. |
| Ações | Consultar, limpar filtros, atualizar, detalhes, nova venda. |
| Validação e comportamento | Filtrar vendas próprias no Service; canceladas identificadas. |

### 07 — FrmDetalhesVenda

**Tipo:** Form modal · **Acesso:** Admin, Caixa (próprias) · **Service/coordenação:** VendaService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Quatro seções: identificação, itens, pagamentos e cancelamento. |
| Campos e dados | ID, data, cliente, operador, status; quantidade/preço/desconto/total; forma, valor, troco, status; cancelador, data e motivo. |
| Ações | Voltar; cancelar integralmente (admin e FINALIZADA). |
| Validação e comportamento | Justificativa e confirmação de devolução física e financeira. Sem edição. |

### 08 — UcClientes

**Tipo:** UserControl + edição modal · **Acesso:** Admin, Caixa · **Service/coordenação:** ClienteService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Pesquisa, status e tabela; formulário de dados cadastrais. |
| Campos e dados | Nome obrigatório; CPF único quando informado; telefone, email, endereço opcionais; ativo por padrão. Lista: ID, nome, CPF, telefone, email, status. |
| Ações | Novo, visualizar, editar, inativar, reativar, excluir sem vínculos, atualizar. |
| Validação e comportamento | Validar CPF; não excluir com vendas. |

### 09 — UcProdutos

**Tipo:** UserControl + edição modal · **Acesso:** Admin, Estoquista · **Service/coordenação:** ProdutoService / FornecedorService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Lista; edição em abas Dados gerais, Fornecedores e Promoções. |
| Campos e dados | Nome, SKU, categoria, unidade e preço venda obrigatórios; código barras/descrição opcionais; custo e mínimo padrão zero; saldo leitura; ativo. Vínculos: fornecedor, código, custo, ativo; promoção e vigência. Lista: SKU, nome, categoria, unidade, preço, saldo, status. |
| Ações | Novo, visualizar, editar, inativar/reativar, vincular fornecedor, consultar promoção (estoquista); gestão de campanha só admin. |
| Validação e comportamento | Sem edição de saldo; bloquear inativação com saldo/compras pendentes ou campanha sem ativo; unidade imutável após histórico. Filtros nome, SKU, barras, categoria, status. |

### 10 — UcCategorias

**Tipo:** UserControl + edição modal · **Acesso:** Admin, Estoquista · **Service/coordenação:** CategoriaService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Pesquisa, tabela e formulário simples. |
| Campos e dados | Nome único obrigatório, descrição opcional, ativo. Lista: ID, nome, descrição, quantidade vinculada, status. |
| Ações | Novo, visualizar, editar, inativar, reativar, excluir quando permitido. |
| Validação e comportamento | Bloquear inativação com produtos ativos e exclusão com vínculos; filtros nome/status. |

### 11 — UcFornecedores

**Tipo:** UserControl + edição modal · **Acesso:** Admin, Estoquista · **Service/coordenação:** FornecedorService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Lista e abas Dados gerais e Produtos fornecidos. |
| Campos e dados | Razão social e CNPJ obrigatórios; nome fantasia, telefone, email, endereço opcionais; ativo. Vínculo: produto, código, custo, status. Lista: razão, fantasia, CNPJ, telefone, status. |
| Ações | Novo, visualizar, editar, vincular produto, inativar/reativar, excluir sem vínculos. |
| Validação e comportamento | CNPJ numérico/alfanumérico; não inativar com pedidos pendentes; filtros nome/CNPJ/status. |

### 12 — UcUsuarios

**Tipo:** UserControl + edição modal · **Acesso:** Admin · **Service/coordenação:** UsuarioService / PermissionService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Lista, edição e diálogo separado de redefinição. |
| Campos e dados | Nome, email, perfil obrigatórios; senha e confirmação na criação/redefinição; ativo. Lista: nome, email, perfil, status, criado em. |
| Ações | Novo, visualizar, editar, redefinir senha, inativar e reativar. |
| Validação e comportamento | Senha mínimo 12 caracteres, até 72 bytes; não expor hash; proteger último admin. Filtros nome/perfil/status. |

### 13 — UcEstoque

**Tipo:** UserControl · **Acesso:** Admin, Estoquista · **Service/coordenação:** EstoqueService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Cards de saldos e alertas, filtros, tabela. |
| Campos e dados | Filtros produto, SKU, categoria, situação, status. Colunas SKU, produto, categoria, unidade, saldo, mínimo, situação. |
| Ações | Ajustar estoque, histórico do produto, atualizar, limpar filtros. |
| Validação e comportamento | Cards de ativos; com saldo inclui baixos; baixo positivo, zerado separado; sem edição direta. |

### 14 — FrmAjusteEstoque

**Tipo:** Form modal · **Acesso:** Admin, Estoquista · **Service/coordenação:** EstoqueService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Produto/saldo atuais, tipo, quantidade, justificativa, prévia. |
| Campos e dados | Produto e unidade leitura; entrada/saída, quantidade positiva, justificativa obrigatória. |
| Ações | Confirmar ajuste, voltar. |
| Validação e comportamento | Revalidar saldo; impedir negativo; auditar; registrar nova movimentação para correções. |

### 15 — UcMovimentacoes

**Tipo:** UserControl · **Acesso:** Admin, Estoquista · **Service/coordenação:** EstoqueService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Filtros e tabela de histórico; detalhes da origem. |
| Campos e dados | Período, produto, tipo, responsável; data, produto, tipo, quantidade, saldo anterior/posterior, usuário, origem, justificativa. |
| Ações | Consultar detalhes, atualizar, limpar filtros. |
| Validação e comportamento | Somente leitura; entrada verde, saída vermelha, texto e sinais. |

### 16 — UcPedidosCompra

**Tipo:** UserControl · **Acesso:** Admin, Estoquista · **Service/coordenação:** PedidoCompraService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Indicadores, filtros, lista e detalhes. |
| Campos e dados | Número, fornecedor, período, status; ID, fornecedor, data, previsão, valor, responsável, status; itens/recebimentos em detalhes. |
| Ações | Novo pedido, visualizar, receber mercadorias, cancelar quando permitido. |
| Validação e comportamento | Cancelamento só antes de recebimentos, motivo obrigatório; não editar pedido registrado. |

### 17 — FrmNovoPedido

**Tipo:** Form modal · **Acesso:** Admin, Estoquista · **Service/coordenação:** PedidoCompraService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Cabeçalho e carrinho de compras; total no rodapé. |
| Campos e dados | Fornecedor ativo, previsão opcional, observação; data e usuário automáticos; produto vinculado ativo, quantidade, custo unitário sugerido/editável, subtotal. |
| Ações | Adicionar/remover, alterar quantidade, confirmar pedido, voltar. |
| Validação e comportamento | Pelo menos um item; custo >= 0; previsão válida; pedido ABERTO; não alterar estoque. |

### 18 — UcRecebimentoCompra

**Tipo:** UserControl · **Acesso:** Admin, Estoquista · **Service/coordenação:** RecebimentoService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Selecionar pedido pendente; tabela de quantidades; histórico e confirmação. |
| Campos e dados | Produto, unidade, solicitado, recebido, pendente, receber agora; documento e observação opcionais; histórico por pedido/data/fornecedor/documento/responsável. |
| Ações | Consultar pedido, confirmar recebimento, consultar histórico. |
| Validação e comportamento | Zero na linha significa não receber; ao menos uma linha positiva; nunca ultrapassar pendente; sem edição/cancelamento de recebimento. |

### 19 — UcPromocoes

**Tipo:** UserControl + edição modal · **Acesso:** Admin · **Service/coordenação:** PromocaoService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Listagem filtrável (DataGridView ou cards) e edição de campanha/vínculos. |
| Campos e dados | Nome obrigatório, descrição, percentual/fixo, valor, início/fim, produtos vinculados, habilitação. Filtros nome/tipo/período/situação. |
| Ações | Nova, visualizar, editar quando permitido, gerenciar produtos, inativar/reativar. |
| Validação e comportamento | Vigente/agendada/encerrada/inativa calculados; congelar tipo/valor/período após uso; bloquear campanha habilitada sem produto ativo. |

### 20 — UcRelatorios

**Tipo:** UserControl · **Acesso:** Admin · **Service/coordenação:** RelatorioService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Central de oito relatórios; seleção, filtros, indicadores e grade. |
| Campos e dados | Filtros por relatório (período, status, entidade); totais e linhas conforme seção de relatórios. |
| Ações | Consultar, limpar filtros, voltar; exportar somente se implementado. |
| Validação e comportamento | Sem lucro histórico; resultados filtrados, vazios não são erros. |

### 21 — UcAuditoria

**Tipo:** UserControl · **Acesso:** Admin · **Service/coordenação:** AuditoriaService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Filtros, grade e descrição detalhada. |
| Campos e dados | Período, usuário, ação, entidade; data/hora, responsável, ação, entidade, registro, descrição. |
| Ações | Consultar, detalhes, atualizar. |
| Validação e comportamento | Somente leitura; nenhum segredo em registros. |

### 22 — UcConfiguracoes

**Tipo:** UserControl · **Acesso:** Admin · **Service/coordenação:** ConfiguracaoService.

| Aspecto | Especificação |
| --- | --- |
| Layout | Seções aplicativo, banco, regionalização, aparência e diagnóstico. |
| Campos e dados | Nome/versão/tecnologias, estado e identificação do banco, pt-BR, BRL, fuso, dark padrão. |
| Ações | Testar conexão. |
| Validação e comportamento | Não exibir senha; conexão configurada durante instalação; sem tabela de configurações. |

## Componentes e padrões de interação

| Componente | Função |
| --- | --- |
| SidebarControl | Navegação e grupos por perfil. |
| HeaderControl | Título, usuário e sessão. |
| KpiCard | Indicadores. |
| StatusBadge | Status textual e visual. |
| SearchBox | Pesquisa e limpeza. |
| NexusDataGridView | Cabeçalho, formatação e seleção padronizados. |
| NexusButton | Ações primárias, secundárias e destrutivas. |
| SimpleChartControl | Gráficos simples. |
| LoadingControl | Progresso da consulta/operação. |
| EmptyStateControl | Consulta bem-sucedida sem registros. |
| ConfirmationDialog | Operações críticas. |
| NotificationControl | Sucesso, alerta, erro. |

NexusColors, NexusFonts, NexusTheme centralizam identidade visual. Controles nativos: Panel, TableLayoutPanel, DataGridView, ComboBox, TextBox, NumericUpDown. Criar componentes sob demanda. Modais auxiliares dos CRUDs serão nomeados na implementação; não acrescentam módulos nem tabelas.

Estados: carregando (ações conflitantes desabilitadas), sem resultados (consulta bem-sucedida), sucesso (confirmação), falha (mensagem e tentativa consciente). Validar campos obrigatórios, manter dados em erro corrigível; nunca mostrar falha como lista vazia. Confirmação para cancelamento, inativação/exclusão, ajustes, recebimentos e descarte de alterações/carrinho. Sem confirmação redundante em pesquisas e salvamentos comuns. Mensagens com ErrorProvider ou equivalente nativo; não expor exceções técnicas.

Atalhos gerais: Ctrl+N novo; Ctrl+S salvar; F5 atualizar; Ctrl+F pesquisa; Esc fechar diálogo; Tab/Shift+Tab navegação. PDV: F2 pesquisa, F4 cliente, F6 quantidade, F8 remover, F9 pagamento, Enter seleção, Esc janela auxiliar. Atalhos não ignoram autorização ou validação.

Exibir moeda R$ 1.250,90; quantidade 85 un. ou 2,500 kg; data dd/MM/yyyy, horário HH:mm; IDs #000125; CPF com máscara quando exibido. Armazenamento sem máscara conforme dicionário. O indicador de caixa ativo significa sessão autenticada, não caixa financeiro aberto. Exportações P2 ocultas se não implementadas.

## Relatórios — filtros e resultados

| Relatório | Filtros | Resultado |
| --- | --- | --- |
| Vendas | Período, operador, cliente, status | ID, subtotal, desconto, total, quantidade de vendas |
| Produtos vendidos | Período, categoria, produto | Quantidade por unidade, desconto, faturamento |
| Estoque | Categoria, produto, situação | Saldo atual, mínimo, alertas |
| Movimentações | Período, produto, responsável, tipo | Entradas, saídas, saldo e origem |
| Compras | Período, fornecedor, status | Pedidos, valores e situação |
| Recebimentos | Período, pedido, fornecedor | Quantidades recebidas e pendentes por item |
| Pagamentos | Período, forma, status | Confirmados/estornados separados |
| Clientes | Nome, CPF, status | Dados cadastrais e situação |

Wireframes ilustrativos nas próximas figuras: representam organização, não screenshots do aplicativo. Dados fictícios, sem conectividade, ações ou código funcional.
### Wireframe — Login

![Login; protótipo conceitual](diagrams/Wireframe-Login.svg)

### Wireframe — Dashboard administrativo

![Dashboard administrativo; protótipo conceitual](diagrams/Wireframe-Dashboard.svg)

### Wireframe — PDV

![PDV; protótipo conceitual](diagrams/Wireframe-PDV.svg)

### Wireframe — Cadastro de produtos

![Cadastro de produtos; protótipo conceitual](diagrams/Wireframe-Produtos.svg)

### Wireframe — Controle de estoque

![Controle de estoque; protótipo conceitual](diagrams/Wireframe-Estoque.svg)
