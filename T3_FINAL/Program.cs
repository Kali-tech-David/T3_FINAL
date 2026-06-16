using System;
using Uber;

namespace Uber
{
    public class Program
    {
        static Grafo grafo = new Grafo();
        static Carro[] carros = new Carro[100];
        static int cantCarros = 0;
        static Random rnd = new Random();

        public static void Main(string[] args)
        {
            //SembrarDatos();

            int opcion;

            do
            {
                //Console.Clear();
                Console.WriteLine();
                Console.WriteLine("========= SIMULADOR UBER =========");
                Console.WriteLine("0 - Agregar Vertice");
                Console.WriteLine("1 - Agrega Carro");
                Console.WriteLine("2 - Modifica Tipo Carro");
                Console.WriteLine("3 - Agrega Arista");
                Console.WriteLine("4 - Asignar Ubicaciones a Taxis");
                Console.WriteLine("5 - Busca Taxis Cercanos");
                Console.WriteLine("6 - Distancia entre 2 puntos");
                Console.WriteLine("7 - Tomar Taxi");
                Console.WriteLine("9 - Fin");
                Console.Write("Opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 0:
                        AgregarVerticeMenu();
                        break;

                    case 1:
                        AgregarCarro();
                        break;

                    case 2:
                        ModificarTipo();
                        break;

                    case 3:
                        AgregarAristaMenu();
                        break;

                    case 4:
                        AsignarUbicacionesTaxis();
                        break;

                    case 5:
                        BuscarTaxisCercanos();
                        break;

                    case 6:
                        DistanciaEntrePuntos();
                        break;

                    case 7:
                        TomarTaxi();
                        break;

                    case 9:
                        Console.WriteLine("Saliendo del simulador...");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
                Console.ReadKey();
            } while (opcion != 9);
        }
        public static int VerticeAlAzar()
        {
            int total = grafo.ContarVertices();
            if (total == 0)
            {
                return -1;
            }
            int pos = rnd.Next(total);
            return grafo.VerticePorPosicion(pos);
        }

        static Carro BuscarCarro(string placa)
        {
            for (int i = 0; i < cantCarros; i++)
            {
                if (carros[i].Placa.ToLower() == placa.ToLower())
                {
                    return carros[i];
                }
            }
            return null;
        }

        public static void AgregarCarro()
        {
            Carro c = new Carro();
            Console.Write("Placa: ");
            c.Placa = Console.ReadLine();
            Console.Write("Color: ");
            c.Color = Console.ReadLine();
            Console.Write("Tipo (Particular/Taxi): ");
            string tipo = Console.ReadLine();

            if (tipo.ToLower() == "taxi")
            {
                c.Tipo = "Taxi";
                double soles = 0;
                Console.Write("Soles x min (obligatorio para Taxi): ");
                while (!double.TryParse(Console.ReadLine(), out soles) || soles <= 0)
                {
                    Console.Write("Valor invalido. Soles x min: ");
                }
                c.SolesXMin = soles;
                c.Vertice = VerticeAlAzar();
            }
            else
            {
                c.Tipo = "Particular";
                c.SolesXMin = 0;
                c.Vertice = -1;
            }

            carros[cantCarros] = c;
            cantCarros++;
            Console.WriteLine("Carro " + c.Placa + " agregado como " + c.Tipo + ".");
        }

        public static void ModificarTipo()
        {
            Console.Write("Placa del carro a modificar: ");
            string placa = Console.ReadLine();
            Carro c = BuscarCarro(placa);
            if (c == null)
            {
                Console.WriteLine("No existe un carro con esa placa.");
                return;
            }

            Console.Write("Nuevo tipo (Particular/Taxi): ");
            string tipo = Console.ReadLine();

            if (tipo.ToLower() == "taxi")
            {
                c.Tipo = "Taxi";
                double soles = 0;
                Console.Write("Soles x min: ");
                while (!double.TryParse(Console.ReadLine(), out soles) || soles <= 0)
                {
                    Console.Write("Valor invalido. Soles x min: ");
                }
                c.SolesXMin = soles;
                c.Vertice = VerticeAlAzar();
                Console.WriteLine("Carro actualizado a Taxi en la interseccion " + c.Vertice + ".");
            }
            else
            {
                c.Tipo = "Particular";
                c.SolesXMin = 0;
                c.Vertice = -1;
                Console.WriteLine("Carro actualizado a Particular. Se borraron soles x min y vertice.");
            }
        }

        public static void AgregarAristaMenu()
        {
            int a, b;
            double distancia, tiempo;
            Console.Write("Vertice origen: ");
            int.TryParse(Console.ReadLine(), out a);
            Console.Write("Vertice destino: ");
            int.TryParse(Console.ReadLine(), out b);
            Console.Write("Distancia (km): ");
            double.TryParse(Console.ReadLine(), out distancia);
            Console.Write("Tiempo (min): ");
            double.TryParse(Console.ReadLine(), out tiempo);

            if (!grafo.ExisteVertice(a) || !grafo.ExisteVertice(b))
            {
                Console.WriteLine("Uno de los vertices no existe.");
                return;
            }
            if (grafo.ExisteArista(a, b))
            {
                Console.WriteLine("Esos vertices ya estan conectados. No se crea otra arista.");
                return;
            }
            if (grafo.AgregarArista(a, b, distancia, tiempo))
            {
                Console.WriteLine("Arista creada entre " + a + " y " + b + ".");
            }
            else
            {
                Console.WriteLine("No se pudo crear la arista.");
            }
        }

        public static void AsignarUbicacionesTaxis()
        {
            int contador = 0;
            for (int i = 0; i < cantCarros; i++)
            {
                if (carros[i].Tipo == "Taxi")
                {
                    carros[i].Vertice = VerticeAlAzar();
                    Console.WriteLine("Taxi " + carros[i].Placa + " ubicado en la interseccion " + carros[i].Vertice + ".");
                    contador++;
                }
            }
            if (contador == 0)
            {
                Console.WriteLine("No hay taxis registrados.");
            }
        }

        public static void BuscarTaxisCercanos()
        {
            int origen;
            Console.Write("Vertice de referencia: ");
            int.TryParse(Console.ReadLine(), out origen);

            if (!grafo.ExisteVertice(origen))
            {
                Console.WriteLine("Ese vertice no existe.");
                return;
            }

            int[] ids;
            int[] nivel;
            double[] distancia;
            double[] tiempo;
            grafo.RecorrerNiveles(origen, out ids, out nivel, out distancia, out tiempo);

            int total = grafo.ContarVertices();
            int encontrados = 0;
            Console.WriteLine("Taxis hasta el segundo nivel de cercania del vertice " + origen + ":");
            for (int i = 0; i < cantCarros; i++)
            {
                if (carros[i].Tipo == "Taxi")
                {
                    int pos = grafo.Posicion(ids, total, carros[i].Vertice);
                    if (pos != -1 && nivel[pos] >= 0 && nivel[pos] <= 2)
                    {
                        Console.WriteLine("  " + carros[i].Placa + " en interseccion " + carros[i].Vertice + " (nivel " + nivel[pos] + ")");
                        encontrados++;
                    }
                }
            }
            if (encontrados == 0)
            {
                Console.WriteLine("  No hay taxis cercanos.");
            }
        }

        public static void DistanciaEntrePuntos()
        {
            int origen, destino;
            Console.Write("Vertice origen: ");
            int.TryParse(Console.ReadLine(), out origen);
            Console.Write("Vertice destino: ");
            int.TryParse(Console.ReadLine(), out destino);

            if (!grafo.ExisteVertice(origen) || !grafo.ExisteVertice(destino))
            {
                Console.WriteLine("Uno de los vertices no existe.");
                return;
            }

            int[] ids;
            int[] nivel;
            double[] distancia;
            double[] tiempo;
            grafo.RecorrerNiveles(origen, out ids, out nivel, out distancia, out tiempo);

            int total = grafo.ContarVertices();
            int pos = grafo.Posicion(ids, total, destino);

            if (pos != -1 && nivel[pos] >= 1 && nivel[pos] <= 3)
            {
                Console.WriteLine("Los vertices estan conectados (nivel " + nivel[pos] + ").");
                Console.WriteLine("Distancia total: " + distancia[pos] + " km");
                Console.WriteLine("Tiempo total: " + tiempo[pos] + " min");
            }
            else
            {
                Console.WriteLine("Los vertices no estan conectados hasta un tercer nivel.");
            }
        }

        public static void TomarTaxi()
        {
            int origen, destino;
            Console.Write("Vertice de origen: ");
            int.TryParse(Console.ReadLine(), out origen);
            Console.Write("Vertice de destino: ");
            int.TryParse(Console.ReadLine(), out destino);

            if (!grafo.ExisteVertice(origen) || !grafo.ExisteVertice(destino))
            {
                Console.WriteLine("Uno de los vertices no existe.");
                return;
            }

            int[] ids;
            int[] nivel;
            double[] distancia;
            double[] tiempo;
            grafo.RecorrerNiveles(origen, out ids, out nivel, out distancia, out tiempo);

            int total = grafo.ContarVertices();
            int posDestino = grafo.Posicion(ids, total, destino);

            if (posDestino == -1 || nivel[posDestino] == -1 || nivel[posDestino] > 3)
            {
                Console.WriteLine("El destino esta a mas de 3 niveles. Carrera rechazada.");
                return;
            }

            double tiempoCarrera = tiempo[posDestino];

            int[] cercanos = new int[cantCarros];
            int cantCercanos = 0;
            Console.WriteLine("Taxis disponibles hasta 2 niveles del origen:");
            for (int i = 0; i < cantCarros; i++)
            {
                if (carros[i].Tipo == "Taxi")
                {
                    int pos = grafo.Posicion(ids, total, carros[i].Vertice);
                    if (pos != -1 && nivel[pos] >= 0 && nivel[pos] <= 2)
                    {
                        double costo = carros[i].SolesXMin * tiempoCarrera;
                        cercanos[cantCercanos] = i;
                        cantCercanos++;
                        Console.WriteLine("  " + cantCercanos + ") " + carros[i].Placa +
                            " | llega al origen en " + tiempo[pos] + " min" +
                            " | costo carrera S/ " + Math.Round(costo, 2) +
                            " | llegada al destino en " + tiempoCarrera + " min");
                    }
                }
            }

            if (cantCercanos == 0)
            {
                Console.WriteLine("No hay taxis cercanos disponibles.");
                return;
            }

            Console.Write("Elija el numero del taxi: ");
            int eleccion;
            int.TryParse(Console.ReadLine(), out eleccion);

            if (eleccion < 1 || eleccion > cantCercanos)
            {
                Console.WriteLine("Eleccion no valida.");
                return;
            }

            Carro elegido = carros[cercanos[eleccion - 1]];
            double total_pagar = Math.Round(elegido.SolesXMin * tiempoCarrera, 2);
            Console.WriteLine("Ha elegido al taxi " + elegido.Placa + ".");
            Console.WriteLine("Por favor yapee el monto total de S/ " + total_pagar + " para confirmar su carrera.");
        }

        //public static void SembrarDatos()
        //{
        //    for (int i = 1; i <= 10; i++)
        //    {
        //grafo.AgregarVertice(i);
        //    }

        //    grafo.AgregarArista(1, 2, 2, 5);
        //    grafo.AgregarArista(2, 3, 1, 3);
        //    grafo.AgregarArista(3, 4, 4, 8);
        //    grafo.AgregarArista(4, 5, 2, 6);
        //    grafo.AgregarArista(5, 6, 3, 7);
        //    grafo.AgregarArista(6, 7, 1, 4);
        //    grafo.AgregarArista(7, 8, 5, 10);
        //    grafo.AgregarArista(8, 9, 2, 5);
        //    grafo.AgregarArista(9, 10, 3, 6);
        //    grafo.AgregarArista(2, 5, 6, 9);

        //    AgregarCarroSemilla("ABC-111", "Rojo", "Taxi", 1.5);
        //    AgregarCarroSemilla("DEF-222", "Negro", "Taxi", 2.0);
        //    AgregarCarroSemilla("GHI-333", "Blanco", "Taxi", 1.8);
        //    AgregarCarroSemilla("JKL-444", "Azul", "Taxi", 2.5);
        //    AgregarCarroSemilla("MNO-555", "Gris", "Particular", 0);
        //}

        //public static void AgregarCarroSemilla(string placa, string color, string tipo, double soles)
        //{
        //    Carro c = new Carro();
        //    c.Placa = placa;
        //    c.Color = color;
        //    c.Tipo = tipo;
        //    if (tipo == "Taxi")
        //    {
        //        c.SolesXMin = soles;
        //        c.Vertice = VerticeAlAzar();
        //    }
        //    else
        //    {
        //        c.SolesXMin = 0;
        //        c.Vertice = -1;
        //    }
        //    carros[cantCarros] = c;
        //    cantCarros++;
        //}
        static void AgregarVerticeMenu()
        {
            int id;

            Console.Write("Ingrese ID del vertice: ");

            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("ID invalido.");
                return;
            }

            if (grafo.AgregarVertice(id))
            {
                Console.WriteLine("Vertice agregado correctamente.");
            }
            else
            {
                Console.WriteLine("Ese vertice ya existe.");
            }
        }
    }
}



