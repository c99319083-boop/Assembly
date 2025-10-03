// Decompiled with JetBrains decompiler
// Type: ES2UserType_ManagerController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ManagerController : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ManagerController managerController = (ManagerController) obj;
    writer.writer.Write(managerController.NextManagerId);
    writer.Write<int, ManagerData>(managerController.ManagerDataList);
    writer.Write<ManagerHiringScheduler>(managerController.HiringScheduler);
    writer.writer.Write(managerController.UnemployedManagers.Count);
    foreach (int unemployedManager in managerController.UnemployedManagers)
      writer.writer.Write(unemployedManager);
  }

  public override object Read(ES2Reader reader)
  {
    ManagerController c = new ManagerController();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ManagerController managerController = (ManagerController) c;
    managerController.NextManagerId = reader.reader.ReadInt32();
    managerController.ManagerDataList = reader.ReadDictionary<int, ManagerData>();
    managerController.HiringScheduler = reader.Read<ManagerHiringScheduler>();
    int num = reader.reader.ReadInt32();
    managerController.UnemployedManagers.Capacity = num;
    for (int index = 0; index < num; ++index)
      managerController.UnemployedManagers.Add(reader.reader.ReadInt32());
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ManagerController()
    : base(typeof (ManagerController))
  {
  }
}
