// Decompiled with JetBrains decompiler
// Type: ClubSquadStatusTypeProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ClubSquadStatusTypeProfile
{
  private const int MaxRating = 99;

  public int Count { get; private set; }

  public int MinRating { get; private set; } = 99;

  public void Reset()
  {
    this.Count = 0;
    this.MinRating = 99;
  }

  public void AddPlayer(byte playerRating)
  {
    ++this.Count;
    if ((int) playerRating >= this.MinRating)
      return;
    this.MinRating = (int) playerRating;
  }
}
