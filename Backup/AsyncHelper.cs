// Decompiled with JetBrains decompiler
// Type: AsyncHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Threading;
using System.Threading.Tasks;

#nullable disable
public static class AsyncHelper
{
  private static readonly TaskFactory _taskFactory = new TaskFactory(CancellationToken.None, TaskCreationOptions.None, TaskContinuationOptions.None, TaskScheduler.Default);

  public static TResult RunSync<TResult>(Func<Task<TResult>> func)
  {
    return AsyncHelper._taskFactory.StartNew<Task<TResult>>(func).Unwrap<TResult>().GetAwaiter().GetResult();
  }

  public static void RunSync(Func<Task> func)
  {
    AsyncHelper._taskFactory.StartNew<Task>(func).Unwrap().GetAwaiter().GetResult();
  }
}
