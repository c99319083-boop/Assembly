// Decompiled with JetBrains decompiler
// Type: SQLite4Unity3d.SQLiteConnection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading;

#nullable disable
namespace SQLite4Unity3d;

public class SQLiteConnection : IDisposable
{
  private bool _open;
  private TimeSpan _busyTimeout;
  private Dictionary<string, TableMapping> _mappings;
  private Dictionary<string, TableMapping> _tables;
  private Stopwatch _sw;
  private TimeSpan _elapsed;
  private int _transactionDepth;
  private Random _rand = new Random();
  internal static readonly IntPtr NullHandle = new IntPtr();
  private static Dictionary<string, object> syncObjects = new Dictionary<string, object>();
  private static bool _preserveDuringLinkMagic;

  public IntPtr Handle { get; private set; }

  public string DatabasePath { get; private set; }

  public bool Trace { get; set; }

  public bool TimeExecution { get; set; }

  public event SQLiteConnection.TraceHandler TraceEvent;

  internal void InvokeTrace(string message)
  {
    if (this.TraceEvent == null)
      return;
    this.TraceEvent(message);
  }

  public event SQLiteConnection.TimeExecutionHandler TimeExecutionEvent;

  internal void InvokeTimeExecution(TimeSpan executionTime, TimeSpan totalExecutionTime)
  {
    if (this.TimeExecutionEvent == null)
      return;
    this.TimeExecutionEvent(executionTime, totalExecutionTime);
  }

  public bool StoreDateTimeAsTicks { get; private set; }

  public SQLiteConnection(string databasePath, bool storeDateTimeAsTicks = false)
    : this(databasePath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create, storeDateTimeAsTicks)
  {
  }

  public SQLiteConnection(
    string databasePath,
    SQLiteOpenFlags openFlags,
    bool storeDateTimeAsTicks = false)
  {
    this.DatabasePath = !string.IsNullOrEmpty(databasePath) ? databasePath : throw new ArgumentException("Must be specified", nameof (databasePath));
    this.mayCreateSyncObject(databasePath);
    IntPtr db;
    SQLite3.Result r = SQLite3.Open(SQLiteConnection.GetNullTerminatedUtf8(this.DatabasePath), out db, (int) openFlags, IntPtr.Zero);
    this.Handle = db;
    if (r != SQLite3.Result.OK)
      throw SQLiteException.New(r, $"Could not open database file: {this.DatabasePath} ({r})");
    this._open = true;
    this.StoreDateTimeAsTicks = storeDateTimeAsTicks;
    this.BusyTimeout = TimeSpan.FromSeconds(0.1);
  }

  static SQLiteConnection()
  {
    if (!SQLiteConnection._preserveDuringLinkMagic)
      return;
    new SQLiteConnection.ColumnInfo().Name = "magic";
  }

  private void mayCreateSyncObject(string databasePath)
  {
    if (SQLiteConnection.syncObjects.ContainsKey(databasePath))
      return;
    SQLiteConnection.syncObjects[databasePath] = new object();
  }

  public object SyncObject => SQLiteConnection.syncObjects[this.DatabasePath];

  public void EnableLoadExtension(int onoff)
  {
    SQLite3.Result r = SQLite3.EnableLoadExtension(this.Handle, onoff);
    if (r != SQLite3.Result.OK)
    {
      string errmsg = SQLite3.GetErrmsg(this.Handle);
      throw SQLiteException.New(r, errmsg);
    }
  }

  private static byte[] GetNullTerminatedUtf8(string s)
  {
    byte[] bytes = new byte[Encoding.UTF8.GetByteCount(s) + 1];
    Encoding.UTF8.GetBytes(s, 0, s.Length, bytes, 0);
    return bytes;
  }

  public TimeSpan BusyTimeout
  {
    get => this._busyTimeout;
    set
    {
      this._busyTimeout = value;
      if (!(this.Handle != SQLiteConnection.NullHandle))
        return;
      int num = (int) SQLite3.BusyTimeout(this.Handle, (int) this._busyTimeout.TotalMilliseconds);
    }
  }

