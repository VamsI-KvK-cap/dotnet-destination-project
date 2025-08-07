package backend.Controllers;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;
import javax.validation.constraints.NotNull;

@RestController
@RequestMapping("/api/logging")
@Validated
public class LoggingController {

    private final LoggingService loggingService;

    @Autowired
    public LoggingController(LoggingService loggingService) {
        this.loggingService = loggingService;
    }

    @PostMapping
    public ResponseEntity<Void> logSystemEvent(@RequestBody @Valid LogEntry logEntry) {
        if (logEntry.getEventDetails() == null || !logEntry.isCashAdjustmentFormShown()) {
            return ResponseEntity.status(HttpStatus.BAD_REQUEST).build();
        }
        try {
            loggingService.logSystemEvent(logEntry);
            return ResponseEntity.ok().build();
        } catch (Exception e) {
            throw new LoggingException("Error occurred while logging system event", e);
        }
    }

    @PostMapping("/logUserAction")
    public ResponseEntity<Void> logUserAction(@RequestBody @Valid UserActionLog userActionLog) {
        if (userActionLog.getActionType() == null || userActionLog.getUserId() == null) {
            return ResponseEntity.status(HttpStatus.BAD_REQUEST).build();
        }
        try {
            loggingService.logUserAction(userActionLog);
            return ResponseEntity.status(HttpStatus.CREATED).build();
        } catch (Exception e) {
            throw new LoggingException("Error occurred while logging user action", e);
        }
    }

    @ExceptionHandler(LoggingException.class)
    public ResponseEntity<String> handleLoggingException(LoggingException ex) {
        return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(ex.getMessage());
    }
}

class LoggingException extends RuntimeException {
    public LoggingException(String message, Throwable cause) {
        super(message, cause);
    }
}

class LogEntry {
    @NotNull
    private String eventDetails;

    private boolean cashAdjustmentFormShown;

    public String getEventDetails() {
        return eventDetails;
    }

    public void setEventDetails(String eventDetails) {
        this.eventDetails = eventDetails;
    }

    public boolean isCashAdjustmentFormShown() {
        return cashAdjustmentFormShown;
    }

    public void setCashAdjustmentFormShown(boolean cashAdjustmentFormShown) {
        this.cashAdjustmentFormShown = cashAdjustmentFormShown;
    }
}

class UserActionLog {
    @NotNull
    private String actionType;

    @NotNull
    private String userId;

    private String actionDetails;

    public String getActionType() {
        return actionType;
    }

    public void setActionType(String actionType) {
        this.actionType = actionType;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getActionDetails() {
        return actionDetails;
    }

    public void setActionDetails(String actionDetails) {
        this.actionDetails = actionDetails;
    }
}

interface LoggingService {
    void logSystemEvent(LogEntry logEntry);

    void logUserAction(UserActionLog userActionLog);
}