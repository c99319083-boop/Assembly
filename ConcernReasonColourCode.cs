// Decompiled with JetBrains decompiler
// Type: ConcernReasonColourCode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConcernReasonColourCode : ConcernReason
{
  private string[] happyReasons = new string[2]
  {
    "concern-personalhappy-1",
    "concern-personalhappy-2"
  };

  public override string GetTextID(int level, PlayerData playerData)
  {
    if (level == 1)
      return "concern-personalunhappy-1";
    return level == -1 ? this.GetSeededRandomString(playerData, this.happyReasons) : "";
  }
}
