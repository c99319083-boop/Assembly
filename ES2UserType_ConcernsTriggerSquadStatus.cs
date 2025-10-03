// Decompiled with JetBrains decompiler
// Type: ES2UserType_ConcernsTriggerSquadStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ConcernsTriggerSquadStatus : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ConcernsTriggerSquadStatus triggerSquadStatus = (ConcernsTriggerSquadStatus) obj;
    writer.WriteDate(triggerSquadStatus.dateLastTriggered);
    writer.Write<short>(triggerSquadStatus.clubIdQueue);
    writer.Write<ConcernsQueueJob>(triggerSquadStatus.clubIdPriorityQueue);
    writer.writer.Write(triggerSquadStatus.queueDailyProcessNum);
  }

  public override object Read(ES2Reader reader)
  {
    ConcernsTriggerSquadStatus c = new ConcernsTriggerSquadStatus();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ConcernsTriggerSquadStatus triggerSquadStatus = (ConcernsTriggerSquadStatus) c;
    triggerSquadStatus.dateLastTriggered = reader.ReadDateTime();
    triggerSquadStatus.clubIdQueue = reader.ReadList<short>();
    triggerSquadStatus.clubIdPriorityQueue = reader.ReadList<ConcernsQueueJob>();
    triggerSquadStatus.queueDailyProcessNum = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ConcernsTriggerSquadStatus()
    : base(typeof (ConcernsTriggerSquadStatus))
  {
  }
}
