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
    public class AdminResul2Model : PageModel
    {
        private readonly IRepositorio _repo;

        public AdminResul2Model(IRepositorio repo)
        {
            _repo = repo;
        }
        public List<SelectListItem> Names { get; set; } // Propiedad Programa

        public List<SelectListItem> NamesC { get; set; } // Propiedad Competencia

        public IQueryable<Resultados> ListResultados{ get; set; }

        public Competencia competencia { get; set; }

        public Programa programa { get; set; }

        public Resultados resultado { get; set; }
        public string Nombrep {get;set;}
        public string Nombrec {get;set;}
        public int numero { get; set; } 
        public void OnGet(string nombrec, string nombrep, int resultadoId)
        {
            Names = new List<SelectListItem>();
            Names = _repo.ConsultarNombresPrograma(); 
            NamesC = new List<SelectListItem>();
            programa = new Programa(); 
            competencia = new Competencia();  
            Nombrep=nombrep;
            Nombrec=nombrec; 
            ListResultados = Enumerable.Empty<Resultados>().AsQueryable();
            ListResultados=_repo.ConsultarNombresResultadosxNombreCompetencia(nombrec);
            
            _repo.EliminarResultado(resultadoId); 
          
        }
        
        
    }
}
