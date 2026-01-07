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
    public class AdminProgModel : PageModel
    { 
       private readonly IRepositorio _repo;  
        public AdminProgModel(IRepositorio repo)
        {
            _repo=repo;  
        }
        [BindProperty]
        
        public IEnumerable<Programa> ListaPrograma{get; set;}
        public void OnGet(int programaId)
        { 
            ListaPrograma=_repo.ConsultarProgramas(); 
            _repo.EliminarPrograma(programaId); 
        }
    } 
}
