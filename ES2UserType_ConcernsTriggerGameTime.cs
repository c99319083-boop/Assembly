// Decompiled with JetBrains decompiler
// Type: ES2UserType_ConcernsTriggerGameTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ConcernsTriggerGameTime : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ConcernsTriggerGameTime concernsTriggerGameTime = (ConcernsTriggerGameTime) obj;
    writer.WriteDate(concernsTriggerGameTime.dateLastTriggered);
    writer.Write<short>(concernsTriggerGameTime.clubIdQueue);
    writer.Write<ConcernsQueueJob>(concernsTriggerGameTime.clubIdPriorityQueue);
    writer.writer.Write(concernsTriggerGameTime.queueDailyProcessNum);
  }

  public override object Read(ES2Reader reader)
  {
    ConcernsTriggerGameTime c = new ConcernsTriggerGameTime();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ConcernsTriggerGameTime concernsTriggerGameTime = (ConcernsTriggerGameTime) c;
    concernsTriggerGameTime.dateLastTriggered = reader.ReadDateTime();
    concernsTriggerGameTime.clubIdQueue = reader.ReadList<short>();
    concernsTriggerGameTime.clubIdPriorityQueue = reader.ReadList<ConcernsQueueJob>();
    concernsTriggerGameTime.queueDailyProcessNum = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ConcernsTriggerGameTime()
    : base(typeof (ConcernsTriggerGameTime))
  {
  }
}
