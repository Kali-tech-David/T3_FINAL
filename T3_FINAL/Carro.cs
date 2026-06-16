namespace Uber
{
    internal class Carro
    {
        public string Placa { get; set; }
        public string Color { get; set; }
        public string Tipo { get; set; }
        public double SolesXMin { get; set; }
        public int Vertice { get; set; }

        public Carro()
        {
            Placa = "";
            Color = "";
            Tipo = "";
            SolesXMin = 0;
            Vertice = -1;
        }
    }
}
