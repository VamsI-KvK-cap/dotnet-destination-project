package backend.DataAccess;

import jakarta.persistence.EntityManager;
import jakarta.persistence.PersistenceContext;
import jakarta.transaction.Transactional;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class CashAdjustmentRepository {

    @PersistenceContext
    private EntityManager entityManager;

    public List<String> getAdjustmentTypes() {
        String query = "SELECT a.adjustmentType FROM AdjustmentTypes a WHERE a.actif = 1";
        return entityManager.createQuery(query, String.class).getResultList();
    }

    public boolean validateCashDesk(String cashDeskId) {
        String query = "SELECT COUNT(c) FROM CashDesks c WHERE c.cashDeskId = :cashDeskId AND c.actif = 1";
        Long count = entityManager.createQuery(query, Long.class)
                .setParameter("cashDeskId", cashDeskId)
                .getSingleResult();
        return count > 0;
    }

    public boolean validateSlotMachine(String slotMachineId) {
        String query = "SELECT COUNT(s) FROM SlotMachines s WHERE s.slotMachineId = :slotMachineId AND s.actif = 1";
        Long count = entityManager.createQuery(query, Long.class)
                .setParameter("slotMachineId", slotMachineId)
                .getSingleResult();
        return count > 0;
    }

    @Transactional
    public void executeSlotHistoryProcedure(String slotMachineId) {
        entityManager.createNativeQuery("CALL GetSlotHistory(:slotMachineId)")
                .setParameter("slotMachineId", slotMachineId)
                .executeUpdate();
    }

    @Transactional
    public void executeFutureSlotsProcedure(String slotMachineId) {
        entityManager.createNativeQuery("CALL GetFutureSlots(:slotMachineId)")
                .setParameter("slotMachineId", slotMachineId)
                .executeUpdate();
    }

    public List<String> getDropAdjustments() {
        String query = "SELECT a.adjustmentType FROM Adjustments a WHERE a.sens = 0 AND a.actif = 1";
        return entityManager.createQuery(query, String.class).getResultList();
    }

    public List<String> getSortieAdjustments() {
        String query = "SELECT a.adjustmentType FROM Adjustments a WHERE a.sens = 1 AND a.actif = 1";
        return entityManager.createQuery(query, String.class).getResultList();
    }
}