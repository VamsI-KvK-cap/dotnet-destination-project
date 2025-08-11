package backend.Repositories;

import java.sql.Connection;
import java.sql.CallableStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.ArrayList;
import java.util.List;

import backend.Models.SlotMachine;
import backend.Database.DatabaseConnection;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

public class SlotRepository {

    private final DatabaseConnection databaseConnection;
    private static final Logger logger = LoggerFactory.getLogger(SlotRepository.class);

    public SlotRepository(DatabaseConnection databaseConnection) {
        this.databaseConnection = databaseConnection;
    }

    public List<SlotMachine> getSlotMachines() throws SQLException {
        List<SlotMachine> slotMachines = new ArrayList<>();
        String storedProcedure = "{call GetSlotMachines()}";

        try (Connection connection = databaseConnection.getConnection();
             CallableStatement callableStatement = connection.prepareCall(storedProcedure)) {

            if (callableStatement.execute()) {
                try (ResultSet resultSet = callableStatement.getResultSet()) {
                    while (resultSet.next()) {
                        SlotMachine slotMachine = new SlotMachine();
                        slotMachine.setId(resultSet.getInt("Id"));
                        slotMachine.setName(resultSet.getString("Name"));
                        slotMachine.setLocation(resultSet.getString("Location"));
                        slotMachine.setStatus(resultSet.getString("Status"));
                        slotMachines.add(slotMachine);
                    }
                }
            } else {
                logger.error("Stored procedure '{}' did not return a result set.", storedProcedure);
            }
        } catch (SQLException e) {
            logger.error("Error executing stored procedure '{}': {}", storedProcedure, e.getMessage());
            throw e;
        }

        if (slotMachines.isEmpty()) {
            logger.warn("No slot machines were retrieved from the database.");
        }

        return slotMachines;
    }
}