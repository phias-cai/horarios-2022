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
    public class AdminAmbModel : PageModel
    {
        private readonly IRepositorio _repo;  
        public AdminAmbModel(IRepositorio repo)
        {
            _repo=repo;  
        }
        [BindProperty]
        
        public IEnumerable<Ambiente> ListaAmbientes{get; set;}

        public void OnGet(int ambienteId)
        {
            ListaAmbientes=_repo.ConsultarAmbientes();
            _repo.EliminarAmbiente(ambienteId);
        }
    }
}
