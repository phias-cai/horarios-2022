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
    public class FormResultadoModel : PageModel
    {
        private readonly IRepositorio _repo;
          public FormResultadoModel(IRepositorio repo )
        {
            _repo = repo;
            
        }
        public List<SelectListItem> Names { get; set; } // Propiedad Programa
         
        public List<SelectListItem> NamesC { get; set; } // Propiedad Competencia
         
        public IQueryable<Competencia> ListCompetencias{get;set;}
         
        public Competencia competencia { get; set; }
        
        public Programa programa { get; set; }
         
        public Resultados resultado1 { get; set; }
         
               
        public int numero{get;set;}
        public void OnGet()
        {
            
            Names = new List<SelectListItem>();
            Names = _repo.ConsultarNombresPrograma();
            NamesC = new List<SelectListItem>();
            programa = new Programa();
            competencia = new Competencia();
            ListCompetencias=Enumerable.Empty<Competencia>().AsQueryable();

        }
        public void OnPostUno()
        {
            Names = _repo.ConsultarNombresPrograma();
            string Nombre = Request.Form["dato"];
            Console.WriteLine("este es el programa: " + Nombre);
            ViewData["Programa"]="Adicionando Resultado a: " + "\n"+Nombre;
            ListCompetencias = _repo.ConsultarNombresCompetenciasxNombrePrograma(Nombre);
            NamesC=LeerCompetencias(ListCompetencias);
        }

         public async Task<IActionResult> OnPostDos()
        {
            Names = _repo.ConsultarNombresPrograma();
            string Comp = Request.Form["Competencia"];
            Console.WriteLine("este es el programa: " + Comp);
            competencia=_repo.ConsultarCompetenciaxNombre(Comp);
            Console.WriteLine(competencia.Numero);
            numero = Int32.Parse(Request.Form["numero"]);
            return Page();

        }

        public async Task<IActionResult> OnPostTres()
        {
            Names = _repo.ConsultarNombresPrograma();
            Console.WriteLine("entra al post");
            competencia=_repo.ConsultarCompetenciaxNombre(competencia.Nombre);
            Console.WriteLine(competencia.Numero);
           string este= Request.Form["resultado0"];
          
           Console.WriteLine(este);
            if(numero!=0){
                Console.WriteLine("exito");
            }
            Console.WriteLine("cantidad " + numero);
            return Page();

        }

        

        public List<SelectListItem> LeerCompetencias(IQueryable<Competencia> datos)
        {
            List<SelectListItem> res = new List<SelectListItem>();
            foreach (var i in datos)
            {
                res.Add(new SelectListItem
                {
                    Value = i.Nombre.ToString(),
                    Text = i.Nombre
                });
            }
            return res;
        }
    }
}
