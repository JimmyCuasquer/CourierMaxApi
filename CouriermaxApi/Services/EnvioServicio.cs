using CouriermaxApi.Models;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CouriermaxApi.Services
{
    public class EnvioServicio : IEnvioServicio
    {
        private readonly List<Envio> _envios = new();
        private readonly List<Conductor> _conductores = new();
        private readonly List<Vehiculo> _vehiculos = new();
        private readonly Dictionary<(string, string), decimal> _matrizTarifasDistancia = new();

        public EnvioServicio()
        {
            _vehiculos.Add(new Vehiculo { Id = "1", Placa = "ABC-123", CapacidadMaximaPesoKg = 500.0, CapacidadMaximaVolumenM3 = 10.0 });
            _vehiculos.Add(new Vehiculo { Id = "2", Placa = "DEF-456", CapacidadMaximaPesoKg = 300.0, CapacidadMaximaVolumenM3 = 6.0 });
            _vehiculos.Add(new Vehiculo { Id = "3", Placa = "GHI-789", CapacidadMaximaPesoKg = 800.0, CapacidadMaximaVolumenM3 = 15.0 });

            _conductores.Add(new Conductor { Id = "drv_juan", Nombre = "Juan Pérez", EstaActivo = true, IdVehiculo = "1" });
            _conductores.Add(new Conductor { Id = "drv_maria", Nombre = "María López", EstaActivo = true, IdVehiculo = "2" });
            _conductores.Add(new Conductor { Id = "drv_carlos", Nombre = "Carlos Ruiz", EstaActivo = true, IdVehiculo = "3" });

            RegistrarRuta("Bogotá", "Medellín", 12000m);
            RegistrarRuta("Bogotá", "Cali", 9000m);
            RegistrarRuta("Bogotá", "Barranquilla", 20000m);
            RegistrarRuta("Medellín", "Cali", 8000m);
            RegistrarRuta("Medellín", "Barranquilla", 15000m);
            RegistrarRuta("Cali", "Barranquilla", 18000m);
        }

        private void RegistrarRuta(string origen, string destino, decimal tarifa)
        {
            _matrizTarifasDistancia[(origen.ToLower(), destino.ToLower())] = tarifa;
            _matrizTarifasDistancia[(destino.ToLower(), origen.ToLower())] = tarifa;
        }

        public Envio CrearEnvio(SolicitudCrearEnvio solicitud, out string mensajeError)
        {
            Envio nuevoEnvio;
            Regex regexTelefono;
            Random numeroRegistroaleatorio;
            mensajeError = string.Empty;
            (string, string) claveRuta;
            decimal tarifaBase;
            decimal recargoPesoExtra;
            decimal recargoDistanciaReal;
            decimal subtotalInicial;
            decimal porcentajeAdicional;
            decimal tarifaTotalCalculada;
            try
            {
                if (string.IsNullOrWhiteSpace(solicitud.DireccionRecogida) || string.IsNullOrWhiteSpace(solicitud.DireccionEntrega))
                {
                    mensajeError = "Regla de Negocio: Las direcciones de recogida y entrega no pueden estar vacías.";
                    return null;
                }
                if (string.IsNullOrWhiteSpace(solicitud.NombreRemitente) || string.IsNullOrWhiteSpace(solicitud.NombreDestinatario))
                {
                    mensajeError = "Regla de Negocio: Los nombres de los involucrados no pueden estar vacíos.";
                    return null;
                }
                claveRuta = (solicitud.CiudadOrigen.Trim().ToLower(), solicitud.CiudadDestino.Trim().ToLower());
                if (!_matrizTarifasDistancia.ContainsKey(claveRuta))
                {
                    mensajeError = $"Regla de Negocio: La ruta aérea/terrestre entre '{solicitud.CiudadOrigen}' y '{solicitud.CiudadDestino}' no es válida o no está registrada en el sistema.";
                    return null;
                }

                regexTelefono = new Regex(@"^(3|6)\d{9}$");
                if (!regexTelefono.IsMatch(solicitud.TelefonoRemitente) || !regexTelefono.IsMatch(solicitud.TelefonoDestinatario))
                {
                    mensajeError = "Regla de Negocio: El teléfono debe poseer 10 dígitos numéricos y comenzar estrictamente con 3 o 6.";
                    return null;
                }

                if (solicitud.PesoKg < 0.1 || solicitud.PesoKg > 100.0)
                {
                    mensajeError = "Regla de Negocio: El peso por envío debe mantenerse en el rango de 0.1 kg hasta 100 kg.";
                    return null;
                }

                if (solicitud.LargoCm < 1 || solicitud.LargoCm > 200 ||
                    solicitud.AnchoCm < 1 || solicitud.AnchoCm > 200 ||
                    solicitud.AltoCm < 1 || solicitud.AltoCm > 200)
                {
                    mensajeError = "Regla de Negocio: El largo, ancho y alto del paquete deben estar entre 1 cm y 200 cm.";
                    return null;
                }

                numeroRegistroaleatorio = new Random();
                string codigoRastreoUnico;
                do
                {
                    codigoRastreoUnico = $"CM-{numeroRegistroaleatorio.Next(10000000, 99999999)}";
                } while (_envios.Any(e => e.CodigoRastreo == codigoRastreoUnico));

                tarifaBase = solicitud.TipoServicio switch
                {
                    TipoServicio.Estandar => 8000m,
                    TipoServicio.Express => 15000m,
                    TipoServicio.MismoDia => 25000m,
                    _ => 0m
                };
                recargoPesoExtra = solicitud.PesoKg > 2 ? (decimal)(solicitud.PesoKg - 2) * 1500m : 0m;
                recargoDistanciaReal = _matrizTarifasDistancia[claveRuta];
                subtotalInicial = tarifaBase + recargoPesoExtra + recargoDistanciaReal;
                porcentajeAdicional = solicitud.TipoPaquete switch
                {
                    TipoPaquete.Fragil => 0.30m, 
                    TipoPaquete.Perecedero => 0.25m,
                    _ => 0.0m
                };
                tarifaTotalCalculada = subtotalInicial + (subtotalInicial * porcentajeAdicional);

                nuevoEnvio = new Envio
                {
                    Id = Guid.NewGuid().ToString("n")[..12],
                    CodigoRastreo = codigoRastreoUnico,
                    Estado = EstadoEnvio.CREADO,
                    TarifaTotal = tarifaTotalCalculada,

                    NombreRemitente = solicitud.NombreRemitente,
                    TelefonoRemitente = solicitud.TelefonoRemitente,
                    DireccionRecogida = solicitud.DireccionRecogida,
                    NombreDestinatario = solicitud.NombreDestinatario,
                    TelefonoDestinatario = solicitud.TelefonoDestinatario,
                    DireccionEntrega = solicitud.DireccionEntrega,
                    PesoKg = solicitud.PesoKg,
                    LargoCm = solicitud.LargoCm,
                    AnchoCm = solicitud.AnchoCm,
                    AltoCm = solicitud.AltoCm,
                    TipoPaquete = solicitud.TipoPaquete,
                    TipoServicio = solicitud.TipoServicio,
                    CiudadOrigen = solicitud.CiudadOrigen,
                    CiudadDestino = solicitud.CiudadDestino,
                    CreadoEl = DateTime.UtcNow
                };

                nuevoEnvio.Historial.Add(new HistorialEstado
                {
                    EstadoAnterior = EstadoEnvio.CREADO,
                    EstadoNuevo = EstadoEnvio.CREADO,
                    IdUsuarioCambio = "SISTEMA",
                    Motivo = $"Envío registrado. Ruta liquidada con éxito basada en la matriz de referencia."
                });

                _envios.Add(nuevoEnvio);
            }
            catch (Exception)
            {
                throw;
            }
            return nuevoEnvio;
        }

        public bool AsignarConductor(string idEnvio, string idConductor, string idUsuario, out string mensajeError)
        {
            mensajeError = string.Empty;
            Envio? envio;
            Conductor? conductor;
            Vehiculo? vehiculo;
            double volumenActualCargado;
            double pesoActualCargado;
            try
            {
                envio = _envios.FirstOrDefault(e => e.Id == idEnvio);
                if (envio == null) { mensajeError = "Envío no encontrado."; return false; }

                conductor = _conductores.FirstOrDefault(c => c.Id == idConductor);
                if (conductor == null || !conductor.EstaActivo) { mensajeError = "El conductor solicitado no existe o está inactivo."; return false; }

                vehiculo = _vehiculos.FirstOrDefault(v => v.Id == conductor.IdVehiculo);
                if (vehiculo == null) { mensajeError = "El vehículo asociado no fue localizado."; return false; }

                pesoActualCargado = _envios.Where(e => e.IdConductorAsignado == idConductor && (e.Estado == EstadoEnvio.ASIGNADO || e.Estado == EstadoEnvio.EN_TRANSITO)).Sum(e => e.PesoKg);
                volumenActualCargado = _envios.Where(e => e.IdConductorAsignado == idConductor && (e.Estado == EstadoEnvio.ASIGNADO || e.Estado == EstadoEnvio.EN_TRANSITO)).Sum(e => e.VolumenM3);

                if ((pesoActualCargado + envio.PesoKg) > vehiculo.CapacidadMaximaPesoKg)
                {
                    mensajeError = $"Asignación rechazada. Excede el peso permitido del vehículo ({vehiculo.CapacidadMaximaPesoKg} kg).";
                    return false;
                }
                if ((volumenActualCargado + envio.VolumenM3) > vehiculo.CapacidadMaximaVolumenM3)
                {
                    mensajeError = $"Asignación rechazada. Excede el volumen volumétrico permitido ({vehiculo.CapacidadMaximaVolumenM3} m³).";
                    return false;
                }

                var conductorOptimo = (from c in _conductores
                                       join v in _vehiculos on c.IdVehiculo equals v.Id
                                       where c.EstaActivo &&
                                             (pesoActualCargado + envio.PesoKg) <= v.CapacidadMaximaPesoKg &&
                                             (volumenActualCargado + envio.VolumenM3) <= v.CapacidadMaximaVolumenM3
                                       select new
                                       {
                                           ConductorId = c.Id,
                                           CargaActualPeso = _envios.Where(e => e.IdConductorAsignado == c.Id && (e.Estado == EstadoEnvio.ASIGNADO || e.Estado == EstadoEnvio.EN_TRANSITO)).Sum(e => e.PesoKg)
                                       })
                                      .OrderBy(x => x.CargaActualPeso)
                                      .FirstOrDefault();

                if (conductorOptimo != null && conductorOptimo.ConductorId != idConductor)
                {
                    idConductor = conductorOptimo.ConductorId;
                }

                envio.Historial.Add(new HistorialEstado { EstadoAnterior = envio.Estado, EstadoNuevo = EstadoEnvio.ASIGNADO, IdUsuarioCambio = idUsuario });
                envio.Estado = EstadoEnvio.ASIGNADO;
                envio.IdConductorAsignado = idConductor;
                envio.AsignadoEl = DateTime.UtcNow;
            }
            catch (Exception)
            {
                throw;
            }
            return true;
        }

        public bool CambiarEstado(string idEnvio, EstadoEnvio estadoNuevo, string idUsuario, string? motivo, out string mensajeError)
        {
            mensajeError = string.Empty;
            Envio? envio;
            try
            {
                envio = _envios.FirstOrDefault(e => e.Id == idEnvio);
                if (envio == null) { mensajeError = "Envío no encontrado."; return false; }

                if (estadoNuevo == EstadoEnvio.CANCELADO)
                {
                    if (envio.Estado == EstadoEnvio.ENTREGADO)
                    {
                        mensajeError = "Regala de Negocio: No se puede cancelar un envío que ya ha sido ENTREGADO.";
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(motivo) || motivo.Length < 5)
                    {
                        mensajeError = "La cancelación requiere un motivo obligatorio de mínimo 5 caracteres de longitud.";
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(motivo) || motivo.Trim().Length < 5)
                    {
                        mensajeError = "Regla de Negocio: La cancelación exige un motivo obligatorio con un mínimo de 5 caracteres.";
                        return false;
                    }
                    envio.IdConductorAsignado = null;
                    envio.AsignadoEl = null;
                }

                if (envio.Estado == EstadoEnvio.ENTREGADO && estadoNuevo != EstadoEnvio.ENTREGADO)
                {
                    mensajeError = "No se permiten cambios operativos posteriores al estado de cierre ENTREGADO.";
                    return false;
                }

                envio.Historial.Add(new HistorialEstado
                {
                    EstadoAnterior = envio.Estado,
                    EstadoNuevo = estadoNuevo,
                    IdUsuarioCambio = idUsuario,
                    Motivo = motivo
                });

                envio.Estado = estadoNuevo;
                if (estadoNuevo == EstadoEnvio.ENTREGADO) envio.EntregadoEl = DateTime.UtcNow;
            }
            catch (Exception)
            {
                throw;
            }
            return true;
        }

        public List<Envio> ObtenerEnviosAtrasados(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                return _envios.Where(e => e.CreadoEl >= fechaInicio && e.CreadoEl <= fechaFin && e.Estado != EstadoEnvio.ENTREGADO).Where(e =>
                {
                    int limiteDiasSla = e.TipoServicio switch
                    {
                        TipoServicio.Estandar => 5,
                        TipoServicio.Express => 2,
                        TipoServicio.MismoDia => 0,
                        _ => 0
                    };

                    int diasTranscurridos = CalculadoraDiasHabiles.ObtenerDiasHabilesTranscurridos(e.CreadoEl, DateTime.UtcNow);
                    return diasTranscurridos > limiteDiasSla;
                }).ToList();
            }
            catch (Exception)
            {
                throw;
            }     
        }

        public object ObtenerMetricasConductor(string idConductor)
        {
            object reporte;
            try
            {
                var enviosDelConductor = _envios.Where(e => e.IdConductorAsignado == idConductor).ToList();
                if (!enviosDelConductor.Any()) return new { mensaje = "El conductor no cuenta con registros históricos cargados." };

                var entregados = enviosDelConductor.Where(e => e.Estado == EstadoEnvio.ENTREGADO).ToList();

                double promedioTiempoEntrega = entregados.Any()
                    ? entregados.Average(e => (e.EntregadoEl!.Value - e.AsignadoEl!.Value).TotalDays)
                    : 0.0;

                int entregasDentroDelSla = entregados.Count(e =>
                {
                    int limiteDiasSla = e.TipoServicio switch { TipoServicio.Estandar => 5, TipoServicio.Express => 2, TipoServicio.MismoDia => 0, _ => 0 };
                    return CalculadoraDiasHabiles.ObtenerDiasHabilesTranscurridos(e.CreadoEl, e.EntregadoEl!.Value) <= limiteDiasSla;
                });

                double porcentajeCumplimientoSla = entregados.Any() ? ((double)entregasDentroDelSla / entregados.Count) * 100 : 0.0;

                reporte = new
                {
                    TotalAsignados = enviosDelConductor.Count,
                    DesgloseEstados = new
                    {
                        Entregados = entregados.Count,
                        Cancelados = enviosDelConductor.Count(e => e.Estado == EstadoEnvio.CANCELADO),
                        EnTransito = enviosDelConductor.Count(e => e.Estado == EstadoEnvio.EN_TRANSITO)
                    },
                    TiempoPromedioEntregaDias = Math.Round(promedioTiempoEntrega, 1),
                    PorcentajeCumplimientoSla = Math.Round(porcentajeCumplimientoSla, 1),
                    PesoTotalTransportadoKg = enviosDelConductor.Sum(e => e.PesoKg)
                };

            }
            catch (Exception)
            {
                throw;
            }
            return reporte;
        }
        public List<Envio> ObtenerTodosLosEnvios()
        {
            try
            {
                return _envios;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
    }
}
