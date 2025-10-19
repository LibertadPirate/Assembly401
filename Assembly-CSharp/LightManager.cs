using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000859 RID: 2137
public class LightManager<T> : MonoBehaviour
{
	// Token: 0x17000A7F RID: 2687
	// (get) Token: 0x0600450D RID: 17677 RVA: 0x001A59C5 File Offset: 0x001A3BC5
	public static LightManager<T> LightManager_0
	{
		get
		{
			if (LightManager<T>.lightManager_0 != null)
			{
				return LightManager<T>.lightManager_0;
			}
			LightManager<T>.lightManager_0 = (LightManager<T>)GClass870.FindUnityObjectOfType(typeof(LightManager<T>));
			return LightManager<T>.lightManager_0;
		}
	}

	// Token: 0x0600450E RID: 17678 RVA: 0x00380DE0 File Offset: 0x0037EFE0
	public static HashSet<T> Get()
	{
		LightManager<T> lightManager = LightManager<T>.LightManager_0;
		if (!(lightManager == null))
		{
			return lightManager.hashSet_0;
		}
		return new HashSet<T>();
	}

	// Token: 0x0600450F RID: 17679 RVA: 0x00380E08 File Offset: 0x0037F008
	public static bool Add(T t)
	{
		LightManager<T> lightManager = LightManager<T>.LightManager_0;
		if (lightManager == null)
		{
			return false;
		}
		lightManager.hashSet_0.Add(t);
		return true;
	}

	// Token: 0x06004510 RID: 17680 RVA: 0x00380E34 File Offset: 0x0037F034
	public static void Remove(T t)
	{
		LightManager<T> lightManager = LightManager<T>.LightManager_0;
		if (lightManager == null)
		{
			return;
		}
		lightManager.hashSet_0.Remove(t);
	}

	// Token: 0x040038E2 RID: 14562
	private static LightManager<T> lightManager_0;

	// Token: 0x040038E3 RID: 14563
	private HashSet<T> hashSet_0 = new HashSet<T>();
}
