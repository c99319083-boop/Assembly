// Decompiled with JetBrains decompiler
// Type: DebugCommandBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class DebugCommandBase
{
  public string CommandId { get; }

  public string CommandDescription { get; }

  public string CommandFormat { get; }

  public DebugCommandBase(string id, string description, string format)
  {
    this.CommandId = id;
    this.CommandDescription = description;
    this.CommandFormat = format;
  }
}
