using MySqlConnector;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Infrastructure.DAO;

internal static class EntityReaders
{
    internal static Perfil ReadPerfil(MySqlDataReader r) => new()
    {
        IdPerfil = DbValue.Read<int>(r, "id_perfil"),
        Nome = DbValue.Read<string>(r, "nome"),
        Descricao = DbValue.OptionalString(r, "descricao"),
    };

    internal static Usuario ReadUsuario(MySqlDataReader r) => new()
    {
        IdUsuario = DbValue.Read<int>(r, "id_usuario"),
        IdPerfil = DbValue.Read<int>(r, "id_perfil"),
        Nome = DbValue.Read<string>(r, "nome"),
        Email = DbValue.Read<string>(r, "email"),
        SenhaHash = DbValue.Read<string>(r, "senha_hash"),
        Ativo = DbValue.Read<bool>(r, "ativo"),
        CriadoEm = DbValue.Read<DateTime>(r, "criado_em"),
        AtualizadoEm = DbValue.Read<DateTime>(r, "atualizado_em"),
    };

    internal static RegistroAuditoria ReadRegistroAuditoria(MySqlDataReader r) => new()
    {
        IdAuditoria = DbValue.Read<int>(r, "id_auditoria"),
        IdUsuario = DbValue.Read<int>(r, "id_usuario"),
        Acao = DbValue.Read<string>(r, "acao"),
        Entidade = DbValue.Read<string>(r, "entidade"),
        IdRegistro = DbValue.OptionalString(r, "id_registro"),
        Descricao = DbValue.Read<string>(r, "descricao"),
        DataHora = DbValue.Read<DateTime>(r, "data_hora"),
    };

    internal static Cliente ReadCliente(MySqlDataReader r) => new()
    {
        IdCliente = DbValue.Read<int>(r, "id_cliente"),
        Nome = DbValue.Read<string>(r, "nome"),
        Cpf = DbValue.OptionalString(r, "cpf"),
        Telefone = DbValue.OptionalString(r, "telefone"),
        Email = DbValue.OptionalString(r, "email"),
        Endereco = DbValue.OptionalString(r, "endereco"),
        Ativo = DbValue.Read<bool>(r, "ativo"),
        CriadoEm = DbValue.Read<DateTime>(r, "criado_em"),
        AtualizadoEm = DbValue.Read<DateTime>(r, "atualizado_em"),
    };

    internal static Categoria ReadCategoria(MySqlDataReader r) => new()
    {
        IdCategoria = DbValue.Read<int>(r, "id_categoria"),
        Nome = DbValue.Read<string>(r, "nome"),
        Descricao = DbValue.OptionalString(r, "descricao"),
        Ativo = DbValue.Read<bool>(r, "ativo"),
    };

    internal static Produto ReadProduto(MySqlDataReader r) => new()
    {
        IdProduto = DbValue.Read<int>(r, "id_produto"),
        IdCategoria = DbValue.Read<int>(r, "id_categoria"),
        Nome = DbValue.Read<string>(r, "nome"),
        Descricao = DbValue.OptionalString(r, "descricao"),
        CodigoBarras = DbValue.OptionalString(r, "codigo_barras"),
        Sku = DbValue.Read<string>(r, "sku"),
        UnidadeMedida = DbEnum.Parse<UnidadeMedida>(r.GetString(r.GetOrdinal("unidade_medida"))),
        PrecoCusto = DbValue.Read<decimal>(r, "preco_custo"),
        PrecoVenda = DbValue.Read<decimal>(r, "preco_venda"),
        EstoqueMinimo = DbValue.Read<decimal>(r, "estoque_minimo"),
        Ativo = DbValue.Read<bool>(r, "ativo"),
        CriadoEm = DbValue.Read<DateTime>(r, "criado_em"),
        AtualizadoEm = DbValue.Read<DateTime>(r, "atualizado_em"),
    };

    internal static Fornecedor ReadFornecedor(MySqlDataReader r) => new()
    {
        IdFornecedor = DbValue.Read<int>(r, "id_fornecedor"),
        RazaoSocial = DbValue.Read<string>(r, "razao_social"),
        NomeFantasia = DbValue.OptionalString(r, "nome_fantasia"),
        Cnpj = DbValue.Read<string>(r, "cnpj"),
        Telefone = DbValue.OptionalString(r, "telefone"),
        Email = DbValue.OptionalString(r, "email"),
        Endereco = DbValue.OptionalString(r, "endereco"),
        Ativo = DbValue.Read<bool>(r, "ativo"),
        CriadoEm = DbValue.Read<DateTime>(r, "criado_em"),
        AtualizadoEm = DbValue.Read<DateTime>(r, "atualizado_em"),
    };

