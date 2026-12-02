# Regras de negócio e fluxos

> Registro do planejamento original v0.7. Para a implementação atual, consulte `Implementacao.md`, os manuais revisados e o PDF v1.1.

As regras abaixo preservam os identificadores aprovados na etapa 04. Os refinamentos das etapas 04 a 06 são detalhados após o catálogo. Todos os módulos devem validar entrada e permissões na Application; a interface não é a fronteira de autorização.

## Regras gerais

| ID | Regra |
| --- | --- |
| RN-GER-001 | Operações comerciais exigem usuário autenticado, ativo e autorizado. |
| RN-GER-002 | Validar campos obrigatórios antes de gravar. |
| RN-GER-003 | Não excluir ou modificar diretamente registros históricos. |
| RN-GER-004 | Usar transações em operações críticas. |
| RN-GER-005 | Falha antes da confirmação exige rollback. |
| RN-GER-006 | Dinheiro com duas casas decimais. |
| RN-GER-007 | Quantidades com até três casas e conforme unidade. |
| RN-GER-008 | Identificar responsável em operações críticas. |
| RN-GER-009 | Inativos não participam de novas operações, exceto quando necessário para preservar/estornar histórico. |
| RN-GER-010 | Datas UTC; exibição no horário local. |
| RN-GER-011 | Formulários não acessam banco diretamente. |
| RN-GER-012 | Erros amigáveis, sem SQL, credenciais ou detalhes internos. |

## Autenticação

| ID | Regra |
| --- | --- |
| RN-AUT-001 | Login por e-mail e senha. |
| RN-AUT-002 | Normalizar e-mail antes da consulta. |
| RN-AUT-003 | Verificar senha contra hash BCrypt. |
| RN-AUT-004 | Bloquear usuário inativo. |
| RN-AUT-005 | Credenciais inválidas retornam mensagem genérica. |
| RN-AUT-006 | Criar sessão em memória após autenticação. |
| RN-AUT-007 | Menu conforme perfil. |
| RN-AUT-008 | Logout encerra sessão e retorna ao login. |
| RN-AUT-009 | Revalidar usuário ativo e permissão em operações protegidas. |

## Usuários

| ID | Regra |
| --- | --- |
| RN-USU-001 | Somente administradores gerenciam usuários. |
| RN-USU-002 | Nome, e-mail, senha inicial e perfil obrigatórios. |
| RN-USU-003 | E-mail único. |
| RN-USU-004 | Armazenar apenas hash BCrypt. |
| RN-USU-005 | Permitir edição, inativação e reativação. |
| RN-USU-006 | Não excluir fisicamente usuários. |
| RN-USU-007 | Preservar pelo menos um administrador ativo, inclusive em concorrência. |
| RN-USU-008 | Auditar alterações de perfil, senha e status. |
| RN-USU-009 | Redefinir senha sem visualizar a anterior. |

## Clientes

| ID | Regra |
| --- | --- |
| RN-CLI-001 | Nome obrigatório. |
| RN-CLI-002 | CPF, telefone, e-mail e endereço opcionais. |
| RN-CLI-003 | CPF informado deve ser válido e único. |
| RN-CLI-004 | Pesquisa por nome ou CPF. |
| RN-CLI-005 | Cliente com vendas só pode ser inativado, não excluído. |
| RN-CLI-006 | Cliente inativo não é elegível para nova venda. |
| RN-CLI-007 | Venda sem cliente identificado permitida. |

## Categorias

| ID | Regra |
| --- | --- |
| RN-CAT-001 | Nome obrigatório e único. |
| RN-CAT-002 | Descrição opcional. |
| RN-CAT-003 | Não excluir categoria vinculada a produtos. |
| RN-CAT-004 | Não inativar categoria com produtos ativos. |
| RN-CAT-005 | Novos produtos exigem categoria ativa. |

## Produtos

