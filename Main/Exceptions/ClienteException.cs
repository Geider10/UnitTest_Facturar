namespace Main.Exceptions
{
    public class AgregarClienteDuplicadoException : Exception
    {
        public AgregarClienteDuplicadoException() : base("Cliente duplicado. Los parametros codigoCliente y razonSocialCliente se repiten.") { }
        public AgregarClienteDuplicadoException(string message) : base(message) { }
    }
    public class AgregarCodigoClienteDuplicadoException : Exception
    {
        public AgregarCodigoClienteDuplicadoException() : base("CodigoCliente duplicado. El parametro codigoCliente esta duplicado.") { }
    }
    public class AgregarRazonSocialClienteDuplicadoException : Exception
    {
        public AgregarRazonSocialClienteDuplicadoException() : base("RazonSocialCliente duplicado. El parametro razonSocialCliente esta duplicado.") { }
    }
    public class ObtenerClienteNoExistenteException : Exception
    {
        public ObtenerClienteNoExistenteException() : base("Cliente no existe. Los parametros codigoCliente y razonSocialCliente no coinciden.") { }
        public ObtenerClienteNoExistenteException(string mensaje) : base(mensaje) { }
    }
}
