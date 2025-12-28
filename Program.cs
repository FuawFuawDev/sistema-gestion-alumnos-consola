using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TpEvaluativoFinalPROG2
{
    internal class Program
    {
        //validar que se ingrese texto y no int
        private static bool EsSoloTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            foreach (char c in texto)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    return false;
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            //Lista que almcena objetos de tipo clase alumno

            GestorDeAlumnos gestor = new GestorDeAlumnos();
            bool continuar = true;

            
            

            while (continuar)
            {
                Console.WriteLine("1. Agregar alumno");
                Console.WriteLine("2. Mostrar todos los alumnos");
                Console.WriteLine("3. Editar alumno");
                Console.WriteLine("4. Eliminar alumno");
                Console.WriteLine("Salir");


                string opcion = Console.ReadLine();

                switch (opcion) //Switch dentro del while para que se pueda ver más de una vez el menú
                {
                    case "1":

                        string nombre; //defini por fuera, dentro de while no lo tomaba
                        while (true)
                        {
                            Console.Write("Ingrese el nombre del alumno: ");
                            nombre = Console.ReadLine();
                            if (EsSoloTexto(nombre))
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Error: El nombre no puede estar vacío o contener números/caracteres especiales. Inténtelo de nuevo.");
                            }


                        }

                        string apellido; //defini por fuera, dentro de while no lo tomaba
                        while (true)
                        {
                            Console.Write("Ingrese el apellido del alumno: ");
                            apellido = Console.ReadLine();
                            if (EsSoloTexto(apellido))
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Error: El apellido no puede estar vacío o contener números/caracteres especiales. Inténtelo de nuevo.");
                            }
                        }


                        long telefono;
                        while (true)
                        {
                            Console.WriteLine("Ingrese número de telefono del alumno:");
                            
                            if (long.TryParse(Console.ReadLine(), out telefono))
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Error: El telefono debe ser un numero entero. Intenete de nuevo:");
                            }
                                
                        }

                        int legajo; //defini por fuera, dentro de while no lo tomaba
                        while (true)
                        {
                            Console.Write("Cree un legajo unico para el alumno: ");
                            if (int.TryParse(Console.ReadLine(), out legajo))
                            {
                                // VALIDACIÓN unico legajo
                                if (gestor.BuscarAlumnoPorLegajo(legajo) == null)
                                {
                                    break; // El legajo es único, fin del bucle
                                }
                                else
                                {
                                    Console.WriteLine("Error: Ya existe un alumno con ese legajo. Inténtelo de nuevo.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Error: El legajo debe ser un número entero. Inténtelo de nuevo.");
                            }

                        }

                        int dni;
                        while (true)
                        {
                            Console.Write("Ingrese DNI del alumno: ");
                            if (int.TryParse(Console.ReadLine(), out dni))
                            {
                                // igual que legajo
                                if (!gestor.ListaDeAlumnos.Any(a => a.DNI == dni))
                                {
                                    break; // El DNI es único, sale del bucle
                                }
                                else
                                {
                                    Console.WriteLine("Error: Ya existe un alumno con ese DNI. Inténtelo de nuevo.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Error: El DNI debe ser un número entero. Inténtelo de nuevo.");
                            }
                        }
                        Console.WriteLine("Ingrese su domicilio");
                        Console.WriteLine("Calle:");
                        string calle = Console.ReadLine();

                        int numero;
                        while (true)
                        {
                            Console.WriteLine("Numero:");
                            if (int.TryParse(Console.ReadLine(), out numero))
                            {
                                
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Error: El número de calle debe ser un número entero.");
                            }
                        }

                        DateTime fechaDeNac;

                        while (true)
                        {
                            Console.Write("Ingrese la fecha de nacimiento (dd/mm/aaaa): ");
                            if (DateTime.TryParse(Console.ReadLine(), out fechaDeNac))
                            {
                                
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Error: Formato de fecha de nacimiento incorrecto."); 
                            }

                        }

                        DateTime fechaDeAlta = DateTime.Now; //toma la fecha actual del sistema


                        string resultado = gestor.RegistrarAlumno(legajo, dni, nombre, apellido, telefono, calle, numero, fechaDeNac, fechaDeAlta);
                        Console.WriteLine(resultado);

                        break;

                    case "2":
                        gestor.MostrarAlumnos();
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;


                    case "3":

                        int legajoEdicion; //defino ffuera de while
                        while (true)
                        {
                            Console.Write("Ingrese el legajo del alumno a editar: ");
                            if (int.TryParse(Console.ReadLine(), out legajoEdicion))
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Error: El legajo debe ser un número entero.");
                            }
                        }

                        Alumno alumnoAEditar = gestor.BuscarAlumnoPorLegajo(legajoEdicion); //Dentro de alumno editar está buscar por legajo busca legajo edicion
                        if (alumnoAEditar == null)
                        {
                            Console.WriteLine($"\nNo se encontró un alumno con el legajo {legajoEdicion}.");
                        }
                        else
                        {
                            Console.WriteLine($"\nEditando alumno con legajo {legajoEdicion}:");
                            Console.WriteLine($"Nombre actual: {alumnoAEditar.Nombre}");
                            Console.Write("Ingrese nuevo nombre (o deje en blanco para no cambiar): ");
                            string nuevoNombre = Console.ReadLine();

                            Console.WriteLine($"Apellido actual: {alumnoAEditar.Apellido}");
                            Console.Write("Ingrese nuevo apellido (o deje en blanco para no cambiar): ");
                            string nuevoApellido = Console.ReadLine();

                            Console.WriteLine($"Teléfono actual: {alumnoAEditar.Telefono}");
                            Console.Write("Ingrese nuevo teléfono (o 0 para no cambiar): ");
                            long nuevoTelefono; 
                            if (!long.TryParse(Console.ReadLine(), out nuevoTelefono))
                            {
                                nuevoTelefono = 0; // Si no es un número válido, se establece en 0
                            }
                            Console.WriteLine($"Calle actual: {alumnoAEditar.Calle}");
                            Console.Write("Ingrese nueva calle (o deje en blanco para no cambiar): ");
                            string nuevaCalle = Console.ReadLine();

                            int nuevoNumero = 0;
                            Console.WriteLine($"Número actual: {alumnoAEditar.Numero}");
                            Console.Write("Ingrese nuevo número (o 0 para no cambiar): ");
                            int.TryParse(Console.ReadLine(), out nuevoNumero);

                            string resultadoEdicion = gestor.EditarAlumno(legajoEdicion, nuevoNombre, nuevoApellido, nuevoTelefono, nuevaCalle, nuevoNumero);
                            Console.WriteLine(resultadoEdicion);
                        }
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;


                    case "4":

                        int legajoEliminar;
                        while (true)
                        {
                            Console.Write("Ingrese el legajo del alumno a eliminar: ");
                            if (int.TryParse(Console.ReadLine(), out legajoEliminar))
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Error: El legajo debe ser un número entero.");
                            }
                        }

                        string resultadoEliminar = gestor.EliminarAlumno(legajoEliminar);
                        Console.WriteLine(resultadoEliminar);

                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "5":

                        continuar = false;
                        Console.WriteLine("Saliendo del programa...");
                        break;

                     



                }

            }
        }
    }
}
