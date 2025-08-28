using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ExpensesTracker.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public int Value { get; set; }

        [Required]
        public string? Description { get; set; }
    }
}