  public IEnumerable<TableMapping> TableMappings
  {
    get
    {
      return this._tables == null ? Enumerable.Empty<TableMapping>() : (IEnumerable<TableMapping>) this._tables.Values;
    }
  }

  public TableMapping GetMapping(Type type, CreateFlags createFlags = CreateFlags.None)
  {
    if (this._mappings == null)
      this._mappings = new Dictionary<string, TableMapping>();
    TableMapping mapping;
    if (!this._mappings.TryGetValue(type.FullName, out mapping))
    {
      mapping = new TableMapping(type, createFlags);
      this._mappings[type.FullName] = mapping;
    }
    return mapping;
  }

  public TableMapping GetMapping<T>() => this.GetMapping(typeof (T));

  public int DropTable<T>()
  {
    return this.Execute($"drop table if exists \"{this.GetMapping(typeof (T)).TableName}\"");
  }

  public int CreateTable<T>(CreateFlags createFlags = CreateFlags.None)
  {
    return this.CreateTable(typeof (T), createFlags);
  }

  public int CreateTable(Type ty, CreateFlags createFlags = CreateFlags.None)
  {
    if (this._tables == null)
      this._tables = new Dictionary<string, TableMapping>();
    TableMapping mapping;
    if (!this._tables.TryGetValue(ty.FullName, out mapping))
    {
      mapping = this.GetMapping(ty, createFlags);
      this._tables.Add(ty.FullName, mapping);
    }
    int table = this.Execute($"create table if not exists \"{mapping.TableName}\"(\n" + string.Join(",\n", ((IEnumerable<TableMapping.Column>) mapping.Columns).Select<TableMapping.Column, string>((Func<TableMapping.Column, string>) (p => Orm.SqlDecl(p, this.StoreDateTimeAsTicks))).ToArray<string>()) + ")");
    if (table == 0)
      this.MigrateTable(mapping);
    Dictionary<string, SQLiteConnection.IndexInfo> dictionary = new Dictionary<string, SQLiteConnection.IndexInfo>();
    foreach (TableMapping.Column column in mapping.Columns)
    {
      foreach (IndexedAttribute index in column.Indices)
      {
        string key = index.Name ?? $"{mapping.TableName}_{column.Name}";
        SQLiteConnection.IndexInfo indexInfo;
        if (!dictionary.TryGetValue(key, out indexInfo))
        {
          indexInfo = new SQLiteConnection.IndexInfo()
          {
            IndexName = key,
            TableName = mapping.TableName,
            Unique = index.Unique,
            Columns = new List<SQLiteConnection.IndexedColumn>()
          };
          dictionary.Add(key, indexInfo);
        }
        if (index.Unique != indexInfo.Unique)
          throw new Exception("All the columns in an index must have the same value for their Unique property");
        indexInfo.Columns.Add(new SQLiteConnection.IndexedColumn()
        {
          Order = index.Order,
          ColumnName = column.Name
        });
      }
    }
    foreach (string key in dictionary.Keys)
    {
      SQLiteConnection.IndexInfo indexInfo = dictionary[key];
      string[] columnNames = new string[indexInfo.Columns.Count];
      if (indexInfo.Columns.Count == 1)
      {
        columnNames[0] = indexInfo.Columns[0].ColumnName;
      }
      else
      {
        indexInfo.Columns.Sort((Comparison<SQLiteConnection.IndexedColumn>) ((lhs, rhs) => lhs.Order - rhs.Order));
        int index = 0;
        for (int count = indexInfo.Columns.Count; index < count; ++index)
          columnNames[index] = indexInfo.Columns[index].ColumnName;
      }
      table += this.CreateIndex(key, indexInfo.TableName, columnNames, indexInfo.Unique);
    }
    return table;
  }

  public int CreateIndex(string indexName, string tableName, string[] columnNames, bool unique = false)
  {
    return this.Execute(string.Format("create {2} index if not exists \"{3}\" on \"{0}\"(\"{1}\")", (object) tableName, (object) string.Join("\", \"", columnNames), unique ? (object) nameof (unique) : (object) "", (object) indexName));
  }

