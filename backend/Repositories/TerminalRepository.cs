package backend.Repositories;

import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.ArrayList;
import java.util.List;

import backend.Models.Terminal;
import backend.Database.DatabaseConnection;
import java.util.logging.Level;
import java.util.logging.Logger;

public class TerminalRepository {

    private final DatabaseConnection databaseConnection;
    private static final Logger logger = Logger.getLogger(TerminalRepository.class.getName());

    public TerminalRepository(DatabaseConnection databaseConnection) {
        this.databaseConnection = databaseConnection;
    }

    public List<Terminal> getAllTerminals() {
        String query = "SELECT id, name, location, status FROM terminals";
        List<Terminal> terminals = new ArrayList<>();
        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query);
             ResultSet resultSet = statement.executeQuery()) {

            while (resultSet.next()) {
                Terminal terminal = new Terminal();
                terminal.setId(resultSet.getInt("id"));
                terminal.setName(resultSet.getString("name"));
                terminal.setLocation(resultSet.getString("location"));
                terminal.setStatus(resultSet.getString("status"));
                terminals.add(terminal);
            }
        } catch (SQLException e) {
            logger.log(Level.SEVERE, "Error fetching all terminals", e);
        }
        return terminals;
    }

    public Terminal getTerminalById(int id) {
        String query = "SELECT id, name, location, status FROM terminals WHERE id = ?";
        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setInt(1, id);
            try (ResultSet resultSet = statement.executeQuery()) {
                if (resultSet.next()) {
                    Terminal terminal = new Terminal();
                    terminal.setId(resultSet.getInt("id"));
                    terminal.setName(resultSet.getString("name"));
                    terminal.setLocation(resultSet.getString("location"));
                    terminal.setStatus(resultSet.getString("status"));
                    return terminal;
                }
            }
        } catch (SQLException e) {
            logger.log(Level.SEVERE, "Error fetching terminal by ID: " + id, e);
        }
        return null;
    }

    public List<Terminal> getTerminalsByStatus(String status) {
        String query = "SELECT id, name, location, status FROM terminals WHERE status = ?";
        List<Terminal> terminals = new ArrayList<>();
        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setString(1, status);
            try (ResultSet resultSet = statement.executeQuery()) {
                while (resultSet.next()) {
                    Terminal terminal = new Terminal();
                    terminal.setId(resultSet.getInt("id"));
                    terminal.setName(resultSet.getString("name"));
                    terminal.setLocation(resultSet.getString("location"));
                    terminal.setStatus(resultSet.getString("status"));
                    terminals.add(terminal);
                }
            }
        } catch (SQLException e) {
            logger.log(Level.SEVERE, "Error fetching terminals by status: " + status, e);
        }
        return terminals;
    }

    public boolean addTerminal(Terminal terminal) {
        if (!isValidTerminal(terminal)) {
            logger.log(Level.WARNING, "Invalid terminal data: " + terminal);
            return false;
        }
        String query = "INSERT INTO terminals (name, location, status) VALUES (?, ?, ?)";
        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setString(1, terminal.getName());
            statement.setString(2, terminal.getLocation());
            statement.setString(3, terminal.getStatus());
            statement.executeUpdate();
            return true;
        } catch (SQLException e) {
            logger.log(Level.SEVERE, "Error adding terminal", e);
        }
        return false;
    }

    public boolean updateTerminal(Terminal terminal) {
        if (!isValidTerminal(terminal)) {
            logger.log(Level.WARNING, "Invalid terminal data: " + terminal);
            return false;
        }
        String query = "UPDATE terminals SET name = ?, location = ?, status = ? WHERE id = ?";
        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setString(1, terminal.getName());
            statement.setString(2, terminal.getLocation());
            statement.setString(3, terminal.getStatus());
            statement.setInt(4, terminal.getId());
            statement.executeUpdate();
            return true;
        } catch (SQLException e) {
            logger.log(Level.SEVERE, "Error updating terminal with ID: " + terminal.getId(), e);
        }
        return false;
    }

    public boolean deleteTerminal(int id) {
        String query = "DELETE FROM terminals WHERE id = ?";
        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setInt(1, id);
            statement.executeUpdate();
            return true;
        } catch (SQLException e) {
            logger.log(Level.SEVERE, "Error deleting terminal with ID: " + id, e);
        }
        return false;
    }

    private boolean isValidTerminal(Terminal terminal) {
        return terminal != null &&
               terminal.getName() != null && !terminal.getName().isEmpty() &&
               terminal.getLocation() != null && !terminal.getLocation().isEmpty() &&
               terminal.getStatus() != null && !terminal.getStatus().isEmpty();
    }
}