// Decompiled with JetBrains decompiler
// Type: TacticsGridSpace
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class TacticsGridSpace : MonoBehaviour
{
  public FormationPosData formationPosData;
  public int positionX;
  public int positionY;
  public TacticsGridSpace.GridSection AssignedGridSection;
  public TacticsGridSpace.PositionSection AssignedPositionSection;
  public bool occupied;

  public void InitSpace(FormationPosData posData, bool occupy)
  {
    this.formationPosData = posData;
    this.positionX = this.formationPosData.pos[0];
    this.positionY = this.formationPosData.pos[1];
    this.occupied = occupy;
    this.InitGridSection();
    this.InitPositionSection();
    this.InitVisuals();
    if (!CustomFormationController.GetInstance().TacticSpaces.Contains(this))
      CustomFormationController.GetInstance().TacticSpaces.Add(this);
    TacticsController.Instance.onTacticsScreenShow += new System.Action(this.RefreshCollider);
  }

  private void OnDestroy()
  {
    TacticsController.Instance.onTacticsScreenShow -= new System.Action(this.RefreshCollider);
  }

  public void RefreshCollider()
  {
    if (!((UnityEngine.Object) this != (UnityEngine.Object) null))
      return;
    Collider2D component = this.GetComponent<Collider2D>();
    bool enabled = component.enabled;
    component.enabled = true;
    component.enabled = enabled;
  }

  public void SetOccupied() => this.occupied = true;

  private void InitVisuals()
  {
    this.transform.GetComponent<Image>().enabled = !this.occupied;
    this.transform.GetComponent<CircleCollider2D>().enabled = !this.occupied;
  }

  public void UpdateVisual()
  {
    this.transform.GetComponent<Image>().enabled = !this.occupied;
    this.transform.GetComponent<CircleCollider2D>().enabled = !this.occupied;
  }

  private void InitGridSection()
  {
    int positionX = this.positionX;
    this.AssignedGridSection = positionX < 2 ? TacticsGridSpace.GridSection.Right : (positionX < 5 ? TacticsGridSpace.GridSection.Middle : TacticsGridSpace.GridSection.Left);
  }

  private void InitPositionSection()
  {
    int positionY = this.positionY;
    this.AssignedPositionSection = positionY < 4 ? TacticsGridSpace.PositionSection.Defence : (positionY < 7 ? TacticsGridSpace.PositionSection.Midfielder : TacticsGridSpace.PositionSection.Forward);
  }

  public enum GridSection
  {
    Left,
    Right,
    Middle,
  }

  public enum PositionSection
  {
    Defence,
    Midfielder,
    Forward,
  }
}
