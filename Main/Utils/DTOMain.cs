using Main.Model;

namespace Main.Utils
{
    public class FacturaValida
    {
        public required string CodigoCliente { get; set; }
        public required string RazonSocialCliente { get; set; }
        public required List<RenglonPedido> Renglones { get; set; }
        public double TotalSinImpuestos { get; set; }
        public double TotalImpuestos { get; set; }
        public double TotalConImpuestos { get; set; }
    }
}
