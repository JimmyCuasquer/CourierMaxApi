using CouriermaxApi.Services;
using FluentAssertions;
using Xunit;

namespace CouriermaxApi.Pruebas
{
    public class CalculadoraDiasHabilesPruebas
    {
        [Fact]
        public void ObtenerDiasHabilesTranscurridos_DebeIgnorarFinesDeSemana()
        {
            DateTime fechaInicio = new DateTime(2026, 6, 19);
            DateTime fechaFin = new DateTime(2026, 6, 22);

            int diasHabiles = CalculadoraDiasHabiles.ObtenerDiasHabilesTranscurridos(fechaInicio, fechaFin);

            diasHabiles.Should().Be(1);
        }

        [Fact]
        public void ObtenerDiasHabilesTranscurridos_DebeIgnorarFestivosColombianos2026()
        {
            DateTime fechaInicio = new DateTime(2026, 7, 17);
            DateTime fechaFin = new DateTime(2026, 7, 21);

            int diasHabiles = CalculadoraDiasHabiles.ObtenerDiasHabilesTranscurridos(fechaInicio, fechaFin);
            diasHabiles.Should().Be(1);
        }
    }
}
