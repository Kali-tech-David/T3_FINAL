namespace Uber
{
    internal class Vertice
    {
        public int Id { get; set; }
        public Arista PrimeraArista { get; set; }
        public Vertice Siguiente { get; set; }

        public Vertice(int id)
        {
            Id = id;
            PrimeraArista = null;
            Siguiente = null;
        }
    }
}
