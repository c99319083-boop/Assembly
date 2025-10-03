// Decompiled with JetBrains decompiler
// Type: SimpleJSON.JSONNodeType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SimpleJSON;

public enum JSONNodeType
{
  Array = 1,
  Object = 2,
  String = 3,
  Number = 4,
  NullValue = 5,
  Boolean = 6,
  None = 7,
  Custom = 255, // 0x000000FF
}
