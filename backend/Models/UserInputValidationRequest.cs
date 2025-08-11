package backend.Models;

import javax.validation.constraints.Required;

public class UserInputValidationRequest {
    @Required
    private int CashDeskId;

    @Required
    private int SlotMachineId;

    public int getCashDeskId() {
        return CashDeskId;
    }

    public void setCashDeskId(int CashDeskId) {
        this.CashDeskId = CashDeskId;
    }

    public int getSlotMachineId() {
        return SlotMachineId;
    }

    public void setSlotMachineId(int SlotMachineId) {
        this.SlotMachineId = SlotMachineId;
    }
}