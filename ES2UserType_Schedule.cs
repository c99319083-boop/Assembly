// Decompiled with JetBrains decompiler
// Type: ES2UserType_Schedule
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Schedule : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Schedule schedule = (Schedule) obj;
    writer.Write<FixtureSetList>(schedule.schedule);
    writer.WriteDate(schedule.UnplayedScheduleDate);
    writer.WriteDate(schedule.UnplayedScheduleDateForDisplay);
    writer.WriteDate(schedule.UnplayedScheduleDateForCustomer);
  }

  public override object Read(ES2Reader reader)
  {
    Schedule c = new Schedule();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Schedule schedule = (Schedule) c;
    schedule.schedule = reader.Read<FixtureSetList>();
    schedule.UnplayedScheduleDate = reader.ReadDateTime();
    schedule.UnplayedScheduleDateForDisplay = reader.ReadDateTime();
    schedule.UnplayedScheduleDateForCustomer = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Schedule()
    : base(typeof (Schedule))
  {
  }
}
