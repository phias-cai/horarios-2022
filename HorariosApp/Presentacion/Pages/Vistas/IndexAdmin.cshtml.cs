using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
namespace Presentacion.Pages
{
    //[Authorize(Policy = "Admin")]
    [Authorize(Policy = "Edit" )]
    public class IndexAdminModel : PageModel
    {
        public int dato{get;set;}
        public void OnGet(int datoId)
        {
            dato=datoId;
        }
    }
}
