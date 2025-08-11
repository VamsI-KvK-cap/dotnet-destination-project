package backend.Services;

import backend.Models.LogEntry;
import backend.Data.ApplicationDbContext;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.client.RestTemplate;

import java.time.LocalDateTime;
import java.util.concurrent.CompletableFuture;

@Service
public class LoggingService {

    private static final Logger logger = LoggerFactory.getLogger(LoggingService.class);

    @Autowired
    private ApplicationDbContext dbContext;

    @Value("${logging.externalServiceUrl}")
    private String externalServiceUrl;

    private final RestTemplate restTemplate = new RestTemplate();

    public void LogInfo(String message) {
        LogMessage(message, LogLevel.INFORMATION);
    }

    public void LogError(String message) {
        LogMessage(message, LogLevel.ERROR);
    }

    public void LogCritical(String message) {
        LogMessage(message, LogLevel.CRITICAL);
    }

    public CompletableFuture<Void> LogEventAsync(LogEntry logEntry) {
        return CompletableFuture.runAsync(() -> {
            try {
                validateLogEntry(logEntry);
                logEntry.setTimestamp(LocalDateTime.now());
                dbContext.getLogEntries().add(logEntry);
                dbContext.saveChanges();
                sendToExternalService(logEntry);
            } catch (Exception e) {
                logger.error("Failed to log event asynchronously", e);
            }
        });
    }

    @Transactional
    public void LogAction(LogEntry logEntry) {
        try {
            validateLogEntry(logEntry);
            logEntry.setTimestamp(LocalDateTime.now());
            dbContext.getLogEntries().add(logEntry);
            dbContext.saveChanges();
            sendToExternalService(logEntry);
        } catch (Exception e) {
            logger.error("Failed to log action", e);
        }
    }

    public void LogMessage(String message, LogLevel logLevel) {
        try {
            LogEntry logEntry = new LogEntry();
            logEntry.setMessage(message);
            logEntry.setSeverity(logLevel);
            logEntry.setTimestamp(LocalDateTime.now());
            dbContext.getLogEntries().add(logEntry);
            dbContext.saveChanges();
            sendToExternalService(logEntry);
        } catch (Exception e) {
            logger.error("Failed to log message", e);
        }
    }

    private void validateLogEntry(LogEntry logEntry) {
        if (logEntry == null || logEntry.getMessage() == null || logEntry.getMessage().isEmpty()) {
            throw new IllegalArgumentException("Invalid log entry");
        }
    }

    private void sendToExternalService(LogEntry logEntry) {
        try {
            restTemplate.postForEntity(externalServiceUrl, logEntry, Void.class);
        } catch (Exception e) {
            logger.error("Failed to send log entry to external service", e);
        }
    }

    public enum LogLevel {
        INFORMATION,
        ERROR,
        CRITICAL
    }
}