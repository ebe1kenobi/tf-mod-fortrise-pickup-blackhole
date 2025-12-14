using FortRise;
using Monocle;
using TowerFall;

namespace TFModFortRisePickupBlackHole;

// Optional way to use textures
public class TextureRegistry : IRegisterable
{
    // Variants
    public static ISubtextureEntry BlackHole { get; private set; } = null!;

    public static void Register(IModContent content, IModRegistry registry)
    {
    BlackHole = registry.Subtextures.RegisterTexture(
                content.Root.GetRelativePath("Content/Atlas/blackhole.png")
            );
    }
}