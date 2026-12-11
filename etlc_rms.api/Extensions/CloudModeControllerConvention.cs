using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace etlc_rms.api.Extensions;

public sealed class CloudModeControllerConvention : IApplicationModelConvention
{
    private readonly bool _isCloudMode;

    public CloudModeControllerConvention(string mode)
    {
        _isCloudMode = string.Equals(mode, "Cloud", StringComparison.OrdinalIgnoreCase);
    }

    public void Apply(ApplicationModel application)
    {
        if (!_isCloudMode)
        {
            return;
        }

        for (var i = application.Controllers.Count - 1; i >= 0; i--)
        {
            var controller = application.Controllers[i];
            var name = controller.ControllerName;
            if (!string.Equals(name, "Health", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(name, "Sync", StringComparison.OrdinalIgnoreCase))
            {
                application.Controllers.RemoveAt(i);
            }
        }
    }
}
