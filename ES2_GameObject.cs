// Decompiled with JetBrains decompiler
// Type: ES2_GameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public sealed class ES2_GameObject : ES2Type
{
  public ES2_GameObject()
    : base(typeof (GameObject))
  {
  }

  public override void Write(object data, ES2Writer writer)
  {
    Component[] components = ((GameObject) data).GetComponents(typeof (Component));
    List<Component> componentList = new List<Component>();
    foreach (Component component in components)
    {
      if (ES2TypeManager.GetES2Type(component.GetType()) != null)
        componentList.Add(component);
    }
    writer.Write<int>(componentList.Count);
    foreach (Component component in componentList)
    {
      ES2Type es2Type = ES2TypeManager.GetES2Type(component.GetType());
      writer.Write<int>(es2Type.hash);
      writer.Write<Component>(component);
    }
  }

  public override void Read(ES2Reader reader, object c)
  {
    GameObject gameObject = (GameObject) c;
    int num = reader.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
    {
      ES2Type es2Type = ES2TypeManager.GetES2Type(reader.reader.ReadInt32());
      Component c1 = gameObject.GetComponent(es2Type.type);
      if ((UnityEngine.Object) c1 == (UnityEngine.Object) null)
        c1 = gameObject.AddComponent(es2Type.type);
      reader.Read<object>(es2Type, (object) c1);
    }
  }

  public override object Read(ES2Reader reader)
  {
    GameObject c = new GameObject();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();
}
