using CouriermaxApi.Models;
using CouriermaxApi.Services;
using FluentAssertions;
using Xunit;

namespace CouriermaxApi.Pruebas
{
    public class EnvioServicioPruebas
    {
        private readonly EnvioServicio _servicio;

        public EnvioServicioPruebas()
        {
            _servicio = new EnvioServicio();
        }

        [Fact]
        public void CrearEnvio_CasoEjemploEnunciado_DebeCalcularTarifaPerfecta()
        {
            var solicitud = new SolicitudCrearEnvio
            {
                NombreRemitente = "Empresa Ejemplo",
                TelefonoRemitente = "3151234567",
                DireccionRecogida = "Calle 100 #15-30, Bogotá",
                NombreDestinatario = "Destinatario Ejemplo",
                TelefonoDestinatario = "3007654321",
                DireccionEntrega = "Av El Poblado #45-10, Medellín",
                PesoKg = 5.0,
                LargoCm = 10,
                AnchoCm = 10,
                AltoCm = 10,
                TipoPaquete = TipoPaquete.Fragil,
                TipoServicio = TipoServicio.Express,
                CiudadOrigen = "Bogotá",
                CiudadDestino = "Medellín"
            };

            Envio resultado = _servicio.CrearEnvio(solicitud, out string mensajeError);

            mensajeError.Should().BeEmpty();
            resultado.Should().NotBeNull();
            resultado.Estado.Should().Be(EstadoEnvio.CREADO);
            resultado.CodigoRastreo.Should().StartWith("CM-").And.HaveLength(11);

            resultado.TarifaTotal.Should().Be(40950m);
        }

        [Fact]
        public void CrearEnvio_TelefonoInvalido_DebeRechazarConError()
        {
            var solicitudInvalida = new SolicitudCrearEnvio
            {
                NombreRemitente = "Remitente",
                TelefonoRemitente = "12345",
                DireccionRecogida = "Calle 1",
                NombreDestinatario = "Destinatario",
                TelefonoDestinatario = "3001112233",
                DireccionEntrega = "Calle 2",
                PesoKg = 1.0,
                LargoCm = 10,
                AnchoCm = 10,
                AltoCm = 10,
                TipoPaquete = TipoPaquete.Paquete,
                TipoServicio = TipoServicio.Estandar,
                CiudadOrigen = "Bogotá",
                CiudadDestino = "Cali"
            };

            Envio resultado = _servicio.CrearEnvio(solicitudInvalida, out string mensajeError);

            resultado.Should().BeNull();
            mensajeError.Should().Contain("El teléfono debe tener 10 dígitos y comenzar estrictamente con 3 o 6");
        }

        [Fact]
        public void CrearEnvio_PesoExcedido_DebeRechazarConError()
        {
            var solicitudPesoInvalido = new SolicitudCrearEnvio
            {
                NombreRemitente = "Remitente",
                TelefonoRemitente = "3001234567",
                DireccionRecogida = "Calle 1",
                NombreDestinatario = "Destinatario",
                TelefonoDestinatario = "3001234567",
                DireccionEntrega = "Calle 2",
                PesoKg = 150.0,
                LargoCm = 10,
                AnchoCm = 10,
                AltoCm = 10,
                TipoPaquete = TipoPaquete.Paquete,
                TipoServicio = TipoServicio.Estandar,
                CiudadOrigen = "Bogotá",
                CiudadDestino = "Cali"
            };

            Envio resultado = _servicio.CrearEnvio(solicitudPesoInvalido, out string mensajeError);

            resultado.Should().BeNull();
            mensajeError.Should().Contain("El peso del paquete debe estar entre 0.1 kg y 100 kg");
        }
        [Fact]
        public void AsignarConductor_ExcedeCapacidad_DebeRetornarFalso()
        {
            var solicitudCargaPesada = new SolicitudCrearEnvio
            {
                NombreRemitente = "Test",
                TelefonoRemitente = "3001234567",
                DireccionRecogida = "Dir 1",
                NombreDestinatario = "Test",
                TelefonoDestinatario = "3001234567",
                DireccionEntrega = "Dir 2",
                PesoKg = 90.0,
                LargoCm = 10,
                AnchoCm = 10,
                AltoCm = 10,
                TipoPaquete = TipoPaquete.Paquete,
                TipoServicio = TipoServicio.Estandar,
                CiudadOrigen = "Bogotá",
                CiudadDestino = "Medellín"
            };

            Envio envio = _servicio.CrearEnvio(solicitudCargaPesada, out _);
            bool asignacionExitosa = _servicio.AsignarConductor(envio.Id, "drv_carlos", "usuario_admin", out string error);

            asignacionExitosa.Should().BeFalse();
            error.Should().Contain("Excede el peso permitido del vehículo");
        }

        [Fact]
        public void CancelarEnvio_MotivoCorto_DebeRechazarCancelacion()
        {
            var solicitud = new SolicitudCrearEnvio
            {
                NombreRemitente = "Test",
                TelefonoRemitente = "3001234567",
                DireccionRecogida = "Dir 1",
                NombreDestinatario = "Test",
                TelefonoDestinatario = "3001234567",
                DireccionEntrega = "Dir 2",
                PesoKg = 5.0,
                LargoCm = 10,
                AnchoCm = 10,
                AltoCm = 10,
                TipoPaquete = TipoPaquete.Paquete,
                TipoServicio = TipoServicio.Estandar,
                CiudadOrigen = "Bogotá",
                CiudadDestino = "Medellín"
            };

            Envio envio = _servicio.CrearEnvio(solicitud, out _);

            bool cancelacionExitosa = _servicio.CambiarEstado(envio.Id, EstadoEnvio.CANCELADO, "usuario_admin", "No", out string error);

            cancelacionExitosa.Should().BeFalse();
            error.Should().Contain("La cancelación exige un motivo obligatorio con un mínimo de 5 caracteres");
        }
    }
}
