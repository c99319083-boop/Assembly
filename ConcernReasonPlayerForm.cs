// Decompiled with JetBrains decompiler
// Type: ConcernReasonPlayerForm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConcernReasonPlayerForm : ConcernReason
{
  public override string GetTextID(int level, PlayerData playerData)
  {
    switch (level)
    {
      case -3:
        return "concern-formhappy-3";
      case -2:
        return "concern-formhappy-2";
      case -1:
        return "concern-formhappy-1";
      case 1:
        return "concern-formunhappy-1";
      case 2:
        return "concern-formunhappy-2";
      case 3:
        return "concern-formunhappy-3";
      default:
        return "";
    }
  }
}