  public int CreateIndex(string indexName, string tableName, string columnName, bool unique = false)
  {
    return this.CreateIndex(indexName, tableName, new string[1]
    {
      columnName
    }, (unique ? 1 : 0) != 0);
  }

  public int CreateIndex(string tableName, string columnName, bool unique = false)
  {
    return this.CreateIndex($"{tableName}_{columnName}", tableName, columnName, unique);
  }

  public int CreateIndex(string tableName, string[] columnNames, bool unique = false)
  {
    return this.CreateIndex($"{tableName}_{string.Join("_", columnNames)}", tableName, columnNames, unique);
  }

  public void CreateIndex<T>(Expression<Func<T, object>> property, bool unique = false)
  {
    PropertyInfo member = (property.Body.NodeType != ExpressionType.Convert ? property.Body as MemberExpression : ((UnaryExpression) property.Body).Operand as MemberExpression).Member as PropertyInfo;
    string propertyName = !(member == (PropertyInfo) null) ? member.Name : throw new ArgumentException("The lambda expression 'property' should point to a valid Property");
    TableMapping mapping = this.GetMapping<T>();
    string name = mapping.FindColumnWithPropertyName(propertyName).Name;
    this.CreateIndex(mapping.TableName, name, unique);
  }

  public List<SQLiteConnection.ColumnInfo> GetTableInfo(string tableName)
  {
    return this.Query<SQLiteConnection.ColumnInfo>($"pragma table_info(\"{tableName}\")");
  }

  private void MigrateTable(TableMapping map)
  {
    List<SQLiteConnection.ColumnInfo> tableInfo = this.GetTableInfo(map.TableName);
    List<TableMapping.Column> columnList = new List<TableMapping.Column>();
    foreach (TableMapping.Column column in map.Columns)
    {
      bool flag = false;
      foreach (SQLiteConnection.ColumnInfo columnInfo in tableInfo)
      {
        flag = string.Compare(column.Name, columnInfo.Name, StringComparison.OrdinalIgnoreCase) == 0;
        if (flag)
          break;
      }
      if (!flag)
        columnList.Add(column);
    }
    foreach (TableMapping.Column p in columnList)
      this.Execute($"alter table \"{map.TableName}\" add column {Orm.SqlDecl(p, this.StoreDateTimeAsTicks)}");
  }

  protected virtual SQLiteCommand NewCommand() => new SQLiteCommand(this);

  public SQLiteCommand CreateCommand(string cmdText, params object[] ps)
  {
    if (!this._open)
      throw SQLiteException.New(SQLite3.Result.Error, "Cannot create commands from unopened database");
    SQLiteCommand command = this.NewCommand();
    command.CommandText = cmdText;
    foreach (object p in ps)
      command.Bind(p);
    return command;
  }

  public int Execute(string query, params object[] args)
  {
    SQLiteCommand command = this.CreateCommand(query, args);
    if (this.TimeExecution)
    {
      if (this._sw == null)
        this._sw = new Stopwatch();
      this._sw.Reset();
      this._sw.Start();
    }
    int num = command.ExecuteNonQuery();
    if (!this.TimeExecution)
      return num;
    this._sw.Stop();
    this._elapsed += this._sw.Elapsed;
    this.InvokeTimeExecution(this._sw.Elapsed, this._elapsed);
    return num;
  }

  public T ExecuteScalar<T>(string query, params object[] args)
  {
    SQLiteCommand command = this.CreateCommand(query, args);
    if (this.TimeExecution)
    {
      if (this._sw == null)
        this._sw = new Stopwatch();
      this._sw.Reset();
      this._sw.Start();
    }
    T obj = command.ExecuteScalar<T>();
    if (!this.TimeExecution)
      return obj;
    this._sw.Stop();
    this._elapsed += this._sw.Elapsed;
    this.InvokeTimeExecution(this._sw.Elapsed, this._elapsed);
    return obj;
  }

