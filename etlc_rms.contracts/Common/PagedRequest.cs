namespace etlc_rms.contracts.Common
{
    public class PagedRequest
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string Search { get; set; }
        public string SortBy { get; set; }
        public bool SortDesc { get; set; }

        public PagedRequest()
        {
            Page = 1;
            PageSize = 25;
        }
    }
}
