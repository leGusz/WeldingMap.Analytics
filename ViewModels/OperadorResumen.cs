namespace WeldingMap.Analytics.ViewModels
{
    public class OperadorResumen
    {
        public int Puntos { get; set; }
        public string Nomina { get; set; } = "";
        public string Nombre { get; set; } = "";

        public int Soldaduras { get; set; }

        public int Rechazos { get; set; }

        public int Defectos { get; set; }

        public int Fugas { get; set; }

        public int RechazosTubo { get; set; }

        public double Calidad =>
            Soldaduras == 0
                ? 0
                : ((double)(Soldaduras - Rechazos) / Soldaduras) * 100;
    }
}
