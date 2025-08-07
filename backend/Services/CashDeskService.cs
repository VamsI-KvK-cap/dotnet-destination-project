package backend.Services;

import System.Collections.Generic;
import System.Linq;
import backend.Models.CashDesk;
import Microsoft.EntityFrameworkCore;

public class CashDeskService implements ICashDeskService {
    private final ApplicationDbContext _context;

    public CashDeskService(ApplicationDbContext context) {
        this._context = context;
    }

    @Override
    public List<CashDesk> GetCashDesks() {
        try {
            return _context.CashDesks
                .Select(cashDesk -> new CashDesk {
                    Id = cashDesk.Id,
                    Name = cashDesk.Name,
                    Location = cashDesk.Location
                })
                .ToList();
        } catch (Exception ex) {
            throw new RuntimeException("An error occurred while retrieving cash desks.", ex);
        }
    }
}