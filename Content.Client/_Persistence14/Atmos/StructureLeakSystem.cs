using System.Linq;
using Content.Client.IconSmoothing;
using Content.Shared._Persistence14.Atmos.Components;
using Robust.Client.GameObjects;
using Robust.Shared.Utility;

namespace Content.Client._Persistence14.Atmos;

public sealed partial class StructureLeakSystem : EntitySystem
{
    [Dependency] private readonly IconSmoothSystem _smooth = default!;
    [Dependency] private readonly SpriteSystem _sprite = default!;
    public override void Initialize()
    {
        base.Initialize();
    }

    [SubscribeLocalEvent]
    public void OnAfterAutoHandleState(EntityUid uid, StructureLeakComponent component, ref AfterAutoHandleStateEvent args)
    {
        UpdateAppearance(uid, component);
    }

    private void UpdateAppearance(EntityUid uid, StructureLeakComponent component)
    {
        if (!TryComp<SpriteComponent>(uid, out var sprite))
            return;

        var spriteEnt = (uid, sprite);
        if (_sprite.LayerMapTryGet(spriteEnt, "leaking", out var layerIndex, false))
            _sprite.LayerSetVisible(spriteEnt, layerIndex, component.Leaking);
    }

    [SubscribeLocalEvent]
    public void OnAppearanceChange(EntityUid uid, StructureLeakComponent component, ref AppearanceChangeEvent args)
    {
        if (TryComp<IconSmoothComponent>(uid, out var iconSmooth))
            _smooth.SetEnabled(uid, !component.Leaking, iconSmooth);

        if (args.Sprite == null)
            return;

        var sprite = (uid, args.Sprite);

        if (_sprite.LayerMapTryGet(sprite, "leaking", out var layerIndex, false))
        {
            _sprite.RemoveLayer(sprite, layerIndex, false);
        }

        if (!component.Leaking)
            return;

        var index = args.Sprite.AllLayers.Count() - 1;
        var newLayer = _sprite.AddLayer(
            uid,
            new SpriteSpecifier.Rsi(
                new(component.Sprite),
                "DamageLeak"
            ),
            index
        );
        _sprite.LayerMapSet(uid, "leaking", newLayer);
    }
}
