// Decompiled with JetBrains decompiler
// Type: ES2UserType_ConcernsTriggerColourCode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ConcernsTriggerColourCode : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ConcernsTriggerColourCode triggerColourCode = (ConcernsTriggerColourCode) obj;
    writer.WriteDate(triggerColourCode.dateLastTriggered);
    writer.writer.Write(triggerColourCode.queueDailyProcessNum);
    writer.Write<short>(triggerColourCode.clubIdQueue);
    writer.Write<ConcernsQueueJob>(triggerColourCode.clubIdPriorityQueue);
  }

  public override object Read(ES2Reader reader)
  {
    ConcernsTriggerColourCode c = new ConcernsTriggerColourCode();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ConcernsTriggerColourCode triggerColourCode = (ConcernsTriggerColourCode) c;
    triggerColourCode.dateLastTriggered = reader.ReadDateTime();
    triggerColourCode.queueDailyProcessNum = reader.reader.ReadInt32();
    triggerColourCode.clubIdQueue = reader.ReadList<short>();
    triggerColourCode.clubIdPriorityQueue = reader.ReadList<ConcernsQueueJob>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ConcernsTriggerColourCode()
    : base(typeof (ConcernsTriggerColourCode))
  {
  }
}
