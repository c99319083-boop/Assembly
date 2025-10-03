// Decompiled with JetBrains decompiler
// Type: CustomSort
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class CustomSort
{
  public static int SortByRatingQuickOnlyDesc(int a, int b)
  {
    return (int) Game.playerData(b).RatingQuick - (int) Game.playerData(a).RatingQuick;
  }

  public static int SortByRatingQuickOnlyDesc(PlayerData a, PlayerData b)
  {
    return (int) b.RatingQuick - (int) a.RatingQuick;
  }

  public static int SortByRatingDesc(PlayerData a, PlayerData b)
  {
    int ratingPrecise1 = (int) a.GetRatingPrecise(Game.instance.CurrentDate);
    int ratingPrecise2 = (int) b.GetRatingPrecise(Game.instance.CurrentDate);
    return ratingPrecise1 != ratingPrecise2 ? ratingPrecise2 - ratingPrecise1 : string.Compare(a.GetSurname(), b.GetSurname());
  }

  public static int ClubSortByValue(ChosenLeague.ClubValue a, ChosenLeague.ClubValue b)
  {
    if (a.Value < b.Value)
      return 1;
    return a.Value > b.Value ? -1 : 0;
  }
}
