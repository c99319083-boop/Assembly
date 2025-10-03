// Decompiled with JetBrains decompiler
// Type: ES2UserType_ClubFacilitites
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ES2UserType_ClubFacilitites : ES2Type
{
  public override void WriteNonAlloc(ES2Writer writer)
  {
  }

  public override void Write(object obj, ES2Writer writer)
  {
    ClubFacilitites clubFacilitites = (ClubFacilitites) obj;
    writer.Write<StadiumPiece>(clubFacilitites.StadiumPieces);
    writer.writer.Write(clubFacilitites.AddedStadiumSeats);
    writer.Write<Facility, int>(clubFacilitites.FacilityLevels);
  }

  public override object Read(ES2Reader reader)
  {
    ClubFacilitites c = new ClubFacilitites();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ClubFacilitites clubFacilitites = (ClubFacilitites) c;
    clubFacilitites.StadiumPieces = reader.ReadArray<StadiumPiece>();
    clubFacilitites.AddedStadiumSeats = reader.reader.ReadInt32();
    clubFacilitites.FacilityLevels = this.CheckFacilityLevelsForVIP(reader.ReadDictionary<Facility, int>());
  }

  private Dictionary<Facility, int> CheckFacilityLevelsForVIP(Dictionary<Facility, int> data)
  {
    if (CustomerDataController.Instance.IsVIPUser)
    {
      List<Facility> list = Enum.GetValues(typeof (Facility)).Cast<Facility>().ToList<Facility>();
      for (int index = 0; index < list.Count; ++index)
      {
        Facility facility = list[index];
        if (data[facility] < 3)
        {
          Facilities.RemoveFacilityFromInProgress(facility);
          data[facility] = 3;
        }
      }
    }
    return data;
  }

  public ES2UserType_ClubFacilitites()
    : base(typeof (ClubFacilitites))
  {
  }
}
