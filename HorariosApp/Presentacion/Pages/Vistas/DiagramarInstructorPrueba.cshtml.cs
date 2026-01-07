using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HorariosApp.Dominio;
using HorariosApp.Persistencia;
using Microsoft.AspNetCore.Mvc.Rendering;

using System.IO;
using Microsoft.AspNetCore.Hosting;

using System.IO;
using System.Text;
using System.Text.RegularExpressions;


namespace HorariosApp.Presentacion
{
    public class DiagramarInstructorPruebaModel : PageModel
    {
        private readonly IRepositorio _repo;
        public DiagramarInstructorPruebaModel(IRepositorio repo)
        {
            _repo = repo;
        }
        [BindProperty]
        public List<SelectListItem> NamesI { get; set; }
        public Dato Datos { get; set; }
        public IEnumerable<Dato> ListOfDatos { get; set; }
        public Instructor instructor { get; set; }
        public Dato[,] MFicha { get; set; }//Matriz para ficha
        public void OnGet()
        {
            instructor = new Instructor();
            NamesI = new List<SelectListItem>();
            NamesI = _repo.ConsultarNombresInstructor();
            Dato Rellenar = new Dato
            { //Adicion de dato para comparar
                Competencia = " ",
                Instructor = " ",
                Ambiente = " ",
                Ficha = " ",
                Dia = " ",
                HoraInicio = new TimeSpan(0, 0, 0),
                HoraFinal = new TimeSpan(0, 0, 0)
            };

            ListOfDatos = new List<Dato>();
            MFicha = new Dato[17, 7];
            for (int i = 1; i < 17; i++)
            {

                for (int j = 1; j < 7; j++)
                {
                    MFicha[i, j] = Rellenar;
                    Console.WriteLine(j);
                }
                Console.WriteLine(i);
            }

        }

