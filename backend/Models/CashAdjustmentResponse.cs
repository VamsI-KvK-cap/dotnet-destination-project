package backend.Models;

import java.util.List;
import java.util.Objects;

public class CashAdjustmentResponse {
    private boolean isSuccess;
    private String message;
    private List<String> errorMessages;
    private Object additionalData;

    public boolean getIsSuccess() {
        return isSuccess;
    }

    public void setIsSuccess(boolean isSuccess) {
        this.isSuccess = isSuccess;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        if (message == null || message.trim().isEmpty()) {
            throw new IllegalArgumentException("Message cannot be null or empty.");
        }
        this.message = message;
    }

    public List<String> getErrorMessages() {
        return errorMessages;
    }

    public void setErrorMessages(List<String> errorMessages) {
        if (errorMessages != null && errorMessages.stream().anyMatch(Objects::isNull)) {
            throw new IllegalArgumentException("Error messages list cannot contain null values.");
        }
        this.errorMessages = errorMessages;
    }

    public Object getAdditionalData() {
        return additionalData;
    }

    public void setAdditionalData(Object additionalData) {
        this.additionalData = additionalData;
    }
}