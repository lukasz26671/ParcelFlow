namespace ParcelFlow.Maui.Pages.Resources.Creators;

internal interface IResourceCreator
{
    Task<ResourceCreateResult?> CreateAsync(Page host, ParcelFlowApiClient api);
}