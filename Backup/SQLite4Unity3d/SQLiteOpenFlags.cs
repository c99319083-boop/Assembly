// Decompiled with JetBrains decompiler
// Type: SQLite4Unity3d.SQLiteOpenFlags
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SQLite4Unity3d;

[Flags]
public enum SQLiteOpenFlags
{
  ReadOnly = 1,
  ReadWrite = 2,
  Create = 4,
  NoMutex = 32768, // 0x00008000
  FullMutex = 65536, // 0x00010000
  SharedCache = 131072, // 0x00020000
  PrivateCache = 262144, // 0x00040000
  ProtectionComplete = 1048576, // 0x00100000
  ProtectionCompleteUnlessOpen = 2097152, // 0x00200000
  ProtectionCompleteUntilFirstUserAuthentication = ProtectionCompleteUnlessOpen | ProtectionComplete, // 0x00300000
  ProtectionNone = 4194304, // 0x00400000
}
