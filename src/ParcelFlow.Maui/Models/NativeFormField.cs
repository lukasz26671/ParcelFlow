using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui;

public enum NativeFormFieldKind
{
    Text,
    Email,
    Multiline,
    Decimal,
    Integer,
    Date,
    Choice,
    OptionalChoice,
    Toggle,
}

public sealed class NativeFormOption
{
    public string Id { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public override string ToString() => Label;
}

public sealed class NativeFormField : INotifyPropertyChanged
{
    private string _value = string.Empty;
    private bool _boolValue;
    private NativeFormOption? _selectedOption;
    private string? _error;
    private DateTime _dateValue = DateTime.Today;

    public string Key { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string Placeholder { get; init; } = string.Empty;
    public string HelpText { get; init; } = string.Empty;
    public bool IsRequired { get; init; }
    public int MaxLength { get; init; } = 512;
    public NativeFormFieldKind Kind { get; init; }
    public IReadOnlyList<NativeFormOption> Options { get; init; } = [];

    public string Value
    {
        get => _value;
        set => Set(ref _value, value);
    }

    public DateTime DateValue
    {
        get => _dateValue;
        set => Set(ref _dateValue, value);
    }

    public bool BoolValue
    {
        get => _boolValue;
        set => Set(ref _boolValue, value);
    }

    public NativeFormOption? SelectedOption
    {
        get => _selectedOption;
        set => Set(ref _selectedOption, value);
    }

    public string? Error
    {
        get => _error;
        set
        {
            if (Set(ref _error, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool IsTextInput => Kind is NativeFormFieldKind.Text or NativeFormFieldKind.Email or NativeFormFieldKind.Decimal or NativeFormFieldKind.Integer;
    public bool IsMultiline => Kind == NativeFormFieldKind.Multiline;
    public bool IsChoice => Kind is NativeFormFieldKind.Choice or NativeFormFieldKind.OptionalChoice;
    public bool IsToggle => Kind == NativeFormFieldKind.Toggle;
    public bool IsDate => Kind == NativeFormFieldKind.Date;
    public bool HasHelp => !string.IsNullOrWhiteSpace(HelpText);
    public bool HasError => !string.IsNullOrWhiteSpace(Error);
    public bool ShowsRequiredMarker => IsRequired;

    public Keyboard Keyboard => Kind switch
    {
        NativeFormFieldKind.Decimal or NativeFormFieldKind.Integer => Keyboard.Numeric,
        NativeFormFieldKind.Email => Keyboard.Email,
        _ => Keyboard.Default,
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
