using Main.Exceptions;
using Main.Model;
using Main;

namespace Test
{
    [TestClass]
    public class ValidationTest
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

        #region validaciones simples
        //cliente
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void AgregarCliente_ClienteDuplicado_TiraErrorClienteDuplicado(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            Negocio negocio = new();

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Assert.ThrowsException<AgregarClienteDuplicadoException>(() => negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto));
        }

        [DataRow(codigoCliente1)]
        [DataRow(codigoCliente2)]
        [TestMethod]
        public void AgregarCliente_CodigoClienteDuplicado_TiraErrorCodigoClienteDuplicado(string codigoClienteDuplicado)
        {
            Negocio negocio = new();

            negocio.AgregarCliente(codigoClienteDuplicado, razonSocialCliente1, porcentajeImpuestoCliente1);

            Assert.ThrowsException<AgregarCodigoClienteDuplicadoException>(() => negocio.AgregarCliente(codigoClienteDuplicado, razonSocialCliente2, porcentajeImpuestoCliente2));
        }

        [DataRow(razonSocialCliente1)]
        [DataRow(razonSocialCliente2)]
        [TestMethod]
        public void AgregarCliente_RazonSocialClienteDuplicado_TiraErrorRazonSocialClienteDuplicado(string razonSocialClienteDuplicado)
        {
            Negocio negocio = new();

            negocio.AgregarCliente(codigoCliente1, razonSocialClienteDuplicado, porcentajeImpuestoCliente1);

            Assert.ThrowsException<AgregarRazonSocialClienteDuplicadoException>(() => negocio.AgregarCliente(codigoCliente2, razonSocialClienteDuplicado, porcentajeImpuestoCliente2));
        }
        //pedido
        [DataRow(3, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(8, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void AgregarPedido_NumeroNoCorrelativo_TiraErrorNumeroNoCorrelativo(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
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
                }
            ];

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Assert.ThrowsException<AgregarNumeroPedidoNoCorrelativoException>(() => negocio.AgregarPedido(numero, fecha1, codigoCliente, razonSocialCliente, renglones));
        }
        [DataRow(1, codigoCliente2, razonSocialCliente2)]
        [DataRow(1, "codigoCliente3", "razonSocialCliente3")]
        [TestMethod]
        public void AgregarPedido_ClienteNoExiste_TiraErrorClienteNoExiste(int numero, string codigoClienteInvalido, string razonSocialClienteInvalido)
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
                }
            ];

            negocio.AgregarCliente(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1);

            Assert.ThrowsException<ObtenerClienteNoExistenteException>(() => negocio.AgregarPedido(numero, fecha1, codigoClienteInvalido, razonSocialClienteInvalido, renglones));
        }
        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(1, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void AgregarPedido_PedidoSinRenglones_TiraErrorPedidoSinRenglones(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            Negocio negocio = new();
            List<RenglonPedido> renglonesVacios = [];

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Assert.ThrowsException<AgregarPedidoSinRenglonesException>(() => negocio.AgregarPedido(numero, fecha1, codigoCliente, razonSocialCliente, renglonesVacios));
        }

        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(1, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void AgregarPedido_RenglonPedidoDuplicado_TiraErrorRenglonPedidoDuplicado(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            Negocio negocio = new();
            List<RenglonPedido> renglonesDuplicados =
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
                    CodigoArticulo = codigoArticulo1,
                    DescripcionArticulo = descripcionArticulo1,
                    CantidadPedida = cantidadPedida1,
                    PrecioUnitario = precioUnitario1,
                    PrecioTotal = precioTotal1
                },
            ];

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Assert.ThrowsException<AgregarRenglonPedidoDuplicadoException>(() => negocio.AgregarPedido(numero, fecha1, codigoCliente, razonSocialCliente, renglonesDuplicados));
        }
        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, -2)]
        [DataRow(1, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2, 0)]
        [TestMethod]
        public void AgregarPedido_CantidadRenglonInvalida_TiraErrorCantidadRenglonInvalida(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double cantidadPedidaInvalida)
        {
            Negocio negocio = new();
            List<RenglonPedido> renglonesCantidadInvalida =
            [
                new RenglonPedido{
                    Numero = 1,
                    CodigoArticulo = codigoArticulo1,
                    DescripcionArticulo = descripcionArticulo1,
                    CantidadPedida = cantidadPedidaInvalida,
                    PrecioUnitario = precioUnitario1,
                    PrecioTotal = precioTotal1
                },
                 new RenglonPedido{
                    Numero = 2,
                    CodigoArticulo = codigoArticulo2,
                    DescripcionArticulo = descripcionArticulo2,
                    CantidadPedida = cantidadPedidaInvalida,
                    PrecioUnitario = precioUnitario2,
                    PrecioTotal = precioTotal2
                },
            ];

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Assert.ThrowsException<AgregarCantidadRenglonPedidoInvalidaException>(() => negocio.AgregarPedido(numero, fecha1, codigoCliente, razonSocialCliente, renglonesCantidadInvalida));
        }
        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, 23)]
        [DataRow(1, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2, 50)]
        [TestMethod]
        public void AgregarPedido_TotalRenglonInvalido_TirErrorTotalRenglonInvalido(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double precioTotalInvalido)
        {
            Negocio negocio = new();
            List<RenglonPedido> renglonesTotalInvalido =
            [
                new RenglonPedido{
                    Numero = 1,
                    CodigoArticulo = codigoArticulo1,
                    DescripcionArticulo = descripcionArticulo1,
                    CantidadPedida = cantidadPedida1,
                    PrecioUnitario = precioUnitario1,
                    PrecioTotal = precioTotalInvalido
                },
                 new RenglonPedido{
                    Numero = 2,
                    CodigoArticulo = codigoArticulo2,
                    DescripcionArticulo = descripcionArticulo2,
                    CantidadPedida = cantidadPedida2,
                    PrecioUnitario = precioUnitario2,
                    PrecioTotal = precioTotalInvalido
                },
            ];

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Assert.ThrowsException<AgregarTotalRenglonPedidoInvalidoException>(() => negocio.AgregarPedido(numero, fecha1, codigoCliente, razonSocialCliente, renglonesTotalInvalido));
        }
        //recibo
        [DataRow(2, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, importeRecibo1)]
        [DataRow(9, codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2, importeRecibo2)]
        [TestMethod]
        public void AgregarRecibo_NumeroNoCorrelativo_TiraErrorNumeroNoCorrelativo(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double importeRecibo)
        {
            Negocio negocio = new();

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Assert.ThrowsException<AgregarNumeroReciboNoCorrelativoException>(() => negocio.AgregarRecibo(numero, fecha1, codigoCliente, razonSocialCliente, importeRecibo));
        }

        [DataRow(1, codigoCliente2, razonSocialCliente2, importeRecibo2)]
        [DataRow(1, "codigoCliente3", "razonSocialCliente3", 32.15)]
        [TestMethod]
        public void AgregarRecibo_ClienteNoExiste_TiraErrorClienteNoExiste(int numero, string codigoClienteInvalido, string razonSocialClienteInvalido, double importeRecibo)
        {
            Negocio negocio = new();

            negocio.AgregarCliente(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1);

            Assert.ThrowsException<ObtenerClienteNoExistenteException>(() => negocio.AgregarRecibo(numero, fecha1, codigoClienteInvalido, razonSocialClienteInvalido, importeRecibo));
        }
        [TestMethod]
        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, -3.33)]
        [DataRow(1, codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, -6.8)]
        public void AgregarRecibo_ImporteInvalido_TiraErrorImporteInvalido(int numero, string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double importeReciboInvalido)
        {
            Negocio negocio = new();

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Assert.ThrowsException<AgregarImporteReciboInvalidoException>(() => negocio.AgregarRecibo(numero, fecha1, codigoCliente, razonSocialCliente, importeReciboInvalido));
        }
        #endregion
    }
}
