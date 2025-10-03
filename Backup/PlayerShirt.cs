// Decompiled with JetBrains decompiler
// Type: PlayerShirt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using SMSeries.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class PlayerShirt : MonoBehaviour
{
  private PlayerData playerData;

  private void OnEnable()
  {
    SquadNumberModal.OnConfirmSquadNumberChanges += new System.Action(this.OnConfirmSquadNumberChanges);
  }

  private void OnDisable()
  {
    SquadNumberModal.OnConfirmSquadNumberChanges -= new System.Action(this.OnConfirmSquadNumberChanges);
  }

  private void OnConfirmSquadNumberChanges() => this.SetNumber();

  public void DisplayShirt(PlayerData data)
  {
    this.playerData = data;
    this.SetNumber();
    if (!this.playerData.IsFreeAgent)
    {
      Color colour = Helpers.HexToColour(Game.instance.g_ClubData[(int) this.playerData.ClubId].HomeColour1);
      this.transform.Find("Shirt").GetComponent<Image>().color = this.playerData.IsGoalKeeper ? Color.green : colour;
      this.DrawShirtStyle();
    }
    else
      this.transform.Find("Shirt").GetComponent<Image>().color = Color.grey;
  }

  private void SetNumber()
  {
    this.transform.parent.Find("PlayerNumber").GetComponent<TMP_Text>().text = this.playerData.SquadNo == (byte) 0 ? "" : this.playerData.SquadNo.ToString();
  }

  private void DrawShirtStyle()
  {
    if (this.playerData.IsGoalKeeper)
      return;
    ClubKitStyle kitStyle = Club.GetKitStyle(Game.instance.g_ClubData[(int) this.playerData.ClubId].KitID);
    if (kitStyle == ClubKitStyle.Block)
      return;
    Transform transform = (Transform) null;
    switch (kitStyle - 1)
    {
      case ClubKitStyle.Block:
        transform = this.transform.Find("Stripes");
        break;
      case ClubKitStyle.Stripes:
        transform = this.transform.Find("Sleeves");
        break;
      case ClubKitStyle.Sleeves:
        transform = this.transform.Find("Halves");
        break;
      case ClubKitStyle.HalfHalf:
        transform = this.transform.Find("Hoops");
        break;
    }
    if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
      return;
    transform.gameObject.SetActive(true);
    transform.GetComponent<Image>().color = Helpers.HexToColour(Game.instance.g_ClubData[(int) this.playerData.ClubId].HomeColour2);
  }
}
