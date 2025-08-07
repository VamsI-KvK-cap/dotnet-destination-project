package backend.Models;

import javax.validation.constraints.NotNull;

public class ValidationResponse {
    private boolean isValid;
    private String errorMessage;

    public ValidationResponse() {}

    public ValidationResponse(boolean isValid, String errorMessage) {
        this.isValid = isValid;
        this.errorMessage = errorMessage;
    }

    public boolean getIsValid() {
        return isValid;
    }

    public void setIsValid(boolean isValid) {
        this.isValid = isValid;
    }

    public String getErrorMessage() {
        return errorMessage;
    }

    public void setErrorMessage(String errorMessage) {
        this.errorMessage = errorMessage;
    }

    public static ValidationResponse validate(@NotNull Object input) {
        if (input == null) {
            return new ValidationResponse(false, "Input cannot be null.");
        }
        return new ValidationResponse(true, null);
    }
}