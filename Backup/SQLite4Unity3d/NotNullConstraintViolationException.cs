// Decompiled with JetBrains decompiler
// Type: SQLite4Unity3d.NotNullConstraintViolationException
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace SQLite4Unity3d;

public class NotNullConstraintViolationException : SQLiteException
{
  public IEnumerable<TableMapping.Column> Columns { get; protected set; }

  protected NotNullConstraintViolationException(SQLite3.Result r, string message)
    : this(r, message, (TableMapping) null, (object) null)
  {
  }

  protected NotNullConstraintViolationException(
    SQLite3.Result r,
    string message,
    TableMapping mapping,
    object obj)
    : base(r, message)
  {
    if (mapping == null || obj == null)
      return;
    this.Columns = ((IEnumerable<TableMapping.Column>) mapping.Columns).Where<TableMapping.Column>((Func<TableMapping.Column, bool>) (c => !c.IsNullable && c.GetValue(obj) == null));
  }

  public static NotNullConstraintViolationException New(SQLite3.Result r, string message)
  {
    return new NotNullConstraintViolationException(r, message);
  }

  public static NotNullConstraintViolationException New(
    SQLite3.Result r,
    string message,
    TableMapping mapping,
    object obj)
  {
    return new NotNullConstraintViolationException(r, message, mapping, obj);
  }

  public static NotNullConstraintViolationException New(
    SQLiteException exception,
    TableMapping mapping,
    object obj)
  {
    return new NotNullConstraintViolationException(exception.Result, exception.Message, mapping, obj);
  }
}
