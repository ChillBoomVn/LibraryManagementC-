using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WPF_SERVER.Models
{
    public class BorrowCard
    {
        [Key]
        public int BorrowID { get; set; }   

        [ForeignKey("Card")]
        public int CardID { get; set; }

        [ForeignKey("BookCopy")]
        public int CopyID { get; set; }

        public int BookID { get; set; }


        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }//borrowed,returned,overdue

        // 🔹 Navigation Properties
        public Card Card { get; set; }
        public BookCopy BookCopy { get; set; }

        public Book Book { get; set; } 

    }
}
