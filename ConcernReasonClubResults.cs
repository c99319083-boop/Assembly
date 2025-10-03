// Decompiled with JetBrains decompiler
// Type: ConcernReasonClubResults
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConcernReasonClubResults : ConcernReason
{
  public override string GetTextID(int level, PlayerData playerData)
  {
    switch (level)
    {
      case -2:
        return "concern-resultshappy-2";
      case -1:
        return "concern-resultshappy-1";
      case 1:
        return "concern-resultsunhappy-1";
      case 2:
        return "concern-resultsunhappy-2";
      case 3:
        return "concern-resultsunhappy-3";
      default:
        return "";
    }
  }
}
