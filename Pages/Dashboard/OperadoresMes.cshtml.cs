using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using WeldingMap.Analytics.ViewModels;
using WeldingMap.Core.Enums;
using WeldingMap.Data;

namespace WeldingMap.Analytics.Pages.Dashboard
{
    public class OperadoresMesModel : PageModel
    {
        private readonly WeldingMapDbContext _db;

        public List<OperadorResumen> Operadores { get; set; }
            = new();


        public OperadoresMesModel(
            WeldingMapDbContext db)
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

            var operadores = _db.Usuarios
                .Where(x =>
                    x.Rol == RolUsuario.Operador &&
                    x.Activo)
                .ToList();

            var ponderacionesMapa =
                _db.PonderacionesMapa
                .ToList();

            foreach (var operador in operadores)
            {
                var nombreUsuario = operador.NombreUsuario;

                // =========================
                // MAPA
                // =========================

                var soldadurasMapa =
                    _db.EventosMapa.Count(x =>
                        x.TipoEvento == TipoEventoMapa.Proceso &&
                        x.TipoProceso == TipoProceso.Soldadura &&
                        x.Usuario == nombreUsuario &&
                        x.FechaHora >= inicioMes);

                var rechazosMapa =
                    _db.EventosMapa.Count(x =>
                        x.TipoEvento == TipoEventoMapa.Proceso &&
                        x.TipoProceso == TipoProceso.Soldadura &&
                        x.Usuario == nombreUsuario &&
                        !x.Activo &&
                        x.FechaHora >= inicioMes);

                var defectosMapa =
                    _db.EventosMapa.Count(x =>
                        x.TipoEvento == TipoEventoMapa.Proceso &&
                        x.TipoProceso == TipoProceso.Soldadura &&
                        x.Usuario == nombreUsuario &&
                        !x.Activo &&
                        x.DefectoId != null &&
                        x.FechaHora >= inicioMes);

                var fugasMapa =
                    _db.EventosMapa.Count(x =>
                        x.TipoEvento == TipoEventoMapa.Proceso &&
                        x.TipoProceso == TipoProceso.Soldadura &&
                        x.Usuario == nombreUsuario &&
                        !x.Activo &&
                        x.PosicionFuga != null &&
                        x.FechaHora >= inicioMes);

           
                // =========================
                // COLECTOR
                // =========================

                var soldadurasColector =
                    _db.EventosColector.Count(x =>
                        x.TipoEvento == TipoEventoColector.Proceso &&
                        x.Usuario == nombreUsuario &&
                        x.FechaHora >= inicioMes);

                var rechazosColector =
                    _db.EventosColector.Count(x =>
                        x.TipoEvento == TipoEventoColector.Proceso &&
                        x.Usuario == nombreUsuario &&
                        !x.Activo &&
                        x.FechaHora >= inicioMes);

                var defectosColector =
                    _db.EventosColector.Count(x =>
                        x.TipoEvento == TipoEventoColector.Proceso &&
                        x.Usuario == nombreUsuario &&
                        !x.Activo &&
                        x.DefectoId != null &&
                        x.FechaHora >= inicioMes);

                var fugasColector =
                    _db.EventosColector.Count(x =>
                        x.TipoEvento == TipoEventoColector.Proceso &&
                        x.Usuario == nombreUsuario &&
                        !x.Activo &&
                        x.PosicionFuga != null &&
                        x.FechaHora >= inicioMes);

               
                // =========================
                // TUBOS
                // =========================

                var soldadurasTubo =
                    _db.EventosTubo.Count(x =>
                        x.TipoEvento == TipoEventoTubo.Soldadura &&
                        x.Usuario == nombreUsuario &&
                        x.FechaHora >= inicioMes);

                var rechazosTubo =
                    _db.EventosTubo.Count(x =>
                        x.TipoEvento == TipoEventoTubo.Soldadura &&
                        x.Usuario == nombreUsuario &&
                        !x.Activo &&
                        x.FechaHora >= inicioMes);

                //Puntos obtenidos
                //Score Mapa
                var eventosMapaActivos =
                    _db.EventosMapa
                    .Where(e =>
                        e.TipoEvento == TipoEventoMapa.Proceso &&
                        e.TipoProceso == TipoProceso.Soldadura &&
                        e.Usuario == nombreUsuario &&
                        e.Activo &&
                        e.FechaHora >= inicioMes)
                    .ToList();


                var puntosMapa = 0;

                foreach (var evento in eventosMapaActivos)
                {
                    var ponderacion =
                        ponderacionesMapa.FirstOrDefault(p =>
                            p.OrdenProduccionId == evento.OrdenProduccionId &&
                            p.Fila == evento.Fila &&
                            p.Columna == evento.Columna &&
                            p.Lado == evento.Lado);

                    puntosMapa += ponderacion?.Valor ?? 1;
                }

                //Score colector
                var puntosColector =
                    _db.EventosColector.Count(x =>
                        x.TipoEvento == TipoEventoColector.Proceso &&
                        x.Usuario == nombreUsuario &&
                        x.Activo &&
                        x.FechaHora >= inicioMes);

                //Score Tubos
                var puntosTubo =
                    _db.EventosTubo
                    .Where(x =>
                        x.TipoEvento == TipoEventoTubo.Soldadura &&
                        x.Usuario == nombreUsuario &&
                        x.Activo &&
                        x.FechaHora >= inicioMes)
                    .Sum(x =>
                        x.OrdenTuboItem.TuboConexion.Ponderacion);

                //Score total
                var puntosTotales =
                        puntosMapa +
                        puntosColector +
                        puntosTubo;

                //Llenar Viewmodel
                Operadores.Add(
                    new OperadorResumen
                    {
                        Puntos = puntosTotales,
                        Nomina = operador.NombreUsuario,

                        Nombre =
                            operador.NombreMostrar ??
                            operador.NombreUsuario,

                        Soldaduras = soldadurasMapa + soldadurasColector + soldadurasTubo,
                        Rechazos = rechazosMapa + rechazosColector + rechazosTubo,
                        Defectos = defectosMapa + defectosColector,
                        Fugas = fugasMapa + fugasColector,
                        RechazosTubo = rechazosTubo

                    });
            }
            Operadores = Operadores
                .OrderByDescending(x => x.Calidad)
                .ThenByDescending(x => x.Puntos)
                .ToList();
        }
    }
}
