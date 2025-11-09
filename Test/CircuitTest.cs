using Main;
using Main.Exceptions;
using Main.Model;

namespace Test
{
    [TestClass]
    public sealed class CircuitTest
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

        #region tests de circuito
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1,
            codigoArticulo1, descripcionArticulo1, cantidadPedida1, precioUnitario1, precioTotal1)]
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1,
            codigoArticulo2, descripcionArticulo2, cantidadPedida2, precioUnitario2, precioTotal2)]
        [DataRow(codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2,
            codigoArticulo2, descripcionArticulo2, cantidadPedida2, precioUnitario2, precioTotal2)]
        [TestMethod]
        public void Facturar_UnClienteUnPedidoUnArticulo_CompararAtributosFacturaCorrectamente(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto,
            string codigoArticulo, string descripcionArticulo, double cantidadPedida, double precioUnitario, double precioTotal)
        {
            Negocio negocio = new();
            List<RenglonPedido> renglones =
            [
                new RenglonPedido{
                    Numero = 1,
                    CodigoArticulo = codigoArticulo,
                    DescripcionArticulo = descripcionArticulo,
                    CantidadPedida = cantidadPedida,
                    PrecioUnitario = precioUnitario,
                    PrecioTotal = precioTotal
                }
            ];
            double totalSinImpuestos = cantidadPedida * precioUnitario;
            double totalImpuestos = totalSinImpuestos * porcentajeImpuesto;
            double totalConImpuestos = totalSinImpuestos + totalImpuestos;

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);
            negocio.AgregarPedido(1, fecha1, codigoCliente, razonSocialCliente, renglones);
            negocio.AgregarRecibo(1, fecha2, codigoCliente, razonSocialCliente, totalConImpuestos);
            int numeroFactura = negocio.Facturar(1, 1, fecha3);
            Factura factura = negocio.ObtenerFactura(numeroFactura);
            RenglonFactura renglonFactura = factura.Renglones.First();

            //Factura
            Assert.AreEqual(1, factura.Numero);
            Assert.AreEqual(fecha3, factura.Fecha);
            Assert.AreEqual(codigoCliente, factura.CodigoCliente);
            Assert.AreEqual(razonSocialCliente, factura.RazonSocialCliente);
            Assert.AreEqual(totalSinImpuestos, factura.TotalSinImpuestos);
            Assert.AreEqual(totalImpuestos, factura.TotalImpuestos);
            Assert.AreEqual(totalConImpuestos, factura.TotalConImpuestos);
            //1 articulo del pedido
            Assert.AreEqual(1, factura.Renglones.Count);
            Assert.AreEqual(1, renglonFactura.Numero);
            Assert.AreEqual(codigoArticulo, renglonFactura.CodigoArticulo);
            Assert.AreEqual(descripcionArticulo, renglonFactura.DescripcionArticulo);
            Assert.AreEqual(cantidadPedida, renglonFactura.CantidadPedida);
            Assert.AreEqual(precioUnitario, renglonFactura.PrecioUnitario);
            Assert.AreEqual(precioTotal, renglonFactura.PrecioTotal);
        }
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void Facturar_UnClienteUnPedidoDosArticulos_CompararAtributosFacturaCorrectamente(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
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
            double totalSinImpuestos = precioTotal1 + precioTotal2;
            double totalImpuestos = totalSinImpuestos * porcentajeImpuesto;
            double totalConImpuestos = totalSinImpuestos + totalImpuestos;

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);
            negocio.AgregarPedido(1, fecha1, codigoCliente, razonSocialCliente, renglones);
            negocio.AgregarRecibo(1, fecha2, codigoCliente, razonSocialCliente, totalConImpuestos);
            int numeroFactura = negocio.Facturar(1, 1, fecha3);
            Factura factura = negocio.ObtenerFactura(numeroFactura);

            Assert.AreEqual(1, factura.Numero);
            Assert.AreEqual(fecha3, factura.Fecha);
            Assert.AreEqual(codigoCliente, factura.CodigoCliente);
            Assert.AreEqual(razonSocialCliente, factura.RazonSocialCliente);
            Assert.AreEqual(2, factura.Renglones.Count);
            Assert.AreEqual(totalSinImpuestos, factura.TotalSinImpuestos);
            Assert.AreEqual(totalImpuestos, factura.TotalImpuestos);
            Assert.AreEqual(totalConImpuestos, factura.TotalConImpuestos);
        }
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1)]
        [DataRow(codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2)]
        [TestMethod]
        public void Facturar_UnClienteDosPedidosDosArticulos_CompararAtributosCorrectamente(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            Negocio negocio = new();
            //renglones Pedido1
            List<RenglonPedido> renglones1 =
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
            double totalSinImpuestos1 = precioTotal1 + precioTotal2;
            double totalImpuestos1 = totalSinImpuestos1 * porcentajeImpuesto;
            double totalConImpuestos1 = totalSinImpuestos1 + totalImpuestos1;
            //renglones Pedido2
            List<RenglonPedido> renglones2 =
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
                },
                new RenglonPedido{
                    Numero = 3,
                    CodigoArticulo = "codigoArticulo3",
                    DescripcionArticulo = "descripcionArticulo3",
                    CantidadPedida = 2,
                    PrecioUnitario = 25,
                    PrecioTotal = 50,
                }
            ];
            double totalSinImpuestos2 = precioTotal1 + precioTotal2 + 50;
            double totalImpuestos2 = totalSinImpuestos2 * porcentajeImpuesto;
            double totalConImpuestos2 = totalSinImpuestos2 + totalImpuestos2;

            negocio.AgregarCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);
            //Facturar : Pedido1 y Recibo1
            negocio.AgregarPedido(1, fecha1, codigoCliente, razonSocialCliente, renglones1);
            negocio.AgregarRecibo(1, fecha2, codigoCliente, razonSocialCliente, totalConImpuestos1);
            int numeroFactura1 = negocio.Facturar(1, 1, fecha3);
            Factura factura1 = negocio.ObtenerFactura(numeroFactura1);
            //Facturar : Pedido2 y Recibo2
            negocio.AgregarPedido(2, fecha1, codigoCliente, razonSocialCliente, renglones2);
            negocio.AgregarRecibo(2, fecha2, codigoCliente, razonSocialCliente, totalConImpuestos2);
            int numeroFactura2 = negocio.Facturar(2, 2, fecha3);
            Factura factura2 = negocio.ObtenerFactura(numeroFactura2);

            //Factura1
            Assert.AreEqual(1, factura1.Numero);
            Assert.AreEqual(fecha3, factura1.Fecha);
            Assert.AreEqual(codigoCliente, factura1.CodigoCliente);
            Assert.AreEqual(razonSocialCliente, factura1.RazonSocialCliente);
            Assert.AreEqual(2, factura1.Renglones.Count);
            Assert.AreEqual(totalSinImpuestos1, factura1.TotalSinImpuestos);
            Assert.AreEqual(totalImpuestos1, factura1.TotalImpuestos);
            Assert.AreEqual(totalConImpuestos1, factura1.TotalConImpuestos);
            //Factura2
            Assert.AreEqual(2, factura2.Numero);
            Assert.AreEqual(fecha3, factura2.Fecha);
            Assert.AreEqual(codigoCliente, factura2.CodigoCliente);
            Assert.AreEqual(razonSocialCliente, factura2.RazonSocialCliente);
            Assert.AreEqual(3, factura2.Renglones.Count);
            Assert.AreEqual(totalSinImpuestos2, factura2.TotalSinImpuestos);
            Assert.AreEqual(totalImpuestos2, factura2.TotalImpuestos);
            Assert.AreEqual(totalConImpuestos2, factura2.TotalConImpuestos);
        }
        #endregion
        #region validaciones de circuito
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, importeRecibo1, -5)]
        [DataRow(codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2, importeRecibo2, 8)]
        [TestMethod]
        public void Facturar_UnClienteUnPedidoUnArticulo_TiraErrorPedidoNoExiste(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double importe, int numeroPedidoInexistente)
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
            negocio.AgregarPedido(1, fecha1, codigoCliente, razonSocialCliente, renglones);
            negocio.AgregarRecibo(1, fecha2, codigoCliente, razonSocialCliente, importe);

            Assert.ThrowsException<ObtenerPedidoNoExistenteException>(() => negocio.Facturar(numeroPedidoInexistente, 1, fecha3));
        }
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, importeRecibo1, -2)]
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, importeRecibo1, 2)]
        [TestMethod]
        public void Facturar_UnClienteUnPedidoUnArticulo_TiraErrorReciboNoExiste(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double importe, int numeroReciboInexistente)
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
            negocio.AgregarPedido(1, fecha1, codigoCliente, razonSocialCliente, renglones);
            negocio.AgregarRecibo(1, fecha2, codigoCliente, razonSocialCliente, importe);

            Assert.ThrowsException<ObtenerReciboNoExistenteException>(() => negocio.Facturar(1, numeroReciboInexistente, fecha3));
        }
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, importeRecibo1, "codigoClienteInvalido", "razonSocialClienteInvalido")]
        [TestMethod]
        public void Facturar_UnClienteUnPedidoUnArticulo_TiraErrorClienteNoCoincide(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double importe, string codigoClienteInvalido, string razonSocialClienteInvalido)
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
            negocio.AgregarPedido(1, fecha1, codigoClienteInvalido, razonSocialClienteInvalido, renglones);
            negocio.AgregarRecibo(1, fecha2, codigoCliente, razonSocialCliente, importe);

            Assert.ThrowsException<NoCoincideClientePedidoyReciboException>(() => negocio.Facturar(1, 1, fecha3));
        }
        [DataRow(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1, 1050)]
        [DataRow(codigoCliente2, razonSocialCliente2, porcentajeImpuestoCliente2, 563.25)]
        [TestMethod]
        public void Facturar_UnClienteUnPedidoUnArticulo_TiraErrorPrecioTotalInvalido(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto, double importeInvalido)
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
            negocio.AgregarPedido(1, fecha1, codigoCliente, razonSocialCliente, renglones);
            negocio.AgregarRecibo(1, fecha2, codigoCliente, razonSocialCliente, importeInvalido);

            Assert.ThrowsException<FacturarPrecioTotalInvalidoException>(() => negocio.Facturar(1, 1, fecha3));
        }
        #endregion
    }
}
