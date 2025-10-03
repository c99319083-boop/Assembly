// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SquadNumberPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SquadNumberPanel : MonoBehaviour
{
  public static Action<int, byte> OnRemoveNumber;
  public static Action<byte, bool, GameObject> OnSetPlayerNumber;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private TMP_Text shirtNumberText;
  [SerializeField]
  private Image shirtImage;
  [SerializeField]
  private Button removeButton;
  private Button button;
  private int shirtNumber;

  public void Draw(int shirtNumber, bool shirtOccupied, int playerId)
  {
    this.shirtNumber = shirtNumber;
    this.shirtNumberText.SetText("{0}", (float) shirtNumber);
    this.button = this.GetComponent<Button>();
    this.button.onClick.RemoveAllListeners();
    if (shirtOccupied)
    {
      PlayerData playerData = Game.playerData(playerId);
      this.AssignShirtColour(playerData);
      this.playerName.SetText(playerData.GetSurname(true));
      this.PopulateRemoveButton(playerId);
    }
    else
      this.EmptyColour();
    this.playerName.gameObject.SetActive(shirtOccupied);
    this.removeButton.gameObject.SetActive(shirtOccupied);
    this.button.onClick.AddListener((UnityAction) (() => this.SetPlayerNumber(shirtOccupied)));
  }

  public void PopulateShirt(int playerID)
  {
    PlayerData playerData = Game.playerData(playerID);
    this.AssignShirtColour(playerData);
    this.playerName.gameObject.SetActive(true);
    this.playerName.SetText(playerData.GetSurname(true));
    this.shirtNumberText.SetText("{0}", (float) this.shirtNumber);
    this.PopulateRemoveButton(playerID);
    this.removeButton.gameObject.SetActive(true);
    this.button.onClick.RemoveAllListeners();
    this.button.onClick.AddListener((UnityAction) (() => this.SetPlayerNumber(true)));
  }

  private void SetPlayerNumber(bool replace)
  {
    Action<byte, bool, GameObject> onSetPlayerNumber = SquadNumberPanel.OnSetPlayerNumber;
    if (onSetPlayerNumber == null)
      return;
    onSetPlayerNumber((byte) this.shirtNumber, replace, this.gameObject);
  }

  private void AssignShirtColour(PlayerData playerData)
  {
    Color colour = Helpers.HexToColour(Game.instance.g_ClubData[(int) Game.instance.CurrentManagedClubId].HomeColour1);
    this.GetComponent<Image>().color = Color.white;
    this.shirtImage.color = playerData.IsGoalKeeper ? FixtureKitHelper.GetHomeKeeperColor(colour, colour) : colour;
  }

  public void AutoPick(PlayerData playerData)
  {
    this.AssignShirtColour(playerData);
    this.playerName.gameObject.SetActive(true);
    this.playerName.SetText(playerData.GetSurname(true));
    this.PopulateRemoveButton(playerData.Id);
    this.removeButton.gameObject.SetActive(true);
    this.button.onClick.RemoveAllListeners();
    this.button.onClick.AddListener((UnityAction) (() => this.SetPlayerNumber(true)));
  }

  public void Clear()
  {
    this.EmptyColour();
    this.playerName.gameObject.SetActive(false);
    this.removeButton.gameObject.SetActive(false);
    this.button.onClick.RemoveAllListeners();
    this.button.onClick.AddListener((UnityAction) (() => this.SetPlayerNumber(false)));
  }

  private void PopulateRemoveButton(int playerID)
  {
    this.removeButton.onClick.RemoveAllListeners();
    this.removeButton.onClick.AddListener((UnityAction) (() => this.RemoveNumber(playerID)));
  }

  private void RemoveNumber(int playerID)
  {
    this.EmptyColour();
    this.playerName.gameObject.SetActive(false);
    this.removeButton.gameObject.SetActive(false);
    this.button.onClick.RemoveAllListeners();
    this.button.onClick.AddListener((UnityAction) (() => this.SetPlayerNumber(false)));
    Action<int, byte> onRemoveNumber = SquadNumberPanel.OnRemoveNumber;
    if (onRemoveNumber == null)
      return;
    onRemoveNumber(playerID, (byte) this.shirtNumber);
  }

  private void EmptyColour()
  {
    this.GetComponent<Image>().color = Color.clear;
    this.shirtImage.color = Helpers.HexToColour(Game.instance.g_ClubData[(int) Game.instance.CurrentManagedClubId].HomeColour1);
  }
}
