using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

// Token: 0x020006C3 RID: 1731
public abstract class GClass862
{
	// Token: 0x06003978 RID: 14712 RVA: 0x00350888 File Offset: 0x0034EA88
	public static void RegisterInSystem<T>(T component) where T : GInterface31
	{
		if (!Singleton<GInterface32<T>>.Instantiated)
		{
			Type typeFromHandle = typeof(T);
			if (!GClass862.HashSet_0.Contains(typeFromHandle))
			{
				GClass862.HashSet_0.Add(typeFromHandle);
				Debug.LogError("System " + typeof(T).Name + " NOT instantiated!!!");
				return;
			}
		}
		Singleton<GInterface32<T>>.Instance.Register(component);
	}

	// Token: 0x06003979 RID: 14713 RVA: 0x0019D6C2 File Offset: 0x0019B8C2
	public static void UnregisterInSystem<T>(T component) where T : GInterface31
	{
		if (!Singleton<GInterface32<T>>.Instantiated)
		{
			return;
		}
		Singleton<GInterface32<T>>.Instance.Unregister(component);
	}

	// Token: 0x04002E14 RID: 11796
	[NonSerialized]
	public static HashSet<Type> HashSet_0 = new HashSet<Type>();
}