    internal static FornecedorProduto ReadFornecedorProduto(MySqlDataReader r) => new()
    {
        IdFornecedor = DbValue.Read<int>(r, "id_fornecedor"),
        IdProduto = DbValue.Read<int>(r, "id_produto"),
        CodigoFornecedor = DbValue.OptionalString(r, "codigo_fornecedor"),
        CustoAtual = DbValue.Optional<decimal>(r, "custo_atual"),
        Ativo = DbValue.Read<bool>(r, "ativo"),
    };

    internal static Venda ReadVenda(MySqlDataReader r) => new()
    {
        IdVenda = DbValue.Read<int>(r, "id_venda"),
        IdCliente = DbValue.Optional<int>(r, "id_cliente"),
        IdUsuario = DbValue.Read<int>(r, "id_usuario"),
        DataVenda = DbValue.Read<DateTime>(r, "data_venda"),
        Subtotal = DbValue.Read<decimal>(r, "subtotal"),
        Desconto = DbValue.Read<decimal>(r, "desconto"),
        Total = DbValue.Read<decimal>(r, "total"),
        Status = DbEnum.Parse<StatusVenda>(r.GetString(r.GetOrdinal("status"))),
        CanceladoEm = DbValue.Optional<DateTime>(r, "cancelado_em"),
        CanceladoPor = DbValue.Optional<int>(r, "cancelado_por"),
        MotivoCancelamento = DbValue.OptionalString(r, "motivo_cancelamento"),
    };

    internal static ItemVenda ReadItemVenda(MySqlDataReader r) => new()
    {
        IdItemVenda = DbValue.Read<int>(r, "id_item_venda"),
        IdVenda = DbValue.Read<int>(r, "id_venda"),
        IdProduto = DbValue.Read<int>(r, "id_produto"),
        IdPromocao = DbValue.Optional<int>(r, "id_promocao"),
        Quantidade = DbValue.Read<decimal>(r, "quantidade"),
        PrecoUnitario = DbValue.Read<decimal>(r, "preco_unitario"),
        Subtotal = DbValue.Read<decimal>(r, "subtotal"),
        Desconto = DbValue.Read<decimal>(r, "desconto"),
        TotalItem = DbValue.Read<decimal>(r, "total_item"),
    };

    internal static Pagamento ReadPagamento(MySqlDataReader r) => new()
    {
        IdPagamento = DbValue.Read<int>(r, "id_pagamento"),
        IdVenda = DbValue.Read<int>(r, "id_venda"),
        FormaPagamento = DbEnum.Parse<FormaPagamento>(r.GetString(r.GetOrdinal("forma_pagamento"))),
        Valor = DbValue.Read<decimal>(r, "valor"),
        ValorRecebido = DbValue.Optional<decimal>(r, "valor_recebido"),
        Troco = DbValue.Optional<decimal>(r, "troco"),
        DataPagamento = DbValue.Read<DateTime>(r, "data_pagamento"),
        Status = DbEnum.Parse<StatusPagamento>(r.GetString(r.GetOrdinal("status"))),
        EstornadoEm = DbValue.Optional<DateTime>(r, "estornado_em"),
    };

    internal static PedidoCompra ReadPedidoCompra(MySqlDataReader r) => new()
    {
        IdPedido = DbValue.Read<int>(r, "id_pedido"),
        IdFornecedor = DbValue.Read<int>(r, "id_fornecedor"),
        IdUsuario = DbValue.Read<int>(r, "id_usuario"),
        DataPedido = DbValue.Read<DateTime>(r, "data_pedido"),
        DataPrevisao = DbValue.Optional<DateTime>(r, "data_previsao"),
        Status = DbEnum.Parse<StatusPedidoCompra>(r.GetString(r.GetOrdinal("status"))),
        ValorTotal = DbValue.Read<decimal>(r, "valor_total"),
        Observacao = DbValue.OptionalString(r, "observacao"),
        CanceladoEm = DbValue.Optional<DateTime>(r, "cancelado_em"),
        CanceladoPor = DbValue.Optional<int>(r, "cancelado_por"),
        MotivoCancelamento = DbValue.OptionalString(r, "motivo_cancelamento"),
    };

