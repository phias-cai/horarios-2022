
//style="background-color: #fc7323;"   
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HorariosApp.Dominio;
using HorariosApp.Persistencia;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
namespace Presentacion.Pages
{
    [Authorize(Policy = "Admin")]
    [Authorize(Policy = "Edit")]
    public class FormClaseModel : PageModel
    {
        private readonly IRepositorio _repo;
        public FormClaseModel(IRepositorio repo)
        {
            _repo = repo;
        }
        //------//
        [BindProperty]
        public Ficha ficha { get; set; }
        [BindProperty]
        public List<SelectListItem> NamesF { get; set; }
        [BindProperty]
        public List<SelectListItem> NamesI { get; set; }
        [BindProperty]
        public List<SelectListItem> NamesC { get; set; }
        [BindProperty]
        public List<SelectListItem> NamesA { get; set; }
        [BindProperty]
        public Instructor instructor { get; set; }
        [BindProperty]
        public Programa programa { get; set; }
        [BindProperty]
        public Competencia competencia { get; set; }
        [BindProperty]
        public Clase clase { get; set; }
        [BindProperty]
        public List<Clase> Clases { get; set; }
        [BindProperty]
        public Ambiente ambiente { get; set; }

        public List<string> Temp { get; set; }
        public string Temp1 { get; set; }
        //--------PROPIEDADES PRA VALIDAR FORMULARIO-------->
        public Dato Datos { get; set; }
        public IEnumerable<Dato> ListOfDatosFicha { get; set; }
        public Dato[,] MFicha { get; set; }
        public IEnumerable<Dato> ListOfDatosInstructor { get; set; }
        public IEnumerable<Dato> ListOfDatosAmbiente { get; set; }
        public void OnGet()
        {
            ficha = _repo.ConsultarFicha(2);
            NamesF = new List<SelectListItem>();
            NamesF = _repo.ConsultarNombresFicha();
            //aux= Enumerable.Empty<Competencia>().AsQueryable();
            NamesI = new List<SelectListItem>();
            NamesI = _repo.ConsultarNombresInstructor();
            instructor = new Instructor();
            NamesC = new List<SelectListItem>();
            NamesA = new List<SelectListItem>();
            Clases = new List<Clase>();
 
 
        }

        public async Task<IActionResult> OnPostUno()
        {
            NamesI = _repo.ConsultarNombresInstructor();
            NamesF = _repo.ConsultarNombresFicha();
            string Numero = Request.Form["Ficha"];
            ficha.Numero = Numero;
            Console.WriteLine("este es el NOmbre: " + Numero);
            Temp = _repo.ConsultarProgramaxFicha1(Numero);
            Temp1 = Temp[0];
            Console.WriteLine("este es el Programa: " + Temp1);
            programa.Nombre = Temp1;
            programa = _repo.ConsultarProgramaNombre(Temp1);
            var aux = _repo.ConsultarNombresCompetenciasxNombreFicha(programa.Numero);
            NamesC = LeerCompetencias(aux);
            NamesA = _repo.ConsultarNombresAmbientes();
            ficha = _repo.ConsultarFichaxPrograma(Numero);
            Console.WriteLine(ficha.Id);
            return Page();

        }

        public async Task<IActionResult> OnPostDos()
        {
            //--------construccion de los datos del formulario-------//
            string Inst = Request.Form["Instructor"];
            string Comp = Request.Form["Competencia"];
            string Amb = Request.Form["Ambiente"];
            clase.Instructor = _repo.ConsultarInstructorxNombre(Inst);
            clase.Competencia = _repo.ConsultarCompetenciaxNombre(Comp);
            clase.Ambiente = _repo.ConsultarAmbientexNombre(Amb);
            
           
            
            
            
            if (competencia != null)
            {
               
                
                return RedirectToPage("/Clases/FormClaseExtra", new{fichaId=ficha.Id,programaN=programa.Nombre,competenciaN=Comp});
            }

            Console.WriteLine("este es el Instructor: " + Inst);
            Console.WriteLine("esta es la Competencia: " + Comp);
            Console.WriteLine("esta es el ambiente: " + Amb);
            Console.WriteLine("esta es el dia: " + clase.Dia);
            Console.WriteLine("esta es el Hora Inicio: " + clase.HoraInicio);
            Console.WriteLine("esta es el Hora Final: " + clase.HoraFinal);

            return RedirectToPage("/Error");
        }

        public List<SelectListItem> LeerCompetencias(IQueryable<Competencia> datos)
        {
            List<SelectListItem> res = new List<SelectListItem>();
            foreach (var i in datos)
            {
                res.Add(new SelectListItem
                {
                    Value = i.Nombre.ToString(),
                    Text = i.Nombre
                });
            }
            return res;
        }


    }
}
