namespace Main.Model
{
    public class Factura
    {
        public int Numero { get; set; }
        public DateTime Fecha { get; set; }
        public required string CodigoCliente { get; set; }
        public required string RazonSocialCliente { get; set; }
        public required List<RenglonFactura> Renglones { get; set; }
        public double TotalSinImpuestos { get; set; }
        public double TotalImpuestos { get; set; }
        public double TotalConImpuestos { get; set; }
    }
}
