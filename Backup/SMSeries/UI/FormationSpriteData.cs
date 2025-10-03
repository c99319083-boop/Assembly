// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FormationSpriteData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

[CreateAssetMenu(fileName = "Formation Data", menuName = "UI/Data/Tactics/Create Formation Sprite Data")]
public class FormationSpriteData : ScriptableObject
{
  [SerializeField]
  private List<FormationDataEntry> formationData = new List<FormationDataEntry>();
  [SerializeField]
  private Sprite customFormationSprite;

  public Sprite GetFormationSprite(int formationID)
  {
    for (int index = 0; index < this.formationData.Count; ++index)
    {
      if (this.formationData[index].ID == formationID)
        return this.formationData[index].Sprite;
    }
    return this.customFormationSprite;
  }
}
