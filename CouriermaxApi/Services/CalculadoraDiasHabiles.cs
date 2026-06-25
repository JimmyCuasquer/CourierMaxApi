namespace CouriermaxApi.Services
{
    public class CalculadoraDiasHabiles
    {
        private static readonly HashSet<DateTime> Festivos2026 = new()
        {
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 26),
            new DateTime(2026, 1, 30),
            new DateTime(2026, 3, 24),
            new DateTime(2026, 5, 1),
            new DateTime(2026, 6, 1),
            new DateTime(2026, 6, 29),
            new DateTime(2026, 7, 13),
            new DateTime(2026, 7, 20),
            new DateTime(2026, 8, 17),
            new DateTime(2026, 10, 20),
            new DateTime(2026, 11, 9),
            new DateTime(2026, 12, 8),
            new DateTime(2026, 12, 25)
        };

        public static int ObtenerDiasHabilesTranscurridos(DateTime inicio, DateTime fin)
        {
            int dias = 0;
            DateTime actual;
            try
            {
                actual = inicio.Date;
                while (actual < fin.Date)
                {
                    actual = actual.AddDays(1);
                    if (actual.DayOfWeek != DayOfWeek.Saturday &&
                        actual.DayOfWeek != DayOfWeek.Sunday &&
                        !Festivos2026.Contains(actual))
                    {
                        dias++;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return dias;
        }
    }
}
