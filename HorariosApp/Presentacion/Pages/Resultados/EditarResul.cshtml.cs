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
    public class EditarResulModel : PageModel
    {
        private readonly IRepositorio _repo;
        public EditarResulModel(IRepositorio repo)
        {
            _repo = repo;

        }
        public List<SelectListItem> Names { get; set; } // Propiedad Programa

        public List<SelectListItem> NamesC { get; set; } // Propiedad Competencia
        public IQueryable<Resultados> ListResultados{ get; set; }
        public Competencia competencia { get; set; }
        public Programa programa { get; set; }
        public Resultados resultado { get; set; }
        public string Nombrep { get; set; }
        public string Nombrec { get; set; }
        public int numero { get; set; }  
        List<Resultados> x { get; set; }
        public void OnGet(string nombreP,string nombreC, string nombreR)
        {
            competencia=new Competencia();
            Nombrec=nombreC;
            Nombrep=nombreP; 
            resultado=new Resultados();  
            resultado=_repo.ConsultarResultadosxNombre(nombreR);
            x= new List<Resultados> ();
        }
        public async Task<IActionResult> OnPost(string nombreC,string nombreR,string nombreP)

        {
            resultado=_repo.ConsultarResultadosxNombre(nombreR);
            competencia=_repo.ConsultarCompetenciaxNombre(nombreC);
            Console.WriteLine(competencia.Nombre);
            x=competencia.Resultados;
            Console.WriteLine(resultado.Id);
            var y=x.FindIndex(r=>r.Id==resultado.Id);
            Console.WriteLine(y);
            
            string Nombre = Request.Form["dato"];
            resultado.NombreR=Nombre;
            Console.WriteLine(resultado.NombreR);
            x[y]=resultado;
            competencia.Resultados=x;
            competencia=_repo.ActualizarCompetencia(competencia);
            if (competencia==null)
            {
                return Page();
            }

            return RedirectToPage("/Resultados/AdminResul2", new{ nombrec=nombreC, nombrep=nombreP});

        }
    } 
} 
