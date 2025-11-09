using Main.Model;
using Main;

namespace Test
{
    [TestClass]
    public class HappyPathTest
    {
        #region valores para testear
        private const string codigoCliente1 = "codigoCliente1";
        private const string razonSocialCliente1 = "razonSocialCliente1";
        private const double porcentajeImpuestoCliente1 = 0.1;
        private const string codigoArticulo1 = "codigoArticulo1";
        private const string descripcionArticulo1 = "descripcionArticulo1";
        private const double cantidadPedida1 = 3;
        private const double precioUnitario1 = 5;
        private const double precioTotal1 = 15;
        private const double importeRecibo1 = 16.5;

        private readonly DateTime fecha1 = new(2025, 10, 7);
        private readonly DateTime fecha2 = new(2025, 10, 8);
        private readonly DateTime fecha3 = new(2025, 10, 9);

        private const string codigoCliente2 = "codigoCliente2";
        private const string razonSocialCliente2 = "razonSocialCliente2";
        private const double porcentajeImpuestoCliente2 = 0.2;
        private const string codigoArticulo2 = "codigoArticulo2";
        private const string descripcionArticulo2 = "descripcionArticulo2";
        private const double cantidadPedida2 = 5;
        private const double precioUnitario2 = 10;
        private const double precioTotal2 = 50;
        private const double importeRecibo2 = 60;
        #endregion

        #region happy path
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void AgregarCliente_ClienteNuevo_ValidarCantidadClientesCorrectamente(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            Negocio negocio = new();
            int cantidadClientesEspearados = 1;

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);
            int cantidadClientes = negocio.ObtenerClientes().Count;

            Assert.AreEqual(cantidadClientesEspearados, cantidadClientes);
        }
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void AgregarCliente_ClienteNuevo_CompararAtributosClienteCorrectamente(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            Negocio negocio = new();

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);
            Cliente cliente = negocio.ObtenerCliente(codigoCliente);

            Assert.AreEqual(codigoCliente, cliente.CodigoCliente);
            Assert.AreEqual(razonSocialCliente, cliente.RazonSocialCliente);
            Assert.AreEqual(porcentajeImpuesto, cliente.PorcenajeImpuesto);
        }

        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(1, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void AgregarPedido_PedidoNuevo_ValidarCantidadPedidosCorrectamente(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            Negocio negocio = new();
            List<RenglonPedido> renglones =
            [
                new RenglonPedido{
                    Numero = 1,
                    CodigoArticulo = codigoArticulo1,
                    DescripcionArticulo = descripcionArticulo1,
                    CantidadPedida = cantidadPedida1,
                    PrecioUnitario = precioUnitario1,
                    PrecioTotal = precioTotal1
                },
                new RenglonPedido{
                    Numero = 2,
                    CodigoArticulo = codigoArticulo2,
                    DescripcionArticulo = descripcionArticulo2,
                    CantidadPedida = cantidadPedida2,
                    PrecioUnitario = precioUnitario2,
                    PrecioTotal = precioTotal2
                }
            ];
            int cantidadPedidosEsperados = 1;

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);
            negocio.AgregarPedido(numero, fecha1, codigoCliente, razonSocialCliente, renglones);
            int cantidadPedidos = negocio.ObtenerPedidos().Count;

            Assert.AreEqual(cantidadPedidosEsperados, cantidadPedidos);
        }
        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(1, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void AgregarPedido_PedidoNuevo_CompararAtributosPedidoCorrectamente(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            Negocio negocio = new();
            List<RenglonPedido> renglones =
            [
                new RenglonPedido{
                    Numero = 1,
                    CodigoArticulo = codigoArticulo1,
                    DescripcionArticulo = descripcionArticulo1,
                    CantidadPedida = cantidadPedida1,
                    PrecioUnitario = precioUnitario1,
                    PrecioTotal = precioTotal1
                },
                new RenglonPedido{
                    Numero = 2,
                    CodigoArticulo = codigoArticulo2,
                    DescripcionArticulo = descripcionArticulo2,
                    CantidadPedida = cantidadPedida2,
                    PrecioUnitario = precioUnitario2,
                    PrecioTotal = precioTotal2
                }
            ];
            int cantidadRenglonesEsperados = 2;

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);
            negocio.AgregarPedido(numero, fecha1, codigoCliente, razonSocialCliente, renglones);
            Pedido pedido = negocio.ObtenerPedido(numero);

            Assert.AreEqual(numero, pedido.Numero);
            Assert.AreEqual(fecha1, pedido.Fecha);
            Assert.AreEqual(codigoCliente, pedido.CodigoCliente);
            Assert.AreEqual(razonSocialCliente, pedido.RazonSocialCliente);
            Assert.AreEqual(cantidadRenglonesEsperados, pedido.Renglones.Count);
        }
        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, importeRecibo1)]
        [DataRow(1, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2, importeRecibo2)]
        [TestMethod]
        public void AgregarRecibo_ReciboNuevo_ValidarCantidadRecibosCorrectamente(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double importe)
        {
            //TODO: testear
            Negocio negocio = new();
            int cantidadRecibosEsperados = 1;

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);
            negocio.AgregarRecibo(numero, fecha1, codigoCliente, razonSocialCliente, importe);
            int cantidadRecibos = negocio.ObtenerRecibos().Count;

            Assert.AreEqual(cantidadRecibosEsperados, cantidadRecibos);
        }
        #endregion
    }
}
