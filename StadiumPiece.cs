// Decompiled with JetBrains decompiler
// Type: StadiumPiece
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class StadiumPiece
{
  public StadiumGenerator.StadiumPos pieceLocation;
  public int pieceLevel;
  public int roofType;
  public bool isCorner;
  public bool underConstruction;
  public bool leftCap = true;
  public bool rightCap = true;

  public StadiumGenerator StadiumGenerator { get; set; }

  public StadiumPiece(StadiumGenerator.StadiumPos piecePos, int level = 0)
  {
    this.pieceLevel = level;
    this.pieceLocation = piecePos;
    if (piecePos == StadiumGenerator.StadiumPos.NORTH || piecePos == StadiumGenerator.StadiumPos.EAST || piecePos == StadiumGenerator.StadiumPos.SOUTH || piecePos == StadiumGenerator.StadiumPos.WEST)
      return;
    this.isCorner = true;
  }

  public string GetStandName()
  {
    string standName;
    switch (this.pieceLocation)
    {
      case StadiumGenerator.StadiumPos.NORTH:
        standName = Translation.GetText("north");
        break;
      case StadiumGenerator.StadiumPos.NORTH_EAST:
        standName = Translation.GetText("north-east");
        break;
      case StadiumGenerator.StadiumPos.EAST:
        standName = Translation.GetText("east");
        break;
      case StadiumGenerator.StadiumPos.SOUTH_EAST:
        standName = Translation.GetText("south-east");
        break;
      case StadiumGenerator.StadiumPos.SOUTH:
        standName = Translation.GetText("south");
        break;
      case StadiumGenerator.StadiumPos.SOUTH_WEST:
        standName = Translation.GetText("south-west");
        break;
      case StadiumGenerator.StadiumPos.WEST:
        standName = Translation.GetText("west");
        break;
      case StadiumGenerator.StadiumPos.NORTH_WEST:
        standName = Translation.GetText("north-west");
        break;
      default:
        standName = "UNKNOWN";
        break;
    }
    return standName;
  }

  private StadiumGenerator.StadiumPos GetSectionToLeft()
  {
    StadiumGenerator.StadiumPos sectionToLeft;
    switch (this.pieceLocation)
    {
      case StadiumGenerator.StadiumPos.NORTH:
        sectionToLeft = StadiumGenerator.StadiumPos.NORTH_WEST;
        break;
      case StadiumGenerator.StadiumPos.NORTH_EAST:
        sectionToLeft = StadiumGenerator.StadiumPos.NORTH;
        break;
      case StadiumGenerator.StadiumPos.EAST:
        sectionToLeft = StadiumGenerator.StadiumPos.NORTH_EAST;
        break;
      case StadiumGenerator.StadiumPos.SOUTH_EAST:
        sectionToLeft = StadiumGenerator.StadiumPos.EAST;
        break;
      case StadiumGenerator.StadiumPos.SOUTH:
        sectionToLeft = StadiumGenerator.StadiumPos.SOUTH_EAST;
        break;
      case StadiumGenerator.StadiumPos.SOUTH_WEST:
        sectionToLeft = StadiumGenerator.StadiumPos.SOUTH;
        break;
      case StadiumGenerator.StadiumPos.WEST:
        sectionToLeft = StadiumGenerator.StadiumPos.SOUTH_WEST;
        break;
      case StadiumGenerator.StadiumPos.NORTH_WEST:
        sectionToLeft = StadiumGenerator.StadiumPos.WEST;
        break;
      default:
        sectionToLeft = StadiumGenerator.StadiumPos.WEST;
        break;
    }
    return sectionToLeft;
  }

  private StadiumGenerator.StadiumPos GetSectionToRight()
  {
    StadiumGenerator.StadiumPos sectionToRight;
    switch (this.pieceLocation)
    {
      case StadiumGenerator.StadiumPos.NORTH:
        sectionToRight = StadiumGenerator.StadiumPos.NORTH_EAST;
        break;
      case StadiumGenerator.StadiumPos.NORTH_EAST:
        sectionToRight = StadiumGenerator.StadiumPos.EAST;
        break;
      case StadiumGenerator.StadiumPos.EAST:
        sectionToRight = StadiumGenerator.StadiumPos.SOUTH_EAST;
        break;
      case StadiumGenerator.StadiumPos.SOUTH_EAST:
        sectionToRight = StadiumGenerator.StadiumPos.SOUTH;
        break;
      case StadiumGenerator.StadiumPos.SOUTH:
        sectionToRight = StadiumGenerator.StadiumPos.SOUTH_WEST;
        break;
      case StadiumGenerator.StadiumPos.SOUTH_WEST:
        sectionToRight = StadiumGenerator.StadiumPos.WEST;
        break;
      case StadiumGenerator.StadiumPos.WEST:
        sectionToRight = StadiumGenerator.StadiumPos.NORTH_WEST;
        break;
      case StadiumGenerator.StadiumPos.NORTH_WEST:
        sectionToRight = StadiumGenerator.StadiumPos.NORTH;
        break;
      default:
        sectionToRight = StadiumGenerator.StadiumPos.WEST;
        break;
    }
    return sectionToRight;
  }

  private bool IsCorner()
  {
    bool flag;
    switch (this.pieceLocation)
    {
      case StadiumGenerator.StadiumPos.NORTH_EAST:
      case StadiumGenerator.StadiumPos.SOUTH_EAST:
      case StadiumGenerator.StadiumPos.SOUTH_WEST:
      case StadiumGenerator.StadiumPos.NORTH_WEST:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  private void SetEdgeBlock(StadiumPieceModel mod, StadiumPiece adj, bool val = true)
  {
    if (!StadiumGenerator.Instance.stadiumDict.ContainsKey(adj.pieceLocation) || (Object) mod.safetyEdgeLeft == (Object) null || (Object) mod.safetyEdgeRight == (Object) null)
      return;
    if (this.IsCorner())
    {
      if (!((Object) mod.safetyEdgeLeft != (Object) null))
        return;
      mod.safetyEdgeLeft.SetActive(false);
      mod.safetyEdgeRight.SetActive(false);
    }
    else
    {
      Vector3 position1 = mod.safetyEdgeLeft.transform.position;
      Vector3 position2 = mod.safetyEdgeRight.transform.position;
      Vector3 position3 = StadiumGenerator.Instance.stadiumDict[adj.pieceLocation].transform.position;
      Vector3 b = position3;
      if ((double) Vector3.Distance(position1, b) < (double) Vector3.Distance(position2, position3))
      {
        if (!((Object) mod.safetyEdgeLeft != (Object) null))
          return;
        mod.safetyEdgeLeft.SetActive(val);
      }
      else
      {
        if (!((Object) mod.safetyEdgeRight != (Object) null))
          return;
        mod.safetyEdgeRight.SetActive(val);
      }
    }
  }

  public void SupportsCheck(StadiumPieceModel myModel, bool updateBothAdj = false, int overrideValue = -1)
  {
    if (overrideValue == -1)
      overrideValue = this.pieceLevel;
    int num = 0;
    myModel.HideAllSupports(true);
    StadiumGenerator.StadiumPos sectionToRight = this.GetSectionToRight();
    StadiumGenerator.StadiumPos sectionToLeft = this.GetSectionToLeft();
    if (StadiumGenerator.Instance.stadiumPieceDict.ContainsKey(sectionToRight) && StadiumGenerator.Instance.stadiumPieceDict.ContainsKey(sectionToLeft))
    {
      StadiumPiece adj1 = StadiumGenerator.Instance.stadiumPieceDict[sectionToRight];
      StadiumPiece adj2 = StadiumGenerator.Instance.stadiumPieceDict[sectionToLeft];
      if (!this.AreAllSectionsLow(adj2.pieceLevel, adj1.pieceLevel, overrideValue))
      {
        if (this.isCorner && overrideValue < 2)
        {
          if (adj1.pieceLevel > 2)
            ++num;
          if (adj2.pieceLevel > 2)
            ++num;
        }
        if (adj1.pieceLevel < 1)
        {
          if (adj1.isCorner)
            this.SetEdgeBlock(myModel, adj1);
        }
        else if ((Object) myModel.leftSupportParent != (Object) null)
        {
          myModel.HideAllSupports(true);
          if (myModel.leftSupportParent.transform.childCount >= adj1.pieceLevel - 1)
            myModel.leftSupportParent.transform.GetChild(adj1.pieceLevel - 1).gameObject.SetActive(true);
        }
        if (adj2.pieceLevel < 1 && adj2.isCorner)
          this.SetEdgeBlock(myModel, adj2);
        if (updateBothAdj)
        {
          if ((Object) StadiumGenerator.Instance.stadiumDict[adj2.pieceLocation] != (Object) null && (Object) StadiumGenerator.Instance.stadiumDict[adj2.pieceLocation].GetComponentInChildren<StadiumPieceModel>().leftSupportParent != (Object) null)
          {
            if (overrideValue > 1 && !adj2.isCorner)
              adj2.SetEdgeBlock(StadiumGenerator.Instance.stadiumDict[adj2.pieceLocation].GetComponentInChildren<StadiumPieceModel>(), this, false);
            if (overrideValue - 1 > 0 && StadiumGenerator.Instance.stadiumDict[adj2.pieceLocation].GetComponentInChildren<StadiumPieceModel>().leftSupportParent.transform.childCount >= overrideValue - 1)
            {
              StadiumGenerator.Instance.stadiumDict[adj2.pieceLocation].GetComponentInChildren<StadiumPieceModel>().HideAllSupports();
              StadiumGenerator.Instance.stadiumDict[adj2.pieceLocation].GetComponentInChildren<StadiumPieceModel>().leftSupportParent?.transform.GetChild(overrideValue - 1).gameObject.SetActive(true);
            }
          }
          if (overrideValue > 1 && !adj1.isCorner)
            adj1.SetEdgeBlock(StadiumGenerator.Instance.stadiumDict[adj1.pieceLocation].GetComponentInChildren<StadiumPieceModel>(), this, false);
        }
      }
    }
    if (this.IsCorner() && (Object) myModel.safetyEdgeLeft != (Object) null)
    {
      myModel.safetyEdgeLeft.SetActive(false);
      myModel.safetyEdgeRight.SetActive(false);
    }
    this.DisableSafetyEdgeIfNotNeeded();
    if (num != 2 || !((Object) myModel.floodlight != (Object) null))
      return;
    myModel.floodlight.SetActive(false);
  }

  public void DisableSafetyEdgeIfNotNeeded()
  {
    StadiumGenerator.StadiumPos sectionToRight = this.GetSectionToRight();
    StadiumGenerator.StadiumPos sectionToLeft = this.GetSectionToLeft();
    if (!StadiumGenerator.Instance.stadiumPieceDict.ContainsKey(sectionToRight) || !StadiumGenerator.Instance.stadiumPieceDict.ContainsKey(sectionToLeft))
      return;
    StadiumPiece stadiumPiece1 = StadiumGenerator.Instance.stadiumPieceDict[this.GetSectionToRight()];
    StadiumPiece stadiumPiece2 = StadiumGenerator.Instance.stadiumPieceDict[this.GetSectionToLeft()];
    StadiumPieceModel componentInChildren = StadiumGenerator.Instance.stadiumDict[this.pieceLocation].GetComponentInChildren<StadiumPieceModel>();
    if (stadiumPiece2.pieceLevel <= 1 || stadiumPiece1.pieceLevel <= 1 || !((Object) componentInChildren.safetyEdgeLeft != (Object) null) || !((Object) componentInChildren.safetyEdgeRight != (Object) null))
      return;
    componentInChildren.safetyEdgeLeft.SetActive(false);
    componentInChildren.safetyEdgeRight.SetActive(false);
  }

  private bool AreAllSectionsLow(int l, int r, int o) => l <= 2 && r <= 2 && o < 2;

  public void ShouldDisableSupports(
    StadiumPieceModel myModel,
    bool updateBothAdj = false,
    int overrideValue = -1)
  {
    this.SupportsCheck(myModel, updateBothAdj, overrideValue);
  }

  public StadiumPiece()
  {
  }
}
