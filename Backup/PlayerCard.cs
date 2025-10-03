// Decompiled with JetBrains decompiler
// Type: PlayerCard
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine.UI;

#nullable disable
public abstract class PlayerCard : PersonCard<PlayerData>
{
  public abstract override void Populate(PlayerData playerData);

  public abstract void Populate(YouthPlayer youthPlayer);

  public virtual void RemoveOnClick() => this.GetComponent<Button>().onClick.RemoveAllListeners();
}
