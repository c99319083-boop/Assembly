// Decompiled with JetBrains decompiler
// Type: StadiumStaticData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class StadiumStaticData
{
  private static bool isLoaded = false;

  public static Dictionary<short, StadiumStaticData.StadiumBuilding> StadiumList { get; set; } = new Dictionary<short, StadiumStaticData.StadiumBuilding>();

  public static Dictionary<int, StadiumCapacities> StadiumPieceCapacitiesList { get; set; } = new Dictionary<int, StadiumCapacities>();

  public static Dictionary<int, StadiumBuildTimes> StadiumPieceConstructDaysList { get; set; } = new Dictionary<int, StadiumBuildTimes>();

  internal static void Load()
  {
    if (StadiumStaticData.isLoaded)
      return;
    StadiumStaticData.LoadStadiumList();
    StadiumStaticData.LoadStadiumCapacitiesList();
    StadiumStaticData.LoadStadiumConstructDaysList();
    StadiumStaticData.isLoaded = true;
  }

  private static void LoadStadiumList()
  {
    foreach (StadiumBuildingRec stadiumBuildingRec in Game.instance.sqLiteDataService.stadiumBuildingTbl.GetItems())
      StadiumStaticData.StadiumList.Add(stadiumBuildingRec.clubId, new StadiumStaticData.StadiumBuilding(stadiumBuildingRec.BuildStandList(), stadiumBuildingRec.BuildRoofList()));
  }

  private static void LoadStadiumCapacitiesList()
  {
    foreach (StadiumPieceCapacitiesRec stadiumPieceCapacitiesRec in Game.instance.sqLiteDataService.StadiumPieceCapacitiesTbl.GetItems())
      StadiumStaticData.StadiumPieceCapacitiesList.Add((int) stadiumPieceCapacitiesRec.pieceId, new StadiumCapacities(stadiumPieceCapacitiesRec));
  }

  private static void LoadStadiumConstructDaysList()
  {
    foreach (StadiumBuildTimesRec stadiumBuildTimesRec in Game.instance.sqLiteDataService.stadiumBuildTimesTbl.GetItems())
      StadiumStaticData.StadiumPieceConstructDaysList.Add((int) stadiumBuildTimesRec.level, new StadiumBuildTimes(stadiumBuildTimesRec));
  }

  public static int GetStadiumPieceCapacity(int level, StadiumGenerator.StadiumPos pos)
  {
    StadiumStaticData.Load();
    if ((int) pos % 4 == 0)
      return StadiumStaticData.StadiumPieceCapacitiesList[level].standAmount;
    return (int) pos % 2 == 0 ? StadiumStaticData.StadiumPieceCapacitiesList[level].goalAmount : StadiumStaticData.StadiumPieceCapacitiesList[level].cornerAmount;
  }

  public static int GetStadiumPieceBuildDays(int level, StadiumGenerator.StadiumPos pos)
  {
    int originalValue = 70 + 28 * level;
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.QuickDryCement, out trait))
      originalValue = (int) Helpers.ApplyPercentageModifier((float) originalValue, trait.CurrentLevelData.AffectAmount);
    return originalValue;
  }

  public static StadiumStaticData.StadiumBuilding GetFallbackStadium(short clubID)
  {
    Club.GetStadiumDataID(clubID);
    int stadiumSize1 = Club.GetStadiumSize(clubID);
    Dictionary<short, short> inGameAndWikiIds = ClubList.GetClubInGameAndWikiIDs();
    short key = -1;
    int num1 = 0;
    foreach (KeyValuePair<short, StadiumStaticData.StadiumBuilding> stadium in StadiumStaticData.StadiumList)
    {
      if (inGameAndWikiIds.ContainsKey(stadium.Key))
      {
        StadiumData.GetName(Club.GetStadiumDataID(inGameAndWikiIds[stadium.Key]));
        int stadiumSize2 = Club.GetStadiumSize(inGameAndWikiIds[stadium.Key]);
        if (stadiumSize2 == stadiumSize1)
          return stadium.Value;
        int num2 = stadiumSize2 >= stadiumSize1 ? stadiumSize2 - stadiumSize1 : stadiumSize1 - stadiumSize2;
        if (key == (short) -1)
        {
          key = stadium.Key;
          num1 = num2;
        }
        else if (num2 < num1)
        {
          key = stadium.Key;
          num1 = num2;
        }
      }
    }
    return StadiumStaticData.StadiumList[key];
  }

  public class StadiumBuilding
  {
    public byte[] stands;
    public byte[] roof;

    public StadiumBuilding(byte[] Stands, byte[] Roofs)
    {
      this.stands = Stands;
      this.roof = Roofs;
    }
  }
}
