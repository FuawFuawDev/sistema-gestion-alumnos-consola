using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TpEvaluativoFinalPROG2
{
    public class Alumno
    {
        public int Legajo { get; set; }

        public int DNI { get; set; }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public long Telefono { get; set; } // usé long porque no pude lograr que con string solo ingresen numeros y int era muy pequeño para un numero de telefono
        public string Calle { get; set; }
        public int Numero { get; set; }
        public DateTime FechaDeNac { get; set; }
        public DateTime FechaDeAlta { get; set; }
   

        public Alumno (int legajo, int dni, string nombre, string apellido,long telefono, string calle, int numero, DateTime fechaDeNac, DateTime fechaDeAlta)
        {
            Legajo = legajo;
            DNI = dni;
            Nombre = nombre;
            Apellido = apellido;
            Telefono = telefono;
            Calle = calle;
            Numero = numero;
            FechaDeNac = fechaDeNac;
            FechaDeAlta = fechaDeAlta;
        }

    }
}
