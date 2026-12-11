namespace etlc_rms.domain.Common;

public static class SequentialGuid
{
    public static Guid NewGuid() => Guid.CreateVersion7();
}
