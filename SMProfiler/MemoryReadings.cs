// Decompiled with JetBrains decompiler
// Type: SMProfiler.MemoryReadings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMProfiler;

public struct MemoryReadings
{
  public ulong TotalReserved { get; set; }

  public ulong TotalSystem { get; set; }

  public static bool operator >(MemoryReadings a, MemoryReadings b)
  {
    return a.TotalReserved > b.TotalReserved && a.TotalSystem < b.TotalSystem;
  }

  public static bool operator <(MemoryReadings a, MemoryReadings b)
  {
    return a.TotalReserved < b.TotalReserved && a.TotalSystem < b.TotalSystem;
  }

  public static bool operator ==(MemoryReadings a, MemoryReadings b)
  {
    return (long) a.TotalReserved == (long) b.TotalReserved && (long) a.TotalSystem == (long) b.TotalSystem;
  }

  public static bool operator !=(MemoryReadings a, MemoryReadings b) => !(a == b);

  public void LogToConsole()
  {
  }
}
