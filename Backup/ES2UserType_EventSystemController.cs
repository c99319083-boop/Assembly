// Decompiled with JetBrains decompiler
// Type: ES2UserType_EventSystemController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_EventSystemController : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    EventSystemController systemController = (EventSystemController) obj;
    writer.Write<RandomGameEvent>(systemController.PooledEvents);
    writer.Write<EventDebugData>(DebugEventSystem.EventHistory);
  }

  public override object Read(ES2Reader reader)
  {
    EventSystemController c = new EventSystemController();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ((EventSystemController) c).PooledEvents = reader.ReadList<RandomGameEvent>();
    DebugEventSystem.EventHistory = reader.ReadList<EventDebugData>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_EventSystemController()
    : base(typeof (EventSystemController))
  {
  }
}
