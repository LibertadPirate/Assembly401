using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001595 RID: 5525
public abstract class CacheResourcesPopAbstractClass
{
	// Token: 0x0600AEDB RID: 44763 RVA: 0x0050DA30 File Offset: 0x0050BC30
	[CanBeNull]
	public static TV Pop<TV>(string key) where TV : UnityEngine.Object
	{
		if (!CacheResourcesPopAbstractClass.Dictionary_0.ContainsKey(key))
		{
			TV tv = GClass861.Load<TV>(key);
			CacheResourcesPopAbstractClass.Dictionary_0.Add(key, tv);
			return tv;
		}
		TV tv2 = CacheResourcesPopAbstractClass.Dictionary_0[key] as TV;
		if (!(tv2 != null))
		{
			return default(TV);
		}
		return tv2;
	}

	// Token: 0x0600AEDC RID: 44764 RVA: 0x001EC612 File Offset: 0x001EA812
	public static void RemoveFromCache(string key)
	{
		CacheResourcesPopAbstractClass.Dictionary_0.Remove(key);
	}

	// Token: 0x04008D9A RID: 36250
	[NonSerialized]
	public static Dictionary<string, object> Dictionary_0 = new Dictionary<string, object>();
}
