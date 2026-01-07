using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using HorariosApp.Persistencia;
using HorariosApp.Dominio;
using Microsoft.AspNetCore.Authorization;

namespace Presentacion.Pages
{
    [Authorize(Policy = "Admin")]
    public class EditarCompModel : PageModel
    {
        private readonly IRepositorio _repo;
        [BindProperty]
        public List<SelectListItem> Names { get; set; }
        [BindProperty]
        public Competencia competencia { get; set; }
        [BindProperty]
        public Programa programa { get; set; }
        public string Nombre { get; set; }
        public EditarCompModel(IRepositorio repo)
        {
            _repo = repo;
        }
        public void OnGet(string nombre, int competenciaId)
        {
            Nombre = nombre;
            Names = new List<SelectListItem>();
            Names = _repo.ConsultarNombresPrograma();
            programa = new Programa();
            competencia = new Competencia();
            competencia= _repo.ConsultarCompetencia(competenciaId);
            competencia.Nombre=competencia.Nombre.ToUpper();
        }
        public async Task<IActionResult> OnPost()

        {
            competencia=_repo.ActualizarCompetencia(competencia);
            if (competencia==null)
            {
                return Page();
            }

            return RedirectToPage("/Competencia/AdminComp");

        }
    }
}

