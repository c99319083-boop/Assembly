// Decompiled with JetBrains decompiler
// Type: ES2UserType_FacilityManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_FacilityManager : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    FacilityManager facilityManager = (FacilityManager) obj;
    writer.writer.Write(facilityManager.FacilityUnlockInProgress);
    writer.Write<FacilityUnlock>(facilityManager.FacilityUnlocksInProgress);
    writer.Write<int, Facility>(facilityManager.FacilityBlobs);
    writer.Write<FacilityUnlock>(facilityManager.RewardAdUnlock);
  }

  public override object Read(ES2Reader reader)
  {
    FacilityManager c = new FacilityManager();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    FacilityManager facilityManager = (FacilityManager) c;
    facilityManager.FacilityUnlockInProgress = reader.reader.ReadBoolean();
    facilityManager.FacilityUnlocksInProgress = reader.ReadList<FacilityUnlock>();
    facilityManager.FacilityBlobs = reader.ReadDictionary<int, Facility>();
    facilityManager.RewardAdUnlock = reader.Read<FacilityUnlock>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_FacilityManager()
    : base(typeof (FacilityManager))
  {
  }
}
