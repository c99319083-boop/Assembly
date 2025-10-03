// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Club.ClubTransfersScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Club;

public class ClubTransfersScreen : MonoBehaviour
{
  [Header("Game Mode & Team")]
  [SerializeField]
  private bool displayUserClub;
  [SerializeField]
  private List<SMSeries.UI.TransfersScreen.Club.TransfersScreen> screens;

  private void OnEnable()
  {
    if (!this.displayUserClub)
      return;
    this.Populate(Game.instance.CurrentManagedClubId);
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(40);

  public void Populate(short teamID)
  {
    for (int index = 0; index < this.screens.Count; ++index)
      this.screens[index].SetTeamID(teamID);
  }
}