| ID | Regra |
| --- | --- |
| RN-PRO-001 | Nome, SKU, categoria, unidade e preço de venda obrigatórios. |
| RN-PRO-002 | SKU único. |
| RN-PRO-003 | Código de barras opcional e único quando informado. |
| RN-PRO-004 | Custo não negativo. |
| RN-PRO-005 | Preço de venda positivo. |
| RN-PRO-006 | Estoque mínimo não negativo. |
| RN-PRO-007 | Produto criado com saldo zero. |
| RN-PRO-008 | Produto e saldo criados na mesma transação. |
| RN-PRO-009 | Cadastro não modifica saldo diretamente. |
| RN-PRO-010 | Alterações de preço não afetam vendas anteriores. |
| RN-PRO-011 | Não excluir produto fisicamente. |
| RN-PRO-012 | Inativos não são elegíveis para venda ou novo pedido. |
| RN-PRO-013 | Unidade imutável após histórico. |
| RN-PRO-014 | Permitir vários fornecedores e promoções por produto. |
| RN-PRO-015 | Fracionamento conforme unidade de medida. |

## Fornecedores

| ID | Regra |
| --- | --- |
| RN-FOR-001 | Razão social e CNPJ obrigatórios. |
| RN-FOR-002 | CNPJ válido e único; aceitar numérico e alfanumérico. |
| RN-FOR-003 | Nome fantasia e contatos opcionais. |
| RN-FOR-004 | Um fornecedor pode fornecer vários produtos. |
| RN-FOR-005 | Um produto pode ter vários fornecedores. |
| RN-FOR-006 | Inativos não recebem novos pedidos. |
| RN-FOR-007 | Fornecedor com histórico não pode ser excluído. |
| RN-FOR-008 | Custo do vínculo não altera automaticamente custo cadastral. |
| RN-FOR-009 | Impedir inativação com pedidos pendentes. |

## Vendas

| ID | Regra |
| --- | --- |
| RN-VEN-001 | Exigir autorização para vender. |
| RN-VEN-002 | Cliente opcional. |
| RN-VEN-003 | Somente produtos ativos no carrinho. |
| RN-VEN-004 | Pelo menos um item. |
| RN-VEN-005 | Quantidades positivas e compatíveis com a unidade. |
| RN-VEN-006 | Agrupar produtos iguais no carrinho. |
| RN-VEN-007 | Conferir estoque na finalização. |
| RN-VEN-008 | Preservar preço original e desconto efetivo no item. |
| RN-VEN-009 | Aplicar promoções válidas automaticamente. |
| RN-VEN-010 | Sem descontos manuais. |
| RN-VEN-011 | Total = soma dos valores líquidos dos itens. |
| RN-VEN-012 | Pagamentos somam exatamente o total. |
| RN-VEN-013 | Venda confirmada somente após sucesso da transação. |
| RN-VEN-014 | Uma saída de estoque por item vendido. |
| RN-VEN-015 | Venda finalizada não é editada ou excluída. |
| RN-VEN-016 | Cancelamento integral, somente administrador. |
| RN-VEN-017 | Não cancelar duas vezes. |
| RN-VEN-018 | Carrinho em memória sem reserva de saldo. |
| RN-VEN-019 | Revalidar preços, promoções, estoque e permissões ao finalizar. |
| RN-VEN-020 | Alteração de preço/desconto exige revisão e confirmação do novo total. |

## Pagamentos

| ID | Regra |
| --- | --- |
| RN-PAG-001 | Aceitar dinheiro, PIX, crédito e débito. |
| RN-PAG-002 | Permitir múltiplas formas por venda. |
| RN-PAG-003 | Cada pagamento tem valor positivo. |
| RN-PAG-004 | Soma dos pagamentos igual ao total da venda. |
| RN-PAG-005 | Bloquear pagamento insuficiente. |
| RN-PAG-006 | Troco somente em dinheiro. |
| RN-PAG-007 | Dinheiro recebido >= parcela aplicada. |
| RN-PAG-008 | Troco não integra faturamento. |
| RN-PAG-009 | Marcar pagamentos de venda cancelada como ESTORNADO. |
| RN-PAG-010 | Venda total zero não possui pagamentos. |
| RN-PAG-011 | Sem venda a prazo, fiado ou controle de parcelas. |

