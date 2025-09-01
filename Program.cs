using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Linq;
using System.Globalization;

class Program
{
    static Dictionary<string,string> esToEn = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    static Dictionary<string,string> enToEs = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    const string DataFile = "diccionario.json";
    static readonly CultureInfo Culture = new CultureInfo("es-ES");

    static void Main()
    {
        CargarDiccionario();
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            var op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    Traducir();
                    Pausa();
                    break;
                case "2":
                    AgregarPalabra();
                    GuardarDiccionario();
                    Pausa();
                    break;
                case "0":
                    GuardarDiccionario();
                    return;
                default:
                    Console.WriteLine("Opción no válida.");
                    Pausa();
                    break;
            }
            Console.Clear();
        }
    }

    static void Traducir()
    {
        Console.WriteLine("\nDirección de traducción:");
        Console.WriteLine("1. Español → Inglés");
        Console.WriteLine("2. Inglés → Español");
        Console.Write("Elija 1 o 2: ");
        var dir = Console.ReadLine();

        Console.Write("Ingrese la frase: ");
        var frase = Console.ReadLine() ?? "";

        var dict = dir == "2" ? enToEs : esToEn;

        string resultado = TraducirFrase(frase, dict);
        Console.WriteLine("\nTraducción (parcial si faltan palabras):");
        Console.WriteLine(resultado);
    }

    static string TraducirFrase(string input, Dictionary<string,string> dict)
    {
        return Regex.Replace(input, @"\p{L}+", m =>
        {
            string original = m.Value;
            string lower = original.ToLower(Culture);

            if (dict.TryGetValue(lower, out var mapped))
            {
                return AjustarMayusculas(original, mapped);
            }
            return original;
        });
    }

    static string AjustarMayusculas(string plantilla, string palabra)
    {
        if (plantilla.All(char.IsUpper))
            return palabra.ToUpper(Culture);
        if (char.IsUpper(plantilla[0]) && plantilla.Skip(1).All(char.IsLower))
            return char.ToUpper(palabra[0], Culture) + (palabra.Length > 1 ? palabra.Substring(1).ToLower(Culture) : "");
        return palabra.ToLower(Culture);
    }

    static void AgregarPalabra()
    {
        Console.WriteLine("\nSeleccione la dirección:");
        Console.WriteLine("1. Español → Inglés");
        Console.WriteLine("2. Inglés → Español");
        Console.Write("Elija 1 o 2: ");
        var dir = Console.ReadLine();

        if (dir == "2")
        {
            Console.Write("Palabra en inglés: ");
            var en = (Console.ReadLine() ?? "").Trim();
            Console.Write("Equivalente en español: ");
            var es = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(en) || string.IsNullOrWhiteSpace(es))
            {
                Console.WriteLine("Entradas inválidas.");
                return;
            }
            enToEs[en.ToLower(Culture)] = es.ToLower(Culture);
            esToEn[es.ToLower(Culture)] = en.ToLower(Culture);
            Console.WriteLine($"Agregado: {en} ↔ {es}");
        }
        else
        {
            Console.Write("Palabra en español: ");
            var es = (Console.ReadLine() ?? "").Trim();
            Console.Write("Equivalente en inglés: ");
            var en = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(en) || string.IsNullOrWhiteSpace(es))
            {
                Console.WriteLine("Entradas inválidas.");
                return;
            }
            esToEn[es.ToLower(Culture)] = en.ToLower(Culture);
            enToEs[en.ToLower(Culture)] = es.ToLower(Culture);
            Console.WriteLine($"Agregado: {es} ↔ {en}");
        }
    }

    static void CargarDiccionario()
    {
        if (File.Exists(DataFile))
        {
            try
            {
                var json = File.ReadAllText(DataFile);
                var data = JsonSerializer.Deserialize<DicData>(json);
                esToEn = new Dictionary<string,string>(data?.EsToEn ?? new(), StringComparer.OrdinalIgnoreCase);
                enToEs = new Dictionary<string,string>(data?.EnToEs ?? new(), StringComparer.OrdinalIgnoreCase);
                if (esToEn.Count == 0 || enToEs.Count == 0)
                {
                    InicializarBase();
                }
            }
            catch
            {
                Console.WriteLine("No se pudo leer el archivo de diccionario. Se usará la base por defecto.");
                InicializarBase();
            }
        }
        else
        {
            InicializarBase();
        }
    }

    static void GuardarDiccionario()
    {
        try
        {
            var data = new DicData { EsToEn = esToEn, EnToEs = enToEs };
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(DataFile, json);
        }
        catch
        {
            Console.WriteLine("No se pudo guardar el diccionario (se seguirá usando en memoria).");
        }
    }

    static void InicializarBase()
    {
        var pares = new (string es, string en)[]
        {
            ("tiempo","time"),
            ("persona","person"),
            ("año","year"),
            ("camino","way"),
            ("día","day"),
            ("cosa","thing"),
            ("hombre","man"),
            ("mundo","world"),
            ("vida","life"),
            ("mano","hand"),
            ("parte","part"),
            ("niño","child"),
            ("ojo","eye"),
            ("mujer","woman"),
            ("lugar","place"),
            ("trabajo","work"),
            ("semana","week"),
            ("caso","case"),
            ("punto","point"),
            ("gobierno","government"),
            ("empresa","company")
        };

        foreach (var (es, en) in pares)
        {
            esToEn[es] = en;
            enToEs[en] = es;
        }
        // Nota: Si quieres que "forma" también traduzca a "way", agrega luego con la opción 2 del menú.
    }

    static void Pausa()
    {
        Console.WriteLine("\nPresiona ENTER para continuar...");
        Console.ReadLine();
    }

    class DicData
    {
        public Dictionary<string,string> EsToEn { get; set; } = new();
        public Dictionary<string,string> EnToEs { get; set; } = new();
    }
}
