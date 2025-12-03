namespace Webshop.Model
{
    public class Category
    {
        public int Id { get; set; }
        public string Nev { get; set; } = string.Empty;
    }

    public class Product
    {
        public int Id { get; set; }
        public string Nev { get; set; } = string.Empty;
        public decimal Ar { get; set; }
        public string Leiras { get; set; } = string.Empty;
        public int KategoriaId { get; set; }
    }

}
