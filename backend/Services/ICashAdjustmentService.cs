package backend.Services;

import java.util.concurrent.CompletableFuture;

public interface ICashAdjustmentService {
    CompletableFuture<Void> DestroyCashAdjustmentAsync(String adjustmentId);
    boolean ValidateCashDeskSelection(String cashDeskId);
    boolean ValidateSlotMachineSelection(String slotMachineId);
}