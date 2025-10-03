// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.RecordsRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class RecordsRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text value;
  [SerializeField]
  private Image recordImage;
  [SerializeField]
  private TMP_Text recordHolderName;

  public void SetTitle(string text) => this.title.text = text;

  public void PopulatePlayer(string text, int playerID)
  {
    this.value.text = text;
    this.recordHolderName.text = Game.playerData(playerID).ShortName;
    ImageController.GetInstance().LoadImage(playerID, this.recordImage, ImageType.Player);
  }

  public void PopulateTeam(string text, short teamID, bool isClubMode)
  {
    if (isClubMode)
      this.PopulateClub(text, teamID);
    else
      this.PopulateInternational(text, (int) teamID);
  }

  private void PopulateClub(string text, short teamID)
  {
    this.value.text = text;
    this.recordHolderName.text = Club.GetName(teamID);
    ImageController.GetInstance().LoadImage((int) teamID, this.recordImage, ImageType.Club);
  }

  private void PopulateInternational(string text, int teamID)
  {
    this.value.text = text;
    this.recordHolderName.text = Game.GetInternationalTeam(teamID).Name;
    ImageController.GetInstance().LoadInternationalTeamImage(Game.GetInternationalTeam(teamID), this.recordImage);
  }
}
