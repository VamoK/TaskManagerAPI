namespace TaskManagerAPI.Dtos
{
    /// <summary>
    /// Filtering, sorting, and paging options read from the query string.
    /// The setters clamp bad values instead of rejecting the request.
    /// </summary>
    public class TaskQueryParameters
    {
        private const int MaxPageSize = 50;
        private int _page = 1;
        private int _pageSize = 10;

        private string? _search;

        public bool? Completed { get; set; }

        // <summary>
        /// Optional text to look for in a task's title or description.
        /// Blank values are treated as "no search", and long values are cut to 100 characters.
        /// </summary>
        public string? Search
        {
            get => _search;
            set
            {
                var trimmed = value?.Trim();

                if (string.IsNullOrEmpty(trimmed))
                {
                    _search = null;
                    return;
                }

                _search = trimmed.Length > 100 ? trimmed[..100] : trimmed;
            }
        }

        public int Page
        {
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value < 1 ? 1 : Math.Min(value, MaxPageSize);
        }

        public string? SortBy { get; set; } = "createdAt";
        public string? SortDir { get; set; } = "desc";
    }
}