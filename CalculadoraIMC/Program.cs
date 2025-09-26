using System;
using System.Globalization;

public class Persona
{
    public string Nombre { get; set; }
    public double Peso { get; set; }
    public double Altura { get; set; }

    public int Edad { get; set; }
    public string Genero { get; set; }
    public string Ocupacion { get; set; }
    public string Nacionalidad { get; set; }
    public string EstadoCivil { get; set; }

    public Persona()
    {
        Console.Write("Ingrese el nombre: ");
        Nombre = Console.ReadLine();

        Peso = LeerDouble("Ingrese el peso (kg): ");
        Altura = LeerDouble("Ingrese la altura (m): ");

        Console.Write("Ingrese la edad: ");
        Edad = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el género: ");
        Genero = Console.ReadLine();

        Console.Write("Ingrese la ocupación: ");
        Ocupacion = Console.ReadLine();

        Console.Write("Ingrese la nacionalidad: ");
        Nacionalidad = Console.ReadLine();

        Console.Write("Ingrese el estado civil: ");
        EstadoCivil = Console.ReadLine();
    }

    private double LeerDouble(string mensaje)
    {
        double valor;
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            if (double.TryParse(entrada.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out valor) && valor > 0)
                return valor;
            Console.WriteLine("Valor inválido. Intente de nuevo usando punto o coma para decimales.");
        }
    }

    public double CalcularIMC()
    {
        return Peso / (Altura * Altura);
    }
}
