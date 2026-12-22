
using Robust.Shared.Utility;

namespace Content.Shared._Persistence14.Asteroid;

[RegisterComponent]
public sealed partial class OreVeinVisualsComponent : Component
{

    [DataField("sprite", required: true)] public ResPath Sprite = default!;

    [DataField]
    public string State { get; set; } = "";

    [DataField]
    public bool Shines = false;
}
