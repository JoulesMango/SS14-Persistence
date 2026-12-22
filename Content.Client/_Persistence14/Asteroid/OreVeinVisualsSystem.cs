using Content.Shared._Persistence14.Asteroid;
using Content.Shared.Mining.Components;
using Robust.Client.GameObjects;
using Robust.Shared.Utility;

namespace Content.Client._Persistence14.Asteroid;

public sealed partial class OreVeinVisualsSystem : EntitySystem
{
    [Dependency] private readonly SpriteSystem _sprite = default!;

    [SubscribeLocalEvent]
    private void OnStartup(Entity<OreVeinVisualsComponent> ent, ref ComponentStartup args)
    {
        if (!TryComp<SpriteComponent>(ent.Owner, out var sprite))
            return;

        var spriteEnt = (ent.Owner, sprite);
        if (_sprite.LayerMapTryGet(spriteEnt, MiningScannerVisualLayers.Overlay, out var layerIndex, false))
        {
            _sprite.LayerSetRsi(spriteEnt, layerIndex, ent.Comp.Sprite, ent.Comp.State);
        }
        else
        {
            layerIndex = _sprite.AddLayer(
                spriteEnt,
                new SpriteSpecifier.Rsi(
                    ent.Comp.Sprite,
                    ent.Comp.State
                )
            );
            _sprite.LayerMapSet(spriteEnt, MiningScannerVisualLayers.Overlay, layerIndex);
        }

        if (ent.Comp.Shines)
            sprite.LayerSetShader(layerIndex, "unshaded");
    }
}
