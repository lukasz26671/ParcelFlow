using ParcelFlow.Maui.Services.Forms;

namespace ParcelFlow.Maui.Pages.Resources.Creators;

internal sealed class PackageCreator : IResourceCreator
{
    public async Task<ResourceCreateResult?> CreateAsync(Page host, ParcelFlowApiClient api)
    {
        var entityId = await new PackOrderWorkflow(api, host).RunAsync();
        return entityId is null ? null : new ResourceCreateResult(string.IsNullOrWhiteSpace(entityId) ? null : entityId);
    }
}
