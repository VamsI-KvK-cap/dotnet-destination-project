package backend.Repositories;

import backend.Models.Cashdesk;
import backend.Database.DatabaseConnection;

import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.ArrayList;
import java.util.List;

public class CashdeskRepository {

    private final DatabaseConnection databaseConnection;

    public CashdeskRepository(DatabaseConnection databaseConnection) {
        this.databaseConnection = databaseConnection;
    }

    public List<Cashdesk> getAllCashdesks() throws SQLException {
        String query = "SELECT id, name, location FROM cashdesks";
        List<Cashdesk> cashdesks = new ArrayList<>();

        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query);
             ResultSet resultSet = statement.executeQuery()) {

            while (resultSet.next()) {
                Cashdesk cashdesk = new Cashdesk(
                    resultSet.getInt("id"),
                    resultSet.getString("name"),
                    resultSet.getString("location")
                );
                cashdesks.add(cashdesk);
            }
        } catch (SQLException e) {
            throw new SQLException("Error fetching all cashdesks", e);
        }

        return cashdesks;
    }

    public Cashdesk getCashdeskById(int id) throws SQLException {
        String query = "SELECT id, name, location FROM cashdesks WHERE id = ?";
        Cashdesk cashdesk = null;

        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setInt(1, id);
            try (ResultSet resultSet = statement.executeQuery()) {
                if (resultSet.next()) {
                    cashdesk = new Cashdesk(
                        resultSet.getInt("id"),
                        resultSet.getString("name"),
                        resultSet.getString("location")
                    );
                }
            }
        } catch (SQLException e) {
            throw new SQLException("Error fetching cashdesk by ID", e);
        }

        return cashdesk;
    }

    public void addCashdesk(Cashdesk cashdesk) throws SQLException {
        String query = "INSERT INTO cashdesks (name, location) VALUES (?, ?)";

        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setString(1, cashdesk.getName());
            statement.setString(2, cashdesk.getLocation());
            statement.executeUpdate();
        } catch (SQLException e) {
            throw new SQLException("Error adding new cashdesk", e);
        }
    }

    public void updateCashdesk(Cashdesk cashdesk) throws SQLException {
        String query = "UPDATE cashdesks SET name = ?, location = ? WHERE id = ?";

        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setString(1, cashdesk.getName());
            statement.setString(2, cashdesk.getLocation());
            statement.setInt(3, cashdesk.getId());
            statement.executeUpdate();
        } catch (SQLException e) {
            throw new SQLException("Error updating cashdesk", e);
        }
    }

    public void deleteCashdesk(int id) throws SQLException {
        String query = "DELETE FROM cashdesks WHERE id = ?";

        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement statement = connection.prepareStatement(query)) {

            statement.setInt(1, id);
            statement.executeUpdate();
        } catch (SQLException e) {
            throw new SQLException("Error deleting cashdesk", e);
        }
    }
}