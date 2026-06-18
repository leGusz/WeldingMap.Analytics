using Microsoft.AspNetCore.Mvc.RazorPages;
using WeldingMap.Core.Enums;
using WeldingMap.Data;

namespace WeldingMap.Analytics.Pages.Dashboard
{
    public class HoyModel : PageModel
    {
        private readonly WeldingMapDbContext _db;

        // MAPA
        public int SoldadurasHoy { get; set; }
        public int RechazadasHoy { get; set; }
        public int RechazosAHoy { get; set; }
        public int RechazosBHoy { get; set; }

        // COLECTOR
        public int SoldadurasColectorHoy { get; set; }
        public int RechazosColectorHoy { get; set; }
        public int RechazosColectorAHoy { get; set; }
        public int RechazosColectorBHoy { get; set; }

        // TUBOS
        public int SoldadurasTuboHoy { get; set; }
        public int RechazosTuboHoy { get; set; }
        public int RechazosTuboAHoy { get; set; }
        public int RechazosTuboBHoy { get; set; }

        // GLOBALES
        public int SoldadurasGlobalHoy { get; set; }
        public int RechazosGlobalHoy { get; set; }
        public int RechazosGlobalAHoy { get; set; }
        public int RechazosGlobalBHoy { get; set; }

        // CALIDAD
        public double CalidadMapaHoy { get; set; }
        public double CalidadColectorHoy { get; set; }
        public double CalidadTuboHoy { get; set; }
        public double CalidadGlobalHoy { get; set; }

        // GRAFICA

        public List<string> Horas { get; set; } = new();

        public List<int> ProduccionHora { get; set; } = new();

        public HoyModel(WeldingMapDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            var hoy = DateTime.Today;

            // =========================
            // COLECTOR
            // =========================

            SoldadurasColectorHoy = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Proceso &&
                x.FechaHora.Date == hoy);

            RechazosColectorHoy = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date == hoy);

            RechazosColectorAHoy = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.A &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date == hoy);

            RechazosColectorBHoy = _db.EventosColector.Count(x =>
                x.TipoEvento == TipoEventoColector.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.B &&
                x.Resultado == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date == hoy);

            // =========================
            // TUBOS
            // =========================

            SoldadurasTuboHoy = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.Soldadura &&
                x.FechaHora.Date == hoy);

            RechazosTuboHoy = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.Soldadura &&
                x.Activo == false &&
                x.FechaHora.Date == hoy);

            RechazosTuboAHoy = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.RechazadoA &&
                x.FechaHora.Date == hoy);

            RechazosTuboBHoy = _db.EventosTubo.Count(x =>
                x.TipoEvento == TipoEventoTubo.RechazadoB &&
                x.FechaHora.Date == hoy);

            // =========================
            // MAPA
            // =========================

            SoldadurasHoy = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Proceso &&
                x.TipoProceso == TipoProceso.Soldadura &&
                x.FechaHora.Date == hoy);

            RechazadasHoy = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date == hoy);

            RechazosAHoy = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.A &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date == hoy);

            RechazosBHoy = _db.EventosMapa.Count(x =>
                x.TipoEvento == TipoEventoMapa.Inspeccion &&
                x.TipoInspeccion == TipoInspeccion.B &&
                x.ResultadoInspeccion == ResultadoInspeccion.Rechazado &&
                x.FechaHora.Date == hoy);

            // =========================
            // GLOBALES
            // =========================

            SoldadurasGlobalHoy =
                SoldadurasHoy +
                SoldadurasColectorHoy +
                SoldadurasTuboHoy;

            RechazosGlobalHoy =
                RechazadasHoy +
                RechazosColectorHoy +
                RechazosTuboHoy;

            RechazosGlobalAHoy =
                RechazosAHoy +
                RechazosColectorAHoy +
                RechazosTuboAHoy;

            RechazosGlobalBHoy =
                RechazosBHoy +
                RechazosColectorBHoy +
                RechazosTuboBHoy;

            // =========================
            // CALIDAD
            // =========================

            if (SoldadurasHoy > 0)
            {
                CalidadMapaHoy =
                    ((double)(SoldadurasHoy - RechazadasHoy)
                    / SoldadurasHoy) * 100;
            }

            if (SoldadurasColectorHoy > 0)
            {
                CalidadColectorHoy =
                    ((double)(SoldadurasColectorHoy - RechazosColectorHoy)
                    / SoldadurasColectorHoy) * 100;
            }

            if (SoldadurasTuboHoy > 0)
            {
                CalidadTuboHoy =
                    ((double)(SoldadurasTuboHoy - RechazosTuboHoy)
                    / SoldadurasTuboHoy) * 100;
            }

            if (SoldadurasGlobalHoy > 0)
            {
                CalidadGlobalHoy =
                    ((double)(SoldadurasGlobalHoy - RechazosGlobalHoy)
                    / SoldadurasGlobalHoy) * 100;
            }

            // =========================
            // GRAFICA POR HORA
            // =========================

            for (int hora = 0; hora <= DateTime.Now.Hour; hora++)
            {
                Horas.Add($"{hora:00}:00");

                var inicioHora = hoy.AddHours(hora);
                var finHora = inicioHora.AddHours(1);

                var totalMapa = _db.EventosMapa.Count(x =>
                    x.TipoEvento == TipoEventoMapa.Proceso &&
                    x.TipoProceso == TipoProceso.Soldadura &&
                    x.FechaHora >= inicioHora &&
                    x.FechaHora < finHora
                );

                var totalColector = _db.EventosColector.Count(x =>
                    x.TipoEvento == TipoEventoColector.Proceso &&
                    x.FechaHora >= inicioHora &&
                    x.FechaHora < finHora
                );

                var totalTubos = _db.EventosTubo.Count(x =>
                    x.TipoEvento == TipoEventoTubo.Soldadura &&
                    x.FechaHora >= inicioHora &&
                    x.FechaHora < finHora
                );

                ProduccionHora.Add(
                    totalMapa +
                    totalColector +
                    totalTubos
                );
            }
        }
    }
}