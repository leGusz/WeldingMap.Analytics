using Microsoft.AspNetCore.Mvc.RazorPages;
using WeldingMap.Core.Entities;
using WeldingMap.Core.Enums;
using WeldingMap.Data;

namespace WeldingMap.Analytics.Pages.Dashboard
{
    public class ProduccionModel : PageModel
    {
        private readonly WeldingMapDbContext _db;


        //mapa
        public int SoldadurasHoy { get; set; }
        public int RechazadasHoy { get; set; }
        public int RechazosAHoy { get; set; }
        public int RechazosBHoy { get; set; }


        public int SoldadurasSemana { get; set; }
        public int RechazadasSemana { get; set; }
        public int RechazosASemana { get; set; }
        public int RechazosBSemana { get; set; }
 

        public int SoldadurasMes { get; set; }
        public int RechazadasMes { get; set; }
        public int RechazosAMes { get; set; }
        public int RechazosBMes { get; set; }

        public List<string> Semanas { get; set; } = new();

        public List<int> ProduccionSemanal { get; set; } = new();

        //colector

        //soldaduras colector propiedades
        public int SoldadurasColectorHoy { get; set; }
        public int SoldadurasColectorSemana { get; set; }
        public int SoldadurasColectorMes { get; set; }
        //rechazos colector
        public int RechazosColectorHoy { get; set; }
        public int RechazosColectorAHoy { get; set; }
        public int RechazosColectorBHoy { get; set; }

        public int RechazosColectorSemana { get; set; }
        public int RechazosColectorASemana { get; set; }
        public int RechazosColectorBSemana { get; set; }

        public int RechazosColectorMes { get; set; }
        public int RechazosColectorAMes { get; set; }
        public int RechazosColectorBMes { get; set; }

        // TUBOS

        public int SoldadurasTuboHoy { get; set; }
        public int RechazosTuboHoy { get; set; }
        public int RechazosTuboAHoy { get; set; }
        public int RechazosTuboBHoy { get; set; }

        public int SoldadurasTuboSemana { get; set; }
        public int RechazosTuboSemana { get; set; }
        public int RechazosTuboASemana { get; set; }
        public int RechazosTuboBSemana { get; set; }

        public int SoldadurasTuboMes { get; set; }
        public int RechazosTuboMes { get; set; }
        public int RechazosTuboAMes { get; set; }
        public int RechazosTuboBMes { get; set; }

        // Globales

        public int SoldadurasGlobalHoy { get; set; }
        public int RechazosGlobalHoy { get; set; }
        public int RechazosGlobalAHoy { get; set; }
        public int RechazosGlobalBHoy { get; set; }

        public int SoldadurasGlobalSemana { get; set; }
        public int RechazosGlobalSemana { get; set; }
        public int RechazosGlobalASemana { get; set; }
        public int RechazosGlobalBSemana { get; set; }

        public int SoldadurasGlobalMes { get; set; }
        public int RechazosGlobalMes { get; set; }
        public int RechazosGlobalAMes { get; set; }
        public int RechazosGlobalBMes { get; set; }

        // MAPA
        public double CalidadMapaHoy { get; set; }
        public double CalidadMapaSemana { get; set; }
        public double CalidadMapaMes { get; set; }

        // COLECTOR
        public double CalidadColectorHoy { get; set; }
        public double CalidadColectorSemana { get; set; }
        public double CalidadColectorMes { get; set; }

        // TUBOS
        public double CalidadTuboHoy { get; set; }
        public double CalidadTuboSemana { get; set; }
        public double CalidadTuboMes { get; set; }

        // GLOBAL
        public double CalidadGlobalHoy { get; set; }
        public double CalidadGlobalSemana { get; set; }
        public double CalidadGlobalMes { get; set; }


