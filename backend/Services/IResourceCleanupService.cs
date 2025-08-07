package backend.Services;

import java.util.List;

public interface IResourceCleanupService {
    void CleanupResources(String formId);
    List<String> GetResourceIds(String formId);
    boolean ValidateResource(String resourceId);
    void DeleteResource(String resourceId);
}