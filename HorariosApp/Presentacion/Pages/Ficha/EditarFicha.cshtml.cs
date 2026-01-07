using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HorariosApp.Dominio;
using HorariosApp.Persistencia;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace Presentacion.Pages
{
    [Authorize(Policy = "Admin")]
    public class EditarFichaModel : PageModel
    {
        private readonly IRepositorio _repo;
        [BindProperty]
        public Programa Programa{get;set;}
        [BindProperty]
        public Ficha Ficha{get;set;} 
        [BindProperty]
        public List<SelectListItem> Names {get;set;}
        public string nombrep {get;set;}
        public EditarFichaModel(IRepositorio repo)
        {
            _repo=repo;
        }
        public void OnGet(string ficha)
        {
            Ficha=_repo.ConsultarFichaxNumero(ficha);
            var j= _repo.ConsultarProgramaxFicha1(Ficha.Numero);
            foreach (var item in j)
            {
                nombrep=item.ToUpper();
            }
            Names= new List<SelectListItem>();
            Names=_repo.ConsultarNombresPrograma();
        }
        public async Task<IActionResult> OnPost()
        {
            
            string Nombre= Request.Form["Nombre"];
            
            Programa=_repo.ConsultarProgramaNombre(Nombre);
            
            Ficha.Programa=Programa;
            Ficha=_repo.ActualizarFicha(Ficha);  
            if(Ficha==null){
               return Page(); 
            }         
            return RedirectToPage("/Ficha/AdminFicha");

        }
    }
}
