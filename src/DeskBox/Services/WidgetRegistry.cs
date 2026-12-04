using DeskBox.Models;

namespace DeskBox.Services;

public sealed record WidgetKindRegistration(
    WidgetKind WidgetKind,
    bool CanCreateWindow,
    bool IsImplemented);

/// <summary>
/// Central registry for widget kinds known to DeskBox.
/// It keeps future kinds persistable without making them creatable before their windows exist.
/// </summary>
public sealed class WidgetRegistry
{
    private readonly IReadOnlyDictionary<WidgetKind, WidgetKindRegistration> _registrations;

    public static WidgetRegistry Default { get; } = CreateDefault();

    public WidgetRegistry(IEnumerable<WidgetKindRegistration> registrations)
    {
        _registrations = registrations.ToDictionary(registration => registration.WidgetKind);
    }

    public bool IsKnown(WidgetKind widgetKind)
    {
        return _registrations.ContainsKey(widgetKind);
    }

    public bool CanCreateWindow(WidgetKind widgetKind)
    {
        return _registrations.TryGetValue(widgetKind, out var registration) &&
               registration.CanCreateWindow;
    }

    public bool IsImplemented(WidgetKind widgetKind)
    {
        return _registrations.TryGetValue(widgetKind, out var registration) &&
               registration.IsImplemented;
    }

    public bool IsAvailableForSession(WidgetConfig widget, AppSettings settings)
    {
        if (!CanCreateWindow(widget.WidgetKind))
        {
            return false;
        }

        if (FeatureWidgetSettings.IsFeatureWidget(widget.WidgetKind))
        {
            return FeatureWidgetSettings.IsEnabled(settings, widget.WidgetKind);
        }

        return true;
    }

    private static WidgetRegistry CreateDefault()
    {
        // Slim build: only the file widget remains creatable. The desktop-organization
        // workbench routes files into widget-backed folders, so WidgetKind.File must
        // stay; every other kind is retired through the same unsupported-kind path
        // the product already uses for unshipped kinds.
        return new WidgetRegistry(
        [
            new(WidgetKind.File, CanCreateWindow: true, IsImplemented: true),
            new(WidgetKind.QuickCapture, CanCreateWindow: false, IsImplemented: true),
            new(WidgetKind.Weather, CanCreateWindow: false, IsImplemented: true),
            new(WidgetKind.Todo, CanCreateWindow: false, IsImplemented: true),
            new(WidgetKind.Tags, CanCreateWindow: false, IsImplemented: false),
            new(WidgetKind.Music, CanCreateWindow: false, IsImplemented: true),
            new(WidgetKind.Glance, CanCreateWindow: false, IsImplemented: true),
            new(WidgetKind.Custom, CanCreateWindow: false, IsImplemented: true),
            new(WidgetKind.Clipboard, CanCreateWindow: false, IsImplemented: true),
            new(WidgetKind.Search, CanCreateWindow: false, IsImplemented: true),
            new(WidgetKind.SystemMonitor, CanCreateWindow: false, IsImplemented: false)
        ]);
    }
}
