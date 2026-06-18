using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeldingMap.Data;

namespace WeldingMap.Analytics.Pages
{
    public class TestModel : PageModel
    {
        private readonly WeldingMapDbContext _db;

        public int TotalEventos { get; set; }

        public TestModel(WeldingMapDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            TotalEventos = _db.EventosMapa.Count();
        }
    }
}