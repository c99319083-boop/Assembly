// Decompiled with JetBrains decompiler
// Type: ES2UserType_ConcernsTriggerPlayerForm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ConcernsTriggerPlayerForm : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ConcernsTriggerPlayerForm triggerPlayerForm = (ConcernsTriggerPlayerForm) obj;
    writer.WriteDate(triggerPlayerForm.dateLastTriggered);
    writer.writer.Write(triggerPlayerForm.queueDailyProcessNum);
    writer.Write<short>(triggerPlayerForm.clubIdQueue);
    writer.Write<ConcernsQueueJob>(triggerPlayerForm.clubIdPriorityQueue);
  }

  public override object Read(ES2Reader reader)
  {
    ConcernsTriggerPlayerForm c = new ConcernsTriggerPlayerForm();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ConcernsTriggerPlayerForm triggerPlayerForm = (ConcernsTriggerPlayerForm) c;
    triggerPlayerForm.dateLastTriggered = reader.ReadDateTime();
    triggerPlayerForm.queueDailyProcessNum = reader.reader.ReadInt32();
    triggerPlayerForm.clubIdQueue = reader.ReadList<short>();
    triggerPlayerForm.clubIdPriorityQueue = reader.ReadList<ConcernsQueueJob>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ConcernsTriggerPlayerForm()
    : base(typeof (ConcernsTriggerPlayerForm))
  {
  }
}
