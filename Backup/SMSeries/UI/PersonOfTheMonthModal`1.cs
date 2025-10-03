// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PersonOfTheMonthModal`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public abstract class PersonOfTheMonthModal<T> : MonoBehaviour where T : PersonData
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private Animation anim;
  [Header("Nominations")]
  [SerializeField]
  private GameObject nominationsPanel;
  [SerializeField]
  private List<PersonCard<T>> nominationCards;
  protected List<int> nominations;
  [Header("Winner")]
  [SerializeField]
  private GameObject winnerPanel;
  [SerializeField]
  private PersonCard<T> winnerCard;
  [SerializeField]
  private Button revealButton;
  [SerializeField]
  protected Image winnerClubTeam;
  protected T winnerData;

  private void Awake()
  {
    this.revealButton.onClick.AddListener(new UnityAction(this.OnClickRevealAwardWinner));
  }

  public void Populate(AwardType awardType, List<int> nominations, int winnerID)
  {
    this.nominations = nominations;
    this.title.SetText(Awards.GetAwardName(awardType));
    this.PopulateWinnerData(winnerID);
    this.winnerCard.Populate(this.winnerData);
    this.PopulateNominations();
  }

  protected abstract void PopulateWinnerData(int winnerId);

  protected abstract void PopulateNominations();

  protected void PopulateNominationCards(List<T> personDatas)
  {
    for (int index = 0; index < this.nominationCards.Count; ++index)
    {
      if (index < this.nominations.Count)
        this.nominationCards[index].Populate(personDatas[index]);
      else
        this.nominationCards[index].transform.parent.gameObject.SetActive(false);
    }
  }

  protected virtual void OnClickRevealAwardWinner()
  {
    this.winnerPanel.SetActive(true);
    this.anim.Play("MOMShowWinner");
    this.nominationsPanel.SetActive(false);
    this.revealButton.gameObject.SetActive(false);
  }
}
