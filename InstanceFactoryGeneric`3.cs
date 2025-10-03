// Decompiled with JetBrains decompiler
// Type: InstanceFactoryGeneric`3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public static class InstanceFactoryGeneric<TArg1, TArg2, TArg3>
{
  private static ConcurrentDictionary<System.Type, Func<TArg1, TArg2, TArg3, object>> cachedFuncs = new ConcurrentDictionary<System.Type, Func<TArg1, TArg2, TArg3, object>>();

  public static object CreateInstance(System.Type type, TArg1 arg1, TArg2 arg2, TArg3 arg3)
  {
    Func<TArg1, TArg2, TArg3, object> func;
    return InstanceFactoryGeneric<TArg1, TArg2, TArg3>.cachedFuncs.TryGetValue(type, out func) ? func(arg1, arg2, arg3) : InstanceFactoryGeneric<TArg1, TArg2, TArg3>.CacheFunc(type, arg1, arg2, arg3)(arg1, arg2, arg3);
  }

  private static Func<TArg1, TArg2, TArg3, object> CacheFunc(
    System.Type type,
    TArg1 arg1,
    TArg2 arg2,
    TArg3 arg3)
  {
    List<System.Type> typeList = new List<System.Type>();
    if (typeof (TArg1) != typeof (TypeToIgnore))
      typeList.Add(typeof (TArg1));
    if (typeof (TArg2) != typeof (TypeToIgnore))
      typeList.Add(typeof (TArg2));
    if (typeof (TArg3) != typeof (TypeToIgnore))
      typeList.Add(typeof (TArg3));
    List<ParameterExpression> parameterExpressionList = new List<ParameterExpression>()
    {
      Expression.Parameter(typeof (TArg1)),
      Expression.Parameter(typeof (TArg2)),
      Expression.Parameter(typeof (TArg3))
    };
    Func<TArg1, TArg2, TArg3, object> func = Expression.Lambda<Func<TArg1, TArg2, TArg3, object>>((Expression) Expression.New(type.GetConstructor(typeList.ToArray()), (IEnumerable<Expression>) parameterExpressionList.Take<ParameterExpression>(typeList.Count).ToList<ParameterExpression>()), (IEnumerable<ParameterExpression>) parameterExpressionList).Compile();
    InstanceFactoryGeneric<TArg1, TArg2, TArg3>.cachedFuncs.TryAdd(type, func);
    return func;
  }
}
