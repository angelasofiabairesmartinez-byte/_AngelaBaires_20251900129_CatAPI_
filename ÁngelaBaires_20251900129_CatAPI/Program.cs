using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

public class CatFact
{
    public string fact { get; set; }
    public int length { get; set; }
}

public class CatFactList
{
    public List<CatFact> data { get; set; }
}

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("===============================================");
        Console.WriteLine("Proyecto API Pública - Curiosidades de Gatos");
        Console.WriteLine("Nombre: Ángela Baires");
        Console.WriteLine("Número de cuenta: 20251900129");
        Console.WriteLine("===============================================\n");

        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("Seleccione una opción:");
            Console.WriteLine("1. Mostrar una curiosidad");
            Console.WriteLine("2. Mostrar 3 curiosidades");
            Console.WriteLine("3. Salir");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    await MostrarUnaCuriosidad();
                    break;

                case "2":
                    await MostrarVariasCuriosidades(3);
                    break;

                case "3":
                    continuar = false;
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine();
        }
    }

    public static async Task MostrarUnaCuriosidad()
    {
        using (HttpClient client = new HttpClient())
        {
            try
            {
                string url = "https://catfact.ninja/fact";
                CatFact dato = await client.GetFromJsonAsync<CatFact>(url);

                Console.WriteLine("\n¿Sabías que?");
                Console.WriteLine(dato.fact);
                Console.WriteLine($"(Longitud: {dato.length} caracteres)");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al consumir la API: " + ex.Message);
            }
        }
    }

    public static async Task MostrarVariasCuriosidades(int cantidad)
    {
        using (HttpClient client = new HttpClient())
        {
            try
            {
                string url = $"https://catfact.ninja/facts?limit={cantidad}";
                CatFactList lista = await client.GetFromJsonAsync<CatFactList>(url);

                Console.WriteLine("\n=== Lista de Curiosidades ===");

                foreach (var dato in lista.data)
                {
                    Console.WriteLine("\n¿Sabías que?");
                    Console.WriteLine(dato.fact);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al consumir la API: " + ex.Message);
            }
        }
    }
}