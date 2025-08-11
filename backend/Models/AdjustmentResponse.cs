package backend.Models;

import java.util.HashMap;
import java.util.Map;

public class AdjustmentResponse {
    private boolean isValid;
    private String feedback;
    private Map<String, String> validationErrors;

    public AdjustmentResponse() {
        this.validationErrors = new HashMap<>();
    }

    public AdjustmentResponse(boolean isValid, String feedback) {
        this.isValid = isValid;
        this.feedback = feedback;
        this.validationErrors = new HashMap<>();
    }

    public boolean getIsValid() {
        return isValid;
    }

    public void setIsValid(boolean isValid) {
        this.isValid = isValid;
    }

    public String getFeedback() {
        return feedback;
    }

    public void setFeedback(String feedback) {
        this.feedback = feedback;
    }

    public Map<String, String> getValidationErrors() {
        return validationErrors;
    }

    public void addValidationError(String field, String errorMessage) {
        this.validationErrors.put(field, errorMessage);
    }

    public void processRequest(Map<String, String> requestData) {
        this.validationErrors.clear();
        this.isValid = true;

        for (Map.Entry<String, String> entry : requestData.entrySet()) {
            if (entry.getValue() == null || entry.getValue().isEmpty()) {
                this.isValid = false;
                this.addValidationError(entry.getKey(), "Field cannot be empty");
            }
        }

        if (this.isValid) {
            this.feedback = "Request processed successfully.";
        } else {
            this.feedback = "Request contains validation errors.";
        }
    }
}