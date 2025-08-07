package backend.Models;

import jakarta.validation.constraints.NotNull;

public class ValidationRequest {
    private Integer cashDeskId;
    private Integer slotMachineId;
    @NotNull
    private String transactionType;

    public Integer getCashDeskId() {
        return cashDeskId;
    }

    public void setCashDeskId(Integer cashDeskId) {
        this.cashDeskId = cashDeskId;
    }

    public Integer getSlotMachineId() {
        return slotMachineId;
    }

    public void setSlotMachineId(Integer slotMachineId) {
        this.slotMachineId = slotMachineId;
    }

    public String getTransactionType() {
        return transactionType;
    }

    public void setTransactionType(String transactionType) {
        this.transactionType = transactionType;
    }
}