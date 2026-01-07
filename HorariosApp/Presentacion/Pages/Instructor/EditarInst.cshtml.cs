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
    public class EditarInstModel : PageModel
    {
    private readonly IRepositorio _repo;
        public EditarInstModel(IRepositorio repo)
        {
            _repo=repo;
        }
        [BindProperty]
        public Instructor Instructor {get;set;}
    
        public void OnGet(string instructor)
        {
            Instructor=_repo.ConsultarInstructorxNombre(instructor);
        }

        public async Task<IActionResult> OnPost()
        {
            Instructor=_repo.ActualizarInstructor(Instructor);
            if(Instructor==null){
                return Page();
            }
            return RedirectToPage("/Instructor/AdminInst");
        }
    }
}
