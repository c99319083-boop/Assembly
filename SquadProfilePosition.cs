// Decompiled with JetBrains decompiler
// Type: SquadProfilePosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SquadProfilePosition
{
  public short numTopPlayers { get; set; }

  public bool playersRequired { get; set; }

  public short topPlayersRatingAverage { get; set; }

  public void Reset()
  {
    this.topPlayersRatingAverage = (short) 0;
    this.numTopPlayers = (short) 0;
    this.topPlayersRatingAverage = (short) 0;
  }

  public void Add(short playerRating)
  {
    this.topPlayersRatingAverage += playerRating;
    ++this.numTopPlayers;
  }

  public void CalcAverage()
  {
    if (this.numTopPlayers == (short) 0)
      return;
    this.topPlayersRatingAverage /= this.numTopPlayers;
  }

  public void CheckIfRequired(short TopPlayersRatingAverage)
  {
    if ((int) TopPlayersRatingAverage <= (int) this.topPlayersRatingAverage)
      return;
    this.playersRequired = true;
  }
}
