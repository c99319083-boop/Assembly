// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TrainingSpriteData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI;

[CreateAssetMenu(fileName = "Training Drill Data", menuName = "UI/Data/Training/Create Training Drill Sprite Data")]
public class TrainingSpriteData : ScriptableObject
{
  [SerializeField]
  private Sprite attacking;
  [SerializeField]
  private Sprite defending;
  [SerializeField]
  private Sprite goalkeeping;
  [SerializeField]
  private Sprite physical;
  [SerializeField]
  private Sprite technical;
  [SerializeField]
  private Sprite tactical;

  public Sprite GetSprite(Training.TrainingSession trainingSession)
  {
    Sprite sprite;
    switch (trainingSession)
    {
      case Training.TrainingSession.ATTACKING:
        sprite = this.attacking;
        break;
      case Training.TrainingSession.DEFENDING:
        sprite = this.defending;
        break;
      case Training.TrainingSession.GOALKEEPING:
        sprite = this.goalkeeping;
        break;
      case Training.TrainingSession.PHYSICAL:
        sprite = this.physical;
        break;
      case Training.TrainingSession.TECHNICAL:
        sprite = this.technical;
        break;
      case Training.TrainingSession.TACTICAL:
        sprite = this.tactical;
        break;
      default:
        sprite = (Sprite) null;
        break;
    }
    return sprite;
  }
}
