using Main.Model;

namespace Main.Utils
{
    public class MapperMain
    {
        public static List<RenglonFactura> MapRenglonPedidoaRenglonFactura(List<RenglonPedido> renglonesPedido)
        {
            List<RenglonFactura> renglonesFactura = [];

            foreach (RenglonPedido renglon in renglonesPedido)
            {
                renglonesFactura.Add(new RenglonFactura
                {
                    Numero = renglon.Numero,
                    CodigoArticulo = renglon.CodigoArticulo,
                    DescripcionArticulo = renglon.DescripcionArticulo,
                    CantidadPedida = renglon.CantidadPedida,
                    PrecioUnitario = renglon.PrecioUnitario,
                    PrecioTotal = renglon.PrecioTotal
                });
            }
            return renglonesFactura;
        }
    }
}
