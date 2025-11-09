namespace Main.Exceptions
{
    public class AgregarNumeroReciboNoCorrelativoException : Exception
    {
        public AgregarNumeroReciboNoCorrelativoException() : base("Numero no correlativo. El parámetro numero no es correlativo.") { }
    }
    public class AgregarImporteReciboInvalidoException : Exception
    {
        public AgregarImporteReciboInvalidoException() : base("Importe invalido. El parámetro importe no es valido.") { }
    }
    public class ObtenerReciboNoExistenteException : Exception
    {
        public ObtenerReciboNoExistenteException() : base("Recibo no existe. El parametro numero es incorrecto.") { }
    }
}
