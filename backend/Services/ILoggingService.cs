package backend.Services;

public interface ILoggingService {
    void LogMessage(String message, LogLevel logLevel);

    enum LogLevel {
        DEBUG,
        INFO,
        WARN,
        ERROR,
        FATAL
    }
}