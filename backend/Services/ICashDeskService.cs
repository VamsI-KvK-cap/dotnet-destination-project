package backend.Services;

using System.Collections.Generic;
using backend.Models;

public interface ICashDeskService
{
    List<CashDesk> GetCashDesks();
}

public class CashDeskService : ICashDeskService
{
    public List<CashDesk> GetCashDesks()
    {
        // Implementation logic for retrieving cash desks
        return new List<CashDesk>
        {
            new CashDesk { Id = 1, Name = "Main Cash Desk" },
            new CashDesk { Id = 2, Name = "Secondary Cash Desk" }
        };
    }
}