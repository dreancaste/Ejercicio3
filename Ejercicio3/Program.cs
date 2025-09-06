namespace Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Taxi taxi1 = new Taxi(4, "AB123CD", 4, 0);
            taxi1.verGanancia();
            taxi1.TerminarRecorrido(1500);
            taxi1.verGanancia();
            taxi1.TerminarRecorrido(2300);
            taxi1.verGanancia();

            Colectivo_Electrico colectivo1 = new Colectivo_Electrico(40, "EF456GH", 40, "Empresa1", 123, 75);
            colectivo1.Estado();
            colectivo1.ConsultarBateria();

        }

        public class Vehiculo
        {
            public int capacidad_pasajeros;
            public string patente;
            public int asientos;

            public Vehiculo(int capacidad_pasajeros, string patente, int asientos)
            {
                this.capacidad_pasajeros = capacidad_pasajeros;
                this.patente = patente;
                this.asientos = asientos;
            }
            public Vehiculo()
            {
                Console.WriteLine("Constructor Vacio");
            }
        }

        public class Colectivo : Vehiculo
        {
            public string empresa;
            public int nlinea;
            public string ubicacion_actual;

            public Colectivo(int capacidad_pasajeros, string patente, int asientos, string empresa, int nlinea) : base(capacidad_pasajeros, patente, asientos)
            {
                this.empresa = empresa;
                this.nlinea = nlinea;
            }

            public Colectivo()
            {
                Console.WriteLine("Constructor Vacio");
            }
            public void Estado()
            {
                List<string> Ubicaciones = new List<string>() { "Terminal", "Recorrido", "Final de recorrido" };

                ubicacion_actual = Ubicaciones[0];

                Random rnd = new Random();
                ubicacion_actual = Ubicaciones[rnd.Next(Ubicaciones.Count)];

                Console.WriteLine($"El colectivo se encuentra en: {ubicacion_actual}.");
            }

        }

        public class Colectivo_Electrico : Colectivo
        {
            public int bateria;

            public Colectivo_Electrico(int capacidad_pasajeros, string patente, int asientos, string empresa, int nlinea, int bateria) : base(capacidad_pasajeros, patente, asientos, empresa, nlinea)
            {
                this.bateria = bateria;
            }

            public Colectivo_Electrico()
            {
                Console.WriteLine("Constructor Vacio");
            }
            public void ConsultarBateria()
            {
                switch (bateria)
                {
                    case > 80:
                        Console.WriteLine("Perfecto");
                        break;
                    case > 60:
                        Console.WriteLine("Bien");
                        break;
                    case > 40:
                        Console.WriteLine("Regular");
                        break;
                    case > 20:
                        Console.WriteLine("Bajo");
                        break;
                    default:
                        Console.WriteLine("Crítico");
                        break;
                }
            }
        }

        public class Taxi : Vehiculo
        {
            public int ganancia;
            
            public Taxi(int capacidad_pasajeros, string patente, int asientos, int ganancia) : base(capacidad_pasajeros, patente, asientos)
            {
                this.ganancia = 0;
            }
            public Taxi()
            {
                Console.WriteLine("Constructor Vacio");
            }

            public int TerminarRecorrido(int valor)
            {
                return ganancia += valor;
            }

            public void verGanancia()
            {
                Console.WriteLine($"La ganancia actual es de: {ganancia}");
            }
        }
    }
}
