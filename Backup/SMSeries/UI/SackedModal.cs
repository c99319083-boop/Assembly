// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SackedModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.ManagerScreen.JobVacancies;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SackedModal : MonoBehaviour
{
  [SerializeField]
  private List<JobVacancyRow> jobOfferRows;
  [SerializeField]
  private Button exitButton;

  private void Awake()
  {
    global::UI.GetInstance().backButtonEnabled = false;
    Game.instance.Random.SetSeed(Game.instance.CurrentDate.GetEpochSeconds());
    this.Populate(Game.instance.jobApplicationManager.BuildManagerJobOffers());
    this.exitButton.onClick.AddListener(new UnityAction(App.instance.ExitGame));
  }

  public void OnDisable() => global::UI.GetInstance().backButtonEnabled = true;

  private void Populate(List<Club> clubList)
  {
    clubList.Shuffle<Club>();
    for (int index = 0; index < this.jobOfferRows.Count; ++index)
      this.jobOfferRows[index].Populate(clubList[index], true);
  }
}
