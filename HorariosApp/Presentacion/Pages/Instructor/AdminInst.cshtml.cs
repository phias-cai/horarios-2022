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
    public class AdminInstModel : PageModel 
    {
        private readonly IRepositorio _repo;  
        public AdminInstModel(IRepositorio repo)
        {
            _repo=repo; 
        }
        [BindProperty]
        public Instructor Instructor {get;set;}
        public IEnumerable<Instructor> ListaInstructores{get; set;}
        public void OnGet(int instructorId)
        {
            ListaInstructores=_repo.ConsultarInstructores(); 
            _repo.EliminarInstructor(instructorId); 
        }
    }
}
