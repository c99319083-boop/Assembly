// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TutorialDataEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

[Serializable]
public class TutorialDataEntry
{
  [SerializeField]
  private string translation;
  [SerializeField]
  private int screenId;
  [SerializeField]
  private TutorialPosition position;
  [SerializeField]
  private List<Transform> highlightedObjects;

  public string Translation => this.translation;

  public int ScreenId => this.screenId;

  public TutorialPosition Position => this.position;

  public List<Transform> HighlightedObjects => this.highlightedObjects;
}
