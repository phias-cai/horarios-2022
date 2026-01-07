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
    public class EditarAmbModel : PageModel 
    {
         private readonly IRepositorio _repo;
        [BindProperty]
        public Ambiente Ambiente { get; set; }
        public EditarAmbModel(IRepositorio repo)
        {
            _repo = repo;
        }
        public void OnGet(string ambiente)
        {
            Ambiente=_repo.ConsultarAmbientexNombre(ambiente);
        }
        public async Task<IActionResult> OnPost()
        {
            Ambiente=_repo.ActualizarAmbiente(Ambiente);
            if(Ambiente==null)
            {
                return Page(); 
            }
            return RedirectToPage("/Ambiente/AdminAmb");
        }
    
    }
}
