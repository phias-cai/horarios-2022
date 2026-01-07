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
    public class FormInstructorModel : PageModel
    {
        private readonly IRepositorio _repo;
        public FormInstructorModel(IRepositorio repo)
        {
            _repo=repo;
        }
        [BindProperty]
        public Instructor Instructor {get;set;}
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            if(!ModelState.IsValid){
                return Page();
            }
             _repo.AdicionarInstructor(Instructor);
            return RedirectToPage();
        }
    }
}
