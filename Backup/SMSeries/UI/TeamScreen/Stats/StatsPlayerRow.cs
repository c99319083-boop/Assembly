// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Stats.StatsPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen.Stats;

public abstract class StatsPlayerRow : MonoBehaviour
{
  [SerializeField]
  private Image playerImage;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image teamLogo;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text appearances;
  private int playerID;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickStatRow));
  }

  public virtual void Populate(PlayerData playerData, StatContainer stats)
  {
    this.playerID = playerData.Id;
    this.transform.name = playerData.Id.ToString();
    this.playerName.SetText(playerData.FullName);
    ImageController.GetInstance().LoadImage(playerData.Id, this.playerImage, ImageType.Player);
    this.teamName.SetText(playerData.IsFreeAgent ? Translation.GetText("free-agent") : playerData.ClubData.Name);
    ImageController.GetInstance().LoadImage((int) playerData.ClubId, this.teamLogo, ImageType.Club);
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(playerData.CountryData().Code);
    this.appearances.SetText("{0}", (float) stats.TotalAppearances);
  }

  private void OnClickStatRow() => ModalController.Instance().ShowPlayerProfileModal(this.playerID);
}
