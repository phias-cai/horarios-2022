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
    public class AdminResulModel : PageModel
    {
        private readonly IRepositorio _repo;
          public AdminResulModel(IRepositorio repo )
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
            programa = new Programa();
            Names = _repo.ConsultarNombresPrograma();
            string Nombre = Request.Form["dato"];
            programa.Nombre=Nombre;
            Console.WriteLine("este es el programa: " + Nombre);
            ViewData["Programa"]="Adicionando Resultado a: " + "\n"+Nombre;
            ListCompetencias = _repo.ConsultarNombresCompetenciasxNombrePrograma(Nombre);
            NamesC=LeerCompetencias(ListCompetencias); 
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
