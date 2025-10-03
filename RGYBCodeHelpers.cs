// Decompiled with JetBrains decompiler
// Type: RGYBCodeHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class RGYBCodeHelpers
{
  public static RGYBCompatibility GetPlayerCompatibilityWithCurrentClub(PlayerData playerData)
  {
    return RGYBCodeHelpers.GetCodeCompatibility(playerData.ClubData.RGYBCode, playerData.RGYBCode);
  }

  public static RGYBCode GetRandomRGYBCode()
  {
    return (UnityEngine.Object) Game.instance != (UnityEngine.Object) null ? (RGYBCode) (Game.instance.Random.GetRand() % 4) : (RGYBCode) new System.Random().Next(0, 4);
  }

  public static RGYBCode GetRandomWeightedRGYBCode(RGYBCode baseRGYBCode)
  {
    double rand = Game.instance.Random.GetRand(0.0, 1.0);
    if (rand <= 0.5)
      return baseRGYBCode;
    if (rand <= 0.75)
      return RGYBCodeHelpers.GetNextCodeClockwise(baseRGYBCode);
    return rand <= 0.9 ? RGYBCodeHelpers.GetNextCodeAntiClockwise(baseRGYBCode) : RGYBCodeHelpers.GetOppositeCode(baseRGYBCode);
  }

  public static RGYBCode GetNextCodeClockwise(RGYBCode baseRGYBCode)
  {
    return (RGYBCode) ((uint) (baseRGYBCode + (byte) 1) % 4U);
  }

  public static RGYBCode GetNextCodeAntiClockwise(RGYBCode baseRGYBCode)
  {
    return (RGYBCode) ((uint) (baseRGYBCode + (byte) 3) % 4U);
  }

  public static RGYBCode GetOppositeCode(RGYBCode baseRGYBCode)
  {
    return (RGYBCode) ((uint) (baseRGYBCode + (byte) 2) % 4U);
  }

  public static RGYBCompatibility GetCodeCompatibility(RGYBCode compareOne, RGYBCode compareTwo)
  {
    if (compareOne == compareTwo)
      return RGYBCompatibility.High;
    return RGYBCodeHelpers.GetOppositeCode(compareOne) == compareTwo ? RGYBCompatibility.Low : RGYBCompatibility.Medium;
  }

  public static RGYBCompatibility GetCompatiblityForClub(Club clubData, PlayerData playerData)
  {
    return RGYBCodeHelpers.GetCodeCompatibility(clubData.RGYBCode, playerData.RGYBCode);
  }

  public static bool IsPlayerCompatibleWithClubChance(
    RGYBCode playerRGYBCode,
    RGYBCode clubRGYBCode)
  {
    switch (RGYBCodeHelpers.GetCodeCompatibility(clubRGYBCode, playerRGYBCode))
    {
      case RGYBCompatibility.Low:
        if (Game.instance.Random.GetRand(0, 100) > 70)
          return false;
        break;
      case RGYBCompatibility.Medium:
        if (Game.instance.Random.GetRand(0, 100) > 90)
          return false;
        break;
    }
    return true;
  }
}
