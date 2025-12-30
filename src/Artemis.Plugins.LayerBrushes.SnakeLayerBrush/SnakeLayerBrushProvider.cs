using Artemis.Core.LayerBrushes;
using Artemis.UI.Shared.Services.PropertyInput;
using Artemis.Plugins.LayerBrushes.SnakeLayerBrush.LayerBrushes;

namespace Artemis.Plugins.LayerBrushes.SnakeLayerBrush;

public class SnakeLayerBrushProvider : LayerBrushProvider
{
    public override void Enable()
    {
        RegisterLayerBrushDescriptor<Snake>("Snake", "Snake animation", "Snake");
    }

    public override void Disable()
    {
    }
}