  public List<T> Query<T>(string query, params object[] args) where T : new()
  {
    return this.CreateCommand(query, args).ExecuteQuery<T>();
  }

  public IEnumerable<T> DeferredQuery<T>(string query, params object[] args) where T : new()
  {
    return this.CreateCommand(query, args).ExecuteDeferredQuery<T>();
  }

  public List<object> Query(TableMapping map, string query, params object[] args)
  {
    return this.CreateCommand(query, args).ExecuteQuery<object>(map);
  }

  public IEnumerable<object> DeferredQuery(TableMapping map, string query, params object[] args)
  {
    return this.CreateCommand(query, args).ExecuteDeferredQuery<object>(map);
  }

  public TableQuery<T> Table<T>() where T : new() => new TableQuery<T>(this);

  public T Get<T>(object pk) where T : new()
  {
    return this.Query<T>(this.GetMapping(typeof (T)).GetByPrimaryKeySql, pk).First<T>();
  }

  public T Get<T>(Expression<Func<T, bool>> predicate) where T : new()
  {
    return this.Table<T>().Where(predicate).First();
  }

  public T Find<T>(object pk) where T : new()
  {
    return this.Query<T>(this.GetMapping(typeof (T)).GetByPrimaryKeySql, pk).FirstOrDefault<T>();
  }

  public object Find(object pk, TableMapping map)
  {
    return this.Query(map, map.GetByPrimaryKeySql, pk).FirstOrDefault<object>();
  }

  public T Find<T>(Expression<Func<T, bool>> predicate) where T : new()
  {
    return this.Table<T>().Where(predicate).FirstOrDefault();
  }

  public bool IsInTransaction => this._transactionDepth > 0;

  public void BeginTransaction()
  {
    if (Interlocked.CompareExchange(ref this._transactionDepth, 1, 0) != 0)
      throw new InvalidOperationException("Cannot begin a transaction while already in a transaction.");
    try
    {
      this.Execute("begin transaction");
    }
    catch (Exception ex)
    {
      if (ex is SQLiteException sqLiteException)
      {
        switch (sqLiteException.Result)
        {
          case SQLite3.Result.Busy:
          case SQLite3.Result.NoMem:
          case SQLite3.Result.Interrupt:
          case SQLite3.Result.IOError:
          case SQLite3.Result.Full:
            this.RollbackTo((string) null, true);
            break;
        }
      }
      else
        Interlocked.Decrement(ref this._transactionDepth);
      throw;
    }
  }

  public string SaveTransactionPoint()
  {
    int num = Interlocked.Increment(ref this._transactionDepth) - 1;
    string str = $"S{this._rand.Next((int) short.MaxValue).ToString()}D{num.ToString()}";
    try
    {
      this.Execute("savepoint " + str);
    }
    catch (Exception ex)
    {
      if (ex is SQLiteException sqLiteException)
      {
        switch (sqLiteException.Result)
        {
          case SQLite3.Result.Busy:
          case SQLite3.Result.NoMem:
          case SQLite3.Result.Interrupt:
          case SQLite3.Result.IOError:
          case SQLite3.Result.Full:
            this.RollbackTo((string) null, true);
            break;
        }
      }
      else
        Interlocked.Decrement(ref this._transactionDepth);
      throw;
    }
    return str;
  }

  public void Rollback() => this.RollbackTo((string) null, false);

  public void RollbackTo(string savepoint) => this.RollbackTo(savepoint, false);

  private void RollbackTo(string savepoint, bool noThrow)
  {
    try
    {
      if (string.IsNullOrEmpty(savepoint))
      {
        if (Interlocked.Exchange(ref this._transactionDepth, 0) <= 0)
          return;
        this.Execute("rollback");
      }
      else
        this.DoSavePointExecute(savepoint, "rollback to ");
    }
    catch (SQLiteException ex)
    {
      if (noThrow)
        return;
      throw;
    }
  }

  public void Release(string savepoint) => this.DoSavePointExecute(savepoint, "release ");

