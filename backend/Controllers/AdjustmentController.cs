package backend.Controllers;

import backend.Services.ValidationService;
import backend.Services.AdjustmentService;
import backend.Models.ValidationRequest;
import backend.Models.ValidationResponse;
import backend.Models.AdjustmentRequest;
import backend.Models.AdjustmentTypeResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.util.List;

@RestController
@RequestMapping("/api/adjustments")
public class AdjustmentController {

    private static final Logger logger = LoggerFactory.getLogger(AdjustmentController.class);

    private final ValidationService validationService;
    private final AdjustmentService adjustmentService;

    @Autowired
    public AdjustmentController(ValidationService validationService, AdjustmentService adjustmentService) {
        this.validationService = validationService;
        this.adjustmentService = adjustmentService;
    }

    @PostMapping("/validate")
    public ResponseEntity<ValidationResponse> validateAdjustment(@RequestBody ValidationRequest validationRequest) {
        try {
            if (!validationService.hasAdminControl(validationRequest.getTransactionType())) {
                logger.warn("Unauthorized transaction type: {}", validationRequest.getTransactionType());
                return new ResponseEntity<>(HttpStatus.FORBIDDEN);
            }
            ValidationResponse validationResponse = validationService.validate(validationRequest);
            if (validationResponse.isValid()) {
                logger.info("Validation successful for request: {}", validationRequest);
                return new ResponseEntity<>(validationResponse, HttpStatus.OK);
            } else {
                logger.warn("Validation failed for request: {}", validationRequest);
                return new ResponseEntity<>(validationResponse, HttpStatus.BAD_REQUEST);
            }
        } catch (Exception e) {
            logger.error("Error during validation: {}", e.getMessage(), e);
            return new ResponseEntity<>(HttpStatus.INTERNAL_SERVER_ERROR);
        }
    }

    @GetMapping("/types")
    public ResponseEntity<List<AdjustmentTypeResponse>> getAdjustmentTypes() {
        try {
            List<AdjustmentTypeResponse> adjustmentTypes = adjustmentService.getAdjustmentTypes();
            logger.info("Fetched adjustment types successfully");
            return new ResponseEntity<>(adjustmentTypes, HttpStatus.OK);
        } catch (Exception e) {
            logger.error("Error fetching adjustment types: {}", e.getMessage(), e);
            return new ResponseEntity<>(HttpStatus.INTERNAL_SERVER_ERROR);
        }
    }

    @PostMapping("/submit")
    public ResponseEntity<Void> submitAdjustment(@RequestBody AdjustmentRequest adjustmentRequest) {
        try {
            if (!validationService.hasAdminControl(adjustmentRequest.getTransactionType())) {
                logger.warn("Unauthorized transaction type: {}", adjustmentRequest.getTransactionType());
                return new ResponseEntity<>(HttpStatus.FORBIDDEN);
            }
            adjustmentService.submitAdjustment(adjustmentRequest);
            logger.info("Adjustment submitted successfully for request: {}", adjustmentRequest);
            return new ResponseEntity<>(HttpStatus.CREATED);
        } catch (Exception e) {
            logger.error("Error submitting adjustment: {}", e.getMessage(), e);
            return new ResponseEntity<>(HttpStatus.INTERNAL_SERVER_ERROR);
        }
    }
}