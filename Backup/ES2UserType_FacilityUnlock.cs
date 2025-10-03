// Decompiled with JetBrains decompiler
// Type: ES2UserType_FacilityUnlock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_FacilityUnlock : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    FacilityUnlock facilityUnlock = (FacilityUnlock) obj;
    writer.writer.Write(facilityUnlock.Level);
    writer.writer.Write((int) facilityUnlock.FacilityID);
    writer.WriteDate(facilityUnlock.UnlockDate);
  }

  public override object Read(ES2Reader reader)
  {
    FacilityUnlock c = new FacilityUnlock();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    FacilityUnlock facilityUnlock = (FacilityUnlock) c;
    facilityUnlock.Level = reader.reader.ReadInt32();
    facilityUnlock.FacilityID = (Facility) reader.reader.ReadInt32();
    facilityUnlock.UnlockDate = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_FacilityUnlock()
    : base(typeof (FacilityUnlock))
  {
  }
}