## Estoque

| ID | Regra |
| --- | --- |
| RN-EST-001 | Nunca permitir saldo negativo. |
| RN-EST-002 | Exatamente um registro de saldo por produto. |
| RN-EST-003 | Produto novo inicia com saldo zero. |
| RN-EST-004 | Pedido não altera saldo. |
| RN-EST-005 | Recebimento aumenta saldo. |
| RN-EST-006 | Venda reduz saldo. |
| RN-EST-007 | Cancelamento restitui quantidades vendidas. |
| RN-EST-008 | Ajuste manual exige justificativa. |
| RN-EST-009 | Movimentação identifica responsável. |
| RN-EST-010 | Registrar saldo anterior e posterior. |
| RN-EST-011 | Movimentações não são editadas nem excluídas. |
| RN-EST-012 | Não duplicar movimentação do mesmo tipo e origem comercial. |
| RN-EST-013 | Proteger alterações simultâneas por bloqueio transacional. |
| RN-EST-014 | Alertar produtos ativos com saldo <= mínimo, inclusive zero. |
| RN-EST-015 | Histórico acumulado deve corresponder ao saldo atual. |
| RN-EST-016 | Corrigir estoque com nova movimentação, não editando histórico. |

## Compras

| ID | Regra |
| --- | --- |
| RN-COM-001 | Administrador e estoquista criam pedidos. |
| RN-COM-002 | Fornecedor ativo obrigatório. |
| RN-COM-003 | Pelo menos um produto. |
| RN-COM-004 | Produtos ativos. |
| RN-COM-005 | Quantidades positivas. |
| RN-COM-006 | Custo unitário não negativo. |
| RN-COM-007 | Total = soma dos subtotais de linha. |
| RN-COM-008 | Agrupar produtos repetidos. |
| RN-COM-009 | Pedido criado como ABERTO. |
| RN-COM-010 | Criação do pedido não altera estoque. |
| RN-COM-011 | Cancelar apenas antes do primeiro recebimento. |
| RN-COM-012 | Cancelamento exige justificativa e responsável. |
| RN-COM-013 | Preservar custo histórico do pedido. |
| RN-COM-014 | Produto exige vínculo ativo com fornecedor escolhido. |
| RN-COM-015 | Pedido registrado não é editável; cancelar e substituir antes de receber. |
| RN-COM-016 | Previsão opcional, não anterior à data do pedido. |

## Recebimentos

| ID | Regra |
| --- | --- |
| RN-REC-001 | Recebimento vinculado a pedido existente. |
| RN-REC-002 | Somente pedidos ABERTO/PARCIALMENTE_RECEBIDO aceitam recebimentos. |
| RN-REC-003 | Permitir recebimento integral ou parcial. |
| RN-REC-004 | Apenas itens do pedido correspondente. |
| RN-REC-005 | Quantidades recebidas positivas. |
| RN-REC-006 | Acumulado não supera quantidade solicitada. |
| RN-REC-007 | Pelo menos um item recebido. |
| RN-REC-008 | Cada item gera uma entrada de estoque. |
| RN-REC-009 | Atualizar status do pedido automaticamente. |
| RN-REC-010 | Recebimento, estoque e status na mesma transação. |
| RN-REC-011 | Recebimento confirmado não é editado nem excluído. |
| RN-REC-012 | Não alterar automaticamente preços de custo ou venda. |
| RN-REC-013 | Serializar recebimentos do mesmo pedido mediante bloqueio. |

## Promoções