        public ProduccionModel(WeldingMapDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            var hoy = DateTime.Today;

            var inicioSemana = hoy.AddDays(-6);

            var inicioMes = new DateTime(
                hoy.Year,
                hoy.Month,
                1);

            // COLECTOR HOY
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

            // TUBOS HOY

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

            //Soldaduras dia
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

            // GLOBAL HOY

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


            //total Soldaduras dia
            if (SoldadurasHoy > 0)
            {
                // CALIDAD MAPA HOY
                if (SoldadurasHoy > 0)
                {
                    CalidadMapaHoy =
                        ((double)(SoldadurasHoy - RechazadasHoy)
                        / SoldadurasHoy) * 100;
                }

                // CALIDAD COLECTOR HOY
                if (SoldadurasColectorHoy > 0)
                {
                    CalidadColectorHoy =
                        ((double)(SoldadurasColectorHoy - RechazosColectorHoy)
                        / SoldadurasColectorHoy) * 100;
                }

                // CALIDAD TUBOS HOY
                if (SoldadurasTuboHoy > 0)
                {
                    CalidadTuboHoy =
                        ((double)(SoldadurasTuboHoy - RechazosTuboHoy)
                        / SoldadurasTuboHoy) * 100;
                }

                // CALIDAD GLOBAL HOY
                if (SoldadurasGlobalHoy > 0)
                {
                    CalidadGlobalHoy =
                        ((double)(SoldadurasGlobalHoy - RechazosGlobalHoy)
                        / SoldadurasGlobalHoy) * 100;
                }
            }
            //Soldaduras semana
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

            // COLECTOR SEMANA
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

            // TUBOS SEMANA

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

            // GLOBAL SEMANA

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

            if (SoldadurasSemana > 0)
            {
                // CALIDAD MAPA SEMANA
                if (SoldadurasSemana > 0)
                {
                    CalidadMapaSemana =
                        ((double)(SoldadurasSemana - RechazadasSemana)
                        / SoldadurasSemana) * 100;
                }

                // CALIDAD COLECTOR SEMANA
                if (SoldadurasColectorSemana > 0)
                {
                    CalidadColectorSemana =
                        ((double)(SoldadurasColectorSemana - RechazosColectorSemana)
                        / SoldadurasColectorSemana) * 100;
                }

                // CALIDAD TUBOS SEMANA
                if (SoldadurasTuboSemana > 0)
                {
                    CalidadTuboSemana =
                        ((double)(SoldadurasTuboSemana - RechazosTuboSemana)
                        / SoldadurasTuboSemana) * 100;
                }

                // CALIDAD GLOBAL SEMANA
                if (SoldadurasGlobalSemana > 0)
                {
                    CalidadGlobalSemana =
                        ((double)(SoldadurasGlobalSemana - RechazosGlobalSemana)
                        / SoldadurasGlobalSemana) * 100;
                }
            }

            //soldaduras del mes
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

            // COLECTOR MES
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

            // TUBOS MES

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

            // GLOBAL MES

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


            if (SoldadurasMes > 0)
            {
                // CALIDAD MAPA MES
                if (SoldadurasMes > 0)
                {
                    CalidadMapaMes =
                        ((double)(SoldadurasMes - RechazadasMes)
                        / SoldadurasMes) * 100;
                }

                // CALIDAD COLECTOR MES
                if (SoldadurasColectorMes > 0)
                {
                    CalidadColectorMes =
                        ((double)(SoldadurasColectorMes - RechazosColectorMes)
                        / SoldadurasColectorMes) * 100;
                }

                // CALIDAD TUBOS MES
                if (SoldadurasTuboMes > 0)
                {
                    CalidadTuboMes =
                        ((double)(SoldadurasTuboMes - RechazosTuboMes)
                        / SoldadurasTuboMes) * 100;
                }

                // CALIDAD GLOBAL MES
                if (SoldadurasGlobalMes > 0)
                {
                    CalidadGlobalMes =
                        ((double)(SoldadurasGlobalMes - RechazosGlobalMes)
                        / SoldadurasGlobalMes) * 100;
                }
            }

            //Mes  apex chart
            var inicioMesActual = new DateTime(
                hoy.Year,
                hoy.Month,
                1);

            var semanas = new List<(DateTime Inicio, DateTime Fin)>();

            // Primer día del mes
            var primerDiaMes = new DateTime(
                hoy.Year,
                hoy.Month,
                1
            );

            // Último día del mes
            var ultimoDiaMes = primerDiaMes
                .AddMonths(1)
                .AddDays(-1);

            // Obtener lunes de la semana donde inicia el mes
            var inicioSemanaGrafica = primerDiaMes.AddDays(
                -((int)primerDiaMes.DayOfWeek == 0
                    ? 6
                    : (int)primerDiaMes.DayOfWeek - 1)
            );

            // Generar semanas hasta cubrir el mes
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

                var total = _db.EventosMapa.Count(x =>
                    x.TipoEvento == TipoEventoMapa.Proceso &&
                    x.TipoProceso == TipoProceso.Soldadura &&

                    x.FechaHora.Date >= semana.Inicio.Date &&
                    x.FechaHora.Date <= semana.Fin.Date &&

                    x.FechaHora.Date >= primerDiaMes.Date &&
                    x.FechaHora.Date <= ultimoDiaMes.Date
                );

                ProduccionSemanal.Add(total);
            }
        }
    }
}