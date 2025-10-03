// Decompiled with JetBrains decompiler
// Type: InstanceFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

#nullable disable
public static class InstanceFactory
{
  private static ConcurrentDictionary<Tuple<System.Type, System.Type, System.Type, System.Type>, InstanceFactory.CreateDelegate> cachedFuncs = new ConcurrentDictionary<Tuple<System.Type, System.Type, System.Type, System.Type>, InstanceFactory.CreateDelegate>();

  public static object CreateInstance(System.Type type)
  {
    return InstanceFactoryGeneric<TypeToIgnore, TypeToIgnore, TypeToIgnore>.CreateInstance(type, (TypeToIgnore) null, (TypeToIgnore) null, (TypeToIgnore) null);
  }

  public static object CreateInstance<TArg1>(System.Type type, TArg1 arg1)
  {
    return InstanceFactoryGeneric<TArg1, TypeToIgnore, TypeToIgnore>.CreateInstance(type, arg1, (TypeToIgnore) null, (TypeToIgnore) null);
  }

  public static object CreateInstance<TArg1, TArg2>(System.Type type, TArg1 arg1, TArg2 arg2)
  {
    return InstanceFactoryGeneric<TArg1, TArg2, TypeToIgnore>.CreateInstance(type, arg1, arg2, (TypeToIgnore) null);
  }

  public static object CreateInstance<TArg1, TArg2, TArg3>(
    System.Type type,
    TArg1 arg1,
    TArg2 arg2,
    TArg3 arg3)
  {
    return InstanceFactoryGeneric<TArg1, TArg2, TArg3>.CreateInstance(type, arg1, arg2, arg3);
  }

  public static object CreateInstance(System.Type type, params object[] args)
  {
    if (args == null)
      return InstanceFactory.CreateInstance(type);
    if (args.Length > 3 || args.Length != 0 && args[0] == null || args.Length > 1 && args[1] == null || args.Length > 2 && args[2] == null)
      return Activator.CreateInstance(type, args);
    object obj1 = args.Length != 0 ? args[0] : (object) null;
    object obj2 = args.Length > 1 ? args[1] : (object) null;
    object obj3 = args.Length > 2 ? args[2] : (object) null;
    System.Type type1 = type;
    System.Type type2 = obj1?.GetType();
    if ((object) type2 == null)
      type2 = typeof (TypeToIgnore);
    System.Type type3 = obj2?.GetType();
    if ((object) type3 == null)
      type3 = typeof (TypeToIgnore);
    System.Type type4 = obj3?.GetType();
    if ((object) type4 == null)
      type4 = typeof (TypeToIgnore);
    Tuple<System.Type, System.Type, System.Type, System.Type> key = Tuple.Create<System.Type, System.Type, System.Type, System.Type>(type1, type2, type3, type4);
    InstanceFactory.CreateDelegate createDelegate;
    return InstanceFactory.cachedFuncs.TryGetValue(key, out createDelegate) ? createDelegate(type, obj1, obj2, obj3) : InstanceFactory.CacheFunc(key)(type, obj1, obj2, obj3);
  }

  private static InstanceFactory.CreateDelegate CacheFunc(Tuple<System.Type, System.Type, System.Type, System.Type> key)
  {
    System.Type[] typeArray = new System.Type[4]
    {
      key.Item1,
      key.Item2,
      key.Item3,
      key.Item4
    };
    MethodInfo method = ((IEnumerable<MethodInfo>) typeof (InstanceFactory).GetMethods()).Where<MethodInfo>((Func<MethodInfo, bool>) (m => m.Name == "CreateInstance")).Where<MethodInfo>((Func<MethodInfo, bool>) (m => ((IEnumerable<ParameterInfo>) m.GetParameters()).Count<ParameterInfo>() == 4)).Single<MethodInfo>().MakeGenericMethod(key.Item2, key.Item3, key.Item4);
    List<ParameterExpression> parameterExpressionList = new List<ParameterExpression>();
    parameterExpressionList.Add(Expression.Parameter(typeof (System.Type)));
    for (int index = 0; index < 3; ++index)
      parameterExpressionList.Add(Expression.Parameter(typeof (object)));
    List<Expression> arguments = new List<Expression>();
    arguments.Add((Expression) parameterExpressionList[0]);
    for (int index = 1; index < 4; ++index)
      arguments.Add((Expression) Expression.Convert((Expression) parameterExpressionList[index], typeArray[index]));
    InstanceFactory.CreateDelegate createDelegate = ((Expression<InstanceFactory.CreateDelegate>) (() => Expression.Call(method, (IEnumerable<Expression>) arguments))).Compile();
    InstanceFactory.cachedFuncs.TryAdd(key, createDelegate);
    return createDelegate;
  }

  private delegate object CreateDelegate(System.Type type, object arg1, object arg2, object arg3);
}
