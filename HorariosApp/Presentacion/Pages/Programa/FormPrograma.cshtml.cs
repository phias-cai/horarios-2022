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
    public class FormProgramaModel : PageModel 
    { 
        private readonly IRepositorio _repo;
        [BindProperty]
        public Programa programa{get;set;}
        public FormProgramaModel(IRepositorio repo)
        {
            _repo=repo;   
        }   
        public void OnGet()
        { 
        }
        public async Task<IActionResult> OnPost()
        {
            if(!ModelState.IsValid)
            {
                return Page();
            }
            programa=_repo.AdicionarPrograma(programa);
            
            return RedirectToPage();

        }
    }
}
