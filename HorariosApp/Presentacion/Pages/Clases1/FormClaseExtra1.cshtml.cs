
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
    public class FormClaseExtra1Model : PageModel
    {
        private readonly IRepositorio _repo;
        public FormClaseExtra1Model(IRepositorio repo)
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
            MFicha = new Dato[33, 7];
            for (int i = 1; i < 33; i++)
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
                            case "06:00:00":
                                MFicha[1, 1] = x;
                                break;
                            case "06:30:00":
                                MFicha[2, 1] = x;
                                break;
                            case "07:00:00":
                                MFicha[3, 1] = x;
                                break;
                            case "07:30:00":
                                MFicha[4, 1] = x;
                                break;
                            case "08:00:00":
                                MFicha[5, 1] = x;
                                break;
                            case "08:30:00":
                                MFicha[6, 1] = x;
                                break;
                            case "09:00:00":
                                MFicha[7, 1] = x;
                                break;
                            case "09:30:00":
                                MFicha[8, 1] = x;
                                break;
                            case "10:00:00":
                                MFicha[9, 1] = x;
                                break;
                            case "10:30:00":
                                MFicha[10, 1] = x;
                                break;
                            case "11:00:00":
                                MFicha[11, 1] = x;
                                break;
                            case "11:30:00":
                                MFicha[12, 1] = x;
                                break;
                            case "12:00:00":
                                MFicha[13, 1] = x;
                                break;
                            case "12:30:00":
                                MFicha[14, 1] = x;
                                break;
                            case "13:00:00":
                                MFicha[15, 1] = x;
                                break;
                            case "13:30:00":
                                MFicha[16, 1] = x;
                                break;
                            case "14:00:00":
                                MFicha[17, 1] = x;
                                break;
                            case "14:30:00":
                                MFicha[18, 1] = x;
                                break;
                            case "15:00:00":
                                MFicha[19, 1] = x;
                                break;
                            case "15:30:00":
                                MFicha[20, 1] = x;
                                break;
                            case "16:00:00":
                                MFicha[21, 1] = x;
                                break;
                            case "16:30:00":
                                MFicha[22, 1] = x;
                                break;
                            case "17:00:00":
                                MFicha[23, 1] = x;
                                break;
                            case "17:30:00":
                                MFicha[24, 1] = x;
                                break;
                            case "18:00:00":
                                MFicha[25, 1] = x;
                                break;
                            case "18:30:00":
                                MFicha[26, 1] = x;
                                break;
                            case "19:00:00":
                                MFicha[27, 1] = x;
                                break;
                            case "19:30:00":
                                MFicha[28, 1] = x;
                                break;
                            case "20:00:00":
                                MFicha[29, 1] = x;
                                break;
                            case "20:30:00":
                                MFicha[30, 1] = x;
                                break;
                            case "21:00:00":
                                MFicha[31, 1] = x;
                                break;
                            case "21:30:00":
                                MFicha[32, 1] = x;
                                break;
                            case "22:00:00":
                                MFicha[33, 1] = x;
                                break;
                            default:
                                break;
                        }
                        break;
                    case "Martes":
                        Console.WriteLine("Martes");
                        switch (z)
                        {
                            case "06:00:00":
                                MFicha[1, 2] = x;
                                break;
                            case "06:30:00":
                                MFicha[2, 2] = x;
                                break;
                            case "07:00:00":
                                MFicha[3, 2] = x;
                                break;
                            case "07:30:00":
                                MFicha[4, 2] = x;
                                break;
                            case "08:00:00":
                                MFicha[5, 2] = x;
                                break;
                            case "08:30:00":
                                MFicha[6, 2] = x;
                                break;
                            case "09:00:00":
                                MFicha[7, 2] = x;
                                break;
                            case "09:30:00":
                                MFicha[8, 2] = x;
                                break;
                            case "10:00:00":
                                MFicha[9, 2] = x;
                                break;
                            case "10:30:00":
                                MFicha[10, 2] = x;
                                break;
                            case "11:00:00":
                                MFicha[11, 2] = x;
                                break;
                            case "11:30:00":
                                MFicha[12, 2] = x;
                                break;
                            case "12:00:00":
                                MFicha[13, 2] = x;
                                break;
                            case "12:30:00":
                                MFicha[14, 2] = x;
                                break;
                            case "13:00:00":
                                MFicha[15, 2] = x;
                                break;
                            case "13:30:00":
                                MFicha[16, 2] = x;
                                break;
                            case "14:00:00":
                                MFicha[17, 2] = x;
                                break;
                            case "14:30:00":
                                MFicha[18, 2] = x;
                                break;
                            case "15:00:00":
                                MFicha[19, 2] = x;
                                break;
                            case "15:30:00":
                                MFicha[20, 2] = x;
                                break;
                            case "16:00:00":
                                MFicha[21, 2] = x;
                                break;
                            case "16:30:00":
                                MFicha[22, 2] = x;
                                break;
                            case "17:00:00":
                                MFicha[23, 2] = x;
                                break;
                            case "17:30:00":
                                MFicha[24, 2] = x;
                                break;
                            case "18:00:00":
                                MFicha[25, 2] = x;
                                break;
                            case "18:30:00":
                                MFicha[26, 2] = x;
                                break;
                            case "19:00:00":
                                MFicha[27, 2] = x;
                                break;
                            case "19:30:00":
                                MFicha[28, 2] = x;
                                break;
                            case "20:00:00":
                                MFicha[29, 2] = x;
                                break;
                            case "20:30:00":
                                MFicha[30, 2] = x;
                                break;
                            case "21:00:00":
                                MFicha[31, 2] = x;
                                break;
                            case "21:30:00":
                                MFicha[32, 2] = x;
                                break;
                            case "22:00:00":
                                MFicha[33, 2] = x;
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
                            ViewData["ErrorFichaHorario"] = "Ya existe programacion para Ficha: " + temporal + ", este dia y hora.";
                            return Page();
                        }
                    }
                }
            }

            //validacion para Instructor//

            //----llenando la matriz de datos vacios---///
            MFicha = new Dato[33, 7];
            for (int i = 1; i < 33; i++)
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

            for (int k = 1; k < 33; k++)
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
            MFicha = new Dato[33, 7];
            for (int i = 1; i < 33; i++)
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

            for (int k = 1; k < 33; k++)
            {
                for (int l = 1; l < 7; l++)
                {
                    //OJOOOOOOOOOOOOOO revisar biennnnnn
                    var horasAmbiente = (clase.HoraFinal - clase.HoraInicio).Hours;
                    var d = (MFicha[k, l].Dia).ToString();
                    var cd = clase.Dia.ToString();
                    var banderaA = "uno";
                    Console.WriteLine("variable horainicio: " + clase.HoraInicio.Hours);

                    if (d.Equals(cd))
                    {
                        while (banderaA.Equals("uno"))
                        {
                            var numeroinicioA = LeerHora(clase.HoraInicio.ToString());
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
            Dato Nuevo = new Dato
            { //Adicion de dato para comparar
                Competencia = temporal1,
                Instructor = Inst.ToUpper(),
                Ambiente = Amb,
                Resultado = temp,
                Ficha = temporal,
                Clase = claseAlmacenada,
                Apoyo = clase.Apoyo.ToUpper(),
                Observaciones = clase.Observaciones.ToUpper(),
                Dia = clase.Dia.ToString(),
                HoraInicio = clase.HoraInicio,
                HoraFinal = clase.HoraFinal
            };
            _repo.AdicionarDato(Nuevo);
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

        public int LeerHora(string HoraInicio)
    {
        int valor = 0;
        switch (HoraInicio)
        {
            case "06:00:00":
                valor = 1;
                break;
            case "06:30:00":
                valor = 2;
                break;
            case "07:00:00":
                valor = 3;
                break;
            case "07:30:00":
                valor = 4;
                break;
            case "08:00:00":
                valor = 5;
                break;
            case "08:30:00":
                valor = 6;
                break;
            case "09:00:00":
                valor = 7;
                break;
            case "09:30:00":
                valor = 8;
                break;
            case "10:00:00":
                valor = 9;
                break;
            case "10:30:00":
                valor = 10;
                break;
            case "11:00:00":
                valor = 11;
                break;
            case "11:30:00":
                valor = 12;
                break;
            case "12:00:00":
                valor = 13;
                break;
            case "12:30:00":
                valor = 14;
                break;
            case "13:00:00":
                valor = 15;
                break;
            case "13:30:00":
                valor = 16;
                break;
            case "14:00:00":
                valor = 17;
                break;
            case "14:30:00":
                valor = 18;
                break;
            case "15:00:00":
                valor = 19;
                break;
            case "15:30:00":
                valor = 20;
                break;
            case "16:00:00":
                valor = 21;
                break;
            case "16:30:00":
                valor = 22;
                break;
            case "17:00:00":
                valor = 23;
                break;
            case "17:30:00":
                valor = 24;
                break;
            case "18:00:00":
                valor = 25;
                break;
            case "18:30:00":
                valor = 26;
                break;
            case "19:00:00":
                valor = 27;
                break;
            case "19:30:00":
                valor = 28;
                break;
            case "20:00:00":
                valor = 29;
                break;
            case "20:30:00":
                valor = 30;
                break;
            case "21:00:00":
                valor = 31;
                break;
            case "21:30:00":
                valor = 32;
                break;
            case "22:00:00":
                valor = 33;
                break;
            default:
                break;
        }
        
        return valor;
    }

    }
}


