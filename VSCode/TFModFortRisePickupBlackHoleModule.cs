using System;
using System.Diagnostics;
using System.Reflection.Metadata;
using FortRise;
using Microsoft.Extensions.Logging;
using Monocle;
using MonoMod.Cil;
using TowerFall;

namespace TFModFortRisePickupBlackHole
{
  public class TFModFortRisePickupBlackHoleModule : Mod
  {
    public static TFModFortRisePickupBlackHoleModule Instance;


    private static Type[] Registerables = [
        typeof(BlackHolePickup),
        typeof(TextureRegistry),
        typeof(Variants),
        // Apres le pickup : le hook de tour cite sa valeur Pickups, qui n'existe
        // qu'une fois l'enregistrement fait.
        typeof(TreasureRates)
    ];
    internal Type[] Hookables = [
        //typeof(MyPickup),
        //typeof(MySession),
        typeof(MyTreasureSpawner),
        typeof(MyVariantToggle),
    ];
    public static TFModFortRisePickupBlackHoleSettings Settings => Instance.GetSettings<TFModFortRisePickupBlackHoleSettings>()!;
    public Atlas Atlas;
    //public override Type SettingsType => typeof(TFModFortRisePickupBlackHoleSettings);
    //public static TFModFortRisePickupBlackHoleSettings Settings => (TFModFortRisePickupBlackHoleSettings)Instance.InternalSettings;
    public TFModFortRisePickupBlackHoleModule(IModContent content, IModuleContext context, ILogger logger) : base(content, context, logger)
    {
      if(!Debugger.IsAttached)
      {
        //Debugger.Launch(); // Proposera d’attacher Visual Studio
      }
      Instance = this;
      TFModFortRisePickupBlackHole.Logger.Init(logger);

      foreach (var hookable in Hookables)
      {
        hookable.GetMethod(nameof(IHookable.Load))!.Invoke(null, [context.Harmony]);
      }

      foreach (var registerable in Registerables)
      {
        registerable.GetMethod(nameof(IRegisterable.Register))!.Invoke(null, [content, context.Registry]);
      }
    }

    /// <summary>
    /// Ecrit les reglages sur le disque tout de suite.
    ///
    /// FortRise ne les enregistre qu'en sortant de SON ecran d'options : un reglage
    /// change depuis la fenetre de la variante ne vivrait qu'en memoire et serait
    /// perdu en quittant. SaveSettings est internal cote FortRise, d'ou la reflexion.
    /// </summary>
    public static void SaveSettingsNow()
    {
      if (Instance == null)
      {
        return;
      }

      try
      {
        var method = typeof(Mod).GetMethod("SaveSettings",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        method?.Invoke(Instance, null);
      }
      catch (Exception e)
      {
        TFModFortRisePickupBlackHole.Logger.Info($"[Settings] sauvegarde immediate impossible : {e.Message}");
      }
    }

    public override ModuleSettings CreateSettings()
    {
      return new TFModFortRisePickupBlackHoleSettings();
    }

    public static bool activated()
    {
      return Variants.BlackHole.IsActive() || TFModFortRisePickupBlackHoleModule.Settings.activated;
    }
  }
}
