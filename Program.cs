using System;
using System.Collections.Generic;
using System.Linq;

namespace VacunacionCovidConjuntos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int totalCiudadanos = 500;
            const int totalPfizer = 75;
            const int totalAstra = 75;

            // 1) Universo U: 500 ciudadanos ficticios
            HashSet<string> universo = GenerarCiudadanos(totalCiudadanos);

            // 2) Conjuntos vacunados P y A (subconjuntos de U)
            // Usamos una semilla para que siempre te salga igual (reproducible)
            var rng = new Random(2026);

            HashSet<string> pfizer = SeleccionarAleatorios(universo, totalPfizer, rng);
            HashSet<string> astra = SeleccionarAleatorios(universo, totalAstra, rng);

            // 3) Operaciones de teoría de conjuntos
            // Union: vacunados con al menos 1 vacuna
            HashSet<string> vacunados = new HashSet<string>(pfizer);
            vacunados.UnionWith(astra);

            // No vacunados: U \ (P ∪ A)
            HashSet<string> noVacunados = new HashSet<string>(universo);
            noVacunados.ExceptWith(vacunados);

            // Ambas: P ∩ A
            HashSet<string> ambas = new HashSet<string>(pfizer);
            ambas.IntersectWith(astra);

            // Solo Pfizer: P \ A
            HashSet<string> soloPfizer = new HashSet<string>(pfizer);
            soloPfizer.ExceptWith(astra);

            // Solo Astra: A \ P
            HashSet<string> soloAstra = new HashSet<string>(astra);
            soloAstra.ExceptWith(pfizer);

            // 4) Mostrar resultados (resumen + listados)
            Console.WriteLine("=== CAMPAÑA DE VACUNACIÓN COVID-19 (DATOS FICTICIOS) ===\n");

            Console.WriteLine($"Total ciudadanos (U): {universo.Count}");
            Console.WriteLine($"Vacunados Pfizer (P): {pfizer.Count}");
            Console.WriteLine($"Vacunados AstraZeneca (A): {astra.Count}");
            Console.WriteLine($"Vacunados (P ∪ A): {vacunados.Count}");
            Console.WriteLine($"No vacunados U \\ (P ∪ A): {noVacunados.Count}");
            Console.WriteLine($"Ambas (P ∩ A): {ambas.Count}");
            Console.WriteLine($"Solo Pfizer (P \\ A): {soloPfizer.Count}");
            Console.WriteLine($"Solo AstraZeneca (A \\ P): {soloAstra.Count}");

            Console.WriteLine("\n--- LISTADO: NO VACUNADOS ---");
            ImprimirListado(noVacunados);

            Console.WriteLine("\n--- LISTADO: AMBAS DOSIS (P ∩ A) ---");
            ImprimirListado(ambas);

            Console.WriteLine("\n--- LISTADO: SOLO PFIZER (P \\ A) ---");
            ImprimirListado(soloPfizer);

            Console.WriteLine("\n--- LISTADO: SOLO ASTRAZENECA (A \\ P) ---");
            ImprimirListado(soloAstra);

            Console.WriteLine("\n(Enter para salir)");
            Console.ReadLine();
        }

        static HashSet<string> GenerarCiudadanos(int cantidad)
        {
            var ciudadanos = new HashSet<string>();
            for (int i = 1; i <= cantidad; i++)
            {
                ciudadanos.Add($"Ciudadano {i}");
            }
            return ciudadanos;
        }

        static HashSet<string> SeleccionarAleatorios(HashSet<string> universo, int cantidad, Random rng)
        {
            if (cantidad > universo.Count)
                throw new ArgumentException("La cantidad solicitada no puede ser mayor al tamaño del universo.");

            // Convertimos a lista para seleccionar por índice
            List<string> lista = universo.ToList();

            var seleccionados = new HashSet<string>();
            while (seleccionados.Count < cantidad)
            {
                int idx = rng.Next(lista.Count);
                seleccionados.Add(lista[idx]);
            }
            return seleccionados;
        }

        static void ImprimirListado(HashSet<string> conjunto)
        {
            // Ordenado para que se vea bonito
            foreach (var item in conjunto.OrderBy(x => ExtraerNumero(x)))
            {
                Console.WriteLine(item);
            }
        }

        static int ExtraerNumero(string texto)
        {
            // "Ciudadano 123" => 123
            var partes = texto.Split(' ');
            if (partes.Length == 2 && int.TryParse(partes[1], out int n))
                return n;
            return int.MaxValue;
        }
    }
}