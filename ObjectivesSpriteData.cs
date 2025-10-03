// Decompiled with JetBrains decompiler
// Type: ObjectivesSpriteData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "ObjectivesSpriteData", menuName = "Game/Objective Icons")]
public class ObjectivesSpriteData : ScriptableObject
{
  [SerializeField]
  private List<ObjectivesSpriteData.ObjectiveSpriteEntry> spriteEntries = new List<ObjectivesSpriteData.ObjectiveSpriteEntry>();
  private Dictionary<ClubObjectiveSubType, Sprite> spriteLookup;

  private void OnEnable()
  {
    this.spriteLookup = new Dictionary<ClubObjectiveSubType, Sprite>();
    foreach (ObjectivesSpriteData.ObjectiveSpriteEntry spriteEntry in this.spriteEntries)
    {
      if (!this.spriteLookup.ContainsKey(spriteEntry.subType))
        this.spriteLookup.Add(spriteEntry.subType, spriteEntry.icon);
    }
  }

  public Sprite GetIcon(ClubObjectiveSubType subType)
  {
    Sprite sprite;
    return this.spriteLookup != null && this.spriteLookup.TryGetValue(subType, out sprite) ? sprite : (Sprite) null;
  }

  [Serializable]
  public class ObjectiveSpriteEntry
  {
    public ClubObjectiveSubType subType;
    public Sprite icon;
  }
}
