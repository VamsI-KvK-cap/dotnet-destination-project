package backend.Services;

import backend.Models.CashAdjustmentRequest;
import backend.Models.CashAdjustmentResponse;
import backend.Models.CleanupResult;
import backend.Repositories.CashAdjustmentRepository;
import backend.Utilities.ILogger;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.transaction.Transactional;
import java.util.List;

@Service
public class CashAdjustmentService implements ICashAdjustmentService {

    private final CashAdjustmentRepository cashAdjustmentRepository;
    private final ILogger logger;

    @Autowired
    public CashAdjustmentService(CashAdjustmentRepository cashAdjustmentRepository, ILogger logger) {
        this.cashAdjustmentRepository = cashAdjustmentRepository;
        this.logger = logger;
    }

    public void activateDialog(boolean isTouchScreen) {
        try {
            logger.logInfo("Activating dialog...");
            List<String> adjustmentTypes = cashAdjustmentRepository.getAdjustmentTypes(true, true);
            List<String> cashDesks = cashAdjustmentRepository.getCashDesks();
            List<String> terminals = cashAdjustmentRepository.getTerminals();
            List<String> slotMachines = cashAdjustmentRepository.getSlotMachines();

            configureVirtualKeyboard(isTouchScreen);
            initializeTransactionControls(adjustmentTypes, cashDesks, terminals, slotMachines);
        } catch (Exception e) {
            logger.logCritical("Error during dialog activation", e);
            throw e;
        }
    }

    public CashAdjustmentResponse closeDialog(CashAdjustmentRequest request) {
        try {
            logger.logInfo("Closing dialog...");
            validateRequest(request);
            handleEventHandlersOnCloseQuery(request);
            CashAdjustmentResponse response = processAdjustment(request);
            handleEventHandlersOnDestroy();
            return response;
        } catch (Exception e) {
            logger.logCritical("Error during dialog closure", e);
            throw e;
        }
    }

    public CleanupResult performCleanup() {
        try {
            logger.logInfo("Performing resource cleanup...");
            cashAdjustmentRepository.closeActiveConnections();
            handleDefaultParametersDuringCleanup();
            return new CleanupResult(true, "Cleanup successful");
        } catch (Exception e) {
            logger.logCritical("Error during resource cleanup", e);
            return new CleanupResult(false, "Cleanup failed");
        }
    }

    private void validateRequest(CashAdjustmentRequest request) {
        if (!cashAdjustmentRepository.validateAdjustmentType(request.getAdjustmentType())) {
            logger.logError("Invalid adjustment type");
            throw new IllegalArgumentException("Invalid adjustment type");
        }
        if (!cashAdjustmentRepository.validateAffectationType(request.getAffectationType())) {
            logger.logError("Invalid affectation type");
            throw new IllegalArgumentException("Invalid affectation type");
        }
        if (!cashAdjustmentRepository.validateCashDesk(request.getCashDesk())) {
            logger.logError("Invalid cash desk");
            throw new IllegalArgumentException("Invalid cash desk");
        }
        if (!cashAdjustmentRepository.validateSlotMachine(request.getSlotMachine())) {
            logger.logError("Invalid slot machine");
            throw new IllegalArgumentException("Invalid slot machine");
        }
    }

    @Transactional
    private CashAdjustmentResponse processAdjustment(CashAdjustmentRequest request) {
        try {
            logger.logInfo("Processing cash adjustment...");
            cashAdjustmentRepository.executeAdjustment(request);
            return new CashAdjustmentResponse(true, "Adjustment processed successfully");
        } catch (Exception e) {
            logger.logCritical("Error during adjustment processing", e);
            throw e;
        }
    }

    private void configureVirtualKeyboard(boolean isTouchScreen) {
        if (isTouchScreen) {
            logger.logInfo("Configuring virtual keyboard for touch screen...");
        } else {
            logger.logInfo("Configuring virtual keyboard for standard input...");
        }
    }

    private void initializeTransactionControls(List<String> adjustmentTypes, List<String> cashDesks, List<String> terminals, List<String> slotMachines) {
        logger.logInfo("Initializing transaction controls...");
        // Logic for initializing controls based on retrieved data
    }

    private void handleEventHandlersOnCloseQuery(CashAdjustmentRequest request) {
        logger.logInfo("Handling OnCloseQuery event...");
        // Logic for user confirmation and input validation
    }

    private void handleEventHandlersOnDestroy() {
        logger.logInfo("Handling OnDestroy event...");
        // Logic for resource cleanup and destruction
    }

    private void handleDefaultParametersDuringCleanup() {
        logger.logInfo("Handling default parameters during cleanup...");
        // Logic for managing default parameters such as MccCalcFields, MccHardRefresh, MccScrollEventWhenEmpty, and MccDefaultCnx
    }

    public void handleEventLogicForAdjustmentTypeClick(String adjustmentType) {
        try {
            logger.logInfo("Handling AjustTypeClick event...");
            // Logic for handling adjustment type click
        } catch (Exception e) {
            logger.logCritical("Error during AjustTypeClick event handling", e);
            throw e;
        }
    }

    public void handleEventLogicForRdgAffectClick(String affectationType) {
        try {
            logger.logInfo("Handling RdgAffectClick event...");
            // Logic for handling affectation type click
        } catch (Exception e) {
            logger.logCritical("Error during RdgAffectClick event handling", e);
            throw e;
        }
    }

    public void handleEventLogicForRGSortieClick(String sortieType) {
        try {
            logger.logInfo("Handling RGSortieClick event...");
            // Logic for handling sortie type click
        } catch (Exception e) {
            logger.logCritical("Error during RGSortieClick event handling", e);
            throw e;
        }
    }
}