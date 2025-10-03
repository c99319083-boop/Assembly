// Decompiled with JetBrains decompiler
// Type: ES2UserType_App
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ES2UserType_App : ES2Type
{
  public override void WriteNonAlloc(ES2Writer writer)
  {
  }

  public override void Write(object obj, ES2Writer writer)
  {
    App instance = App.instance;
    writer.writer.Write(Save.saveVersion);
    writer.Write<TasklistTask>(instance.TasklistTasks);
    writer.writer.Write(instance.LastSaveServerTimeTicks);
    writer.writer.Write(instance.NumGamesPlayedThisSave);
    writer.writer.Write(instance.NumSeasonsPlayedThisSave);
  }

  public override object Read(ES2Reader reader)
  {
    App c = ES2Type.GetOrCreate<App>();
    this.Read(reader, (Component) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    App instance = App.instance;
    Save.saveVersion = reader.reader.ReadInt32();
    if (Save.saveVersion <= 9)
    {
      reader.reader.ReadInt32();
      reader.reader.ReadBoolean();
      reader.reader.ReadBoolean();
    }
    instance.TasklistTasks = reader.ReadList<TasklistTask>();
    if (Save.saveVersion <= 9)
    {
      reader.reader.ReadInt32();
      reader.reader.ReadInt32();
      reader.reader.ReadInt32();
    }
    instance.LastSaveServerTimeTicks = reader.reader.ReadString();
    instance.NumGamesPlayedThisSave = reader.reader.ReadInt32();
    instance.NumSeasonsPlayedThisSave = reader.reader.ReadInt32();
    if (Save.saveVersion > 9)
      return;
    reader.reader.ReadInt32();
    reader.reader.ReadInt32();
    reader.reader.ReadInt32();
    reader.reader.ReadInt32();
    reader.ReadDateTime();
  }

  public ES2UserType_App()
    : base(typeof (App))
  {
  }
}
