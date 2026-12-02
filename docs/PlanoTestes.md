# Plano de testes e critérios de aceitação

> Registro do planejamento original v0.7. Para a implementação atual, consulte `Implementacao.md`, os manuais revisados e o PDF v1.1.

**Estado inicial: todos os testes pendentes.** Não foi realizada compilação, execução de SQL nem validação funcional nesta etapa. A aprovação do planejamento não constitui aprovação da implementação.

Testes unitários (MSTest) para cálculos, validações e permissões; integração com MySQL em banco isolado `nexus_paper_test`; testes manuais em WinForms e instalação limpa. Preparar fixtures independentes, executar cenários de sucesso e falha, registrar ambiente, resultado real, evidência e correção. Não executar testes destrutivos no banco de demonstração.

| ID | Cenário / resultado esperado | Referência |
| --- | --- | --- |
| T01 | Login válido abre sessão; senha errada e usuário inativo bloqueados. | RN-AUT-001 a 009 |
| T02 | Operador não gerencia usuários ou cancela vendas; consulta só próprias. | RN-USU-001; RN-VEN-016 |
| T03 | Último administrador protegido inclusive sob alterações simultâneas. | RN-USU-007 |
| T04 | Cinco CRUDs: criação, consulta, edição e exclusão física/lógica conforme regras. | RN-CLI, CAT, PRO, FOR, USU |
| T05 | SKU, código de barras, CPF e CNPJ duplicados rejeitados; múltiplos CPF nulos permitidos. | RN-PRO-002/003; RN-CLI-003; RN-FOR-002 |
| T06 | Categoria inexistente ou inativa rejeitada; produto criado com saldo único zero. | RN-CAT-005; RN-PRO-007/008 |
| T07 | UN rejeita 1,500; M/KG aceitam fracionamento válido; limites/precisão respeitados. | RN-PRO-015; RN-GER-006/007 |
| T08 | Estoque negativo e dois saldos para um produto rejeitados. | RN-EST-001/002 |
| T09 | Venda válida com cliente ou sem cliente; itens agrupados, baixa e movimento por item. | RN-VEN-001 a 014 |
| T10 | Venda com quantidade acima do saldo rejeitada sem alteração. | RN-VEN-007; RN-EST-001 |
| T11 | Pagamento misto, troco correto; valor insuficiente/excedente eletrônico rejeitado. | RN-PAG-002 a 008 |
| T12 | Desconto integral permite total zero sem pagamento; subtotal bruto zero rejeitado. | RN-PAG-010; modelo físico |
| T13 | Alterar preço depois da venda preserva valores históricos. | RN-PRO-010; RN-VEN-008 |
| T14 | Mudança de promoção/preço antes do commit requer nova confirmação. | RN-VEN-019/020 |
| T15 | Cancelamento integral recompõe saldo e estorna pagamentos; segundo cancelamento rejeitado. | RN-VEN-016/017; RN-EST-007 |
| T16 | Movimentação de origem duplicada ou de produto incompatível rejeitada. | RN-EST-012; FKs compostas |
| T17 | Ajuste sem justificativa rejeitado; saldo e histórico conciliam. | RN-EST-008/015/016 |
| T18 | Falha após gravar venda ou baixa provoca rollback integral e preserva carrinho. | RN-GER-004/005; RN-VEN-013 |
| T19 | Dois caixas solicitando 4 e 3 com saldo 5: apenas uma operação válida, sem negativo. | RN-EST-013 |
| T20 | Criar pedido sem vínculo ativo rejeitado; pedido válido não altera estoque. | RN-COM-010/014 |
| T21 | Receber 40/100, 35/100 e 25/100: parcial, parcial, recebido; entrada por item. | RN-REC-003/008/009 |
| T22 | Recebimento excedente, item de outro pedido ou concorrência excedente rejeitados. | RN-REC-004/006/013 |
| T23 | Pedido aberto cancela antes de receber; parcial/recebido não cancelam. | RN-COM-011/012 |
| T24 | Promoção expirada/inativa/não vinculada não aplicada; melhor desconto vence, empate menor ID. | RN-PRM-007 a 016 |
| T25 | Promoção usada não muda condições; não deixar campanha habilitada sem produto ativo. | Refinamentos 04/06 |
| T26 | Inativação produto com saldo ou compra pendente, fornecedor pendente e categoria com ativos rejeitada. | Refinamentos 04; RN-FOR-009; RN-CAT-004 |
| T27 | Auditoria contém responsável e operação, sem segredos; falha crítica reverte auditoria e operação. | RN-AUD-001 a 007 |
| T28 | Dashboard e relatórios correspondem às consultas do banco; filtros de dia e perfil corretos. | RN-DSH; RN-REL |
| T29 | UI: login/logout, navegação, foco, atalhos, diálogos, estado vazio/erro, DPI e resolução. | Planejamento de telas |
| T30 | Perda de conexão no commit: resultado indeterminado, sem retry automático. | RN-VEN-013; arquitetura |
| T31 | Instalação em ambiente limpo, build e execução; README e manual verificáveis. | Requisito acadêmico |

## Registro de execução (modelo)

| Teste | Ambiente/data | Resultado real | Evidência | Situação |
| --- | --- | --- | --- | --- |
| T__ | A preencher | A preencher | A preencher | Pendente |

Critério de entrega: P0 funcional, sem erros de compilação; testes críticos de integridade/transação aprovados; dados de demonstração conciliados; documentação atualizada para a versão efetivamente entregue. P1 deve ser demonstrado apenas se implementado e validado. P2 não bloqueia entrega. Reexecutar testes após correções. Apontar pendências honestamente na apresentação.


> Atualização de 01/12/2026: compilação e 35 testes unitários aprovados conforme evidência; 23 itens funcionais aprovados conforme declaração da equipe. Consulte [Validação local](Validacao.md). Responsável: Samuel Pereira De Souza (RA 924112804). O registro histórico acima mantém o estado do planejamento original.
