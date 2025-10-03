// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SeasonWinnerPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SeasonWinnerPanel : MonoBehaviour
{
  [SerializeField]
  private Image winningTeamImage;
  [SerializeField]
  private TMP_Text winningTeamName;
  [SerializeField]
  private TMP_Text awardName;
  private short winningTeamId;

  public void Populate(short winningTeamId, string seasonId)
  {
    this.winningTeamId = winningTeamId;
    ImageController.GetInstance().LoadImage((int) winningTeamId, this.winningTeamImage, ImageType.Club);
    this.winningTeamName.text = Club.GetName(winningTeamId);
    this.awardName.SetText($"{Translation.GetText("trophy-modal-winners")} - {seasonId}");
    Button component = this.GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener(new UnityAction(this.OnClickPanel));
  }

  private void OnClickPanel()
  {
    if ((int) this.winningTeamId == (int) Game.instance.CurrentManagedClubId)
      global::UI.GetInstance().ChangeScreen(9);
    else
      ModalController.Instance().ShowOppositionClubModal((int) this.winningTeamId);
  }
}
