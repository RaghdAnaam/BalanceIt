using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Firebase;
using Firebase.Database;
using Firebase.Database.Query;

namespace BalanceIt
{
    internal class FirebaseHelper
    {
        FirebaseClient firebase = new FirebaseClient("https://balanceit-9442b-default-rtdb.asia-southeast1.firebasedatabase.app/");

        public async Task AddRecord(string ic,double ia, string dt, double or,  string ops)
        {
            await firebase
                .Child("BudgetRecord")
                .PostAsync(new BudgetRecord() { category = ic, amount = ia, date = dt, result = or, budgetStatus=ops });
        }
        public async Task<List<BudgetRecord>> GetAllBudgetRecord()
        {
            return (await firebase
                .Child("BudgetRecord")
                .OnceAsync<BudgetRecord>()).Select(item => new BudgetRecord
                {
                    
                    category = item.Object.category,
                    amount = item.Object.amount,
                    date = item.Object.date,
                    result = item.Object.result,
                    budgetStatus = item.Object.budgetStatus

                }).ToList();
        }

    }
}