  private void DoSavePointExecute(string savepoint, string cmd)
  {
    int num = savepoint.IndexOf('D');
    int result;
    if (num < 2 || savepoint.Length <= num + 1 || !int.TryParse(savepoint.Substring(num + 1), out result) || 0 > result || result >= this._transactionDepth)
      throw new ArgumentException("savePoint is not valid, and should be the result of a call to SaveTransactionPoint.", "savePoint");
    Thread.VolatileWrite(ref this._transactionDepth, result);
    this.Execute(cmd + savepoint);
  }

  public void Commit()
  {
    if (Interlocked.Exchange(ref this._transactionDepth, 0) == 0)
      return;
    this.Execute("commit");
  }

  public void RunInTransaction(Action action)
  {
    try
    {
      lock (SQLiteConnection.syncObjects[this.DatabasePath])
      {
        string savepoint = this.SaveTransactionPoint();
        action();
        this.Release(savepoint);
      }
    }
    catch (Exception ex)
    {
      this.Rollback();
      throw;
    }
  }

  public void RunInDatabaseLock(Action action)
  {
    lock (SQLiteConnection.syncObjects[this.DatabasePath])
      action();
  }

  public int InsertAll(IEnumerable objects)
  {
    int c = 0;
    this.RunInTransaction((Action) (() =>
    {
      foreach (object obj in objects)
        c += this.Insert(obj);
    }));
    return c;
  }

  public int InsertAll(IEnumerable objects, string extra)
  {
    int c = 0;
    this.RunInTransaction((Action) (() =>
    {
      foreach (object obj in objects)
        c += this.Insert(obj, extra);
    }));
    return c;
  }

  public int InsertAll(IEnumerable objects, Type objType)
  {
    int c = 0;
    this.RunInTransaction((Action) (() =>
    {
      foreach (object obj in objects)
        c += this.Insert(obj, objType);
    }));
    return c;
  }

  public int Insert(object obj) => obj == null ? 0 : this.Insert(obj, "", obj.GetType());

  public int InsertOrReplace(object obj)
  {
    return obj == null ? 0 : this.Insert(obj, "OR REPLACE", obj.GetType());
  }

  public int Insert(object obj, Type objType) => this.Insert(obj, "", objType);

  public int InsertOrReplace(object obj, Type objType) => this.Insert(obj, "OR REPLACE", objType);

  public int Insert(object obj, string extra)
  {
    return obj == null ? 0 : this.Insert(obj, extra, obj.GetType());
  }

  public int Insert(object obj, string extra, Type objType)
  {
    if (obj == null || objType == (Type) null)
      return 0;
    TableMapping mapping = this.GetMapping(objType);
    if (mapping.PK != null && mapping.PK.IsAutoGuid)
    {
      PropertyInfo property = objType.GetProperty(mapping.PK.PropertyName);
      if (property != (PropertyInfo) null && property.GetGetMethod().Invoke(obj, (object[]) null).Equals((object) Guid.Empty))
        property.SetValue(obj, (object) Guid.NewGuid(), (object[]) null);
    }
    TableMapping.Column[] columnArray = string.Compare(extra, "OR REPLACE", StringComparison.OrdinalIgnoreCase) == 0 ? mapping.InsertOrReplaceColumns : mapping.InsertColumns;
    object[] source = new object[columnArray.Length];
    for (int index = 0; index < source.Length; ++index)
      source[index] = columnArray[index].GetValue(obj);
    PreparedSqlLiteInsertCommand insertCommand = mapping.GetInsertCommand(this, extra);
    int num1;
    try
    {
      num1 = insertCommand.ExecuteNonQuery(source);
    }
    catch (SQLiteException ex)
    {
      if (SQLite3.ExtendedErrCode(this.Handle) == SQLite3.ExtendedResult.ConstraintNotNull)
        throw NotNullConstraintViolationException.New(ex.Result, ex.Message, mapping, obj);
      throw;
    }
    if (!mapping.HasAutoIncPK)
      return num1;
    long id = SQLite3.LastInsertRowid(this.Handle);
    mapping.SetAutoIncPK(obj, id);
    long num2 = id;
    long num3 = num2 + 1L;
    return (int) num2;
  }

