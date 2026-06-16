using System;

namespace Uber
{
    internal class Grafo
    {
        private Vertice primero;
        private Vertice ultimo;

        public Grafo()
        {
            primero = null;
            ultimo = null;
        }

        public bool ExisteVertice(int id)
        {
            Vertice actual = primero;
            while (actual != null)
            {
                if (actual.Id == id)
                {
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public Vertice BuscarVertice(int id)
        {
            Vertice actual = primero;
            while (actual != null)
            {
                if (actual.Id == id)
                {
                    return actual;
                }
                actual = actual.Siguiente;
            }
            return null;
        }

        public bool AgregarVertice(int id)
        {
            if (ExisteVertice(id))
            {
                return false;
            }
            Vertice nuevo = new Vertice(id);
            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo.Siguiente = nuevo;
                ultimo = nuevo;
            }
            return true;
        }

        public int ContarVertices()
        {
            int cuenta = 0;
            Vertice actual = primero;
            while (actual != null)
            {
                cuenta++;
                actual = actual.Siguiente;
            }
            return cuenta;
        }

        public int VerticePorPosicion(int pos)
        {
            int i = 0;
            Vertice actual = primero;
            while (actual != null)
            {
                if (i == pos)
                {
                    return actual.Id;
                }
                i++;
                actual = actual.Siguiente;
            }
            return -1;
        }

        public bool ExisteArista(int origen, int destino)
        {
            Vertice v = BuscarVertice(origen);
            if (v == null)
            {
                return false;
            }
            Arista a = v.PrimeraArista;
            while (a != null)
            {
                if (a.Destino == destino)
                {
                    return true;
                }
                a = a.Siguiente;
            }
            return false;
        }

        private void InsertarArista(int origen, int destino, double distancia, double tiempo)
        {
            Vertice v = BuscarVertice(origen);
            Arista nueva = new Arista(destino, distancia, tiempo);
            if (v.PrimeraArista == null)
            {
                v.PrimeraArista = nueva;
            }
            else
            {
                Arista actual = v.PrimeraArista;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nueva;
            }
        }

        public bool AgregarArista(int a, int b, double distancia, double tiempo)
        {
            if (!ExisteVertice(a) || !ExisteVertice(b))
            {
                return false;
            }
            if (a == b)
            {
                return false;
            }
            if (ExisteArista(a, b))
            {
                return false;
            }
            InsertarArista(a, b, distancia, tiempo);
            InsertarArista(b, a, distancia, tiempo);
            return true;
        }

        public void Mostrar()
        {
            if (primero == null)
            {
                Console.WriteLine("No hay vertices registrados.");
                return;
            }
            Vertice actual = primero;
            while (actual != null)
            {
                Console.Write("Interseccion " + actual.Id + ":");
                Arista a = actual.PrimeraArista;
                while (a != null)
                {
                    Console.Write(" -> " + a.Destino + " (" + a.Distancia + " km, " + a.Tiempo + " min)");
                    a = a.Siguiente;
                }
                Console.WriteLine();
                actual = actual.Siguiente;
            }
        }

        public int Posicion(int[] ids, int cantidad, int id)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        public void RecorrerNiveles(int origen, out int[] ids, out int[] nivel, out double[] distancia, out double[] tiempo)
        {
            int n = ContarVertices();
            ids = new int[n];
            nivel = new int[n];
            distancia = new double[n];
            tiempo = new double[n];
            bool[] visitado = new bool[n];

            int k = 0;
            Vertice actual = primero;
            while (actual != null)
            {
                ids[k] = actual.Id;
                nivel[k] = -1;
                distancia[k] = 0;
                tiempo[k] = 0;
                visitado[k] = false;
                k++;
                actual = actual.Siguiente;
            }

            int inicio = Posicion(ids, n, origen);
            if (inicio == -1)
            {
                return;
            }

            int[] cola = new int[n];
            int frente = 0;
            int fin = 0;

            visitado[inicio] = true;
            nivel[inicio] = 0;
            cola[fin] = inicio;
            fin++;

            while (frente < fin)
            {
                int posActual = cola[frente];
                frente++;
                Vertice v = BuscarVertice(ids[posActual]);
                Arista a = v.PrimeraArista;
                while (a != null)
                {
                    int posVecino = Posicion(ids, n, a.Destino);
                    if (posVecino != -1 && !visitado[posVecino])
                    {
                        visitado[posVecino] = true;
                        nivel[posVecino] = nivel[posActual] + 1;
                        distancia[posVecino] = distancia[posActual] + a.Distancia;
                        tiempo[posVecino] = tiempo[posActual] + a.Tiempo;
                        cola[fin] = posVecino;
                        fin++;
                    }
                    a = a.Siguiente;
                }
            }
        }
    }
}