| ID | Regra |
| --- | --- |
| RN-PRM-001 | Somente administrador gerencia campanhas. |
| RN-PRM-002 | Desconto percentual ou fixo. |
| RN-PRM-003 | Percentual > 0 e <= 100. |
| RN-PRM-004 | Desconto fixo positivo. |
| RN-PRM-005 | Data final posterior à inicial. |
| RN-PRM-006 | Campanha habilitada exige pelo menos um produto ativo vinculado. |
| RN-PRM-007 | Somente promoção vigente, ativa e com vínculo ativo. |
| RN-PRM-008 | Não acumular promoções. |
| RN-PRM-009 | Escolher maior desconto efetivo. |
| RN-PRM-010 | Desconto não supera subtotal. |
| RN-PRM-011 | Fixo calculado por unidade comercializada. |
| RN-PRM-012 | Registrar promoção e desconto aplicado no item. |
| RN-PRM-013 | Campanhas encerradas não alteram vendas anteriores. |
| RN-PRM-014 | Preservar campanhas e vínculos históricos. |
| RN-PRM-015 | Desempate pelo menor identificador. |
| RN-PRM-016 | Vigência [início, fim): início inclusivo e fim exclusivo. |

## Auditoria

| ID | Regra |
| --- | --- |
| RN-AUD-001 | Operações relevantes geram auditoria. |
| RN-AUD-002 | Identificar usuário responsável. |
| RN-AUD-003 | Registrar ação, entidade, registro, descrição e horário. |
| RN-AUD-004 | Consulta exclusiva de administrador. |
| RN-AUD-005 | Eventos não são editados ou excluídos pelo aplicativo. |
| RN-AUD-006 | Não registrar senhas, hashes ou credenciais. |
| RN-AUD-007 | Auditoria crítica participa da mesma transação. |

## Dashboard

| ID | Regra |
| --- | --- |
| RN-DSH-001 | Indicadores financeiros consideram vendas finalizadas não canceladas. |
| RN-DSH-002 | Faturamento = soma de totais líquidos válidos. |
| RN-DSH-003 | Quantidade = contagem de vendas válidas no período. |
| RN-DSH-004 | Produtos em estoque = SKUs ativos com saldo positivo. |
| RN-DSH-005 | Alertas = produtos ativos com estoque baixo ou zerado. |
| RN-DSH-006 | Pendentes = pedidos ABERTO/PARCIALMENTE_RECEBIDO. |
| RN-DSH-007 | Clientes cadastrados no dashboard = ativos. |
| RN-DSH-008 | Respeitar perfil de acesso. |
| RN-DSH-009 | Atualizar ao abrir ou solicitar atualização. |

## Relatórios

| ID | Regra |
| --- | --- |
| RN-REL-001 | Relatórios gerenciais exclusivos de administrador. |
| RN-REL-002 | Data inicial <= data final. |
| RN-REL-003 | Filtros incluem dias completos no horário local. |
| RN-REL-004 | Identificar vendas canceladas separadamente. |
| RN-REL-005 | Estornados não integram pagamentos confirmados. |
| RN-REL-006 | Usar valores históricos das operações originais. |
| RN-REL-007 | Consultas vazias exibem estado vazio, não erro. |
| RN-REL-008 | Exportações, se implementadas, respeitam filtros. |

## Configurações

| ID | Regra |
| --- | --- |
| RN-CFG-001 | Configurações administrativas exclusivas de administrador. |
| RN-CFG-002 | Nunca publicar credenciais MySQL no GitHub. |
| RN-CFG-003 | Falhas de conexão com mensagem amigável. |
| RN-CFG-004 | Tema dark padrão. |
| RN-CFG-005 | Moeda BRL. |
| RN-CFG-006 | Formatação pt-BR. |
| RN-CFG-007 | Fuso operacional inicialmente America/Sao_Paulo. |

## Matriz de autorização

