// Decompiled with JetBrains decompiler
// Type: DebugConfidenceData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class DebugConfidenceData
{
  public string Result;
  public int PointsAwarded;
  public int UserClubId;
  public int OppClubId;
  public int UserClubRating;
  public int OppClubRating;

  public DebugConfidenceData()
  {
  }

  public DebugConfidenceData(
    string result,
    int pointsAwarded,
    int usersClubId,
    int oppClubId,
    int userRating,
    int oppRating)
  {
    this.Result = result;
    this.PointsAwarded = pointsAwarded;
    this.UserClubId = usersClubId;
    this.OppClubId = oppClubId;
    this.UserClubRating = userRating;
    this.OppClubRating = oppRating;
  }
}
