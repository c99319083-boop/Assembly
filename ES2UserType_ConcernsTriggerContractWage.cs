// Decompiled with JetBrains decompiler
// Type: ES2UserType_ConcernsTriggerContractWage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ConcernsTriggerContractWage : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ConcernsTriggerContractWage triggerContractWage = (ConcernsTriggerContractWage) obj;
    writer.WriteDate(triggerContractWage.dateLastTriggered);
    writer.Write<short>(triggerContractWage.clubIdQueue);
    writer.Write<ConcernsQueueJob>(triggerContractWage.clubIdPriorityQueue);
    writer.writer.Write(triggerContractWage.queueDailyProcessNum);
  }

  public override object Read(ES2Reader reader)
  {
    ConcernsTriggerContractWage c = new ConcernsTriggerContractWage();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ConcernsTriggerContractWage triggerContractWage = (ConcernsTriggerContractWage) c;
    triggerContractWage.dateLastTriggered = reader.ReadDateTime();
    triggerContractWage.clubIdQueue = reader.ReadList<short>();
    triggerContractWage.clubIdPriorityQueue = reader.ReadList<ConcernsQueueJob>();
    triggerContractWage.queueDailyProcessNum = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ConcernsTriggerContractWage()
    : base(typeof (ConcernsTriggerContractWage))
  {
  }
}
