// Decompiled with JetBrains decompiler
// Type: TopYoungster
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class TopYoungster
{
  internal int Id { get; set; } = -1;

  private byte Potential { get; set; }

  private byte Rating { get; set; }

  internal void Clear()
  {
    this.Id = -1;
    this.Potential = (byte) 0;
    this.Rating = (byte) 0;
  }

  internal void ConsiderPlayer(PlayerData playerData)
  {
    if (playerData.Age > 22 || (int) playerData.SupposedPotential <= (int) this.Potential && ((int) playerData.SupposedPotential != (int) this.Potential || (int) playerData.RatingQuick <= (int) this.Rating))
      return;
    this.Id = playerData.Id;
    this.Potential = playerData.SupposedPotential;
    this.Rating = playerData.RatingQuick;
  }
}
