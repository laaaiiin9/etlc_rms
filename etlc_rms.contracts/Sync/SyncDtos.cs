using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Sync
{
    public class SyncStatusDto
    {
        public string Mode { get; set; }
        public bool CloudConfigured { get; set; }
        public int PendingOutboxCount { get; set; }
        public int FailedOutboxCount { get; set; }
        public DateTime? LastSyncedAtUtc { get; set; }
        public string LastError { get; set; }
        public string StatusLabel { get; set; }
    }

    public class SyncOutboxItemDto
    {
        public long Id { get; set; }
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string Operation { get; set; }
        public string PayloadJson { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class SyncBatchRequest
    {
        public string DeviceId { get; set; }
        public List<SyncOutboxItemDto> Items { get; set; }

        public SyncBatchRequest()
        {
            Items = new List<SyncOutboxItemDto>();
        }
    }

    public class SyncBatchResultDto
    {
        public int ReceivedCount { get; set; }
        public int ProcessedCount { get; set; }
        public DateTime ServerUtc { get; set; }
    }
}
