using System;

namespace etlc_rms.contracts.Audit
{
    public class AuditLogDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Username { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
        public int? EntityId { get; set; }
        public string OldValuesJson { get; set; }
        public string NewValuesJson { get; set; }
        public string Notes { get; set; }
        public DateTime OccurredAtUtc { get; set; }
    }
}
