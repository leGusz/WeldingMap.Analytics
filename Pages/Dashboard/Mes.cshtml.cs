using Microsoft.AspNetCore.Mvc.RazorPages;
using WeldingMap.Core.Enums;
using WeldingMap.Data;

namespace WeldingMap.Analytics.Pages.Dashboard
{
    public class MesModel : PageModel
    {
        private readonly WeldingMapDbContext _db;

        // MAPA
        public int SoldadurasMes { get; set; }
        public int RechazadasMes { get; set; }
        public int RechazosAMes { get; set; }
        public int RechazosBMes { get; set; }

        // COLECTOR
        public int SoldadurasColectorMes { get; set; }
        public int RechazosColectorMes { get; set; }
        public int RechazosColectorAMes { get; set; }
        public int RechazosColectorBMes { get; set; }

        // TUBOS
        public int SoldadurasTuboMes { get; set; }
        public int RechazosTuboMes { get; set; }
        public int RechazosTuboAMes { get; set; }
        public int RechazosTuboBMes { get; set; }

        // GLOBALES
        public int SoldadurasGlobalMes { get; set; }
        public int RechazosGlobalMes { get; set; }
        public int RechazosGlobalAMes { get; set; }
        public int RechazosGlobalBMes { get; set; }

        // CALIDAD
        public double CalidadMapaMes { get; set; }
        public double CalidadColectorMes { get; set; }
        public double CalidadTuboMes { get; set; }
        public double CalidadGlobalMes { get; set; }

        // GRAFICA
        public List<string> Semanas { get; set; } = new();

        public List<int> ProduccionSemanal { get; set; } = new();

        public MesModel(WeldingMapDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            var hoy = DateTime.Today;

            var inicioMes = new DateTime(
                hoy.Year,
                hoy.Month,
                1);

            // =========================
            // MAPA
            // =========================

            SoldadurasMes = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Proceso &&
                x.TipoProceso == TipoProceso.Soldadura &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazadasMes = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazosAMes = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.A &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazosBMes = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.B &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioMes.Date);

            // =========================
            // COLECTOR
            // =========================

            SoldadurasColectorMes = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Proceso &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazosColectorMes = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazosColectorAMes = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.A &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazosColectorBMes = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.B &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioMes.Date);

            // =========================
            // TUBOS
            // =========================

            SoldadurasTuboMes = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.Soldadura &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazosTuboMes = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.Soldadura &&
                x.Activo == false &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazosTuboAMes = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.RechazadoA &&
                x.FechaHora.Date >= inicioMes.Date);

            RechazosTuboBMes = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.RechazadoB &&
                x.FechaHora.Date >= inicioMes.Date);

            // =========================
            // GLOBALES
            // =========================

            SoldadurasGlobalMes =
                SoldadurasMes +
                SoldadurasColectorMes +
                SoldadurasTuboMes;

            RechazosGlobalMes =
                RechazadasMes +
                RechazosColectorMes +
                RechazosTuboMes;

            RechazosGlobalAMes =
                RechazosAMes +
                RechazosColectorAMes +
                RechazosTuboAMes;

            RechazosGlobalBMes =
                RechazosBMes +
                RechazosColectorBMes +
                RechazosTuboBMes;

            // =========================
            // CALIDAD
            // =========================

            if (SoldadurasMes > 0)
            {
                CalidadMapaMes =
                    ((double)(SoldadurasMes - RechazadasMes)
                    / SoldadurasMes) * 100;
            }

            if (SoldadurasColectorMes > 0)
            {
                CalidadColectorMes =
                    ((double)(SoldadurasColectorMes - RechazosColectorMes)
                    / SoldadurasColectorMes) * 100;
            }

            if (SoldadurasTuboMes > 0)
            {
                CalidadTuboMes =
                    ((double)(SoldadurasTuboMes - RechazosTuboMes)
                    / SoldadurasTuboMes) * 100;
            }

            if (SoldadurasGlobalMes > 0)
            {
                CalidadGlobalMes =
                    ((double)(SoldadurasGlobalMes - RechazosGlobalMes)
                    / SoldadurasGlobalMes) * 100;
            }

            // =========================
            // GRAFICA GLOBAL MENSUAL
            // =========================

            var semanas = new List<(DateTime Inicio, DateTime Fin)>();

            var primerDiaMes = new DateTime(
                hoy.Year,
                hoy.Month,
                1);

            var ultimoDiaMes = primerDiaMes
                .AddMonths(1)
                .AddDays(-1);

            var inicioSemanaGrafica = primerDiaMes.AddDays(
                -((int)primerDiaMes.DayOfWeek == 0
                    ? 6
                    : (int)primerDiaMes.DayOfWeek - 1)
            );

            while (inicioSemanaGrafica <= ultimoDiaMes)
            {
                var finSemana = inicioSemanaGrafica.AddDays(6);

                semanas.Add((inicioSemanaGrafica, finSemana));

                inicioSemanaGrafica = inicioSemanaGrafica.AddDays(7);
            }

            for (int i = 0; i < semanas.Count; i++)
            {
                var semana = semanas[i];

                Semanas.Add(
                    $"{semana.Inicio:dd MMM} - {semana.Fin:dd MMM}"
                );

                var totalMapa = _db.EventosMapa.Count(x =>
                    x.TipoEvento == TipoEventoMapa.Proceso &&
                    x.TipoProceso == TipoProceso.Soldadura &&
                    x.FechaHora.Date >= semana.Inicio.Date &&
                    x.FechaHora.Date <= semana.Fin.Date &&
                    x.FechaHora.Date >= primerDiaMes.Date &&
                    x.FechaHora.Date <= ultimoDiaMes.Date
                );

                var totalColector = _db.EventosColector.Count(x =>
                    x.TipoEvento == TipoEventoColector.Proceso &&
                    x.FechaHora.Date >= semana.Inicio.Date &&
                    x.FechaHora.Date <= semana.Fin.Date &&
                    x.FechaHora.Date >= primerDiaMes.Date &&
                    x.FechaHora.Date <= ultimoDiaMes.Date
                );

                var totalTubos = _db.EventosTubo.Count(x =>
                    x.TipoEvento == TipoEventoTubo.Soldadura &&
                    x.FechaHora.Date >= semana.Inicio.Date &&
                    x.FechaHora.Date <= semana.Fin.Date &&
                    x.FechaHora.Date >= primerDiaMes.Date &&
                    x.FechaHora.Date <= ultimoDiaMes.Date
                );

                ProduccionSemanal.Add(
                    totalMapa +
                    totalColector +
                    totalTubos
                );
            }
        }
    }
}

