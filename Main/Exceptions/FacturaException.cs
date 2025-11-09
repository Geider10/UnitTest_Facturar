namespace Main.Exceptions
{
    public class NoCoincideClientePedidoyReciboException : Exception
    {
        public NoCoincideClientePedidoyReciboException() : base("No coincide el cliente. Los parametros codigoCliente y razonSocialCliente no coinciden entre Pedido y Recibo.") { }
    }
    public class FacturarPrecioTotalInvalidoException : Exception
    {
        public FacturarPrecioTotalInvalidoException() : base("Precio total invalido. No coincide el total del pedido con el total a facturar.") { }
    }
}