| Operação | Admin | Caixa | Estoque |
| --- | --- | --- | --- |
| Dashboard por perfil | Sim | Sim | Sim |
| PDV e realizar vendas | Sim | Sim | Não |
| Consultar vendas | Todas | Próprias | Não |
| Cancelar vendas | Sim | Não | Não |
| Clientes | Sim | Sim | Não |
| Produtos / categorias / fornecedores | Sim | Não | Sim |
| Disponibilidade no PDV | Sim | Sim | — |
| Estoque e movimentações administrativas | Sim | Não | Sim |
| Ajustes de estoque | Sim | Não | Sim |
| Criar/cancelar pedidos e receber | Sim | Não | Sim |
| Gerenciar promoções | Sim | Não | Não |
| Relatórios gerenciais | Sim | Não | Não |
| Usuários / auditoria / configurações | Sim | Não | Não |

Estoquista consulta campanhas vinculadas a produtos, sem gerenciá-las. A sessão em memória não substitui consulta de usuário ativo e autorização atual. Não expor custos no PDV. O último administrador ativo deve ser protegido por bloqueio comum, inclusive em alterações simultâneas.

## Refinamentos aprovados

- Senha mínima de 12 caracteres e máximo de 72 bytes UTF-8 (sem truncamento); custo BCrypt inicial 12, sujeito à medição. Administrador redefine senha; hashes nunca saem para View.
- Bloquear inativação de produto com saldo positivo ou compras pendentes. Estorno de venda antiga continua possível mesmo para produto inativo. Se gerar saldo, administrador regulariza ou reativa o cadastro.
- Bloquear inativação de fornecedor com pedido pendente; exigir vínculo ativo fornecedor-produto ao criar novo pedido. Recebimentos de pedido existente permanecem baseados nos itens históricos.
- Promoção já aplicada não permite editar tipo, valor ou período. Inativação permanece possível. Bloquear retirada/inativação de produto que deixe uma campanha habilitada sem produto ativo; administrador deve regularizar/inativar a campanha antes.
- O carrinho não reserva estoque, não persiste rascunho e não permite edição de preço. Não haverá venda a prazo nem pagamento integrado.
- Pedido aberto pode ser cancelado antes de qualquer recebimento; após o primeiro, não pode ser cancelado ou encerrado antecipadamente. Ajuste de estoque corrige saldo, mas não corrige recebimento lançado incorretamente.

## Fluxos transacionais de referência

| Operação | Fluxo e efeito esperado |
| --- | --- |
| Login | Validar campos, consultar usuário/perfil, verificar BCrypt e ativo, registrar login, criar sessão; erro genérico se inválido. Logout limpa sessão e descarta dados após confirmação quando necessário. |
| Cadastro de produto | Validar categoria ativa e unicidade; gravar produto e saldo zero; auditar; commit; rollback se falhar. |
| Finalizar venda | Validar carrinho e pagamentos; iniciar transação; revalidar autorização, bloquear produtos e saldos, verificar promoções vigentes e totais; gravar venda, itens, pagamentos, baixa, movimentos e auditoria; commit; só então limpar carrinho. |
| Cancelar venda | Admin confirma devolução física integral e estornos externos quando aplicável; justificar; bloquear venda/saldos, conferir FINALIZADA; marcar CANCELADA, estornar pagamentos, restituir estoque, movimentar e auditar; commit. Produto avariado: ajuste separado. |
| Ajustar estoque | Validar justificativa, quantidade e unidade; bloquear produto e saldo; calcular saldo >= 0; atualizar e registrar movimento e auditoria; commit. |
| Criar pedido | Validar fornecedor, vínculos ativos, itens, custo e previsão; gravar cabeçalho ABERTO, itens e auditoria; não alterar estoque. |
| Cancelar pedido | Bloquear pedido, garantir ABERTO sem recebimentos; justificar, marcar CANCELADO, auditar. |
| Receber compra | Bloquear pedido; revalidar status, quantidades pendentes e itens; gravar recebimento e itens, aumentar estoque, registrar movimentos; atualizar pedido para PARCIALMENTE_RECEBIDO ou RECEBIDO; auditar; commit. |
| Gerenciar promoção | Validar autorização, período e desconto, vínculos, condições históricas; coordenar bloqueio de produtos com venda; gravar campanha/vínculos e auditoria atomicamente. |

