package backend.Repositories;

import backend.Models.AdjustmentType;
import backend.Models.CashDesk;
import backend.Models.Terminal;
import org.springframework.stereotype.Repository;
import org.springframework.beans.factory.annotation.Autowired;
import javax.persistence.EntityManager;
import javax.persistence.StoredProcedureQuery;
import javax.persistence.TypedQuery;
import java.util.List;

@Repository
public class CashAdjustmentRepository {

    @Autowired
    private EntityManager entityManager;

    public List<AdjustmentType> getAdjustmentTypes() {
        String query = "SELECT a FROM AdjustmentType a WHERE a.isActive = true";
        TypedQuery<AdjustmentType> typedQuery = entityManager.createQuery(query, AdjustmentType.class);
        return typedQuery.getResultList();
    }

    public List<CashDesk> getCashDesks() {
        String query = "SELECT c FROM CashDesk c WHERE c.isActive = true";
        TypedQuery<CashDesk> typedQuery = entityManager.createQuery(query, CashDesk.class);
        return typedQuery.getResultList();
    }

    public List<Terminal> getTerminals() {
        String query = "SELECT t FROM Terminal t WHERE t.isActive = true";
        TypedQuery<Terminal> typedQuery = entityManager.createQuery(query, Terminal.class);
        return typedQuery.getResultList();
    }

    public List<Object[]> executeSlotDataProcedure(String parameter1, int parameter2) {
        StoredProcedureQuery storedProcedureQuery = entityManager.createStoredProcedureQuery("GetSlotData");
        storedProcedureQuery.registerStoredProcedureParameter("Parameter1", String.class, javax.persistence.ParameterMode.IN);
        storedProcedureQuery.registerStoredProcedureParameter("Parameter2", Integer.class, javax.persistence.ParameterMode.IN);
        storedProcedureQuery.setParameter("Parameter1", parameter1 != null ? parameter1 : "");
        storedProcedureQuery.setParameter("Parameter2", parameter2 > 0 ? parameter2 : 0);
        return storedProcedureQuery.getResultList();
    }
}