package backend.Services;

import backend.Repositories.AdjustmentRepository;
import backend.Logging.LoggingService;
import backend.Models.TransactionType;
import java.util.ArrayList;
import java.util.List;

public class ValidationService {

    private final AdjustmentRepository adjustmentRepository;
    private final LoggingService loggingService;

    public ValidationService(AdjustmentRepository adjustmentRepository, LoggingService loggingService) {
        this.adjustmentRepository = adjustmentRepository;
        this.loggingService = loggingService;
    }

    public List<String> validateInput(Integer cashDeskId, List<Integer> slotIds, TransactionType transactionType, String editableTextField) {
        List<String> validationErrors = new ArrayList<>();

        if (cashDeskId == null) {
            validationErrors.add("CashDeskId cannot be null.");
            loggingService.logError("Validation Error: CashDeskId is null.");
            setFocus("CashDeskId");
        } else if (!adjustmentRepository.existsCashDeskId(cashDeskId)) {
            validationErrors.add("Invalid CashDeskId.");
            loggingService.logError("Validation Error: Invalid CashDeskId - " + cashDeskId);
            setFocus("CashDeskId");
        }

        if (slotIds == null || slotIds.isEmpty()) {
            validationErrors.add("SlotIds cannot be null or empty.");
            loggingService.logError("Validation Error: SlotIds are null or empty.");
            setFocus("SlotIds");
        } else {
            for (Integer slotId : slotIds) {
                if (!adjustmentRepository.existsSlotId(slotId)) {
                    validationErrors.add("Invalid SlotId: " + slotId);
                    loggingService.logError("Validation Error: Invalid SlotId - " + slotId);
                    setFocus("SlotIds");
                }
            }
        }

        if (transactionType == null) {
            validationErrors.add("TransactionType cannot be null.");
            loggingService.logError("Validation Error: TransactionType is null.");
            setFocus("TransactionType");
        } else if (!isValidTransactionType(transactionType)) {
            validationErrors.add("Invalid TransactionType.");
            loggingService.logError("Validation Error: Invalid TransactionType - " + transactionType);
            setFocus("TransactionType");
        }

        if (editableTextField == null || editableTextField.trim().isEmpty()) {
            validationErrors.add("Editable text field cannot be empty.");
            loggingService.logError("Validation Error: Editable text field is empty.");
            setFocus("EditableTextField");
        } else if (!isValidEditableTextField(editableTextField)) {
            validationErrors.add("Invalid input in editable text field.");
            loggingService.logError("Validation Error: Invalid input in editable text field - " + editableTextField);
            setFocus("EditableTextField");
        }

        return validationErrors;
    }

    private boolean isValidTransactionType(TransactionType transactionType) {
        // Add logic to validate transaction type based on business rules
        return transactionType.isValid();
    }

    private boolean isValidEditableTextField(String input) {
        // Add logic to validate editable text field input based on business rules
        return input.matches("^[a-zA-Z0-9\\s]+$");
    }

    private void setFocus(String controlName) {
        // Add logic to set focus to the respective control for correction
    }
}