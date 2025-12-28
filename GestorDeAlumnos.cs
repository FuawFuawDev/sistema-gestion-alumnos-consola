using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TpEvaluativoFinalPROG2
{
    internal class GestorDeAlumnos //Clase donde se guardan métodos que se usan en el menú
    {
        public List<Alumno> ListaDeAlumnos = new List<Alumno>(); //Lista de Alumnos

        public string RegistrarAlumno(int Legajo, int DNI, string Nombre, string Apellido, long Telefono, string Calle, int Numero, DateTime FechaDeNac, DateTime FechaDeAlta)
        {

            if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Apellido))
            {
                return "Error: El nombre y el apellido no pueden estar vacíos.";
            }

            if (ListaDeAlumnos.Any(e => e.Legajo == Legajo))
            {
                return "Error: Ya existe un estudiante con el mismo legajo.";
            }

            if (ListaDeAlumnos.Any(e => e.DNI == DNI))
            {
                return "Error: Ya existe un estudiante con el mismo DNI.";
            }

            Alumno nuevoAlumno = new Alumno(Legajo, DNI, Nombre, Apellido, Telefono, Calle, Numero, FechaDeNac, FechaDeAlta);

            ListaDeAlumnos.Add(nuevoAlumno);

            return $"El estudiante {Apellido} {Nombre} ha sido agregado con éxito.";
        }        

        public void MostrarAlumnos()
        {

            if (ListaDeAlumnos.Count == 0)
            {
                Console.WriteLine("\nLa lista de estudiantes está vacía.");
                return;
            }

            Console.WriteLine("Lista de estudiantes registrados:");
            foreach (var alumno in ListaDeAlumnos)
            {
                Console.WriteLine($"Nombre: {alumno.Nombre}, Apellido: {alumno.Apellido},DNI:{alumno.DNI},Legajo: {alumno.Legajo},Telefono:{alumno.Telefono},Domicilio: {alumno.Calle}, {alumno.Numero}," +
                    $"Fecha de Nacimiento:{alumno.FechaDeNac},Fecha de Registro:{alumno.FechaDeAlta}");
            }
        }

        // Método para encontrar un alumno por legajo (lo uso para edición y eliminación)
        public Alumno BuscarAlumnoPorLegajo(int legajo)
        {
            return ListaDeAlumnos.FirstOrDefault(a => a.Legajo == legajo);
        }


       //Método para editar alumno
        public string EditarAlumno(int legajo, string nuevoNombre, string nuevoApellido, long nuevoTelefono, string nuevaCalle, int nuevoNumero)
        {
            Alumno alumnoAEditar = BuscarAlumnoPorLegajo(legajo);

            if (alumnoAEditar == null)
            {
                return $"Error: No se encontró un alumno con el legajo {legajo}.";
            }

            // Actualiza solo los campos que no deben ser nulos
            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                alumnoAEditar.Nombre = nuevoNombre;
            }
            if (!string.IsNullOrWhiteSpace(nuevoApellido))
            {
                alumnoAEditar.Apellido = nuevoApellido;
            }
            if (nuevoTelefono != 0) // Asume que un teléfono no puede ser 0
            {
                alumnoAEditar.Telefono = nuevoTelefono;
            }
            if (!string.IsNullOrWhiteSpace(nuevaCalle))
            {
                alumnoAEditar.Calle = nuevaCalle;
            }
            if (nuevoNumero > 0) //numero de calle valido es positivo
            {
                alumnoAEditar.Numero = nuevoNumero;
            }

            return $"El alumno con legajo {legajo} ha sido actualizado con éxito.";
        }

        // Método para eliminar un alumno
        public string EliminarAlumno(int legajo)
        {
            Alumno alumnoAEliminar = BuscarAlumnoPorLegajo(legajo);

            if (alumnoAEliminar == null)
            {
                return $"Error: No se encontró un alumno con el legajo {legajo}.";
            }

            ListaDeAlumnos.Remove(alumnoAEliminar); //remueve de la lista
            return $"El alumno con legajo {legajo} ha sido eliminado con éxito.";
        }
    }
}