Todas as mutações que exigem auditoria devem gravá-la na mesma transação. Rollback confirmado mantém o carrinho para correção. Resultado de commit incerto: não reenviar automaticamente; conferir histórico, sem nova cobrança/devolução externa. Não há identificador único de operação no modelo, logo idempotência completa não é garantida. Pagamentos e estornos externos não são revertidos pelo MySQL. Nenhuma interação com usuário enquanto a transação estiver aberta.

## Exemplos de cálculo

Venda de 2 cadernos a R$ 20,00 e 5 canetas a R$ 3,00: subtotal R$ 55,00; desconto de R$ 4,00; total R$ 51,00. PIX R$ 30,00 + parcela dinheiro R$ 21,00; se o cliente entregar R$ 50,00, troco R$ 29,00. O valor pago no banco é R$ 51,00, não R$ 80,00. Em desconto integral, total zero e nenhum pagamento.

Compra de 100 cadernos: pedido não altera saldo; recebimentos de 40, 35 e 25 geram três entradas e mudam o pedido para PARCIALMENTE_RECEBIDO, depois RECEBIDO. Um recebimento de 30 após 75 recebidos é bloqueado. Saldo anterior 100, venda de 15, ajuste de saída de 5, cancelamento da venda: saldo final 95.

## Indicadores e relatórios

Normal: saldo > mínimo; baixo: 0 < saldo <= mínimo; zerado: saldo = 0. Alertas totais = baixo + zerado, apenas ativos; SKUs com saldo positivo incluem o grupo baixo. Nunca somar unidades, metros e kg como uma mesma quantidade. Ranking geral por faturamento; rankings por quantidade respeitam unidade. Relatório comercial baseado no estado atual das vendas, não fluxo de caixa contábil; cancelamento posterior retira a venda do faturamento do período original.

Filtros de período: início do dia local inclusivo até início do dia após o fim exclusivo, convertidos para UTC. Pagamentos confirmados e estornados separados. Sem cálculo de lucro histórico. Oito relatórios: vendas, produtos vendidos, estoque, movimentações, compras, recebimentos, pagamentos e clientes.

## Mensagens e falhas

| Condição | Mensagem ou resposta |
| --- | --- |
| Credencial inválida | E-mail ou senha inválidos, ou acesso indisponível. |
| Duplicidade | Já existe um cadastro com este identificador. |
| Estoque insuficiente | A quantidade solicitada supera o estoque disponível. |
| Pagamento insuficiente | O valor informado não corresponde ao total da venda. |
| Preço/promoção mudou | Confira o novo total antes de confirmar. |
| Pedido recebido | Este pedido não possui quantidades pendentes. |
| Recebimento excedente | A quantidade supera o saldo pendente do pedido. |
| Cancelamento duplicado | Esta venda já foi cancelada. |
| Acesso negado | Seu perfil não possui permissão para realizar esta operação. |
| Rollback confirmado | Não foi possível concluir. Nenhuma alteração foi efetivada. |
| Resultado incerto | Não foi possível confirmar o resultado. Consulte o histórico antes de tentar novamente. |
| Erro de consulta | Mostrar falha, não estado vazio; permitir nova consulta. |

Ações auditadas: login/logout bem-sucedidos, criação/edição/inativação de cadastros, perfil e senha, preços, vendas/cancelamentos, pedidos/cancelamentos, recebimentos, ajustes e promoções. Não auditar navegação e consultas comuns; falhas técnicas e login sem usuário confiável ficam em log técnico separado, sem segredos. Auditoria somente leitura para administrador.
