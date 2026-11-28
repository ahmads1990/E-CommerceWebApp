namespace E_CommerceWebApp.Models
{
    public class Prefecture
    {
        public int PrefectureID { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(10)]
        public string Kanji { get; set; }
        [MaxLength(50)]
        public string Region { get; set; }
        // nav prop
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
