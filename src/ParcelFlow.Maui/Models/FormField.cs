using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Models;

public sealed class FormField : INotifyPropertyChanged
{
    private string _value = string.Empty;
    private bool _boolValue;
    private FormOption? _selectedOption;
    private string? _error;
    private DateTime _dateValue = DateTime.Today;

    public string Key { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string Placeholder { get; init; } = string.Empty;
    public string HelpText { get; init; } = string.Empty;
    public bool IsRequired { get; init; }
    public int MaxLength { get; init; } = 512;
    public FormFieldKind Kind { get; init; }
    public IReadOnlyList<FormOption> Options { get; init; } = [];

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

    public FormOption? SelectedOption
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

    public bool IsTextInput => Kind is FormFieldKind.Text or FormFieldKind.Email or FormFieldKind.Decimal or FormFieldKind.Integer;
    public bool IsMultiline => Kind == FormFieldKind.Multiline;
    public bool IsChoice => Kind is FormFieldKind.Choice or FormFieldKind.OptionalChoice;
    public bool IsToggle => Kind == FormFieldKind.Toggle;
    public bool IsDate => Kind == FormFieldKind.Date;
    public bool HasHelp => !string.IsNullOrWhiteSpace(HelpText);
    public bool HasError => !string.IsNullOrWhiteSpace(Error);
    public bool ShowsRequiredMarker => IsRequired;

    public Keyboard Keyboard => Kind switch
    {
        FormFieldKind.Decimal or FormFieldKind.Integer => Keyboard.Numeric,
        FormFieldKind.Email => Keyboard.Email,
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
