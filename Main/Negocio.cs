using Main.Exceptions;
using Main.Model;
using Main.Utils;

namespace Main
{
    public class Negocio
    {
        private readonly List<Cliente> Clientes = [];
        private readonly List<Pedido> Pedidos = [];
        private readonly List<Recibo> Recibos = [];
        private readonly List<Factura> Facturas = [];
        private void ValidarNuevoCliente(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            bool estaClienteDuplicado = Clientes.Any(c => c.CodigoCliente == codigoCliente && c.RazonSocialCliente == razonSocialCliente);
            if (estaClienteDuplicado) throw new AgregarClienteDuplicadoException();
            bool estaCodigoClienteDuplicado = Clientes.Any(c => c.CodigoCliente == codigoCliente);
            if (estaCodigoClienteDuplicado) throw new AgregarCodigoClienteDuplicadoException();
            bool estaRazonSocialClienteDuplicado = Clientes.Any(c => c.RazonSocialCliente == razonSocialCliente);
            if (estaRazonSocialClienteDuplicado) throw new AgregarRazonSocialClienteDuplicadoException();
        }
        private void ValidarNuevoPedido(int numero, DateTime fecha, string codigoCliente, string razonSocialCliente, List<RenglonPedido> renglonesPedido)
        {
            int indicePedidoUltimo = Pedidos.Count;
            int indicePedidoActual = indicePedidoUltimo + 1;
            if (numero != indicePedidoActual) throw new AgregarNumeroPedidoNoCorrelativoException();
            bool existeCliente = Clientes.Any(c => c.CodigoCliente == codigoCliente && c.RazonSocialCliente == razonSocialCliente);
            if (!existeCliente) throw new ObtenerClienteNoExistenteException();
            ValidarNuevoRengloPedido(renglonesPedido);
        }
        private void ValidarNuevoRengloPedido(List<RenglonPedido> renglonesPedido)
        {
            int cantidadRenglonesPedido = renglonesPedido.Count;
            if (cantidadRenglonesPedido == 0) throw new AgregarPedidoSinRenglonesException();
            foreach (RenglonPedido renglon in renglonesPedido)
            {
                bool estaRenglonPedidoDuplicado = renglonesPedido.Count(r => r.CodigoArticulo == renglon.CodigoArticulo && r.DescripcionArticulo == renglon.DescripcionArticulo) > 1;
                if (estaRenglonPedidoDuplicado) throw new AgregarRenglonPedidoDuplicadoException();
                double cantidadRenglonPedido = renglon.CantidadPedida;
                if (cantidadRenglonPedido <= 0) throw new AgregarCantidadRenglonPedidoInvalidaException();
                double priceTotal = renglon.CantidadPedida * renglon.PrecioUnitario;
                if (renglon.PrecioTotal != priceTotal) throw new AgregarTotalRenglonPedidoInvalidoException();
            }
        }
        private void ValidarNuevoRecibo(int numero, DateTime fecha, string codigoCliente, string razonSocialCliente, double importe)
        {
            int indiceReciboUltimo = Recibos.Count;
            int indiceReciboActual = indiceReciboUltimo + 1;
            if (numero != indiceReciboActual) throw new AgregarNumeroReciboNoCorrelativoException();
            bool existeCliente = Clientes.Any(c => c.CodigoCliente == codigoCliente && c.RazonSocialCliente == razonSocialCliente);
            if (!existeCliente) throw new ObtenerClienteNoExistenteException();
            double importeRecibo = importe;
            if (importeRecibo <= 0) throw new AgregarImporteReciboInvalidoException();
        }
        private FacturaValida ValidarFactura(int numeroPedido, int numeroRecibo, DateTime fecha)
        {
            Pedido? pedido = Pedidos.FirstOrDefault(p => p.Numero == numeroPedido);
            if (pedido == null) throw new ObtenerPedidoNoExistenteException();
            Recibo recibo = Recibos.FirstOrDefault(r => r.Numero == numeroRecibo) ?? throw new ObtenerReciboNoExistenteException();
            bool coincidenPedidoRecibo = pedido.CodigoCliente == recibo.CodigoCliente && pedido.RazonSocialCliente == recibo.RazonSocialCliente;
            if (!coincidenPedidoRecibo) throw new NoCoincideClientePedidoyReciboException();

            Cliente cliente = Clientes.First(c => c.CodigoCliente == pedido.CodigoCliente && c.RazonSocialCliente == pedido.RazonSocialCliente);
            double totalPedido = 0;
            foreach (RenglonPedido renglon in pedido.Renglones)
            {
                totalPedido += renglon.PrecioTotal;
            }
            double impuestoCliente = totalPedido * cliente.PorcenajeImpuesto;
            double totalConImpuestos = totalPedido + impuestoCliente;
            if (totalConImpuestos != recibo.Importe) throw new FacturarPrecioTotalInvalidoException();

            return new FacturaValida
            {
                CodigoCliente = cliente.CodigoCliente,
                RazonSocialCliente = cliente.RazonSocialCliente,
                Renglones = pedido.Renglones,
                TotalSinImpuestos = totalPedido,
                TotalImpuestos = impuestoCliente,
                TotalConImpuestos = totalConImpuestos
            };
        }
        /// <summary>
        /// Agregar en el registro de clientes del negocio, un nuevo cliente con datos enviados por parámetro.
        /// </summary>
        /// <param name="codigoCliente"></param>
        /// <param name="razonSocialCliente"></param>
        /// <param name="porcentajeImpuesto"></param>
        public void AgregarCliente(string codigoCliente, string razonSocialCliente, double porcentajeImpuesto)
        {
            ValidarNuevoCliente(codigoCliente, razonSocialCliente, porcentajeImpuesto);

            Clientes.Add(new Cliente
            {
                CodigoCliente = codigoCliente,
                RazonSocialCliente = razonSocialCliente,
                PorcenajeImpuesto = porcentajeImpuesto
            });
        }

