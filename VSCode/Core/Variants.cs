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
        // Header commun a tous mes mods : sans lui FortRise retombe sur le nom du
        // mod et chacun cree sa propre colonne dans l'ecran des variantes.
        Header = "EBE1 MODS",
        Title = "BlackHole",
        Flags = CustomVariantFlags.None,
        Icon = TextureRegistry.BlackHole
      });
    }
  }
}
