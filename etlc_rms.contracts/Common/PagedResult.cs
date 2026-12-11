using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Common
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages
        {
            get
            {
                if (PageSize <= 0)
                {
                    return 0;
                }
                return (int)Math.Ceiling((double)TotalCount / PageSize);
            }
        }

        public PagedResult()
        {
            Items = new List<T>();
        }
    }
}
