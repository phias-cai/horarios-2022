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
    public class AgregarModel : PageModel
    {
        private readonly IRepositorio _repo;
        public AgregarModel(IRepositorio repo)
        {
            _repo = repo;

        }
        public int numero { get; set; }
        [BindProperty]
        public Competencia competencia { get; set; }
        public List<Resultados> listResultados { get; set; }
        public Resultados resultados { get; set; }


        public void OnGet(int competenciaId)
        {
            this.competencia = _repo.ConsultarCompetencia(competenciaId);
        }

        public async Task<IActionResult> OnPostUno(int competenciaId)
        {
            listResultados = new List<Resultados>();
            numero = Int32.Parse(Request.Form["cantidad"]);
            Console.WriteLine(numero);
            competencia = _repo.ConsultarCompetencia(competenciaId);
            if (competencia != null)
            {
                Console.WriteLine(competencia.Numero);
            }
            return Page();

            // return RedirectToPage("/Resultados/Agregar","Competencia",new{competenciaId=competencia.Id});

        }
        public async Task<IActionResult> OnPostDos(int competenciaId)
        {
            competencia = _repo.ConsultarCompetencia(competenciaId);
            var x = 0;
            var z = "u";
            while (z != null)
            {
                Console.WriteLine(x);
                z = Request.Form["resultado" + x];
                if (z != null)
                {
                    Console.WriteLine(z);

                    var resultado = new Resultados
                    {
                        NombreR = z
                    };

                    resultado = _repo.AdicionarResultados(resultado);
                    if (competencia != null)
                    {
                        Console.WriteLine(competencia.Numero);
                        if (competencia.Resultados == null)
                        {
                            competencia.Resultados = new List<Resultados>();
                            competencia.Resultados.Add(resultado);
                        }
                        else
                        {
                            competencia.Resultados.Add(resultado);
                        }
                        _repo.ActualizarCompetencia(competencia);
                    }

                    else
                    {
                        return RedirectToPage("/Error");
                    }

                    x = x + 1;
                }
            }


            ViewData["Exitoso"]="&#9989; REGISTRO EXITOSO !!!";

            return Page();

        }
    }
}
