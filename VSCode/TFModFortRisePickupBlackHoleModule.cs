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
        typeof(Variants)

    ];
    internal Type[] Hookables = [
        //typeof(MyPickup),
        //typeof(MySession),
        typeof(MyTreasureSpawner),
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
      TFModFortRisePickupBlackHole.Logger.Init("BlackHole");

      foreach (var hookable in Hookables)
      {
        hookable.GetMethod(nameof(IHookable.Load))!.Invoke(null, [context.Harmony]);
      }

      foreach (var registerable in Registerables)
      {
        registerable.GetMethod(nameof(IRegisterable.Register))!.Invoke(null, [content, context.Registry]);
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
