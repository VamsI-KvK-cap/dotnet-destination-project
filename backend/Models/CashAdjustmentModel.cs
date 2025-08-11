package backend.Models;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import javax.validation.constraints.NotNull;
import javax.validation.constraints.Positive;
import javax.validation.constraints.Size;
import java.time.LocalDateTime;
import java.util.List;

public class CashAdjustmentModel {

    public static class AdjustmentType {
        @NotNull
        private int adjustmentTypeId;

        @NotNull
        @Size(min = 1, max = 100)
        private String name;

        @Size(max = 255)
        private String motif;

        @NotNull
        @Size(min = 1, max = 50)
        private String sens;

        private boolean actif;

        @NotNull
        @Size(min = 1, max = 50)
        private String status;

        public int getAdjustmentTypeId() {
            return adjustmentTypeId;
        }

        public void setAdjustmentTypeId(int adjustmentTypeId) {
            this.adjustmentTypeId = adjustmentTypeId;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getMotif() {
            return motif;
        }

        public void setMotif(String motif) {
            this.motif = motif;
        }

        public String getSens() {
            return sens;
        }

        public void setSens(String sens) {
            this.sens = sens;
        }

        public boolean isActif() {
            return actif;
        }

        public void setActif(boolean actif) {
            this.actif = actif;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }
    }

    public static class CashDesk {
        @NotNull
        private int cashDeskId;

        @NotNull
        @Size(min = 1, max = 100)
        private String name;

        @NotNull
        @Size(min = 1, max = 50)
        private String status;

        public int getCashDeskId() {
            return cashDeskId;
        }

        public void setCashDeskId(int cashDeskId) {
            this.cashDeskId = cashDeskId;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }
    }

    public static class Terminal {
        @NotNull
        private int terminalId;

        @NotNull
        @Size(min = 1, max = 100)
        private String name;

        @NotNull
        @Size(min = 1, max = 50)
        private String status;

        public int getTerminalId() {
            return terminalId;
        }

        public void setTerminalId(int terminalId) {
            this.terminalId = terminalId;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }
    }

    public static class SlotMachine {
        @NotNull
        private int slotMachineId;

        @NotNull
        private int slotId;

        @NotNull
        @Size(min = 1, max = 100)
        private String slotName;

        private List<String> history;

        private List<String> futureData;

        public int getSlotMachineId() {
            return slotMachineId;
        }

        public void setSlotMachineId(int slotMachineId) {
            this.slotMachineId = slotMachineId;
        }

        public int getSlotId() {
            return slotId;
        }

        public void setSlotId(int slotId) {
            this.slotId = slotId;
        }

        public String getSlotName() {
            return slotName;
        }

        public void setSlotName(String slotName) {
            this.slotName = slotName;
        }

        public List<String> getHistory() {
            return history;
        }

        public void setHistory(List<String> history) {
            this.history = history;
        }

        public List<String> getFutureData() {
            return futureData;
        }

        public void setFutureData(List<String> futureData) {
            this.futureData = futureData;
        }
    }

    public static class CashAdjustment {
        @NotNull
        private AdjustmentType adjustmentType;

        @NotNull
        private int cashDeskId;

        @NotNull
        private int terminalId;

        @NotNull
        private int slotId;

        @NotNull
        @Positive
        private double amount;

        @NotNull
        private LocalDateTime timestamp;

        @Size(max = 255)
        private String userInput;

        public AdjustmentType getAdjustmentType() {
            return adjustmentType;
        }

        public void setAdjustmentType(AdjustmentType adjustmentType) {
            this.adjustmentType = adjustmentType;
        }

        public int getCashDeskId() {
            return cashDeskId;
        }

        public void setCashDeskId(int cashDeskId) {
            this.cashDeskId = cashDeskId;
        }

        public int getTerminalId() {
            return terminalId;
        }

        public void setTerminalId(int terminalId) {
            this.terminalId = terminalId;
        }

        public int getSlotId() {
            return slotId;
        }

        public void setSlotId(int slotId) {
            this.slotId = slotId;
        }

        public double getAmount() {
            return amount;
        }

        public void setAmount(double amount) {
            this.amount = amount;
        }

        public LocalDateTime getTimestamp() {
            return timestamp;
        }

        public void setTimestamp(LocalDateTime timestamp) {
            this.timestamp = timestamp;
        }

        public String getUserInput() {
            return userInput;
        }

        public void setUserInput(String userInput) {
            this.userInput = userInput;
        }
    }
}