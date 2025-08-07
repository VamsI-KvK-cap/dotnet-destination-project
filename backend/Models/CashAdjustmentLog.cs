package backend.Models;

import java.time.LocalDateTime;

public class DestructionLog {
    private LocalDateTime timestamp;
    private String message;
    private Severity severity;
    private String userId;

    public enum Severity {
        msgInfo,
        msgCritical
    }

    public DestructionLog(LocalDateTime timestamp, String message, Severity severity, String userId) {
        this.timestamp = timestamp;
        this.message = message;
        this.severity = severity;
        this.userId = userId;
    }

    public LocalDateTime getTimestamp() {
        return timestamp;
    }

    public void setTimestamp(LocalDateTime timestamp) {
        this.timestamp = timestamp;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public Severity getSeverity() {
        return severity;
    }

    public void setSeverity(Severity severity) {
        this.severity = severity;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public void logMessage() {
        System.out.println("Timestamp: " + timestamp);
        System.out.println("Message: " + message);
        System.out.println("Severity: " + severity);
        System.out.println("UserId: " + userId);
    }
}