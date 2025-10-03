// Decompiled with JetBrains decompiler
// Type: Game_Logic.Competition.AssociationList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace Game_Logic.Competition;

public class AssociationList
{
  internal static void TransferWindowClosing()
  {
    foreach (Association association in Game.instance.g_association.Values)
      association.ProcessLastDayOfTransferWindow();
  }

  internal static void BuildCupLists()
  {
    foreach (Association association in Game.instance.g_association.Values)
      association.BuildCupList();
  }
}
