// Decompiled with JetBrains decompiler
// Type: SMProfiler.SMProfiler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace SMProfiler;

public class SMProfiler : MonoBehaviour
{
  private const int MBMultiplier = 1048576 /*0x100000*/;
  private const float ReadingInterval = 1f;
  private static SMProfiler.SMProfiler Instance;
  private SMProfilerUI ui;
  private string reportTsvPath;
  private float timePassed;
  private ulong highMemoryThreshold;
  private MemoryTracker totalReservedMemoryTracker;
  private MemoryTracker systemTotalMemoryTracker;
  private StringBuilder stringBuilder;
  private ProfilerRecorder mainThreadTimeRecorder;
  private ProfilerRecorder totalUsedMemoryRecorder;
  private ProfilerRecorder totalReservedMemoryRecorder;
  private ProfilerRecorder gcUsedMemoryRecorder;
  private ProfilerRecorder gcReservedMemoryRecorder;
  private ProfilerRecorder gfxUsedMemoryRecorder;
  private ProfilerRecorder gfxReservedMemoryRecorder;
  private ProfilerRecorder audioUsedMemoryRecorder;
  private ProfilerRecorder audioReservedMemoryRecorder;
  private ProfilerRecorder videoUsedMemoryRecorder;
  private ProfilerRecorder videoReservedMemoryRecorder;
  private ProfilerRecorder profilerUsedMemoryRecorder;
  private ProfilerRecorder profilerReservedMemoryRecorder;
  private ProfilerRecorder systemUsedMemoryRecorder;

  private string ProfilingFolderPath => Application.persistentDataPath + "/Profiling/";

  private void Awake()
  {
    if ((UnityEngine.Object) SMProfiler.SMProfiler.Instance == (UnityEngine.Object) null)
    {
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
      SMProfiler.SMProfiler.Instance = this;
      this.CreateReportFile();
      this.highMemoryThreshold = (ulong) SystemInfo.systemMemorySize / 2UL;
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  private void OnEnable()
  {
    this.ui = this.GetComponent<SMProfilerUI>();
    this.totalReservedMemoryTracker = new MemoryTracker("Total Reserved");
    this.systemTotalMemoryTracker = new MemoryTracker("Total System Used");
    this.stringBuilder = new StringBuilder(500);
    this.mainThreadTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
    this.totalUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory");
    this.totalReservedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Reserved Memory");
    this.gcUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Used Memory");
    this.gcReservedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Reserved Memory");
    this.gfxUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx Used Memory");
    this.gfxReservedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx Reserved Memory");
    this.audioUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Audio Used Memory");
    this.audioReservedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Audio Reserved Memory");
    this.videoUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Video Used Memory");
    this.videoReservedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Video Reserved Memory");
    this.profilerUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Profiler Used Memory");
    this.profilerReservedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Profiler Reserved Memory");
    this.systemUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
    SceneManager.sceneLoaded += new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.OnSceneUnloaded);
  }

  private void OnDisable()
  {
    this.stringBuilder?.Clear();
    this.mainThreadTimeRecorder.Dispose();
    this.totalUsedMemoryRecorder.Dispose();
    this.totalReservedMemoryRecorder.Dispose();
    this.gcUsedMemoryRecorder.Dispose();
    this.gcReservedMemoryRecorder.Dispose();
    this.gfxUsedMemoryRecorder.Dispose();
    this.gfxReservedMemoryRecorder.Dispose();
    this.audioUsedMemoryRecorder.Dispose();
    this.audioReservedMemoryRecorder.Dispose();
    this.videoUsedMemoryRecorder.Dispose();
    this.videoReservedMemoryRecorder.Dispose();
    this.profilerUsedMemoryRecorder.Dispose();
    this.profilerReservedMemoryRecorder.Dispose();
    this.systemUsedMemoryRecorder.Dispose();
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.OnSceneUnloaded);
  }

  private void Update()
  {
    this.timePassed += Time.deltaTime;
    if ((double) this.timePassed <= 1.0)
      return;
    this.timePassed = 0.0f;
    this.TakeReadings();
  }

