namespace ParcelFlow.Application.Abstractions;

public interface IPackageLabelGenerator
{
    byte[] Generate(PackageLabelModel model);
}
