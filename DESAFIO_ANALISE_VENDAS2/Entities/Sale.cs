using System.Globalization;
using System.Text;

namespace DESAFIO_ANALISE_VENDAS2.Entities {
    internal class Sale {
        CultureInfo CI = CultureInfo.InvariantCulture;

        public int Month { get; set; }
        public int Year { get; set; }
        public string Seller { get; set; }
        public int Items { get; set; }
        public double Total { get; set; }

        public Sale() { }

        public Sale(int month, int year, string seller, int items, double total) {
            Month = month;
            Year = year;
            Seller = seller;
            Items = items;
            Total = total;
        }

        public double AveragePrice() {
            return Total / Items;
        }

        public override string ToString() {
            StringBuilder sb = new StringBuilder();

            sb.Append($"{Month}/{Year}, {Seller}, {Items}, {Total}, pm = {AveragePrice().ToString("F2", CI)}");

            return sb.ToString();
        }
    }
}
