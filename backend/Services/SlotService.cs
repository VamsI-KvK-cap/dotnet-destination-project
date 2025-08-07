package backend.Services;

import backend.Models.Slot;
import backend.Models.SlotModel;
import backend.Utilities.DatabaseConnection;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.sql.*;
import java.util.ArrayList;
import java.util.List;
import java.util.logging.Level;
import java.util.logging.Logger;

@Service
public class SlotService {

    private final DatabaseConnection databaseConnection;
    private static final Logger logger = Logger.getLogger(SlotService.class.getName());

    @Autowired
    public SlotService(DatabaseConnection databaseConnection) {
        this.databaseConnection = databaseConnection;
    }

    public List<SlotModel> getSlotsByTerminalId(int terminalId) {
        List<SlotModel> slotModels = new ArrayList<>();
        String query = "SELECT SlotId, SlotName FROM Slots WHERE TerminalId = ?";

        try (Connection connection = databaseConnection.getConnection();
             PreparedStatement preparedStatement = connection.prepareStatement(query)) {

            preparedStatement.setInt(1, terminalId);
            try (ResultSet resultSet = preparedStatement.executeQuery()) {
                while (resultSet.next()) {
                    SlotModel slotModel = new SlotModel();
                    slotModel.setSlotId(resultSet.getInt("SlotId"));
                    slotModel.setSlotName(resultSet.getString("SlotName"));
                    slotModels.add(slotModel);
                }
            }
        } catch (SQLException e) {
            logger.log(Level.SEVERE, "Error retrieving slots by terminal ID", e);
            throw new RuntimeException("Error retrieving slots by terminal ID", e);
        } catch (Exception e) {
            logger.log(Level.SEVERE, "Unexpected error occurred", e);
            throw new RuntimeException("Unexpected error occurred", e);
        }

        return slotModels;
    }

    public List<Slot> getSlotDetails(int slotId) {
        List<Slot> slots = new ArrayList<>();
        String storedProcedure = "{CALL GetSlotDetails(?)}";

        try (Connection connection = databaseConnection.getConnection();
             CallableStatement callableStatement = connection.prepareCall(storedProcedure)) {

            callableStatement.setInt(1, slotId);
            try (ResultSet resultSet = callableStatement.executeQuery()) {
                while (resultSet.next()) {
                    Slot slot = new Slot();
                    slot.setSlotId(resultSet.getInt("SlotId"));
                    slot.setSlotName(resultSet.getString("SlotName"));
                    slot.setHistory(resultSet.getString("History"));
                    slot.setFuture(resultSet.getString("Future"));
                    slots.add(slot);
                }
            }
        } catch (SQLException e) {
            logger.log(Level.SEVERE, "Error retrieving slot details", e);
            throw new RuntimeException("Error retrieving slot details", e);
        } catch (Exception e) {
            logger.log(Level.SEVERE, "Unexpected error occurred", e);
            throw new RuntimeException("Unexpected error occurred", e);
        }

        return slots;
    }
}