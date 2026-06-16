namespace Uber
{
    internal class Arista
    {
        public int Destino { get; set; }
        public double Distancia { get; set; }
        public double Tiempo { get; set; }
        public Arista Siguiente { get; set; }

        public Arista(int destino, double distancia, double tiempo)
        {
            Destino = destino;
            Distancia = distancia;
            Tiempo = tiempo;
            Siguiente = null;
        }
    }
}
