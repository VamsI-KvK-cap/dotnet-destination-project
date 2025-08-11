package backend.Services;

import backend.Models.Adjustment;
import backend.Utilities.DatabaseConnection;
import backend.Utilities.Logging;
import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.ArrayList;
import java.util.List;

public class AdjustmentService {

    private static final String GET_SORTIE_ADJUSTMENTS_QUERY = "SELECT Id, Motif FROM Adjustments WHERE Sens = 1 AND Actif = 1";

    public List<Adjustment> GetSortieAdjustments(String userInput) {
        validateUserInput(userInput);
        List<Adjustment> adjustments = new ArrayList<>();
        try (Connection connection = DatabaseConnection.getConnection();
             PreparedStatement preparedStatement = connection.prepareStatement(GET_SORTIE_ADJUSTMENTS_QUERY);
             ResultSet resultSet = preparedStatement.executeQuery()) {

            while (resultSet.next()) {
                Adjustment adjustment = new Adjustment();
                adjustment.setId(resultSet.getInt("Id"));
                adjustment.setMotif(resultSet.getString("Motif"));
                adjustments.add(adjustment);
            }
        } catch (SQLException sqlException) {
            Logging.logError("Database error occurred while fetching 'Sortie' adjustments.", sqlException);
            throw new RuntimeException("Error fetching 'Sortie' adjustments.", sqlException);
        } catch (InvalidOperationException invalidOperationException) {
            Logging.logError("Invalid operation occurred while processing 'Sortie' adjustments.", invalidOperationException);
            throw new RuntimeException("Invalid operation fetching 'Sortie' adjustments.", invalidOperationException);
        } catch (Exception exception) {
            Logging.logError("Unexpected error occurred while fetching 'Sortie' adjustments.", exception);
            throw new RuntimeException("Unexpected error fetching 'Sortie' adjustments.", exception);
        }
        return adjustments;
    }

    private void validateUserInput(String userInput) {
        if (userInput == null || userInput.trim().isEmpty()) {
            throw new IllegalArgumentException("User input cannot be null or empty.");
        }
        if (userInput.length() > 255) {
            throw new IllegalArgumentException("User input exceeds maximum allowed length.");
        }
    }
}