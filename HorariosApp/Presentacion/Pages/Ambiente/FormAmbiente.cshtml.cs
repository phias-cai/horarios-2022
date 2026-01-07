using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HorariosApp.Persistencia;
using HorariosApp.Dominio;
using Microsoft.AspNetCore.Authorization;

namespace Presentacion.Pages
{
    [Authorize(Policy = "Admin")]
    public class FormAmbienteModel : PageModel
    {
        private readonly IRepositorio _repo;
        [BindProperty]
        public Ambiente ambiente { get; set; }
        public FormAmbienteModel(IRepositorio repo)
        {
            _repo = repo;
        }
        public void OnGet()
        {

        }
        public async Task<IActionResult> OnPost()
        {
            ambiente = _repo.AdicionarAmbiente(ambiente);
            if (ambiente != null)
            {
                return RedirectToPage();
            }
            return RedirectToPage("/Error");
        }
    }
}
