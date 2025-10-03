// Decompiled with JetBrains decompiler
// Type: YouthAcademy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class YouthAcademy
{
  private const int YouthIntakeSizeBaseAmount = 3;
  private const int YouthIntakeFrequencyBaseAmount = 26;
  private const int YouthPerIntakeBaseAmount = 1;
  private const int YouthCapacityBaseAmount = 5;

  private static int CurrentLevel => Facilities.GetFacilityLevel(Facility.YouthAcademy);

  public static void ClearYouthAcademy()
  {
    Game.instance.g_youthManager = new YouthManager();
    Game.instance.g_youthManager.NextYouthIntakeDate = Game.instance.CurrentDate.AddMonths(6);
  }

  public static int GetCurrentYouthIntakeWeeks()
  {
    return YouthAcademy.GetYouthIntakeWeeks(YouthAcademy.CurrentLevel);
  }

  public static int GetYouthIntakeWeeks(int level)
  {
    return 26 + Facilities.GetUpgradeIncrease((byte) 11, level);
  }

  public static int GetCurrentIntakeSize() => YouthAcademy.GetIntakeSize(YouthAcademy.CurrentLevel);

  public static int GetIntakeSize(int level) => 3 + Facilities.GetUpgradeIncrease((byte) 10, level);

  public static int GetCurrentPerIntakeAmount()
  {
    return YouthAcademy.GetPerIntakeAmount(YouthAcademy.CurrentLevel);
  }

  public static int GetPerIntakeAmount(int level)
  {
    return 1 + Facilities.GetUpgradeIncrease((byte) 14, level);
  }

  public static int GetCurrentCapacity() => YouthAcademy.GetCapacity(YouthAcademy.CurrentLevel);

  public static int GetCapacity(int level) => 5 + Facilities.GetUpgradeIncrease((byte) 15, level);
}
