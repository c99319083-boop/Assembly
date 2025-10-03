// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.TacticsPitch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public abstract class TacticsPitch : MonoBehaviour
{
  protected cTactics.Instructions inst;

  protected virtual void OnEnable()
  {
    this.inst = TacticsController.GetInstance().GetTacticsReference().inst;
    this.UpdatePitch();
  }

  protected abstract void UpdatePitch();
}
