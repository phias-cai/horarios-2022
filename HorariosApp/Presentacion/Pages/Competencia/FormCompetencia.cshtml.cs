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
    public class FormCompetenciaModel : PageModel
    {
        private readonly IRepositorio _repo;
        [BindProperty]
        public List<SelectListItem> Names {get;set;}
        [BindProperty]
        public Competencia competencia{get;set;}
        [BindProperty]
        public Programa programa{get;set;}
        public FormCompetenciaModel(IRepositorio repo)
        {
            _repo=repo;
        }
        public void OnGet()
        {
            Names= new List<SelectListItem>();
            Names=_repo.ConsultarNombresPrograma();
            programa=new Programa();
            competencia=new Competencia();
        }
        public async Task<IActionResult> OnPost()

        {
            string Nombre= Request.Form["Nombre"];
           Console.WriteLine("este es el NOmbre: "+ Nombre);
            Console.WriteLine(competencia.Nombre);
            programa=_repo.ConsultarProgramaNombre(Nombre);
            Console.WriteLine(programa.Id);
            if(programa.Competencias==null){
                
                    programa.Competencias=new List<Competencia>();
                    programa.Competencias.Add(competencia);
                }else{
                    programa.Competencias.Add(competencia);
                }
                _repo.ActualizarPrograma(programa);
                return RedirectToPage();
                
            
            return RedirectToPage("/Error");
           
        }
    }
}
