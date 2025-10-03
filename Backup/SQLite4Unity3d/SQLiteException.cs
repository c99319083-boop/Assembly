// Decompiled with JetBrains decompiler
// Type: SQLite4Unity3d.SQLiteException
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SQLite4Unity3d;

public class SQLiteException : Exception
{
  public SQLite3.Result Result { get; private set; }

  protected SQLiteException(SQLite3.Result r, string message)
    : base(message)
  {
    this.Result = r;
  }

  public static SQLiteException New(SQLite3.Result r, string message)
  {
    return new SQLiteException(r, message);
  }
}