  public int Update(object obj) => obj == null ? 0 : this.Update(obj, obj.GetType());

  public int Update(object obj, Type objType)
  {
    if (obj == null || objType == (Type) null)
      return 0;
    TableMapping mapping = this.GetMapping(objType);
    TableMapping.Column pk = mapping.PK;
    if (pk == null)
      throw new NotSupportedException($"Cannot update {mapping.TableName}: it has no PK");
    IEnumerable<TableMapping.Column> source = ((IEnumerable<TableMapping.Column>) mapping.Columns).Where<TableMapping.Column>((Func<TableMapping.Column, bool>) (p => p != pk));
    List<object> objectList = new List<object>(source.Select<TableMapping.Column, object>((Func<TableMapping.Column, object>) (c => c.GetValue(obj))));
    objectList.Add(pk.GetValue(obj));
    string query = $"update \"{mapping.TableName}\" set {string.Join(",", source.Select<TableMapping.Column, string>((Func<TableMapping.Column, string>) (c => $"\"{c.Name}\" = ? ")).ToArray<string>())} where {pk.Name} = ? ";
    try
    {
      return this.Execute(query, objectList.ToArray());
    }
    catch (SQLiteException ex)
    {
      if (ex.Result == SQLite3.Result.Constraint && SQLite3.ExtendedErrCode(this.Handle) == SQLite3.ExtendedResult.ConstraintNotNull)
        throw NotNullConstraintViolationException.New(ex, mapping, obj);
      throw ex;
    }
  }

  public int UpdateAll(IEnumerable objects)
  {
    int c = 0;
    this.RunInTransaction((Action) (() =>
    {
      foreach (object obj in objects)
        c += this.Update(obj);
    }));
    return c;
  }

  public int Delete(object objectToDelete)
  {
    TableMapping mapping = this.GetMapping(objectToDelete.GetType());
    TableMapping.Column pk = mapping.PK;
    if (pk == null)
      throw new NotSupportedException($"Cannot delete {mapping.TableName}: it has no PK");
    return this.Execute($"delete from \"{mapping.TableName}\" where \"{pk.Name}\" = ?", pk.GetValue(objectToDelete));
  }

  public int Delete<T>(object primaryKey)
  {
    TableMapping mapping = this.GetMapping(typeof (T));
    return this.Execute($"delete from \"{mapping.TableName}\" where \"{(mapping.PK ?? throw new NotSupportedException($"Cannot delete {mapping.TableName}: it has no PK")).Name}\" = ?", primaryKey);
  }

  public int DeleteAll<T>()
  {
    return this.Execute($"delete from \"{this.GetMapping(typeof (T)).TableName}\"");
  }

  ~SQLiteConnection() => this.Dispose(false);

  public void Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  protected virtual void Dispose(bool disposing) => this.Close();

  public void Close()
  {
    if (!this._open)
      return;
    if (!(this.Handle != SQLiteConnection.NullHandle))
      return;
    try
    {
      if (this._mappings != null)
      {
        foreach (TableMapping tableMapping in this._mappings.Values)
          tableMapping.Dispose();
      }
      SQLite3.Result r = SQLite3.Close(this.Handle);
      if (r != SQLite3.Result.OK)
      {
        string errmsg = SQLite3.GetErrmsg(this.Handle);
        throw SQLiteException.New(r, errmsg);
      }
    }
    finally
    {
      this.Handle = SQLiteConnection.NullHandle;
      this._open = false;
    }
  }

  public delegate void TraceHandler(string message);

  public delegate void TimeExecutionHandler(TimeSpan executionTime, TimeSpan totalExecutionTime);

  private struct IndexedColumn
  {
    public int Order;
    public string ColumnName;
  }

  private struct IndexInfo
  {
    public string IndexName;
    public string TableName;
    public bool Unique;
    public List<SQLiteConnection.IndexedColumn> Columns;
  }

  public class ColumnInfo
  {
    [Column("name")]
    public string Name { get; set; }

    public int notnull { get; set; }

    public override string ToString() => this.Name;
  }
}
