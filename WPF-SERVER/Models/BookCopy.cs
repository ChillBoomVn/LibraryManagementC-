using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WPF_SERVER.Models
{
    public class BookCopy
    {
        [Key]
        public int CopyID { get; set; }

        [ForeignKey("Book")]
        public int BookID { get; set; }

        [Required, MaxLength(50)]
        public string Barcode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Available"; // Available, Borrowed, Lost, Damaged

        [MaxLength(100)]
        public string? Location { get; set; }

        public DateTime CreatedAt { get; set; }

        // 🔗 Quan hệ
        public Book Book { get; set; } = null!;
        public ICollection<BorrowCard> BorrowCards { get; set; } = new List<BorrowCard>();
    }
}
