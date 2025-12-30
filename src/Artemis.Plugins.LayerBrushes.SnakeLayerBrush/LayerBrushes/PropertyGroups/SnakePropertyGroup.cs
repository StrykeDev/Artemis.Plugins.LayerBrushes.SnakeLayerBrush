using Artemis.Core;
using SkiaSharp;

namespace Artemis.Plugins.LayerBrushes.SnakeLayerBrush.LayerBrushes.PropertyGroups;

public class SnakePropertyGroup : LayerPropertyGroup
{
    [PropertyDescription(Name = "Grid Width", MinInputValue = 10)]
    public IntLayerProperty GridWidth { get; set; }

    [PropertyDescription(Name = "Grid Height", MinInputValue = 10)]
    public IntLayerProperty GridHeight { get; set; }

    [PropertyDescription(Name = "Spawn Food", Description = "Spawn and chase food or move randomly")]
    public BoolLayerProperty SpawnFood { get; set; }

    [PropertyDescription(Name = "Minimum Length", Description = "The minimum length of the snake", MinInputValue = 1)]
    public IntLayerProperty MinLength { get; set; }

    [PropertyDescription(Name = "Snake Color")]
    public SKColorLayerProperty SnakeColor { get; set; }

    [PropertyDescription(Name = "Food Color")]
    public SKColorLayerProperty FoodColor { get; set; }

    protected override void PopulateDefaults()
    {
        GridWidth.DefaultValue = 80;
        GridHeight.DefaultValue = 40;
        SpawnFood.DefaultValue = true;
        MinLength.DefaultValue = 4;
        SnakeColor.DefaultValue = SKColors.Lime;
        FoodColor.DefaultValue = SKColors.Red;
    }

    protected override void EnableProperties()
    {
    }

    protected override void DisableProperties()
    {
    }
}