        /// <summary>
        /// Agregar en el registro de pedidos del negocio, un nuevo pedido con datos enviados por parámetro.
        /// </summary>
        /// <param name="numero"></param>
        /// <param name="fecha"></param>
        /// <param name="codigoCliente"></param>
        /// <param name="razonSocialCliente"></param>
        /// <param name="renglonesPedido"></param>
        public void AgregarPedido(int numero, DateTime fecha, string codigoCliente, string razonSocialCliente, List<RenglonPedido> renglonesPedido)
        {
            ValidarNuevoPedido(numero, fecha, codigoCliente, razonSocialCliente, renglonesPedido);

            Pedidos.Add(new Pedido
            {
                Numero = numero,
                Fecha = fecha,
                CodigoCliente = codigoCliente,
                RazonSocialCliente = razonSocialCliente,
                Renglones = renglonesPedido
            });
        }

        /// <summary>
        /// Agregar en el registro de recibos del negocio, un nuevo recibo con datos enviados por parámetro.
        /// </summary>
        /// <param name="numero"></param>
        /// <param name="fecha"></param>
        /// <param name="codigoCliente"></param>
        /// <param name="razonSocialCliente"></param>
        /// <param name="importe"></param>
        public void AgregarRecibo(int numero, DateTime fecha, string codigoCliente, string razonSocialCliente, double importe)
        {
            ValidarNuevoRecibo(numero, fecha, codigoCliente, razonSocialCliente, importe);

            Recibos.Add(new Recibo
            {
                Numero = numero,
                Fecha = fecha,
                CodigoCliente = codigoCliente,
                RazonSocialCliente = razonSocialCliente,
                Importe = importe
            });
        }

        /// <summary>
        /// Generar una factura en referencia al pedido y recibo enviados por parámetro.
        /// </summary>
        /// <param name="numeroPedido"></param>
        /// <param name="numeroRecibo"></param>
        /// <param name="fecha"></param>
        /// <returns></returns>
        public int Facturar(int numeroPedido, int numeroRecibo, DateTime fecha)
        {
            FacturaValida facturaValida = ValidarFactura(numeroPedido, numeroRecibo, fecha);
            List<RenglonFactura> renglonesFactura = MapperMain.MapRenglonPedidoaRenglonFactura(facturaValida.Renglones);
            int numeroFactura = Facturas.Count + 1;

            Facturas.Add(new Factura
            {
                Numero = numeroFactura,
                Fecha = fecha,
                CodigoCliente = facturaValida.CodigoCliente,
                RazonSocialCliente = facturaValida.RazonSocialCliente,
                Renglones = renglonesFactura,
                TotalSinImpuestos = facturaValida.TotalSinImpuestos,
                TotalImpuestos = facturaValida.TotalImpuestos,
                TotalConImpuestos = facturaValida.TotalConImpuestos
            });
            return numeroFactura;
        }
        /// <summary>
        /// Busca y devuelve una factura según su número.
        /// </summary>
        /// <param name="numeroFactura">Número de la factura que se quiere obtener.</param>
        /// <returns>La factura encontrada.</returns>
        public Factura ObtenerFactura(int numeroFactura)
        {
            return Facturas.First(f => f.Numero == numeroFactura);
        }

        /// <summary>
        /// Obtener un cliente segun el codigoCliente enviado por parámetro.
        /// </summary>
        /// <param name="codigoCliente"></param>
        /// <returns></returns>
        public Cliente ObtenerCliente(string codigoCliente)
        {
            return Clientes.First(c => c.CodigoCliente == codigoCliente);
        }
        /// <summary>
        /// Obtener todos los clientes registrados.
        /// </summary>
        /// <returns></returns>
        public List<Cliente> ObtenerClientes()
        {
            return Clientes;
        }
        /// <summary>
        /// Obtener un pedido segun el numeroPedido enviado por parámetro.
        /// </summary>
        /// <param name="numero"></param>
        /// <returns></returns>
        public Pedido ObtenerPedido(int numero)
        {
            return Pedidos.First(p => p.Numero == numero);
        }
        /// <summary>
        /// Obtener todos los pedidos registrados.
        /// </summary>
        /// <returns></returns>
        public List<Pedido> ObtenerPedidos()
        {
            return Pedidos;
        }
        /// <summary>
        /// Obtener un recibo segun el numeroRecibo enviado por parámetro.
        /// </summary>
        /// <param name="numero"></param>
        /// <returns></returns>
        public Recibo ObtenerRecibo(int numero)
        {
            return Recibos.First(r => r.Numero == numero);
        }
        /// <summary>
        /// Obtener todos los recibos registrados.
        /// </summary>
        /// <returns></returns>
        public List<Recibo> ObtenerRecibos()
        {
            return Recibos;
        }

    }
}
