using System;
using System.Collections.Generic;

// Token: 0x02000AC2 RID: 2754
public abstract class GClass1163
{
	// Token: 0x060058D8 RID: 22744 RVA: 0x003E85B0 File Offset: 0x003E67B0
	public static GClass835<TCalculator> GetOrCreatePool<TCalculator>(int size, Func<TCalculator> constructor, Action<TCalculator> onReturnInPool = null, Action<TCalculator> destructor = null)
	{
		Type typeFromHandle = typeof(TCalculator);
		object obj;
		if (GClass1163.Dictionary_0.TryGetValue(typeFromHandle, out obj))
		{
			return (GClass835<TCalculator>)obj;
		}
		GClass835<TCalculator> gclass = new GClass835<TCalculator>(size, constructor, onReturnInPool, destructor);
		GClass1163.Dictionary_0[typeFromHandle] = gclass;
		return gclass;
	}

	// Token: 0x060058D9 RID: 22745 RVA: 0x001B37AE File Offset: 0x001B19AE
	public static TCalculator Withdraw<TCalculator>(int size, Func<TCalculator> constructor, Action<TCalculator> onReturnInPool = null, Action<TCalculator> destructor = null)
	{
		return GClass1163.GetOrCreatePool<TCalculator>(size, constructor, onReturnInPool, destructor).Withdraw();
	}

	// Token: 0x060058DA RID: 22746 RVA: 0x003E85F8 File Offset: 0x003E67F8
	public static void Return<TCalculator>(TCalculator calculator)
	{
		Type typeFromHandle = typeof(TCalculator);
		object obj;
		if (GClass1163.Dictionary_0.TryGetValue(typeFromHandle, out obj))
		{
			((GClass835<TCalculator>)obj).Return(calculator);
		}
	}

	// Token: 0x060058DB RID: 22747 RVA: 0x003E862C File Offset: 0x003E682C
	public static void PreCreatePool<TCalculator>(int size, Func<TCalculator> constructor, Action<TCalculator> onReturnInPool = null, Action<TCalculator> destructor = null)
	{
		Type typeFromHandle = typeof(TCalculator);
		if (!GClass1163.Dictionary_0.ContainsKey(typeFromHandle))
		{
			GClass835<TCalculator> value = new GClass835<TCalculator>(size, constructor, onReturnInPool, destructor);
			GClass1163.Dictionary_0[typeFromHandle] = value;
		}
	}

	// Token: 0x060058DC RID: 22748 RVA: 0x003E8668 File Offset: 0x003E6868
	public static void DisposePool<TCalculator>()
	{
		Type typeFromHandle = typeof(TCalculator);
		object obj;
		if (GClass1163.Dictionary_0.TryGetValue(typeFromHandle, out obj))
		{
			((GClass835<TCalculator>)obj).Dispose();
			GClass1163.Dictionary_0.Remove(typeFromHandle);
		}
	}

	// Token: 0x060058DD RID: 22749 RVA: 0x001B37BE File Offset: 0x001B19BE
	public static void ClearPools()
	{
		GClass1163.Dictionary_0.Clear();
	}

	// Token: 0x04004D94 RID: 19860
	[NonSerialized]
	public static Dictionary<Type, object> Dictionary_0 = new Dictionary<Type, object>();
}
