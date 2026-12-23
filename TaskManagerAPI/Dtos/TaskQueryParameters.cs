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

        public bool? Completed { get; set; }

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