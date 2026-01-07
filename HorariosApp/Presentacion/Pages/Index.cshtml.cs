using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using HorariosApp.Persistencia;
using HorariosApp.Dominio;
using Microsoft.AspNetCore.Identity;

namespace Presentacion.Pages  
{
 
    public class IndexModel : PageModel
    {
        private readonly IRepositorio _repo;
        private readonly UserManager<IdentityUser> _UserManager;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger, IRepositorio repo, UserManager<IdentityUser> UserManager)
        {
            _logger = logger;
            _repo = repo;
            _UserManager = UserManager;
        }

        public async Task<IActionResult> OnGet()
        {
            Usuario temp = _repo.ConsultarUsuarioxCorreo(_UserManager.GetUserName(User));
            if(temp==null){
                return RedirectToPage("/Account/Login", new {Area="Identity"});
            }
            else if (temp.Nombres.Equals("Administrador"))
            {
                return RedirectToPage("/Vistas/IndexAdmin");
            }
            else if (temp.Nombres.Equals("Editor"))
            {
                return RedirectToPage("/Vistas/IndexAdmin");
            }else if(temp.Nombres.Equals("Aprendiz"))
            {
                return RedirectToPage("/Vistas/IndexUser"); 
            }else{
                return RedirectToPage("/Account/Login", new {Area="Identity"});
            }

        }
    }
}
