package backend.Repositories;

import backend.Models.Adjustment;
import backend.Models.CashDesk;
import backend.Models.SlotMachine;
import backend.Models.AdjustmentType;
import org.springframework.stereotype.Repository;
import org.springframework.beans.factory.annotation.Autowired;
import javax.persistence.EntityManager;
import javax.persistence.PersistenceContext;
import javax.transaction.Transactional;
import java.util.List;

@Repository
public class AdjustmentRepository {

    @PersistenceContext
    private EntityManager entityManager;

    @Transactional
    public boolean cashDeskExists(Long cashDeskId) {
        String query = "SELECT COUNT(c) FROM CashDesk c WHERE c.id = :cashDeskId";
        Long count = (Long) entityManager.createQuery(query)
                .setParameter("cashDeskId", cashDeskId)
                .getSingleResult();
        return count > 0;
    }

    @Transactional
    public boolean slotMachineExists(Long slotMachineId) {
        String query = "SELECT COUNT(s) FROM SlotMachine s WHERE s.id = :slotMachineId";
        Long count = (Long) entityManager.createQuery(query)
                .setParameter("slotMachineId", slotMachineId)
                .getSingleResult();
        return count > 0;
    }

    @Transactional
    public boolean validateCashDeskAndSlotMachine(Long cashDeskId, Long slotMachineId) {
        return cashDeskExists(cashDeskId) && slotMachineExists(slotMachineId);
    }

    @Transactional
    public List<Long> filterExistingCashDeskIds(List<Long> cashDeskIds) {
        String query = "SELECT c.id FROM CashDesk c WHERE c.id IN :cashDeskIds";
        return entityManager.createQuery(query, Long.class)
                .setParameter("cashDeskIds", cashDeskIds)
                .getResultList();
    }

    @Transactional
    public List<Long> filterExistingSlotMachineIds(List<Long> slotMachineIds) {
        String query = "SELECT s.id FROM SlotMachine s WHERE s.id IN :slotMachineIds";
        return entityManager.createQuery(query, Long.class)
                .setParameter("slotMachineIds", slotMachineIds)
                .getResultList();
    }

    @Transactional
    public List<AdjustmentType> getAdjustmentTypes() {
        String query = "SELECT a FROM AdjustmentType a";
        return entityManager.createQuery(query, AdjustmentType.class).getResultList();
    }

    @Transactional
    public void insertCashAdjustment(Adjustment adjustment) {
        entityManager.persist(adjustment);
    }

    @Transactional
    public void insertCashAdjustments(List<Adjustment> adjustments) {
        for (Adjustment adjustment : adjustments) {
            entityManager.persist(adjustment);
        }
    }
}