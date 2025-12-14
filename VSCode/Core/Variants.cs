using FortRise;

namespace TFModFortRisePickupBlackHole
{
  public class Variants : IRegisterable
  {
    public static IVariantEntry BlackHole = null!;

    public static void Register(IModContent content, IModRegistry registry)
    {
      BlackHole = registry.Variants.RegisterVariant("BlackHole", new()
      {
        Title = "BlackHole",
        Flags = CustomVariantFlags.None,
        Icon = TextureRegistry.BlackHole
      });
    }
  }
}
