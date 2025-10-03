// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.LoadingTipData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

[CreateAssetMenu(fileName = "Loading ToolTip Data", menuName = "UI/Data/Create Loading ToolTip Data")]
public class LoadingTipData : ScriptableObject
{
  [SerializeField]
  private List<LoadingTipData.TipDataEntry> tipDataEntries;

  public LoadingTipData.TipDataEntry GetRandomToolTip()
  {
    return this.tipDataEntries[Game.Rand.Next(this.tipDataEntries.Count)];
  }

  [Serializable]
  public class TipDataEntry
  {
    public string translationIdentifier;
    public Sprite sprite;
  }
}
