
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
    public class FormClaseExtraModel : PageModel
    {
        private readonly IRepositorio _repo;
        public FormClaseExtraModel(IRepositorio repo)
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
        public List<SelectListItem> NamesR { get; set; }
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
        public IQueryable<Resultados> ListOfResultados { get; set; }
        public Resultados resultados { get; set; }
        public void OnGet(int fichaId, string programaN, string competenciaN)
        {
            programa = new Programa();
            competencia = new Competencia();
            ficha = _repo.ConsultarFicha(fichaId);
            programa.Nombre = programaN;
            competencia.Nombre = competenciaN;

            NamesI = new List<SelectListItem>();
            NamesI = _repo.ConsultarNombresInstructor();
            instructor = new Instructor();
            NamesA = new List<SelectListItem>();
            NamesA = _repo.ConsultarNombresAmbientes();
            NamesR = new List<SelectListItem>();
            Clases = new List<Clase>();
            ListOfResultados = _repo.ConsultarNombresResultadosxNombreCompetencia(competenciaN);
            NamesR = LeerResultados(ListOfResultados);



        }

        public async Task<IActionResult> OnPostUno()
        {

            string temporal = Request.Form["numerof"];
            string temporal1 = Request.Form["Comp"];
            Console.WriteLine("esta es la ficha: " + temporal);
            Console.WriteLine("este es el Programa: " + programa.Nombre);
            Console.WriteLine("este es el comptencia: " + temporal1);
            string temp = Request.Form["Resultados"];
            resultados = _repo.ConsultarResultadosxNombre(temp);


            //--------construccion de los datos del formulario-------//
            string Inst = Request.Form["Instructor"];
            string Amb = Request.Form["Ambiente"];
            clase.Resultado = resultados;
            clase.Instructor = _repo.ConsultarInstructorxNombre(Inst);
            clase.Competencia = _repo.ConsultarCompetenciaxNombre(temporal1);
            clase.Ambiente = _repo.ConsultarAmbientexNombre(Amb);
            Console.WriteLine("este es el ambiente: " + Amb);
            //--------Validacion si los datos ya existen en la base de datos---//
            //------------------------------------------------------------//
            Dato Rellenar = new Dato
            { //Adicion de dato para comparar
                Competencia = "Nada",
                Instructor = "Nada",
                Resultado = "Nada",
                Ambiente = "Nada",
                Ficha = "Nada",
                Dia = "Nada",
                HoraInicio = new TimeSpan(0, 0, 0),
                HoraFinal = new TimeSpan(0, 0, 0)
            };
            //----llenando la matriz de datos vacios---///
            MFicha = new Dato[17, 7];
            for (int i = 1; i < 17; i++)
            {
                for (int j = 1; j < 7; j++)
                {
                    MFicha[i, j] = Rellenar;
                }
                Console.WriteLine(i);
            };
            //Obteniendo datos de la base de datos y cambiando la matriz//
            //-----------------------------------------------------------//
            //validacion para Ficha//
            ListOfDatosFicha = new List<Dato>();
            ListOfDatosFicha = _repo.ConsultarDatoxF(temporal);
            Console.WriteLine("este es el Numero de ficha: " + temporal);
            foreach (var x in ListOfDatosFicha)
            {
                var a = x.Dia;
                Console.WriteLine("En ficha este es el dia: " + a);
                var horas = (x.HoraFinal - x.HoraInicio).Hours;
                var z = (x.HoraInicio.ToString());
                Console.WriteLine("En ficha esta es la hora: " + z);
                Console.WriteLine("En ficha esta es la cantidad de horas: " + horas);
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

            Console.WriteLine(" FICHA: Este es el dia seleccionado: " + clase.Dia);
            Console.WriteLine(" FICHA: Esta es la hora seleccionada: " + clase.HoraInicio);

            for (int k = 1; k < 17; k++)
            {
                for (int l = 1; l < 7; l++)
                {
                    //OJOOOOOOOOOOOOOO revisar biennnnnn
                    var horasFicha = (clase.HoraFinal - clase.HoraInicio).Hours;
                    var d = (MFicha[k, l].Dia).ToString();
                    var cd = clase.Dia.ToString();
                    var bandera = "uno";

                    if (d.Equals(cd)) 
                    {
                        while (bandera.Equals("uno"))
                        {
                            var numeroinicio = ((clase.HoraInicio.Hours) - 6);
                            Console.WriteLine("variable inicio: " + numeroinicio);

                            for (int c = numeroinicio; c < numeroinicio + horasFicha; c++)
                            {
                                Console.WriteLine("Inicia for");
                                if (MFicha[c, l].Ficha != "Nada")
                                {
                                    bandera = "dos";
                                    Console.WriteLine("Comparacion Exitosa");
                                    break;
                                }
                                else
                                {
                                    bandera = "tres";
                                }
                            }
                        }
                        if (bandera.Equals("dos"))
                        {
                            Console.WriteLine("no");
                            ViewData["ErrorFichaHorario"] = "Ya existe programacion para Ficha: "+temporal+", este dia y hora.";
                            return Page();
                        }
                    }
                }
            }

            //validacion para Instructor//

            //----llenando la matriz de datos vacios---///
            MFicha = new Dato[17, 7];
            for (int i = 1; i < 17; i++)
            {
                for (int j = 1; j < 7; j++)
                {
                    MFicha[i, j] = Rellenar;
                }
            };

            //----llenando la matriz de datos Instructor---///
            ListOfDatosInstructor = new List<Dato>();
            ListOfDatosInstructor = _repo.ConsultarDatoxI(Inst);
            Console.WriteLine("este es el Nombre del Instructor: " + Inst);

            foreach (var x in ListOfDatosInstructor)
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


            Console.WriteLine(" INSTRUCTOR: Este es el dia seleccionado: " + clase.Dia);
            Console.WriteLine(" INSTRUCTOR: Esta es la hora seleccionada: " + clase.HoraInicio);

            for (int k = 1; k < 17; k++)
            {
                for (int l = 1; l < 7; l++)
                {
                    //OJOOOOOOOOOOOOOO revisar biennnnnn
                    var horasInstructor = (clase.HoraFinal - clase.HoraInicio).Hours;
                    var d = (MFicha[k, l].Dia).ToString();
                    var cd = clase.Dia.ToString();
                    var banderaI = "uno";

                    if (d.Equals(cd))
                    {
                        while (banderaI.Equals("uno"))
                        {
                            var numeroinicioI = ((clase.HoraInicio.Hours) - 6);
                            Console.WriteLine("variable inicio: " + numeroinicioI);

                            for (int c = numeroinicioI; c < numeroinicioI + horasInstructor; c++)
                            {
                                Console.WriteLine("Inicia for");
                                if (MFicha[c, l].Instructor != "Nada")
                                {
                                    banderaI = "dos";
                                    Console.WriteLine("Comparacion Exitosa");
                                    break;
                                }
                                else
                                {
                                    banderaI = "tres";
                                }
                            }
                        }
                        if (banderaI.Equals("dos"))
                        {
                            Console.WriteLine("no");
                            ViewData["ErrorFichaHorario"] = "Ya existe programacion para: " + clase.Instructor.Nombres + ", para este dia y hora.";
                            return Page();
                        }
                    }
                }
            }




            //validacion para Ambiente//

            //----llenando la matriz de datos vacios---///
            MFicha = new Dato[17, 7];
            for (int i = 1; i < 17; i++)
            {
                for (int j = 1; j < 7; j++)
                {
                    MFicha[i, j] = Rellenar;
                }
            };

            //----llenando la matriz de datos Ambiente---///
            ListOfDatosAmbiente = new List<Dato>();
            ListOfDatosAmbiente = _repo.ConsultarDatoxA(Amb);
            Console.WriteLine("este es el Nombre del Ambiente: " + Amb);

            foreach (var x in ListOfDatosAmbiente)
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


            
            Console.WriteLine(" AMBIENTE: Este es el dia seleccionado: " + clase.Dia);
            Console.WriteLine(" AMBIENTE: Esta es la hora seleccionada: " + clase.HoraInicio);

            for (int k = 1; k < 17; k++)
            {
                for (int l = 1; l < 7; l++)
                {
                    //OJOOOOOOOOOOOOOO revisar biennnnnn
                    var horasAmbiente = (clase.HoraFinal - clase.HoraInicio).Hours;
                    var d = (MFicha[k, l].Dia).ToString();
                    var cd = clase.Dia.ToString();
                    var banderaA = "uno";

                    if (d.Equals(cd))
                    {
                        while (banderaA.Equals("uno"))
                        {
                            var numeroinicioA = ((clase.HoraInicio.Hours) - 6);
                            Console.WriteLine("variable inicio: " + numeroinicioA);

                            for (int c = numeroinicioA; c < numeroinicioA + horasAmbiente; c++)
                            {
                                Console.WriteLine("Inicia for");
                                if (MFicha[c, l].Ambiente != "Nada")
                                {
                                    banderaA = "dos";
                                    Console.WriteLine("Comparacion Exitosa");
                                    break;
                                }
                                else
                                {
                                    banderaA = "tres";
                                }
                            }
                        }
                        if (banderaA.Equals("dos"))
                        {
                            Console.WriteLine("no");
                            ViewData["ErrorFichaHorario"] = "Ya existe programacion para: " + clase.Ambiente.Nombre + ", para este dia y hora.";
                            return Page();
                        }
                    }
                }
            }
 

            Clase claseAlmacenada = _repo.AdicionarClase(clase);
            Datos = new Dato
            { //Adicion de dato para comparar
                Competencia = temporal1,
                Instructor = Inst.ToUpper(), 
                Ambiente = Amb,
                Resultado = temp,
                Ficha = temporal,
                Clase = claseAlmacenada,
                Apoyo=clase.Apoyo.ToUpper(),
                Observaciones=clase.Observaciones,
                Dia = clase.Dia.ToString(),
                HoraInicio = clase.HoraInicio, 
                HoraFinal = clase.HoraFinal
            };
            _repo.AdicionarDato(Datos);
            ficha = _repo.ConsultarFichaxNumero(temporal);
            if (claseAlmacenada != null)
            {
                Console.WriteLine(claseAlmacenada.Id);
                if (ficha.Clases == null)
                {
                    Console.WriteLine(ficha.Id);
                    ficha.Clases = new List<Clase>();
                    ficha.Clases.Add(claseAlmacenada);
                }
                else
                {
                    ficha.Clases.Add(claseAlmacenada);
                }
                _repo.ActualizarFicha(ficha);
                ViewData["ErrorFichaHorario"] = "Registro Exitoso!!!";
                return Page();
            }



            return RedirectToPage("/Error");
        }

        public List<SelectListItem> LeerResultados(IQueryable<Resultados> datos)
        {
            List<SelectListItem> res = new List<SelectListItem>();
            foreach (var i in datos)
            {
                res.Add(new SelectListItem
                {
                    Value = i.NombreR.ToString(),
                    Text = i.NombreR
                });
            }
            return res;
        }


    }
}
