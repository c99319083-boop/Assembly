// Decompiled with JetBrains decompiler
// Type: ES2UserType_ConcernsTriggerClubStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ConcernsTriggerClubStatus : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ConcernsTriggerClubStatus triggerClubStatus = (ConcernsTriggerClubStatus) obj;
    writer.WriteDate(triggerClubStatus.dateLastTriggered);
    writer.Write<short>(triggerClubStatus.clubIdQueue);
    writer.Write<ConcernsQueueJob>(triggerClubStatus.clubIdPriorityQueue);
    writer.writer.Write(triggerClubStatus.queueDailyProcessNum);
  }

  public override object Read(ES2Reader reader)
  {
    ConcernsTriggerClubStatus c = new ConcernsTriggerClubStatus();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ConcernsTriggerClubStatus triggerClubStatus = (ConcernsTriggerClubStatus) c;
    triggerClubStatus.dateLastTriggered = reader.ReadDateTime();
    triggerClubStatus.clubIdQueue = reader.ReadList<short>();
    triggerClubStatus.clubIdPriorityQueue = reader.ReadList<ConcernsQueueJob>();
    triggerClubStatus.queueDailyProcessNum = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ConcernsTriggerClubStatus()
    : base(typeof (ConcernsTriggerClubStatus))
  {
  }
}
