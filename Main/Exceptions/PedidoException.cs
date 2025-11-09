namespace Main.Exceptions
{
    public class AgregarNumeroPedidoNoCorrelativoException : Exception
    {
        public AgregarNumeroPedidoNoCorrelativoException() : base("Numero no correlativo. El parametro número no es correlativo") { }
    }
    public class AgregarPedidoSinRenglonesException : Exception
    {
        public AgregarPedidoSinRenglonesException() : base("Pedido sin renglones. El pedido no tiene renglones.") { }
    }
    public class AgregarRenglonPedidoDuplicadoException : Exception
    {
        public AgregarRenglonPedidoDuplicadoException() : base("RenglonPedido duplicado. Los parametros codigoArticulo y descripcionArticulo se repiten.") { }
    }
    public class AgregarCantidadRenglonPedidoInvalidaException : Exception
    {
        public AgregarCantidadRenglonPedidoInvalidaException() : base("CantindadPedadida invalida. El parametro cantidadPedida no es valida.") { }
    }
    public class AgregarTotalRenglonPedidoInvalidoException : Exception
    {
        public AgregarTotalRenglonPedidoInvalidoException() : base("PrecioTotal invlido. El parametro precioTotal no es valido.") { }
    }
    public class ObtenerPedidoNoExistenteException : Exception
    {
        public ObtenerPedidoNoExistenteException() : base("Pedido no existe. El parametro numero es incorrecto") { }
    }
}
