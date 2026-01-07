using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HorariosApp.Dominio;
using HorariosApp.Persistencia;
using Microsoft.AspNetCore.Authorization;

namespace Presentacion.Pages
{
    [Authorize(Policy = "Admin")]
    
    public class EditarProgModel : PageModel
    { 
        private readonly IRepositorio _repo;
        [BindProperty]
        public Programa Programa{get;set;}
        public EditarProgModel (IRepositorio repo)
        {
            _repo=repo;   
        }   
        public void OnGet(string programa)
        {
            Programa=_repo.ConsultarProgramaNombre(programa);
        }
        public async Task<IActionResult> OnPost()
        {
            Programa=_repo.ActualizarPrograma(Programa);
            if(Programa==null)
            {
                return Page();
            }
            return RedirectToPage("/Programa/AdminProg");
        }
    }
}
