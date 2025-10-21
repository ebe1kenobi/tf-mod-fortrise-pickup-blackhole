using FortRise;

namespace TFModFortRisePickupBlackHole
{
  public class TFModFortRisePickupBlackHoleSettings : ModuleSettings
  {


    [SettingsName("Pickup activated even \n\nwhen variant is not selected")]
    public bool activated = false;

    [SettingsName("Treasure Rate 1 chance on N, choose N")]
    [SettingsNumber(10, 100)]
    public int treasureRate = 100;

    public const int OncePerMatch = 0;
    public const int OncePerRound = 1;
    public const int Test = 2;
    [SettingsOptions("OncePerMatch", "OncePerRound", "Test")]
    public int periodicity = 0;
    
    [SettingsName("Random teleportation")]
    public bool random = false;

    [SettingsName("Attraction radius")]
    [SettingsNumber(0, 320)]
    public int attractionRadius = 60;

    [SettingsName("Attraction force")]
    [SettingsNumber(0, 10)]
    public int attractionForce = 3;

    [SettingsName("Teleport radius (distance \n\nwhen the player is teleport)")]
    [SettingsNumber(5, 20)]
    public int teleportRadius = 15;


  }
}
