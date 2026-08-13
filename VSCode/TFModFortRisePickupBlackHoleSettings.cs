using FortRise;

namespace TFModFortRisePickupBlackHole
{
  public class TFModFortRisePickupBlackHoleSettings : ModuleSettings
  {

    public override void Create(ISettingsCreate settings)
    {
      settings.CreateOnOff("Pickup activated even \n\nwhen variant is not selected", activated, (x) => activated = x);
      settings.CreateOptions("Periodicity", periodicity, ["Normal", "Test"], (x) => periodicity = x.Item1);
      settings.CreateOptions("Treasure rate", Rarity.LabelOf(treasureRarity), Rarity.Labels,
          (x) => treasureRarity = x.Item2);
      settings.CreateOnOff("Random teleportation", random, (x) => random = x);
      settings.CreateNumber("Attraction radius", attractionRadius, (x) => attractionRadius = x, 0, 320);
      settings.CreateNumber("Attraction force", attractionForce, (x) => attractionForce = x, 0, 10);
      settings.CreateNumber("Teleport radius (distance \n\nwhen the player is teleport)", teleportRadius, (x) => teleportRadius = x, 5, 20);

    }

    //[SettingsName("Pickup activated even \n\nwhen variant is not selected")]
    public bool activated { get; set; } = false;


    //public const int OncePerMatch = 0;
    //public const int OncePerRound = 1;
    //public const int Test = 2;
    //[SettingsOptions("OncePerMatch", "OncePerRound", "Test")]
    public string periodicity { get; set; } = "Normal";

    /// <summary>
    /// Le cran d'apparition, index dans Rarity.Steps.
    ///
    /// Un index et non le taux lui-meme : c'est ce que rend la liste de l'ecran des
    /// options, et cela evite d'avoir a relire une valeur qui ne serait plus dans
    /// l'echelle. Le defaut est celui de la bombe, l'objet rare du jeu - l'ancien
    /// reglage partait de l'equivalent d'une fleche, ce qui etait beaucoup.
    ///
    /// Sans effet en mode TEST, qui impose son propre taux.
    /// </summary>
    public int treasureRarity { get; set; } = Rarity.Default;
    
    //[SettingsName("Random teleportation")]
    public bool random { get; set; } = false;

    //[SettingsName("Attraction radius")]
    //[SettingsNumber(0, 320)]
    public int attractionRadius { get; set; } = 60;

    //[SettingsName("Attraction force")]
    //[SettingsNumber(0, 10)]
    public int attractionForce { get; set; } = 3;

    //[SettingsName("Teleport radius (distance \n\nwhen the player is teleport)")]
    //[SettingsNumber(5, 20)]
    public int teleportRadius { get; set; } = 15;


  }
}
