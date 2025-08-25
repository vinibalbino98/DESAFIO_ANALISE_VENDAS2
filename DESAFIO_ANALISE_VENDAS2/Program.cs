
using DESAFIO_ANALISE_VENDAS2.Entities;
using System.Globalization;

namespace DESAFIO_ANALISE_VENDAS2 {
    internal class Program {
        static void Main(string[] args) {
            CultureInfo CI = CultureInfo.InvariantCulture;
            try {
                //string sourcePath = "C:\Users\vinib\OneDrive\Área de Trabalho\base_de_dados.csv"

                Console.Write("Entre o caminho do arquivo: ");
                string sourcePath = Console.ReadLine();

                PulaLinha();

                List<Sale> list = new List<Sale>();

                using(StreamReader sr = File.OpenText(sourcePath)) {
                    while(!sr.EndOfStream) {
                        string[] dados = sr.ReadLine().Split(',');

                        int month = int.Parse(dados[0]);
                        int year = int.Parse(dados[1]);
                        string seller = dados[2];
                        int items = int.Parse(dados[3]);
                        double total = double.Parse(dados[4], CI);

                        list.Add(new Sale(month, year, seller, items, total));
                    }
                }

                // Obter nomes únicos de vendedores usando HashSet
                HashSet<string> sellers = new HashSet<string>();
                foreach(Sale sale in list) {
                    sellers.Add(sale.Seller);
                }

                PulaLinha();
                Console.WriteLine("Total de vendas por vendedor:");

                // Calcular total vendido por vendedor usando LINQ
                foreach(string seller in sellers.OrderBy(s => s)) {
                    double totalVendido = list
                        .Where(p => p.Seller == seller)
                        .Sum(p => p.Total);

                    Console.WriteLine($"{seller}: {totalVendido.ToString("F2", CI)}");
                }

            }
            catch(Exception ex) {
                Console.WriteLine("--------------------------------------------------------");
                Console.WriteLine($"Erro ocorrido: {ex.Message}");
            }
        }

        static void PulaLinha() {
            Console.WriteLine();
        }
    }
}
