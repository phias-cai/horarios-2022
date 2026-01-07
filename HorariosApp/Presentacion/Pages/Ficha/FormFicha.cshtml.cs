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
    public class FormFichaModel : PageModel
    {
        private readonly IRepositorio _repo;
        [BindProperty]
        public Programa programa{get;set;}
        [BindProperty]
        public Ficha ficha{get;set;}
        [BindProperty]
        public List<SelectListItem> Names {get;set;}
        public FormFichaModel(IRepositorio repo)
        {
            _repo=repo;
        }
        public void OnGet()
        {
            ficha=new Ficha();
            Names= new List<SelectListItem>();
            Names=_repo.ConsultarNombresPrograma();
        }
        public async Task<IActionResult> OnPost()
        {
            
            string Nombre= Request.Form["Nombre"];
            Console.WriteLine("este es el Nombre: "+ Nombre);
            programa=_repo.ConsultarProgramaNombre(Nombre);
            Console.WriteLine(programa.Id);
            ficha.Programa=programa;
            ficha=_repo.AdicionarFicha(ficha); 
            if(ficha!=null){
               return RedirectToPage(); 
            }         
            return RedirectToPage("/Error");

        }
    }
}
