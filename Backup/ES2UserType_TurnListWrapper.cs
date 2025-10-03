// Decompiled with JetBrains decompiler
// Type: ES2UserType_TurnListWrapper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class ES2UserType_TurnListWrapper : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    TurnListWrapper turnListWrapper = (TurnListWrapper) obj;
    writer.Write<Turn>(turnListWrapper.turnList);
  }

  public override object Read(ES2Reader reader)
  {
    TurnListWrapper c = ES2Type.GetOrCreate<TurnListWrapper>();
    this.Read(reader, (Component) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ((TurnListWrapper) c).turnList = reader.ReadList<Turn>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_TurnListWrapper()
    : base(typeof (TurnListWrapper))
  {
  }
}
