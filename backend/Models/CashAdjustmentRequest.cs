package backend.Models;

import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

public class CashAdjustmentRequest {

    @NotNull
    @Size(max = 50)
    private String adjustmentType;

    @NotNull
    @Size(max = 50)
    private String affectationType;

    @NotNull
    private Long cashDeskId;

    @NotNull
    private Long terminalId;

    @NotNull
    private Long slotId;

    private Boolean touchScreenStatus;

    @NotNull
    @Size(max = 255)
    private String userInput;

    public String getAdjustmentType() {
        return adjustmentType;
    }

    public void setAdjustmentType(String adjustmentType) {
        this.adjustmentType = adjustmentType;
    }

    public String getAffectationType() {
        return affectationType;
    }

    public void setAffectationType(String affectationType) {
        this.affectationType = affectationType;
    }

    public Long getCashDeskId() {
        return cashDeskId;
    }

    public void setCashDeskId(Long cashDeskId) {
        this.cashDeskId = cashDeskId;
    }

    public Long getTerminalId() {
        return terminalId;
    }

    public void setTerminalId(Long terminalId) {
        this.terminalId = terminalId;
    }

    public Long getSlotId() {
        return slotId;
    }

    public void setSlotId(Long slotId) {
        this.slotId = slotId;
    }

    public Boolean getTouchScreenStatus() {
        return touchScreenStatus;
    }

    public void setTouchScreenStatus(Boolean touchScreenStatus) {
        this.touchScreenStatus = touchScreenStatus;
    }

    public String getUserInput() {
        return userInput;
    }

    public void setUserInput(String userInput) {
        this.userInput = userInput;
    }
}