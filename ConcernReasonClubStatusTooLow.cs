// Decompiled with JetBrains decompiler
// Type: ConcernReasonClubStatusTooLow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConcernReasonClubStatusTooLow : ConcernReason
{
  public override string GetTextID(int level, PlayerData playerData)
  {
    switch (level)
    {
      case -2:
        return "concern-clubhappy-2";
      case -1:
        return "concern-clubhappy-1";
      case 1:
        return "concern-clubunhappy-1";
      case 2:
        return "concern-clubunhappy-2";
      default:
        return "";
    }
  }
}
