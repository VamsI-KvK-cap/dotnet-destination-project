package backend.Models;

import javax.validation.constraints.NotNull;
import javax.validation.constraints.Pattern;

public class AdjustmentRequest {

    @NotNull
    private String adjustmentType;

    private String cashDeskId;

    private String slotId;

    private String terminalId;

    public AdjustmentRequest(@NotNull String adjustmentType, String cashDeskId, String slotId, String terminalId) {
        this.adjustmentType = adjustmentType;
        this.cashDeskId = cashDeskId;
        this.slotId = slotId;
        this.terminalId = terminalId;
    }

    public String getAdjustmentType() {
        return adjustmentType;
    }

    public void setAdjustmentType(String adjustmentType) {
        this.adjustmentType = adjustmentType;
    }

    public String getCashDeskId() {
        return cashDeskId;
    }

    public void setCashDeskId(String cashDeskId) {
        this.cashDeskId = cashDeskId;
    }

    public String getSlotId() {
        return slotId;
    }

    public void setSlotId(String slotId) {
        this.slotId = slotId;
    }

    public String getTerminalId() {
        return terminalId;
    }

    public void setTerminalId(String terminalId) {
        this.terminalId = terminalId;
    }

    public boolean isValidAdjustmentRequest() {
        if (adjustmentType == null || adjustmentType.isEmpty()) {
            return false;
        }
        if (cashDeskId == null && slotId == null && terminalId == null) {
            return false;
        }
        return true;
    }
}