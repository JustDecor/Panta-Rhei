using Robust.Shared.Serialization;

namespace Content.JustDecor.Shared.Visuals;

[Serializable, NetSerializable]
public enum JustDecorClientTextureVisionMode : byte
{
    Xeno = 0,
    Skeleton = 1,
    Food = 2,
}
