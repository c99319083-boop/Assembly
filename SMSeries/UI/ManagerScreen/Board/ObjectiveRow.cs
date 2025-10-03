// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Board.ObjectiveRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Board;

public class ObjectiveRow : MonoBehaviour
{
  [Header("Component References")]
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private TMP_Text value;
  [SerializeField]
  private TMP_Text deadline;
  [SerializeField]
  private Image statusImage;
  [SerializeField]
  private Image objectiveTypeImage;
  [Header("Data")]
  [SerializeField]
  private Sprite positiveSprite;
  [SerializeField]
  private Sprite neutralSprite;
  [SerializeField]
  private Sprite negativeSprite;
  [SerializeField]
  private Sprite competitionSprite;
  [SerializeField]
  private Sprite financialSprite;
  [SerializeField]
  private Sprite growthSprite;

  public ClubObjectivesData ClubObjectiveData { get; private set; }

  public void Populate(ClubObjectivesData objective)
  {
    this.ClubObjectiveData = objective;
    this.description.text = objective.GetTitle();
    this.value.text = objective.GetCurrentAmountDisplayText();
    this.deadline.text = objective.EndSeasonID.ToString();
    this.statusImage.sprite = this.SetResultSprite(objective);
    this.gameObject.SetActive(true);
    this.objectiveTypeImage.sprite = this.SetObjectiveSprite(objective.ObjType);
  }

  private Sprite SetResultSprite(ClubObjectivesData objective)
  {
    if (objective.Completed)
      return this.positiveSprite;
    return objective.Failed ? this.negativeSprite : this.neutralSprite;
  }

  private Sprite SetObjectiveSprite(ClubObjectiveType objectiveType)
  {
    Sprite sprite;
    switch (objectiveType)
    {
      case ClubObjectiveType.Comp:
        sprite = this.competitionSprite;
        break;
      case ClubObjectiveType.Financial:
        sprite = this.financialSprite;
        break;
      case ClubObjectiveType.Growth:
        sprite = this.growthSprite;
        break;
      default:
        sprite = (Sprite) null;
        break;
    }
    return sprite;
  }
}
