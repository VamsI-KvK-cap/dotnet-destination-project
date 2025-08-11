package backend.Services;

import backend.Data.DatabaseContext;
import backend.Models.Terminal;
import org.springframework.stereotype.Service;
import org.springframework.beans.factory.annotation.Autowired;

import java.util.List;
import java.util.concurrent.CompletableFuture;
import javax.persistence.EntityManager;
import javax.persistence.PersistenceContext;
import javax.persistence.TypedQuery;

@Service
public class TerminalService {

    @PersistenceContext
    private EntityManager entityManager;

    @Autowired
    public TerminalService(DatabaseContext databaseContext) {
        this.entityManager = databaseContext.getEntityManager();
    }

    public CompletableFuture<List<Terminal>> getTerminalsByCashDeskIdAsync(Long cashDeskId) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                String query = "SELECT t FROM Terminal t WHERE t.cashDeskId = :cashDeskId";
                TypedQuery<Terminal> typedQuery = entityManager.createQuery(query, Terminal.class);
                typedQuery.setParameter("cashDeskId", cashDeskId);
                return typedQuery.getResultList();
            } catch (Exception e) {
                throw new RuntimeException("Error retrieving terminals by cash desk ID", e);
            }
        });
    }
}