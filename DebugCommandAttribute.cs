// Decompiled with JetBrains decompiler
// Type: DebugCommandAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class DebugCommandAttribute : Attribute
{
  public string command;

  public DebugCommandAttribute(string command) => this.command = command;
}
