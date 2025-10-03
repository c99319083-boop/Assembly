// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SquadNumberModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SquadNumberModal : MonoBehaviour
{
  public static System.Action OnConfirmSquadNumberChanges;
  [SerializeField]
  private Button clearButton;
  [SerializeField]
  private Button autoPickButton;
  [SerializeField]
  private Button undoButton;
  [SerializeField]
  private Button submitButton;
  [SerializeField]
  private Transform unassignedPlayersPanel;
  [SerializeField]
  private GameObject helperRow;
  private Dictionary<byte, int> unavailableNumbers = new Dictionary<byte, int>();
  private List<byte> availableNumbers = new List<byte>();
  private List<int> playersToSet = new List<int>();
  private Club clubData;

  public static int SelectedPlayerID { get; set; } = -1;

  private void OnEnable()
  {
    SquadNumberPanel.OnRemoveNumber += new Action<int, byte>(this.RemoveNumber);
    SquadNumberPanel.OnSetPlayerNumber += new Action<byte, bool, GameObject>(this.SetPlayerNumber);
  }

  private void OnDisable()
  {
    SquadNumberPanel.OnRemoveNumber -= new Action<int, byte>(this.RemoveNumber);
    SquadNumberPanel.OnSetPlayerNumber -= new Action<byte, bool, GameObject>(this.SetPlayerNumber);
  }

  public void Populate(int playerFromInbox = -1, List<int> lineup = null)
  {
    this.clubData = Game.CurrentUserClubData;
    SquadNumberModal.SelectedPlayerID = playerFromInbox;
    this.unavailableNumbers = new Dictionary<byte, int>();
    this.availableNumbers = new List<byte>((IEnumerable<byte>) this.clubData.AvailableSquadNo);
    PlayerSquad squad = this.clubData.squad;
    for (int key = 0; key < squad.Count; ++key)
      this.GetUnassignedPlayersAndAvailableNumbers(squad[key]);
    CrashReportLogging.LogToThirdParty("Squad Number Modal: AllPlayers looped");
    if (lineup == null)
    {
      this.playersToSet = this.clubData.PlayersWithoutSquadNumber;
    }
    else
    {
      this.playersToSet = new List<int>((IEnumerable<int>) lineup);
      Helpers.ShowToast(Translation.GetText("unassigned-players-toast"));
    }
    CrashReportLogging.LogToThirdParty("Squad Number Modal: playersToSet assigned");
    this.LoopUnassignedPlayers();
    CrashReportLogging.LogToThirdParty("Squad Number Modal: UnassignedPlayers looped");
    this.InitiateNumberTabs();
    this.DrawTab((byte) 0);
    this.DrawRows((byte) 1, (byte) 20, this.transform.Find("Container/Content/SquadNumberContainer/Container0").gameObject);
    CrashReportLogging.LogToThirdParty("Squad Number Modal: Tabs and Rows drawn");
    this.PopulateButtons(lineup);
    CrashReportLogging.LogToThirdParty("Squad Number Modal: BottomPanel Buttons set");
  }

  private void LoopUnassignedPlayers()
  {
    foreach (int playersTo in this.playersToSet)
    {
      int playerID = playersTo;
      PlayerData playerData = Game.playerData(playerID);
      GameObject playerClone = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
      playerClone.name = "Row " + playerID.ToString();
      this.SetPlayerContent(playerClone, playerData);
      playerClone.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enable => this.OnClickUnassignedPlayerRow(playerID, enable)));
      playerClone.GetComponent<Toggle>().isOn = playerID == SquadNumberModal.SelectedPlayerID;
    }
    this.helperRow.SetActive(false);
  }

  private void OnClickUnassignedPlayerRow(int playerID, bool enable)
  {
    if (!enable)
      return;
    SquadNumberModal.SelectedPlayerID = playerID;
  }

  private void GetUnassignedPlayersAndAvailableNumbers(PlayerData playerData)
  {
    if (playerData.SquadNo == (byte) 0)
      return;
    if (!this.unavailableNumbers.ContainsKey(playerData.SquadNo))
    {
      this.unavailableNumbers.Add(playerData.SquadNo, playerData.Id);
    }
    else
    {
      this.playersToSet.Add(playerData.Id);
      playerData.SquadNo = (byte) 0;
    }
  }

  private void InitiateNumberTabs()
  {
    Transform transform = this.transform.Find("Container/Content/SquadNumberContainer/TabsHorizontalPanel_SquadNumbers");
    transform.Find("Tab0").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled => this.DrawTab((byte) 0)));
    transform.Find("Tab1").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled => this.DrawTab((byte) 1)));
    transform.Find("Tab2").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled => this.DrawTab((byte) 2)));
    transform.Find("Tab3").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled => this.DrawTab((byte) 3)));
    transform.Find("Tab4").GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enabled => this.DrawTab((byte) 4)));
  }

  private void PopulateButtons(List<int> lineup)
  {
    this.autoPickButton.onClick.AddListener(new UnityAction(this.AutoPick));
    this.clearButton.onClick.AddListener(new UnityAction(this.Clear));
    this.clearButton.interactable = true;
    this.submitButton.onClick.AddListener(new UnityAction(this.Submit));
    this.submitButton.interactable = false;
    this.undoButton.onClick.AddListener((UnityAction) (() => this.UndoChanges(lineup)));
    this.undoButton.interactable = false;
  }

  private void DrawTab(byte tab, GameObject undo = null)
  {
    bool flag = true;
    foreach (Transform transform in this.transform.Find("Container/Content/SquadNumberContainer"))
    {
      if (transform.name.Contains("Container"))
      {
        if (transform.name == "Container" + tab.ToString())
        {
          transform.gameObject.SetActive(true);
          flag = false;
        }
        else
          transform.gameObject.SetActive(false);
      }
    }
    if (flag || (UnityEngine.Object) undo != (UnityEngine.Object) null)
    {
      GameObject container;
      if ((UnityEngine.Object) undo == (UnityEngine.Object) null)
      {
        Transform parent = this.transform.Find("Container/Content/SquadNumberContainer");
        container = UnityEngine.Object.Instantiate<GameObject>(parent.Find("Container0").gameObject, parent);
      }
      else
        container = undo;
      container.name = "Container" + tab.ToString();
      container.SetActive(true);
      byte low;
      byte high;
      switch (tab)
      {
        case 0:
          low = (byte) 1;
          high = (byte) 20;
          break;
        case 1:
          low = (byte) 21;
          high = (byte) 40;
          break;
        case 2:
          low = (byte) 41;
          high = (byte) 60;
          break;
        case 3:
          low = (byte) 61;
          high = (byte) 80 /*0x50*/;
          break;
        default:
          low = (byte) 81;
          high = (byte) 99;
          Transform transform = container.transform.Find("Row4/20");
          transform.Find("Number").gameObject.SetActive(false);
          transform.Find("Player Name").gameObject.SetActive(false);
          transform.Find("Remove").gameObject.SetActive(false);
          transform.Find("panel").gameObject.SetActive(false);
          transform.GetComponent<Image>().color = Color.clear;
          transform.GetComponent<Button>().interactable = false;
          break;
      }
      this.DrawRows(low, high, container);
    }
    this.transform.Find("Container/Content/SquadNumberContainer").gameObject.SetActive(true);
  }

  private void DrawRows(byte low, byte high, GameObject container)
  {
    for (byte index = low; (int) index <= (int) high; ++index)
    {
      byte shirtNumber = index;
      GameObject shirtPanel = this.GetShirtPanel(container, index);
      bool shirtOccupied = this.unavailableNumbers.ContainsKey(index);
      int playerId = -1;
      if (shirtOccupied)
        playerId = this.unavailableNumbers[index];
      shirtPanel.GetComponent<SquadNumberPanel>().Draw((int) shirtNumber, shirtOccupied, playerId);
    }
  }

  private GameObject GetShirtContainer(byte squadNo)
  {
    Transform transform = this.transform.Find("Container/Content/SquadNumberContainer");
    if (squadNo < (byte) 21)
      return transform.Find("Container0").gameObject;
    if (squadNo < (byte) 41)
      return transform.Find("Container1").gameObject;
    if (squadNo < (byte) 61)
      return transform.Find("Container2").gameObject;
    return squadNo < (byte) 81 ? transform.Find("Container3").gameObject : transform.Find("Container4").gameObject;
  }

  private GameObject GetShirtPanel(GameObject container, byte squadNo)
  {
    string name = container.name;
    byte numericValue = (byte) char.GetNumericValue(name[name.Length - 1]);
    byte num1 = (byte) ((uint) squadNo - (uint) numericValue * 20U);
    byte num2 = 4;
    if (num1 <= (byte) 5)
      num2 = (byte) 1;
    else if (num1 <= (byte) 10)
      num2 = (byte) 2;
    else if (num1 <= (byte) 15)
      num2 = (byte) 3;
    return container.transform.Find($"Row{num2}/{num1}").gameObject;
  }

  private void RemoveNumber(int playerID, byte number)
  {
    this.availableNumbers.Add(number);
    this.unavailableNumbers.Remove(number);
    this.playersToSet.Add(playerID);
    GameObject playerClone = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
    playerClone.name = "Row " + playerID.ToString();
    PlayerData playerData = Game.playerData(playerID);
    this.SetPlayerContent(playerClone, playerData);
    playerClone.SetActive(true);
    playerClone.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enable => this.OnClickUnassignedPlayerRow(playerID, enable)));
    this.undoButton.interactable = true;
    this.submitButton.interactable = true;
    this.autoPickButton.interactable = true;
  }

  private void AutoPick()
  {
    List<byte> availableNumbers = this.availableNumbers;
    Dictionary<int, byte> source = new Dictionary<int, byte>();
    foreach (int playersTo in this.playersToSet)
    {
      if (!source.ContainsKey(playersTo))
      {
        byte rating = Game.playerData(playersTo).GetRating();
        source.Add(playersTo, rating);
      }
    }
    Dictionary<int, byte> dictionary = source.OrderByDescending<KeyValuePair<int, byte>, byte>((Func<KeyValuePair<int, byte>, byte>) (x => x.Value)).ToDictionary<KeyValuePair<int, byte>, int, byte>((Func<KeyValuePair<int, byte>, int>) (x => x.Key), (Func<KeyValuePair<int, byte>, byte>) (x => x.Value));
    this.CheckDuplicateValues();
    foreach (int key in dictionary.Keys)
    {
      PlayerData playerData = Game.playerData(key);
      byte num = playerData.SetSquadNo(this.availableNumbers);
      if (num != (byte) 0)
      {
        if (this.IsContainerActive(num))
          this.GetShirtPanel(this.GetShirtContainer(num), num).GetComponent<SquadNumberPanel>().AutoPick(playerData);
        this.playersToSet.Remove(key);
        this.availableNumbers.Remove(num);
        this.unavailableNumbers.Add(num, key);
        UnityEngine.Object.Destroy((UnityEngine.Object) this.unassignedPlayersPanel.Find("Row " + key.ToString()).gameObject);
      }
    }
    this.clearButton.interactable = true;
    this.undoButton.interactable = true;
    this.submitButton.interactable = true;
    this.autoPickButton.interactable = false;
    SquadNumberModal.SelectedPlayerID = -1;
  }

  private void CheckDuplicateValues()
  {
    foreach (KeyValuePair<byte, int> unavailableNumber in this.unavailableNumbers)
    {
      byte key = unavailableNumber.Key;
      if (this.availableNumbers.Contains(key))
        this.availableNumbers.Remove(key);
    }
  }

  private void Clear()
  {
    foreach (Transform transform1 in this.transform.Find("Container/Content/SquadNumberContainer"))
    {
      if (transform1.name.Contains("Container"))
      {
        foreach (Transform transform2 in transform1)
        {
          foreach (Transform transform3 in transform2)
          {
            if (transform3.Find("Number").gameObject.activeSelf)
              transform3.GetComponent<SquadNumberPanel>().Clear();
          }
        }
      }
    }
    foreach (byte key in this.unavailableNumbers.Keys)
    {
      int playerID = this.unavailableNumbers[key];
      this.playersToSet.Add(playerID);
      this.availableNumbers.Add(key);
      GameObject playerClone = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
      playerClone.name = "Row " + playerID.ToString();
      PlayerData playerData = Game.playerData(playerID);
      this.SetPlayerContent(playerClone, playerData);
      playerClone.SetActive(true);
      playerClone.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enable => this.OnClickUnassignedPlayerRow(playerID, enable)));
    }
    this.unavailableNumbers.Clear();
    this.undoButton.interactable = true;
    this.clearButton.interactable = false;
    this.autoPickButton.interactable = true;
  }

  private void Submit()
  {
    this.clubData.AvailableSquadNo = this.availableNumbers;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (!this.unavailableNumbers.Values.Contains<int>(player.Id))
        player.SquadNo = (byte) 0;
    }
    foreach (byte key in this.unavailableNumbers.Keys)
    {
      Game.playerData(this.unavailableNumbers[key]).SquadNo = key;
      if (this.clubData.AvailableSquadNo.Contains(key))
        this.clubData.AvailableSquadNo.Remove(key);
    }
    System.Action squadNumberChanges = SquadNumberModal.OnConfirmSquadNumberChanges;
    if (squadNumberChanges != null)
      squadNumberChanges();
    ModalController.Instance().CloseModal();
  }

  private bool IsContainerActive(byte squadNo)
  {
    Transform transform = this.transform.Find("Container/Content/SquadNumberContainer");
    if (squadNo < (byte) 21)
      return (bool) (UnityEngine.Object) transform.Find("Container0");
    if (squadNo < (byte) 41)
      return (bool) (UnityEngine.Object) transform.Find("Container1");
    if (squadNo < (byte) 61)
      return (bool) (UnityEngine.Object) transform.Find("Container2");
    return squadNo < (byte) 81 ? (bool) (UnityEngine.Object) transform.Find("Container3") : (bool) (UnityEngine.Object) transform.Find("Container4");
  }

  private void SetPlayerNumber(byte shirtNo, bool replace, GameObject shirt)
  {
    if (SquadNumberModal.SelectedPlayerID == -1)
      return;
    if (replace)
      this.ReplacePlayerNumber(shirtNo, shirt);
    else
      this.EmptyPlayerNumber(shirtNo, shirt);
    this.undoButton.interactable = true;
    this.submitButton.interactable = true;
    this.clearButton.interactable = true;
    if (this.playersToSet.Count != 0)
      return;
    this.autoPickButton.interactable = false;
  }

  private void ReplacePlayerNumber(byte shirtNo, GameObject shirt)
  {
    int unavailableNumber = this.unavailableNumbers[shirtNo];
    int selectedPlayerId = SquadNumberModal.SelectedPlayerID;
    shirt.GetComponent<SquadNumberPanel>().PopulateShirt(selectedPlayerId);
    this.CreateUnassignedTab(shirtNo, unavailableNumber, selectedPlayerId);
    this.playersToSet.Add(unavailableNumber);
    this.RemoveTab(selectedPlayerId);
  }

  private void CreateUnassignedTab(byte shirtNo, int sel, int temp)
  {
    GameObject playerClone = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
    playerClone.name = "Row " + this.unavailableNumbers[shirtNo].ToString();
    PlayerData playerData = Game.playerData(this.unavailableNumbers[shirtNo]);
    this.SetPlayerContent(playerClone, playerData);
    playerClone.SetActive(true);
    playerClone.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enable => this.OnClickUnassignedPlayerRow(sel, enable)));
    this.unavailableNumbers[shirtNo] = temp;
  }

  private void EmptyPlayerNumber(byte shirtNo, GameObject shirt)
  {
    int selectedPlayerId = SquadNumberModal.SelectedPlayerID;
    shirt.GetComponent<SquadNumberPanel>().PopulateShirt(selectedPlayerId);
    this.availableNumbers.Remove(shirtNo);
    this.unavailableNumbers.Add(shirtNo, selectedPlayerId);
    this.RemoveTab(selectedPlayerId);
  }

  private void RemoveTab(int playerID)
  {
    this.playersToSet.Remove(playerID);
    UnityEngine.Object.Destroy((UnityEngine.Object) this.unassignedPlayersPanel.Find("Row " + playerID.ToString()).gameObject);
    SquadNumberModal.SelectedPlayerID = -1;
  }

  private void UndoChanges(List<int> lineup)
  {
    this.playersToSet.Clear();
    this.unavailableNumbers.Clear();
    this.availableNumbers.Clear();
    foreach (Transform transform in this.unassignedPlayersPanel)
    {
      if (transform.name != "PlayerRow")
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
    this.playersToSet = lineup != null ? new List<int>((IEnumerable<int>) lineup) : this.clubData.PlayersWithoutSquadNumber;
    this.unavailableNumbers = new Dictionary<byte, int>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.clubData.squad.Players)
    {
      if (player.SquadNo != (byte) 0)
        this.unavailableNumbers.Add(player.SquadNo, player.Id);
    }
    this.availableNumbers = new List<byte>((IEnumerable<byte>) this.clubData.AvailableSquadNo);
    foreach (Transform transform in this.transform.Find("Container/Content/SquadNumberContainer"))
    {
      if (transform.name.Contains("Container"))
      {
        if (transform.gameObject.activeSelf)
        {
          string name = transform.name;
          this.DrawTab((byte) char.GetNumericValue(name[name.Length - 1]), transform.gameObject);
        }
        else if (transform.name == "Container0")
        {
          this.DrawRows((byte) 1, (byte) 20, transform.gameObject);
          transform.gameObject.SetActive(false);
        }
        else
          UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
      }
    }
    foreach (int playersTo in this.playersToSet)
    {
      int playerID = playersTo;
      GameObject playerClone = UnityEngine.Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent);
      playerClone.name = "Row " + playerID.ToString();
      PlayerData playerData = Game.playerData(playerID);
      this.SetPlayerContent(playerClone, playerData);
      playerClone.SetActive(true);
      playerClone.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enable => this.OnClickUnassignedPlayerRow(playerID, enable)));
    }
    this.undoButton.interactable = false;
    this.clearButton.interactable = true;
    this.autoPickButton.interactable = this.playersToSet.Count != 0;
    this.submitButton.interactable = false;
  }

  private void SetPlayerContent(GameObject playerClone, PlayerData playerData)
  {
    Transform transform = playerClone.transform.Find("PlayerContent");
    transform.Find("PlayerName").GetComponent<TextMeshProUGUI>().text = playerData.GetSurname(true);
    transform.Find("PlayerPos").GetComponent<TextMeshProUGUI>().text = Helpers.GetPlayerPositionString(playerData.Position);
    transform.Find("POSImage").GetComponent<Image>().color = playerData.PositionColour;
  }

  public void AutoSubmit()
  {
    this.AutoPick();
    this.Submit();
  }
}
