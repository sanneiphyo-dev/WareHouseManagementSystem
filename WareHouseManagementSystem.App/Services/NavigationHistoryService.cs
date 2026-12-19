using Microsoft.AspNetCore.Components;

namespace WareHouseManagementSystem.App.Services;

public sealed class NavigationHistoryService(NavigationManager navigation)
{
    private const int MaxEntries = 50;
    private readonly LinkedList<string> _history = [];
    private bool _isNavigatingBack;

    public void RecordCurrent() => Record(navigation.Uri);

    public void Record(string uri)
    {
        var route = NormalizeRoute(uri);
        if (string.Equals(route, "/login", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (_isNavigatingBack)
        {
            _isNavigatingBack = false;
            return;
        }

        if (_history.Last is not null &&
            string.Equals(_history.Last.Value, route, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _history.AddLast(route);
        if (_history.Count > MaxEntries)
        {
            _history.RemoveFirst();
        }
    }

    public void GoBack(string fallbackUrl)
    {
        var current = NormalizeRoute(navigation.Uri);
        if (_history.Last is not null &&
            string.Equals(_history.Last.Value, current, StringComparison.OrdinalIgnoreCase))
        {
            _history.RemoveLast();
        }

        if (_history.Last is not null)
        {
            var previous = _history.Last.Value;
            _isNavigatingBack = true;
            navigation.NavigateTo(previous);
            return;
        }

        var safeFallback = string.IsNullOrWhiteSpace(fallbackUrl) ? "/" : fallbackUrl;
        navigation.NavigateTo(safeFallback);
    }

    public void Clear()
    {
        _history.Clear();
        _isNavigatingBack = false;
    }

    private string NormalizeRoute(string uri)
    {
        var relative = navigation.ToBaseRelativePath(uri);
        var queryIndex = relative.IndexOfAny(['?', '#']);
        if (queryIndex >= 0)
        {
            var path = relative[..queryIndex].Trim('/');
            return "/" + path + relative[queryIndex..];
        }

        return "/" + relative.Trim('/');
    }
}
