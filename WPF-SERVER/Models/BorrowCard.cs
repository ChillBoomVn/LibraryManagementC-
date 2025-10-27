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

<<<<<<< HEAD
=======
        public int BookID { get; set; }


>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        [MaxLength(50)]
<<<<<<< HEAD
        public string Status { get; set; }
=======
        public string Status { get; set; }//borrowed,returned,overdue
>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526

        // 🔹 Navigation Properties
        public Card Card { get; set; }
        public BookCopy BookCopy { get; set; }
<<<<<<< HEAD
=======

        public Book Book { get; set; } 

>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526
    }
}
