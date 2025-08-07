package backend.Controllers;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import backend.Services.SlotService;
import backend.Models.ApiResponse;

@RestController
@RequestMapping("/api/SlotController")
public class SlotController {

    private final SlotService slotService;

    @Autowired
    public SlotController(SlotService slotService) {
        this.slotService = slotService;
    }

    @GetMapping("/GetSlots")
    public ResponseEntity<ApiResponse> getSlots(@RequestParam(required = false) String terminalId) {
        if (terminalId == null || terminalId.isEmpty()) {
            return ResponseEntity.status(HttpStatus.BAD_REQUEST)
                    .body(new ApiResponse(false, "Invalid terminalId parameter", null));
        }

        try {
            var slotDetails = slotService.getSlotsByTerminalId(terminalId);
            return ResponseEntity.ok(new ApiResponse(true, "Success", slotDetails));
        } catch (Exception e) {
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR)
                    .body(new ApiResponse(false, "An error occurred while fetching slot details", null));
        }
    }

    @GetMapping("/GetSlotDetails")
    public ResponseEntity<ApiResponse> getSlotDetails() {
        try {
            var slotData = slotService.getSlotDetails();
            return ResponseEntity.ok(new ApiResponse(true, "Success", slotData));
        } catch (Exception e) {
            return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR)
                    .body(new ApiResponse(false, "An error occurred while fetching slot details", null));
        }
    }
}