// Decompiled with JetBrains decompiler
// Type: ManyMatchCheckState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using UnityEngine;

#nullable disable
public class ManyMatchCheckState : MonoBehaviour
{
  public int instancesHit;
  public bool ShouldCheck = true;

  public virtual string Title() => nameof (Title);

  public virtual bool CheckOnce() => false;

  public virtual bool ShouldWeCheck() => !this.CheckOnce() || this.instancesHit < 1;

  public virtual void OnCheck() => ++this.instancesHit;

  public virtual bool CheckState(cState toCheck) => false;

  public virtual string GetOutputText() => "";

  public virtual string GetDescription() => "Event Check";

  public virtual bool PauseOnHit() => false;
}
