package backend.Models;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

public class SlotModel {
    @NotNull(message = "SlotId cannot be null.")
    private Integer SlotId;

    @NotBlank(message = "SlotName cannot be blank.")
    private String SlotName;

    public SlotModel() {
    }

    public Integer getSlotId() {
        return SlotId;
    }

    public void setSlotId(Integer SlotId) {
        this.SlotId = SlotId;
    }

    public String getSlotName() {
        return SlotName;
    }

    public void setSlotName(String SlotName) {
        this.SlotName = SlotName;
    }
}