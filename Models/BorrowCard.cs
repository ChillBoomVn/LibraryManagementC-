using System.Text.Json.Serialization;

namespace ProjectPRN222.Models
{
    public class BorrowCard
    {
        public int BorrowID { get; set; }   // 🔑 Primary key

        public int CardID { get; set; }
        public int BookID { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "Borrowed";

        public Card Card { get; set; } = null!;
        [JsonIgnore]
        public Book Book { get; set; } = null!;
    }
}
