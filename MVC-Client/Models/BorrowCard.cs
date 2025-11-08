
﻿
using MVC_Client.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MVC_Client.Models
{
    public class BorrowCard
    {
        public int BorrowID { get; set; }

        [ForeignKey("Card")]
        public int CardID { get; set; }

        [ForeignKey("BookCopy")]
        public int CopyID { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }

        // 🔹 Navigation Properties
        public Card Card { get; set; }
        public BookCopy BookCopy { get; set; }


        public int BorrowCount {  get; set; }
        public string BookTitle {  get; set; }

    }
}


