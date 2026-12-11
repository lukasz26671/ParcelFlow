namespace ParcelFlow.Application.Common.Numbering;

public static class DocumentNumberFormats
{
    public static string Order(int year, long sequence) =>
        $"{DocumentNumberSeriesKeys.Order}-{year}-{sequence:D6}";

    public static string Package(int year, long sequence) =>
        $"{DocumentNumberSeriesKeys.Package}-{year}-{sequence:D6}";

    public static string ExceptionCase(int year, long sequence) =>
        $"{DocumentNumberSeriesKeys.ExceptionCase}-{year}-{sequence:D6}";

    public static string Tracking(int year, long sequence)
    {
        var yy = year % 100;
        return $"15{yy:D2}{sequence:D8}";
    }

    public static string Customer(long sequence) => $"K{sequence:D5}";
}
