// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Club.TransfersOutScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Club;

public class TransfersOutScreen : SMSeries.UI.TransfersScreen.Club.TransfersScreen
{
  protected override IEnumerable<Transfer> Transfers
  {
    get
    {
      TransfersController.instance.HistoryManager.PersistTransferHistory();
      this.transferSearch.RebuildHistory();
      return this.transferSearch.SearchByClubTransfersOut(this.teamID);
    }
  }
}