        public async Task<IActionResult> OnPostUno()
        {
            NamesI = new List<SelectListItem>();
            NamesI = _repo.ConsultarNombresInstructor();
            string Ins = Request.Form["Ambiente"];
            Console.WriteLine(Ins);
            instructor = _repo.ConsultarInstructorxNombre(Ins);
            if (instructor != null)
            {
                Dato Rellenar = new Dato
                { //Adicion de dato para comparar
                    Competencia = " ",
                    Instructor = " ",
                    Resultado = " ",
                    Ambiente = " ",
                    Ficha = " ",
                    Dia = " ",
                    HoraInicio = new TimeSpan(0, 0, 0),
                    HoraFinal = new TimeSpan(0, 0, 0)
                };

                ListOfDatos = new List<Dato>();
                MFicha = new Dato[17, 7];
                MFicha[3, 2] = Rellenar;

                ListOfDatos = _repo.ConsultarDatoxI(Ins);
                for (int i = 1; i < 17; i++)
                {

                    for (int j = 1; j < 7; j++)
                    {
                        MFicha[i, j] = Rellenar;
                        Console.WriteLine(j);
                    }
                    Console.WriteLine(i);
                }

                foreach (var x in ListOfDatos)
                {
                    var a = x.Dia;
                    Console.WriteLine(a);
                    var horas = (x.HoraFinal - x.HoraInicio).Hours;
                    var z = (x.HoraInicio.ToString());
                    Console.WriteLine(x.HoraInicio);
                    Console.WriteLine(horas);
                    switch (a)
                    {
                        case "Lunes":
                            Console.WriteLine("lunes");
                            switch (z)
                            {
                                case "07:00:00":
                                    for (int i = 1; i < 1 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "08:00:00":
                                    for (int i = 2; i < 2 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "09:00:00":
                                    for (int i = 3; i < 3 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "10:00:00":
                                    for (int i = 4; i < 4 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "11:00:00":
                                    for (int i = 5; i < 5 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "12:00:00":
                                    for (int i = 6; i < 6 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "13:00:00":
                                    for (int i = 7; i < 7 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "14:00:00":
                                    for (int i = 8; i < 8 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "15:00:00":
                                    for (int i = 9; i < 9 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "16:00:00":
                                    for (int i = 10; i < 10 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "17:00:00":
                                    for (int i = 11; i < 11 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "18:00:00":
                                    for (int i = 12; i < 12 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "19:00:00":
                                    for (int i = 13; i < 13 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "20:00:00":
                                    for (int i = 14; i < 14 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "21:00:00":
                                    for (int i = 15; i < 15 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;
                                case "22:00:00":
                                    for (int i = 16; i < 16 + horas; i++)
                                    {
                                        MFicha[i, 1] = x;
                                    }
                                    break;

                                default:
                                    break;
                            }
                            break;
                        case "Martes":
                            Console.WriteLine("Martes");
                            switch (z)
                            {
                                case "07:00:00":
                                    for (int i = 1; i < 1 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "08:00:00":
                                    for (int i = 2; i < 2 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "09:00:00":
                                    for (int i = 3; i < 3 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "10:00:00":
                                    for (int i = 4; i < 4 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "11:00:00":
                                    for (int i = 5; i < 5 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "12:00:00":
                                    for (int i = 6; i < 6 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "13:00:00":
                                    for (int i = 7; i < 7 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "14:00:00":
                                    for (int i = 8; i < 8 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "15:00:00":
                                    for (int i = 9; i < 9 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "16:00:00":
                                    for (int i = 10; i < 10 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "17:00:00":
                                    for (int i = 11; i < 11 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "18:00:00":
                                    for (int i = 12; i < 12 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "19:00:00":
                                    for (int i = 13; i < 13 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "20:00:00":
                                    for (int i = 14; i < 14 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "21:00:00":
                                    for (int i = 15; i < 15 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;
                                case "22:00:00":
                                    for (int i = 16; i < 16 + horas; i++)
                                    {
                                        MFicha[i, 2] = x;
                                    }
                                    break;

                                default:
                                    break;
                            }
                            break;
                        case "Miercoles":
                            Console.WriteLine("Miercoles");
                            switch (z)
                            {
                                case "07:00:00":
                                    for (int i = 1; i < 1 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "08:00:00":
                                    for (int i = 2; i < 2 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "09:00:00":
                                    for (int i = 3; i < 3 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "10:00:00":
                                    for (int i = 4; i < 4 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "11:00:00":
                                    for (int i = 5; i < 5 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "12:00:00":
                                    for (int i = 6; i < 6 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "13:00:00":
                                    for (int i = 7; i < 7 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "14:00:00":
                                    for (int i = 8; i < 8 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "15:00:00":
                                    for (int i = 9; i < 9 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "16:00:00":
                                    for (int i = 10; i < 10 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "17:00:00":
                                    for (int i = 11; i < 11 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "18:00:00":
                                    for (int i = 12; i < 12 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "19:00:00":
                                    for (int i = 13; i < 13 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "20:00:00":
                                    for (int i = 14; i < 14 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "21:00:00":
                                    for (int i = 15; i < 15 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;
                                case "22:00:00":
                                    for (int i = 16; i < 16 + horas; i++)
                                    {
                                        MFicha[i, 3] = x;
                                    }
                                    break;

                                default:
                                    break;
                            }
                            break;
                        case "Jueves":
                            Console.WriteLine("Jueves");
                            switch (z)
                            {
                                case "07:00:00":
                                    for (int i = 1; i < 1 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "08:00:00":
                                    for (int i = 2; i < 2 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "09:00:00":
                                    for (int i = 3; i < 3 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "10:00:00":
                                    for (int i = 4; i < 4 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "11:00:00":
                                    for (int i = 5; i < 5 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "12:00:00":
                                    for (int i = 6; i < 6 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "13:00:00":
                                    for (int i = 7; i < 7 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "14:00:00":
                                    for (int i = 8; i < 8 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "15:00:00":
                                    for (int i = 9; i < 9 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "16:00:00":
                                    for (int i = 10; i < 10 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "17:00:00":
                                    for (int i = 11; i < 11 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "18:00:00":
                                    for (int i = 12; i < 12 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "19:00:00":
                                    for (int i = 13; i < 13 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "20:00:00":
                                    for (int i = 14; i < 14 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "21:00:00":
                                    for (int i = 15; i < 15 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;
                                case "22:00:00":
                                    for (int i = 16; i < 16 + horas; i++)
                                    {
                                        MFicha[i, 4] = x;
                                    }
                                    break;

                                default:
                                    break;
                            }
                            break;
                        case "Viernes":
                            Console.WriteLine("Viernes");
                            switch (z)
                            {
                                case "07:00:00":
                                    for (int i = 1; i < 1 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "08:00:00":
                                    for (int i = 2; i < 2 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "09:00:00":
                                    for (int i = 3; i < 3 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "10:00:00":
                                    for (int i = 4; i < 4 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "11:00:00":
                                    for (int i = 5; i < 5 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "12:00:00":
                                    for (int i = 6; i < 6 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "13:00:00":
                                    for (int i = 7; i < 7 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "14:00:00":
                                    for (int i = 8; i < 8 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "15:00:00":
                                    for (int i = 9; i < 9 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "16:00:00":
                                    for (int i = 10; i < 10 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "17:00:00":
                                    for (int i = 11; i < 11 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "18:00:00":
                                    for (int i = 12; i < 12 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "19:00:00":
                                    for (int i = 13; i < 13 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "20:00:00":
                                    for (int i = 14; i < 14 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "21:00:00":
                                    for (int i = 15; i < 15 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;
                                case "22:00:00":
                                    for (int i = 16; i < 16 + horas; i++)
                                    {
                                        MFicha[i, 5] = x;
                                    }
                                    break;

                                default:
                                    break;
                            }
                            break;
                        case "Sabado":
                            Console.WriteLine("Sabado");
                            switch (z)
                            {
                                case "07:00:00":
                                    for (int i = 1; i < 1 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "08:00:00":
                                    for (int i = 2; i < 2 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "09:00:00":
                                    for (int i = 3; i < 3 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "10:00:00":
                                    for (int i = 4; i < 4 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "11:00:00":
                                    for (int i = 5; i < 5 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "12:00:00":
                                    for (int i = 6; i < 6 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "13:00:00":
                                    for (int i = 7; i < 7 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "14:00:00":
                                    for (int i = 8; i < 8 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "15:00:00":
                                    for (int i = 9; i < 9 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "16:00:00":
                                    for (int i = 10; i < 10 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "17:00:00":
                                    for (int i = 11; i < 11 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "18:00:00":
                                    for (int i = 12; i < 12 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "19:00:00":
                                    for (int i = 13; i < 13 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "20:00:00":
                                    for (int i = 14; i < 14 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "21:00:00":
                                    for (int i = 15; i < 15 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;
                                case "22:00:00":
                                    for (int i = 16; i < 16 + horas; i++)
                                    {
                                        MFicha[i, 6] = x;
                                    }
                                    break;

                                default:
                                    break;
                            }
                            break;

                        default:
                            Console.WriteLine("ya salio del semana");
                            break;
                    }

                }
                return Page();
            }

            return RedirectToPage("/Error");
        }

        public async Task<IActionResult> OnPostDos()
        {

            Console.WriteLine("funciona");
            /*//Getting Index view page as HTML
            ViewEngineResult viewResult = ViewEngines.Engines.FindView(ControllerContext, "../Vistas/DiagramarInstructorPrueba", "");
            string html = GetHtmlFromView(ControllerContext, viewResult, "Index", "");
            string baseUrl = string.Empty;

            //Convert the HTML string to PDF document 
            HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter();

            //Convert HTML string to PDF
            PdfDocument document = htmlConverter.Convert(html, baseUrl);

            MemoryStream stream = new MemoryStream();

            //Save and close the PDF document 
            document.Save(stream);
            document.Close(true);

            return File(stream.ToArray(), "application/pdf", "ViewAsPdf.pdf");*/
            return RedirectToPage("/Vistas/IndexAdmin"); 
        }
    }
}
