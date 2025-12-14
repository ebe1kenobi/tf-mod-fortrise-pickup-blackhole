using System;
using System.Collections.Generic;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework;
using MonoMod.Utils;
using TowerFall;

namespace TFModFortRisePickupBlackHole
{
  public class MyTreasureSpawner : IHookable
  {
    public static void Load(IHarmony harmony)
    {
      harmony.Patch(
          AccessTools.DeclaredConstructor(typeof(TreasureSpawner), [typeof(Session), typeof(VersusTowerData)]),
          postfix: new HarmonyMethod(TreasureSpawner_ctor_Postfix)
      );
    }

    public static void TreasureSpawner_ctor_Postfix(TreasureSpawner __instance)
    {
      Logger.Info("TreasureSpawner_ctor_Postfix");
      var ArrowBomb = BlackHolePickup.BlackHoleMeta.Pickups;
      Logger.Info($"BlackHole != null {BlackHolePickup.BlackHoleMeta.Name} {(int)ArrowBomb}");

      if (!TFModFortRisePickupBlackHoleModule.activated())
      {
        __instance.TreasureRates[(int)ArrowBomb] = 0f;
        return;
      }

      Random rnd = new Random();
      int draw;
      if (TFModFortRisePickupBlackHoleModule.Settings.periodicity == "Test")
      {
        draw = 1;
      }
      else
      {
        draw = rnd.Next(0, TFModFortRisePickupBlackHoleModule.Settings.treasureRate);
      }
      Logger.Info($"draw = {draw}");

      if (draw == 1)
      {
        __instance.TreasureRates[(int)ArrowBomb] = 1f;
      }
    }

    //public static List<TreasureChest> GetChestSpawnsForLevel_patch(
    //   On.TowerFall.TreasureSpawner.orig_GetChestSpawnsForLevel orig,
    //   TowerFall.TreasureSpawner self,
    //   List<Vector2> chestPositions,
    //   List<Vector2> bigChestPositions)
    //{ 
    //  List<TreasureChest> chestSpawnsForLevel = orig(self, chestPositions, bigChestPositions);
    //  if (chestSpawnsForLevel.Count == 0)
    //  {
    //    return chestSpawnsForLevel;
    //  }

    //  if (!TFModFortRisePickupBlackHoleModule.activated()) return chestSpawnsForLevel;

    //  if (MySession.NbBlackHolePickupActivated == 0)
    //  {
    //    Random rnd = new Random();
    //    int draw;
    //    if (TFModFortRisePickupBlackHoleModule.Settings.periodicity == TFModFortRisePickupBlackHoleSettings.Test)
    //    {
    //      draw = 1;
    //    }
    //    else
    //    {
    //      draw = rnd.Next(0, TFModFortRisePickupBlackHoleModule.Settings.treasureRate); 
    //    }
    //    Logger.Info("GetChestSpawnsForLevel_patch BlackHole draw="+ draw);
    //    if (draw == 1)
    //    {
    //      var dynData = DynamicData.For(chestSpawnsForLevel[0]);
    //      List<Pickups> pickups = (List<Pickups>)dynData.Get("pickups");
    //      pickups[0] = ModRegisters.PickupType<BlackHolePickup>();
    //      MySession.NbBlackHolePickupActivated++;
    //      dynData.Dispose();
    //    }
    //  }

    //  return chestSpawnsForLevel;
    //}
  }
}