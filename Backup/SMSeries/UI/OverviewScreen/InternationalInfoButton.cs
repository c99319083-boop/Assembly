// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.InternationalInfoButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class InternationalInfoButton : PanelButton
{
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text stadium;
  private InternationalTeam internationalTeam;

  private void Awake() => this.PopulateButton();

  private void OnEnable()
  {
    this.internationalTeam = Game.instance.CurrentManagedInternationalTeam;
    this.Populate();
  }

  private void Populate()
  {
    this.teamName.SetText(this.internationalTeam.Name);
    ImageController.GetInstance().LoadInternationalTeamImage(this.internationalTeam, this.teamImage);
    this.stadium.SetText($"{StadiumData.GetName(this.internationalTeam.StadiumID)}\n{string.Format("{0:#,###0}", (object) StadiumData.GetSize(this.internationalTeam.StadiumID))}");
  }

  protected override void OnClickButton() => global::UI.GetInstance().ChangeScreen(208 /*0xD0*/);
}
