package backend.Services;

import backend.Database.ApplicationDbContext;
import backend.Models.AdjustmentTypeResponse;
import backend.Interfaces.IAdjustmentTypeService;

import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

public class AdjustmentTypeService implements IAdjustmentTypeService {
    private final ApplicationDbContext dbContext;

    public AdjustmentTypeService(ApplicationDbContext dbContext) {
        this.dbContext = dbContext;
    }

    @Override
    public CompletableFuture<List<AdjustmentTypeResponse>> getAdjustmentTypesAsync() {
        return CompletableFuture.supplyAsync(() -> 
            dbContext.AdjustmentTypes
                .select(adjustmentType -> new AdjustmentTypeResponse(
                    adjustmentType.getId(),
                    adjustmentType.getName(),
                    adjustmentType.getDescription()
                ))
                .collect(Collectors.toList())
        );
    }
}