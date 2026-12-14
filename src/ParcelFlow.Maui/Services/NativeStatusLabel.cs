using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public static class NativeStatusLabel
{
    public static string Translate(string status) => status switch
    {
        "true" => "Aktywny",
        "false" => "Nieaktywny",
        "Received" => "Przyjęte",
        "Packing" => "W pakowaniu",
        "Packed" => "Spakowane",
        "Created" => "Utworzona",
        "HandedOver" => "Przekazana",
        "InTransit" => "W transporcie",
        "Delivered" => "Dostarczona",
        "Returned" => "Zwrócona",
        "Open" => "Otwarte",
        "InProgress" => "W realizacji",
        "Resolved" => "Rozwiązane",
        "Running" => "Praca",
        "Idle" => "Bezczynna",
        "Faulted" => "Awaria",
        "Offline" => "Offline",
        _ => status,
    };
}
