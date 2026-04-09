using PooTemperaturas01.Entidades;
using PooTemperaturas01.Servicios;
using System.Globalization;

namespace PooTemperaturas01.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Lista de objetos de tipo TemperaturaCelsius
            //var temperaturas = new List<TemperaturaCelsius>();
            var gestor = new GestorDeTemperaturas();
            string opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("Menú Principal");
                Console.WriteLine("0. Carga Automática de Temperaturas");
                Console.WriteLine("1. Cargar Temperaturas ");
                Console.WriteLine("2. Mostrar Temperaturas");
                Console.WriteLine("3. Estadísticas");
                Console.WriteLine("4. Días temperaturas mayores al promedio List<double>");
                Console.WriteLine("5. Días temperaturas mayores al promedio List<Temp>");
                Console.WriteLine("6. Eliminar Temperatura");
                Console.WriteLine("7. Eliminar Temperatura por posición");
                Console.WriteLine("8. Orden Ascendente");
                Console.WriteLine("9. Orden Decreciente");
                Console.WriteLine("x. Salir");
                Console.Write("Seleccione opción del menú: ");
                opcion = Console.ReadLine()!;
                switch (opcion)
                {
                    case "0":
                        CargaAutomaticaTemperaturas(gestor);
                        break;
                    case "1":
                        CargarTemperaturas(gestor);
                        break;
                    case "2":
                        MostrarTemperaturas(gestor);
                        break;
                    case "3":
                        Estadisticas(gestor);
                        break;
                    case "4":
                        InformarTemperaturasMayoresAlPromedio(gestor);
                        break;
                    case "5":
                        InformarTemperaturasMayores(gestor);
                        break;
                    case "6":
                        EliminarTemperatura(gestor);
                        break;
                    case "8":
                        OrdenAscTemperaturas(gestor);
                        break;
                    case "9":
                        OrdenDescTemperaturas(gestor);
                        break;
                    case "x":
                        Console.WriteLine("Saliendo del programa");
                        break;
                    default:
                        break;
                }

            } while (opcion != "x");
        }

        private static void EliminarTemperatura(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine("Eliminar Temperatura");
            if (gestor.HayDatos())
            {
                var tempBorrar = LeerDouble("Ingrese la temperatura a borrar:",-10,40);
                gestor.Borrar(tempBorrar);
            }
            else
            {
                Console.WriteLine("No hay datos para procesar");

            }
            Pausar("Tecla para continuar");

        }

        private static void CargaAutomaticaTemperaturas(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine("Cargar automática de temperaturas");
            Random r = new Random();
            for (int i = 0; i < 10; i++)
            {
                var valorGenerado = GenerarTemperaturaRandom(r, -10, 40);
                var nuevaTemperatura = new TemperaturaCelsius(valorGenerado);

                gestor.Agregar(nuevaTemperatura);
            }
            Console.WriteLine("Generación finalizada...");
            Pausar("Tecla para continuar");
        }

        private static double GenerarTemperaturaRandom(Random r, int min, int max)
        {
            var valorGenerado=r.Next(min, max)+r.NextDouble();
            return Math.Round(valorGenerado, 1);
        }

        private static void OrdenDescTemperaturas(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine("Listado Descendente de Temperaturas");
            if (gestor.HayDatos())
            {
                ListarTemperaturas(gestor.GetOrdenDesc());
            }
            else
            {
                Console.WriteLine("No hay datos para procesar");

            }
            Pausar("Tecla para continuar");
        }

        private static void OrdenAscTemperaturas(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine("Listado Ascendente de Temperaturas");
            if (gestor.HayDatos())
            {
                ListarTemperaturas(gestor.GetOrdenAsc());
            }
            else
            {
                Console.WriteLine("No hay datos para procesar");

            }
            Pausar("Tecla para continuar");

        }

        private static void InformarTemperaturasMayores(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine("Temperaturas mayores al promedio");
            if (gestor.HayDatos())
            {
                Console.WriteLine($"Promedio de temperaturas: {gestor.GetPromedio():F1}");
                ListarTemperaturas(gestor.GetMayoresPromedio());
            }
            else
            {
                Console.WriteLine("No hay datos para procesar");

            }
            Pausar("Tecla para continuar");
        }

        private static void InformarTemperaturasMayoresAlPromedio(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine("Temperaturas mayores al promedio");
            if (gestor.HayDatos())
            {
                Console.WriteLine($"Promedio de temperaturas: {gestor.GetPromedio():F1}");
                foreach (var d in gestor.GetListaValoresMayoresPromedio())
                {
                    Console.WriteLine($"{d:F1}ºC");
                }
            }
            else
            {
                Console.WriteLine("No hay datos para procesar");

            }
            Pausar("Tecla para continuar");
        }

        private static void Estadisticas(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine("Estadísticas");
            if (gestor.HayDatos())
            {
                Console.WriteLine($"Temperatura máxima...:{gestor.GetMax():F1}");
                Console.WriteLine($"Temperatura mínima...:{gestor.GetMin():F1}");
                Console.WriteLine($"Temperatura media....:{gestor.GetPromedio():F1}");
                Console.WriteLine("Estadísticas finalizadas");
            }
            else
            {
                Console.WriteLine("No hay temperaturas cargadas todavía!!!");
            }
            Pausar("Tecla para continuar");
        }

        private static void MostrarTemperaturas(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine($"Listado de temperaturas ingresadas");
            if (gestor.HayDatos())
            {
                ListarTemperaturas(gestor.GetLista());
                Console.WriteLine("Listado finalizado");

            }
            else
            {
                Console.WriteLine("No se han cargado las temperaturas todavía");
            }
            Pausar("Tecla para continuar...");
        }

        private static void ListarTemperaturas(List<TemperaturaCelsius> lista)
        {
            foreach (var item in lista)
            {
                Console.WriteLine(item);
            }
        }

        private static void CargarTemperaturas(GestorDeTemperaturas gestor)
        {
            Console.Clear();
            Console.WriteLine("Ingresar temperaturas a la lista");
            string respuesta;
            do
            {
                double valorIngresado;
                do
                {
                    valorIngresado = LeerDouble("Ingrese una temperatura [-10,40]:", -10, 50);
                    if (!TieneUnDecimal(valorIngresado))
                    {
                        Console.WriteLine("Temperatura con más de un decimal!!!");
                    }
                    else
                    {
                        break;
                    }
                } while (true);
                var temperaturaNueva = new TemperaturaCelsius(valorIngresado);

                gestor.Agregar(temperaturaNueva);
                
                respuesta = LeerRespuesta("¿Desea agregar otra temperatura?(s/n):");
            } while (respuesta.ToLower() == "s");

            Pausar("Temperaturas agregadas... Tecla para continuar");
        }
        private static double LeerDouble(string mensaje, double minimo, double maximo)
        {
            bool esValido = false;
            double valor;
            do
            {
                Console.Write(mensaje);
                string? stringValor = Console.ReadLine();
                string stringValorRectificado = stringValor!.Replace(",", ".");
                if (double.TryParse(stringValorRectificado,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out valor)
                        && (valor >= minimo && valor <= maximo))
                {
                    esValido = true;
                }
                else
                {
                    Console.WriteLine("El valor ingresado no es válido... Reintentar!!!");
                }

            } while (!esValido);
            return valor;
        }
        private static bool TieneUnDecimal(double valor)//"12.56"
        {
            string valorTexto = valor.ToString(CultureInfo.InvariantCulture);
            if (!valorTexto.Contains('.')) return true;
            var componentes = valorTexto.Split('.'); //[12][56]
            return componentes[1].Length == 1;
        }
        private static void Pausar(string mensaje)
        {
            Console.WriteLine(mensaje);
            Console.ReadLine();
        }
        static string LeerRespuesta(string mensaje)
        {
            string respuesta = string.Empty;
            do
            {
                Console.Write(mensaje);
                respuesta = Console.ReadLine()!;
                if (respuesta.ToLower() == "s" || respuesta.ToLower() == "n")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Respuesta no válida... Reintentar");
                }

            } while (true);
            return respuesta;
        }

    }
}
