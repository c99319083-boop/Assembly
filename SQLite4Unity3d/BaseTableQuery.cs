// Decompiled with JetBrains decompiler
// Type: SQLite4Unity3d.BaseTableQuery
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SQLite4Unity3d;

public abstract class BaseTableQuery
{
  protected class Ordering
  {
    public string ColumnName { get; set; }

    public bool Ascending { get; set; }
  }
}
