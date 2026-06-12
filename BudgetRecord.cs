using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BalanceIt
{
    public class BudgetRecord
    {
        public string category { get; set; } = string.Empty;
        public double amount { get; set; }
        public string date { get; set; } = string.Empty;
        public double result { get; set; }
        public string budgetStatus { get; set; } = string.Empty;

     
    }
}