    internal static ItemPedidoCompra ReadItemPedidoCompra(MySqlDataReader r) => new()
    {
        IdItemPedido = DbValue.Read<int>(r, "id_item_pedido"),
        IdPedido = DbValue.Read<int>(r, "id_pedido"),
        IdProduto = DbValue.Read<int>(r, "id_produto"),
        Quantidade = DbValue.Read<decimal>(r, "quantidade"),
        CustoUnitario = DbValue.Read<decimal>(r, "custo_unitario"),
        Subtotal = DbValue.Read<decimal>(r, "subtotal"),
    };

    internal static RecebimentoCompra ReadRecebimentoCompra(MySqlDataReader r) => new()
    {
        IdRecebimento = DbValue.Read<int>(r, "id_recebimento"),
        IdPedido = DbValue.Read<int>(r, "id_pedido"),
        IdUsuario = DbValue.Read<int>(r, "id_usuario"),
        DataRecebimento = DbValue.Read<DateTime>(r, "data_recebimento"),
        DocumentoReferencia = DbValue.OptionalString(r, "documento_referencia"),
        Observacao = DbValue.OptionalString(r, "observacao"),
    };

    internal static ItemRecebimentoCompra ReadItemRecebimentoCompra(MySqlDataReader r) => new()
    {
        IdItemRecebimento = DbValue.Read<int>(r, "id_item_recebimento"),
        IdRecebimento = DbValue.Read<int>(r, "id_recebimento"),
        IdItemPedido = DbValue.Read<int>(r, "id_item_pedido"),
        IdPedido = DbValue.Read<int>(r, "id_pedido"),
        IdProduto = DbValue.Read<int>(r, "id_produto"),
        QuantidadeRecebida = DbValue.Read<decimal>(r, "quantidade_recebida"),
    };

    internal static Estoque ReadEstoque(MySqlDataReader r) => new()
    {
        IdEstoque = DbValue.Read<int>(r, "id_estoque"),
        IdProduto = DbValue.Read<int>(r, "id_produto"),
        QuantidadeAtual = DbValue.Read<decimal>(r, "quantidade_atual"),
        AtualizadoEm = DbValue.Read<DateTime>(r, "atualizado_em"),
    };

    internal static MovimentacaoEstoque ReadMovimentacaoEstoque(MySqlDataReader r) => new()
    {
        IdMovimentacao = DbValue.Read<int>(r, "id_movimentacao"),
        IdProduto = DbValue.Read<int>(r, "id_produto"),
        IdUsuario = DbValue.Read<int>(r, "id_usuario"),
        IdItemVenda = DbValue.Optional<int>(r, "id_item_venda"),
        IdItemRecebimento = DbValue.Optional<int>(r, "id_item_recebimento"),
        Tipo = DbEnum.Parse<TipoMovimentacaoEstoque>(r.GetString(r.GetOrdinal("tipo"))),
        Quantidade = DbValue.Read<decimal>(r, "quantidade"),
        SaldoAnterior = DbValue.Read<decimal>(r, "saldo_anterior"),
        SaldoPosterior = DbValue.Read<decimal>(r, "saldo_posterior"),
        DataMovimentacao = DbValue.Read<DateTime>(r, "data_movimentacao"),
        Observacao = DbValue.OptionalString(r, "observacao"),
    };

    internal static Promocao ReadPromocao(MySqlDataReader r) => new()
    {
        IdPromocao = DbValue.Read<int>(r, "id_promocao"),
        Nome = DbValue.Read<string>(r, "nome"),
        Descricao = DbValue.OptionalString(r, "descricao"),
        TipoDesconto = DbEnum.Parse<TipoDesconto>(r.GetString(r.GetOrdinal("tipo_desconto"))),
        ValorDesconto = DbValue.Read<decimal>(r, "valor_desconto"),
        DataInicio = DbValue.Read<DateTime>(r, "data_inicio"),
        DataFim = DbValue.Read<DateTime>(r, "data_fim"),
        Ativo = DbValue.Read<bool>(r, "ativo"),
    };

    internal static PromocaoProduto ReadPromocaoProduto(MySqlDataReader r) => new()
    {
        IdPromocao = DbValue.Read<int>(r, "id_promocao"),
        IdProduto = DbValue.Read<int>(r, "id_produto"),
        Ativo = DbValue.Read<bool>(r, "ativo"),
    };
}
