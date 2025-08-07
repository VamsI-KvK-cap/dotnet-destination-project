package backend.Models;

import javax.validation.constraints.NotNull;
import javax.validation.constraints.Size;

public class CleanupResult {
    @NotNull
    private boolean success;

    @NotNull
    @Size(max = 255)
    private String message;

    public CleanupResult() {}

    public CleanupResult(boolean success, String message) {
        validateMessage(message);
        this.success = success;
        this.message = message;
    }

    public boolean isSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        validateMessage(message);
        this.message = message;
    }

    private void validateMessage(String message) {
        if (message == null || message.length() > 255) {
            throw new IllegalArgumentException("Message must not be null and must be 255 characters or less.");
        }
    }
}