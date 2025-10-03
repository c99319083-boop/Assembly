// Decompiled with JetBrains decompiler
// Type: ES2UserType_RandomGameEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ES2UserType_RandomGameEvent : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    RandomGameEvent data = (RandomGameEvent) obj;
    writer.writer.Write(data.EventID);
    writer.writer.Write(data.EventName);
    writer.WriteDate(data.EventStartDate);
    writer.WriteDate(data.TimeOutDate);
    writer.WriteDate(data.LastUpdated);
    writer.writer.Write(data.CurrentNodeID);
    writer.writer.Write(data.EventMessageID);
    writer.writer.Write(data.Int1);
    writer.writer.Write(data.Int2);
    writer.writer.Write(data.Int3);
    writer.writer.Write(data.Int4);
    writer.writer.Write(data.Bool1);
    writer.WriteDate(data.DateTime1);
    writer.WriteDate(data.DateTime2);
    writer.WriteDate(data.DateTime3);
    if (data.CurrentNode is OptionsNode currentNode)
    {
      currentNode.Options.ForEach((Action<NodeOption>) (x => data.StoredOptionTexts.Add(x.OptionText)));
      currentNode.Options.ForEach((Action<NodeOption>) (x => data.StoredOptionIDs.Add(x.OptionID)));
    }
    List<string> list1 = data.StoredOptionTexts.Distinct<string>().ToList<string>();
    List<int> list2 = data.StoredOptionIDs.Distinct<int>().ToList<int>();
    writer.Write<string>(list1);
    writer.Write<int>(list2);
  }

  public override object Read(ES2Reader reader)
  {
    RandomGameEvent randomGameEvent = new RandomGameEvent();
    this.Read(reader, (object) randomGameEvent);
    return (object) RandomGameEvent.GetEventType(randomGameEvent);
  }

  public override void Read(ES2Reader reader, object c)
  {
    RandomGameEvent randomGameEvent = (RandomGameEvent) c;
    randomGameEvent.EventID = reader.reader.ReadInt32();
    randomGameEvent.EventName = reader.reader.ReadString();
    randomGameEvent.EventStartDate = reader.ReadDateTime();
    randomGameEvent.TimeOutDate = reader.ReadDateTime();
    randomGameEvent.LastUpdated = reader.ReadDateTime();
    randomGameEvent.CurrentNodeID = reader.reader.ReadInt32();
    randomGameEvent.EventMessageID = reader.reader.ReadInt32();
    randomGameEvent.Int1 = reader.reader.ReadInt32();
    randomGameEvent.Int2 = reader.reader.ReadInt32();
    randomGameEvent.Int3 = reader.reader.ReadInt32();
    randomGameEvent.Int4 = reader.reader.ReadInt32();
    randomGameEvent.Bool1 = reader.reader.ReadBoolean();
    randomGameEvent.DateTime1 = reader.ReadDateTime();
    randomGameEvent.DateTime2 = reader.ReadDateTime();
    randomGameEvent.DateTime3 = reader.ReadDateTime();
    randomGameEvent.StoredOptionTexts = reader.ReadList<string>();
    randomGameEvent.StoredOptionIDs = reader.ReadList<int>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_RandomGameEvent()
    : base(typeof (RandomGameEvent))
  {
  }
}
