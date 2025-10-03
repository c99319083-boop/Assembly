// Decompiled with JetBrains decompiler
// Type: ClubFacilitites
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ClubFacilitites
{
  public const int VIPStartLevel = 3;
  public StadiumPiece[] StadiumPieces = Enumerable.Range(0, 8).Select<int, StadiumPiece>((Func<int, StadiumPiece>) (i => new StadiumPiece())).ToArray<StadiumPiece>();
  public int AddedStadiumSeats;
  public Dictionary<Facility, int> FacilityLevels = new Dictionary<Facility, int>();

  public float OverallStadiumLevelNormalized
  {
    get
    {
      float num = 0.0f;
      for (int index = 0; index < this.StadiumPieces.Length; ++index)
        num += (float) this.StadiumPieces[index].pieceLevel;
      return num.Map(0.0f, 64f, 0.0f, 10f);
    }
  }

  public float OverallFacilitiesLevelNormalized
  {
    get
    {
      return ((float) (Facilities.GetFacilityLevel(Facility.ClubZone) + Facilities.GetFacilityLevel(Facility.YouthAcademy) + Facilities.GetFacilityLevel(Facility.Training) + Facilities.GetFacilityLevel(Facility.Scouting))).Map(0.0f, 40f, 0.0f, 10f);
    }
  }

  public float OverallLevelNormalized
  {
    get
    {
      return (this.OverallFacilitiesLevelNormalized + this.OverallStadiumLevelNormalized).Map(0.0f, 20f, 0.0f, 10f);
    }
  }

  public void Init()
  {
    int num = CustomerDataController.Instance.IsVIPUser ? 3 : 0;
    this.FacilityLevels = new Dictionary<Facility, int>()
    {
      {
        Facility.Training,
        num
      },
      {
        Facility.YouthAcademy,
        num
      },
      {
        Facility.Scouting,
        num
      },
      {
        Facility.ClubZone,
        num
      }
    };
  }

  public StadiumPiece GetUnderConstructionPiece()
  {
    for (int index = 0; index < this.StadiumPieces.Length; ++index)
    {
      if (this.StadiumPieces[index].underConstruction)
        return this.StadiumPieces[index];
    }
    return (StadiumPiece) null;
  }

  public void PurchasedVIP()
  {
    List<Facility> list = Enum.GetValues(typeof (Facility)).Cast<Facility>().ToList<Facility>();
    for (int index = 0; index < list.Count; ++index)
    {
      Facility facility = list[index];
      if (this.FacilityLevels[facility] < 3)
      {
        Facilities.RemoveFacilityFromInProgress(facility);
        this.FacilityLevels[facility] = 3;
      }
    }
  }
}
