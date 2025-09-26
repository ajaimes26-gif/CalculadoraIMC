using System;
using System.Globalization;
using System.Runtime.CompilerServices;

internal class Program
{
    private static void Main(string[] args)
    {
        Persona persona = new Persona();
        double imc = persona.CalcularIMC();
        Console.WriteLine($"\nIMC de {persona.Nombre}: {imc:F2}");
        persona.MostrarClasificacionIMC(imc);
    }
}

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

        Console.Write("Ingrese su género: ");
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
            Console.WriteLine("Valor invalido. Intente nuevamente con punto o coma para decimales.");
        }
    }

    public double CalcularIMC()
    {
        return Peso / (Altura * Altura);
    }

    public void MostrarClasificacionIMC(double imc)
    {
        string composicion = "";
        string riesgo = "";

        if (imc < 18.5)
        {
            composicion = "Bajo peso";
            riesgo = "Riesgo de deficiencias nutricionales, anemia y osteoporosis.";
        }
        else if (imc < 25)
        {
            composicion = "Normal";
            riesgo = "Riesgo bajo; estado saludable.";
        }
        else if (imc < 30)
        {
            composicion = "Sobrepeso";
            riesgo = "Riesgo aumentado de enfermedades cardiovasculares, hipertensión y diabetes.";
        }
        else if (imc < 35)
        {
            composicion = "Obesidad Tipo I (moderada)";
            riesgo = "Riesgo alto de diabetes tipo 2, hipertensión y problemas cardiovasculares.";
        }
        else if (imc < 40)
        {
            composicion = "Obesidad Tipo II (severa)";
            riesgo = "Riesgo muy alto de complicaciones graves: infartos, apnea del sueño, artrosis.";
        }
        else
        {
            composicion = "Obesidad Tipo III (mórbida)";
            riesgo = "Riesgo extremadamente alto: enfermedades cardiovasculares, metabólicas y mayor mortalidad.";
        }

        Console.WriteLine($"Composición corporal: {composicion}");
        Console.WriteLine($"Riesgo asociado: {riesgo}");
    }
}
