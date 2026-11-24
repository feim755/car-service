namespace CarService.Helpers;

/// <summary>Data for the _SortHeader partial: a column title that sorts the list when clicked.</summary>
public record SortHeaderModel(string Label, string Field, string? CurrentSort, IDictionary<string, string?> Filters)
{
    public bool IsAscending => CurrentSort == Field;
    public bool IsDescending => CurrentSort == Field + "_desc";

    /// <summary>Clicking an ascending column sorts it descending, anything else sorts it ascending.</summary>
    public string NextSort => IsAscending ? Field + "_desc" : Field;

    public Dictionary<string, string> RouteValues()
    {
        var values = Filters.Where(f => !string.IsNullOrEmpty(f.Value)).ToDictionary(f => f.Key, f => f.Value!);
        values["sortOrder"] = NextSort;
        return values;
    }
}

/// <summary>Data for the _Pager partial.</summary>
public record PagerModel(int PageIndex, int TotalPages, int TotalCount, int FirstItem, int LastItem,
    string? CurrentSort, IDictionary<string, string?> Filters, string ItemName)
{
    public static PagerModel From<T>(PaginatedList<T> list, string? sort, IDictionary<string, string?> filters, string itemName) =>
        new(list.PageIndex, list.TotalPages, list.TotalCount, list.FirstItem, list.LastItem, sort, filters, itemName);

    public Dictionary<string, string> RouteValues(int page)
    {
        var values = Filters.Where(f => !string.IsNullOrEmpty(f.Value)).ToDictionary(f => f.Key, f => f.Value!);
        if (!string.IsNullOrEmpty(CurrentSort)) values["sortOrder"] = CurrentSort;
        values["pageIndex"] = page.ToString();
        return values;
    }
}
