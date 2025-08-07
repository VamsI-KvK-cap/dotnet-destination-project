package backend.Models;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Column;
import jakarta.persistence.Table;

@Entity
@Table(name = "AdjustmentTypes")
public class AdjustmentType {

    @Id
    @Column(name = "AdjustmentTypeId", nullable = false)
    private int adjustmentTypeId;

    @Column(name = "Description", nullable = true)
    private String description;

    public int getAdjustmentTypeId() {
        return adjustmentTypeId;
    }

    public void setAdjustmentTypeId(int adjustmentTypeId) {
        this.adjustmentTypeId = adjustmentTypeId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}