// Decompiled with JetBrains decompiler
// Type: ConcernReason
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public abstract class ConcernReason
{
  public abstract string GetTextID(int level, PlayerData playerData);

  public string GetSeededRandomString(PlayerData playerData, string[] strings)
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed(playerData.Id + (int) playerData.ClubId);
    string seededRandomString = strings[Game.instance.Random.GetRand() % strings.Length];
    Game.instance.Random.SetSeed(seed);
    return seededRandomString;
  }
}
