using System;
using System.Collections.Generic;
using Koenigz.PerfectCulling;
using UnityEngine;

// Token: 0x02000BB6 RID: 2998
public class GClass1213 : IEqualityComparer<PerfectCullingBakeGroup>
{
	// Token: 0x06005D90 RID: 23952 RVA: 0x003F61D4 File Offset: 0x003F43D4
	public bool Equals(PerfectCullingBakeGroup x, PerfectCullingBakeGroup y)
	{
		if (x == null || y == null)
		{
			return false;
		}
		Renderer[] renderers = x.renderers;
		int? num = (renderers != null) ? new int?(renderers.Length) : null;
		Renderer[] renderers2 = y.renderers;
		int? num2 = (renderers2 != null) ? new int?(renderers2.Length) : null;
		if (!(num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null)))
		{
			return false;
		}
		if (x.groupType != y.groupType)
		{
			return false;
		}
		if (x.renderers != null && y.renderers != null)
		{
			for (int i = 0; i < x.renderers.Length; i++)
			{
				if (x.renderers[i] != y.renderers[i])
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06005D91 RID: 23953 RVA: 0x003F62A0 File Offset: 0x003F44A0
	public int GetHashCode(PerfectCullingBakeGroup obj)
	{
		if (obj == null)
		{
			return 0;
		}
		int num = (int)(221 + obj.groupType);
		int num2 = 0;
		for (;;)
		{
			int num3 = num2;
			Renderer[] renderers = obj.renderers;
			int? num4 = (renderers == null) ? null : new int?(renderers.Length);
			if (!(num3 < num4.GetValueOrDefault() & num4 != null))
			{
				break;
			}
			num = num * 13 + obj.renderers[num2].GetInstanceID();
			num2++;
		}
		return num;
	}
}