  public string Refresh()
  {
    this.stringBuilder.Clear();
    if (this.mainThreadTimeRecorder.Valid)
      this.stringBuilder.AppendLine($"Frame Time: {this.GetRecorderFrameAverage(this.mainThreadTimeRecorder) * 9.9999999747524271E-07:F1} ms");
    if (this.totalUsedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"Total Used Memory: {this.totalUsedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.totalReservedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"Total Reserved Memory: {this.totalReservedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.gcUsedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"GC Used Memory: {this.gcUsedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.gcReservedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"GC Reserved Memory: {this.gcReservedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.gfxUsedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"GFX Used Memory: {this.gfxUsedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.gfxReservedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"GFX Reserved Memory: {this.gfxReservedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.audioUsedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"Audio Used Memory: {this.audioUsedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.audioReservedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"Audio Reserved Memory: {this.audioReservedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.videoUsedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"Video Used Memory: {this.videoUsedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.videoReservedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"Video Reserved Memory: {this.videoReservedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.profilerUsedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"Profiler Used Memory: {this.profilerUsedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.profilerReservedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"Profiler Reserved Memory: {this.profilerReservedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    if (this.systemUsedMemoryRecorder.Valid)
      this.stringBuilder.AppendLine($"System Used Memory: {this.systemUsedMemoryRecorder.LastValue / 1048576L /*0x100000*/} MB");
    return this.stringBuilder.ToString();
  }

  public string GetReportSummary() => File.ReadAllText(this.reportTsvPath);

  private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
  {
    if (!this.IsSceneToLog(scene.name))
      return;
    this.totalReservedMemoryTracker.Reset();
    this.systemTotalMemoryTracker.Reset();
    this.TakeReadings();
  }

  private void OnSceneUnloaded(Scene scene)
  {
    if (!this.IsSceneToLog(scene.name))
      return;
    this.TakeReadings();
    this.NotifyAndroidPSSMemToolViaLogCat(scene.name);
    this.WriteSummaryToReportTsv(scene.name);
  }

  private void NotifyAndroidPSSMemToolViaLogCat(string sceneName)
  {
    CrashReportLogging.LogToConsole($"###Scene Unloaded ({sceneName})");
  }

  private bool IsSceneToLog(string sceneName) => sceneName != "EmptyScene";

  private void TakeReadings()
  {
    MemoryReadings readings = new MemoryReadings()
    {
      TotalReserved = (ulong) this.totalReservedMemoryRecorder.LastValue / 1048576UL /*0x100000*/,
      TotalSystem = (ulong) this.systemUsedMemoryRecorder.LastValue / 1048576UL /*0x100000*/
    };
    this.totalReservedMemoryTracker.Add(readings.TotalReserved, readings);
    this.systemTotalMemoryTracker.Add(readings.TotalSystem, readings);
    this.ui.ShowMemoryWarningPanel(readings.TotalReserved > this.highMemoryThreshold || readings.TotalSystem > this.highMemoryThreshold);
  }

  private void WriteSummaryToReportTsv(string header)
  {
    if (this.systemTotalMemoryTracker.MaxReadings.TotalSystem == 0UL)
      return;
    string str1 = $"{"\"" + header}{Environment.NewLine}Min:";
    string str2 = $"{(!(this.totalReservedMemoryTracker.MinReadings == this.systemTotalMemoryTracker.MinReadings) ? (!(this.totalReservedMemoryTracker.MinReadings < this.systemTotalMemoryTracker.MinReadings) ? (!(this.systemTotalMemoryTracker.MinReadings < this.totalReservedMemoryTracker.MinReadings) ? str1 + Environment.NewLine + this.MemoryReadingToTSV(this.totalReservedMemoryTracker.MinReadings) + Environment.NewLine + this.MemoryReadingToTSV(this.systemTotalMemoryTracker.MinReadings) : str1 + Environment.NewLine + this.MemoryReadingToTSV(this.systemTotalMemoryTracker.MinReadings)) : str1 + Environment.NewLine + this.MemoryReadingToTSV(this.totalReservedMemoryTracker.MinReadings)) : str1 + Environment.NewLine + this.MemoryReadingToTSV(this.totalReservedMemoryTracker.MinReadings))}{Environment.NewLine}Max:";
    this.AppendToTsv($"{(!(this.totalReservedMemoryTracker.MaxReadings == this.systemTotalMemoryTracker.MaxReadings) ? (!(this.totalReservedMemoryTracker.MaxReadings > this.systemTotalMemoryTracker.MaxReadings) ? (!(this.systemTotalMemoryTracker.MaxReadings > this.totalReservedMemoryTracker.MaxReadings) ? str2 + Environment.NewLine + this.MemoryReadingToTSV(this.totalReservedMemoryTracker.MaxReadings) + Environment.NewLine + this.MemoryReadingToTSV(this.systemTotalMemoryTracker.MaxReadings) : str2 + Environment.NewLine + this.MemoryReadingToTSV(this.systemTotalMemoryTracker.MaxReadings)) : str2 + Environment.NewLine + this.MemoryReadingToTSV(this.totalReservedMemoryTracker.MaxReadings)) : str2 + Environment.NewLine + this.MemoryReadingToTSV(this.totalReservedMemoryTracker.MaxReadings))}{Environment.NewLine}Avg:" + Environment.NewLine + this.MemoryAverageToTSV(this.totalReservedMemoryTracker) + Environment.NewLine + this.MemoryAverageToTSV(this.systemTotalMemoryTracker) + "\"");
  }

  private string MemoryReadingToTSV(MemoryReadings readings)
  {
    return $"totalReserved: {readings.TotalReserved}MB" + Environment.NewLine + $"totalSystem: {readings.TotalSystem}MB";
  }

  private string MemoryAverageToTSV(MemoryTracker tracker)
  {
    return $"{tracker.Name}: {tracker.Average}MB";
  }

  private void AppendToTsv(string tsv)
  {
    using (StreamWriter streamWriter = File.AppendText(this.reportTsvPath))
      streamWriter.Write(tsv + "\t");
  }

  private void CreateReportFile()
  {
    Directory.CreateDirectory(this.ProfilingFolderPath);
    this.reportTsvPath = $"{this.ProfilingFolderPath}Profiling-Report-{DateTime.Now.ToString("yyyy-MM-dd-HHmm")}.tsv";
    File.Create(this.reportTsvPath).Dispose();
  }

  private unsafe double GetRecorderFrameAverage(ProfilerRecorder recorder)
  {
    int capacity = recorder.Capacity;
    if (capacity == 0)
      return 0.0;
    double num = 0.0;
    ProfilerRecorderSample* dest = stackalloc ProfilerRecorderSample[capacity];
    recorder.CopyTo(dest, capacity);
    for (int index = 0; index < capacity; ++index)
      num += (double) dest[index].Value;
    return num / (double) capacity;
  }
}
