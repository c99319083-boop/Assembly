// Decompiled with JetBrains decompiler
// Type: ConcernReasonGameTimeLowForSquadStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConcernReasonGameTimeLowForSquadStatus : ConcernReason
{
  public override string GetTextID(int level, PlayerData playerData)
  {
    switch (level)
    {
      case -1:
        return "concern-gametime-happy";
      case 1:
        return "concern-gametime-1";
      case 2:
        return "concern-gametime-2";
      case 3:
        return "concern-gametime-3";
      default:
        return "";
    }
  }
}
