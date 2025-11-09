namespace Main.Model
{
    public class Cliente
    {
        public required string CodigoCliente { get; set; }
        public required string RazonSocialCliente { get; set; }
        public double PorcenajeImpuesto { get; set; }
    }
}
