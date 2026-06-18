
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using WeldingMap.Core.Enums;
using WeldingMap.Data;

namespace WeldingMap.Analytics.Pages.Dashboard
{
    public class SemanaModel : PageModel
    {
        private readonly WeldingMapDbContext _db;

        // MAPA
        public int SoldadurasSemana { get; set; }
        public int RechazadasSemana { get; set; }
        public int RechazosASemana { get; set; }
        public int RechazosBSemana { get; set; }

        // COLECTOR
        public int SoldadurasColectorSemana { get; set; }
        public int RechazosColectorSemana { get; set; }
        public int RechazosColectorASemana { get; set; }
        public int RechazosColectorBSemana { get; set; }

        // TUBOS
        public int SoldadurasTuboSemana { get; set; }
        public int RechazosTuboSemana { get; set; }
        public int RechazosTuboASemana { get; set; }
        public int RechazosTuboBSemana { get; set; }

        // GLOBALES
        public int SoldadurasGlobalSemana { get; set; }
        public int RechazosGlobalSemana { get; set; }
        public int RechazosGlobalASemana { get; set; }
        public int RechazosGlobalBSemana { get; set; }

        // CALIDAD
        public double CalidadMapaSemana { get; set; }
        public double CalidadColectorSemana { get; set; }
        public double CalidadTuboSemana { get; set; }
        public double CalidadGlobalSemana { get; set; }

        // GRAFICA
        public List<string> DiasSemana { get; set; } = new(); 
        public List<int> ProduccionDiaria { get; set; } = new();

        public SemanaModel(WeldingMapDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            var hoy = DateTime.Today;

            var inicioSemana = hoy.AddDays(
                -((int)hoy.DayOfWeek == 0
                    ? 6
                    : (int)hoy.DayOfWeek - 1)
            );

            // =========================
            // MAPA
            // =========================

            SoldadurasSemana = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Proceso &&
                x.TipoProceso == TipoProceso.Soldadura &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazadasSemana = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazosASemana = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.A &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazosBSemana = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.B &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            // =========================
            // COLECTOR
            // =========================

            SoldadurasColectorSemana = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Proceso &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazosColectorSemana = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazosColectorASemana = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.A &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazosColectorBSemana = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.B &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            // =========================
            // TUBOS
            // =========================

            SoldadurasTuboSemana = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.Soldadura &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazosTuboSemana = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.Soldadura &&
                x.Activo == false &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazosTuboASemana = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.RechazadoA &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            RechazosTuboBSemana = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.RechazadoB &&
                x.FechaHora.Date >= inicioSemana.Date &&
                x.FechaHora.Date <= hoy.Date);

            // =========================
            // GLOBALES
            // =========================

            SoldadurasGlobalSemana =
                SoldadurasSemana +
                SoldadurasColectorSemana +
                SoldadurasTuboSemana;

            RechazosGlobalSemana =
                RechazadasSemana +
                RechazosColectorSemana +
                RechazosTuboSemana;

            RechazosGlobalASemana =
                RechazosASemana +
                RechazosColectorASemana +
                RechazosTuboASemana;

            RechazosGlobalBSemana =
                RechazosBSemana +
                RechazosColectorBSemana +
                RechazosTuboBSemana;

            // =========================
            // CALIDAD
            // =========================

            if (SoldadurasSemana > 0)
            {
                CalidadMapaSemana =
                    ((double)(SoldadurasSemana - RechazadasSemana)
                    / SoldadurasSemana) * 100;
            }

            if (SoldadurasColectorSemana > 0)
            {
                CalidadColectorSemana =
                    ((double)(SoldadurasColectorSemana - RechazosColectorSemana)
                    / SoldadurasColectorSemana) * 100;
            }

            if (SoldadurasTuboSemana > 0)
            {
                CalidadTuboSemana =
                    ((double)(SoldadurasTuboSemana - RechazosTuboSemana)
                    / SoldadurasTuboSemana) * 100;
            }

            if (SoldadurasGlobalSemana > 0)
            {
                CalidadGlobalSemana =
                    ((double)(SoldadurasGlobalSemana - RechazosGlobalSemana)
                    / SoldadurasGlobalSemana) * 100;
            }

         
            // =========================
            // GRAFICA SEMANAL
            // =========================

            var nombresDias = new[]
            {
                "Lun",
                "Mar",
                "Mié",
                "Jue",
                "Vie",
                "Sáb",
                "Dom"
            };

            for (int i = 0; i < 7; i++)
            {
                var dia = inicioSemana.AddDays(i);

                DiasSemana.Add(nombresDias[i]);

                var totalMapa = _db.EventosMapa.Count(x =>
                    x.TipoEvento == TipoEventoMapa.Proceso &&
                    x.TipoProceso == TipoProceso.Soldadura &&
                    x.FechaHora.Date == dia.Date
                );

                var totalColector = _db.EventosColector.Count(x =>
                    x.TipoEvento == TipoEventoColector.Proceso &&
                    x.FechaHora.Date == dia.Date
                );

                var totalTubos = _db.EventosTubo.Count(x =>
                    x.TipoEvento == TipoEventoTubo.Soldadura &&
                    x.FechaHora.Date == dia.Date
                );

                ProduccionDiaria.Add(
                    totalMapa +
                    totalColector +
                    totalTubos
                );
            }


        }
    }
}
