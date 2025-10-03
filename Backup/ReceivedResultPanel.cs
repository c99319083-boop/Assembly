// Decompiled with JetBrains decompiler
// Type: ReceivedResultPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ReceivedResultPanel : MonoBehaviour
{
  [SerializeField]
  private Transform NumberPadPanel;

  private TextMeshProUGUI resultText { get; set; }

  private void SetuPanel()
  {
    this.transform.gameObject.SetActive(true);
    this.transform.Find("ContentHeader/Text").GetComponent<Text>().text = "Auction Result".ToUpper();
    this.resultText = this.transform.Find("ResultText").GetComponent<TextMeshProUGUI>();
  }

  public void DrawBidAcceptedPanel(TransferBid acceptedBid)
  {
    this.SetuPanel();
    this.NumberPadPanel.gameObject.SetActive(false);
    this.resultText.text = Translation.TemplateReplace("You have accepted a bid of {Value} from {Club From Name}.", new Dictionary<string, string>()
    {
      {
        "Value",
        MonetaryHelpers.GetLongValueText((double) acceptedBid.Amount)
      },
      {
        "Club From Name",
        acceptedBid.ClubBidFromName
      }
    });
  }

  public void DrawNoBidAcceptedPanel()
  {
    this.SetuPanel();
    this.NumberPadPanel.gameObject.SetActive(false);
    this.resultText.text = "You have not accepted any bids and the auction has ended other clubs may approach in the future with more acceptable offers.";
  }
}
