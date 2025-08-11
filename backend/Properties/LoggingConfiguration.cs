package backend.Properties;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.slf4j.event.Level;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Paths;

public class LoggingConfiguration {

    private static final Logger logger = LoggerFactory.getLogger(LoggingConfiguration.class);
    private static final String LOG_FILE_PATH = "logs/cleanup.log";
    private static final String MSG_INFO = "INFO";
    private static final String MSG_CRITICAL = "CRITICAL";

    static {
        configureLogging();
    }

    private static void configureLogging() {
        try {
            Files.createDirectories(Paths.get("logs"));
            System.setProperty("logback.configurationFile", "logback.xml");
        } catch (IOException e) {
            logger.error("[{}] Failed to configure logging: {}", MSG_CRITICAL, e.getMessage());
        }
    }

    public static void logCleanupAction(String message) {
        logger.info("[{}] Cleanup Action: {}", MSG_INFO, message);
    }

    public static void logCleanupError(String message, Throwable throwable) {
        logger.error("[{}] Cleanup Error: {}", MSG_CRITICAL, message, throwable);
    }

    public static void logCleanupError(String message) {
        logger.error("[{}] Cleanup Error: {}", MSG_CRITICAL, message);
    }

    public static void log(Level level, String message) {
        switch (level) {
            case INFO:
                logCleanupAction(message);
                break;
            case ERROR:
                logCleanupError(message);
                break;
            default:
                logger.debug(message);
        }
    }
}