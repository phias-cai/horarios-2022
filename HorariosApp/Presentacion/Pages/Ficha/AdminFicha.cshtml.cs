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
    public class AdminFichaModel : PageModel  
    { 
        private readonly IRepositorio _repo;    
        public AdminFichaModel(IRepositorio repo) 
        {
            _repo=repo;     
        } 
        [BindProperty]  
        
         public IEnumerable<Ficha> ListaFicha{get; set;}
        public Programa programa {get; set;} 
        public void OnGet(int fichaId) 
        {
            ListaFicha=_repo.ConsultarFichas();
            _repo.EliminarFicha(fichaId);
        }
    }
}
