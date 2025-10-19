using System;
using System.Collections.Generic;
using JetBrains.Annotations;

// Token: 0x020020B0 RID: 8368
public class GClass3950 : Dictionary<string, GClass3949>
{
	// Token: 0x06010561 RID: 66913 RVA: 0x00229BDC File Offset: 0x00227DDC
	[CanBeNull]
	public GClass3948 GetInsurePrice(ItemClass item, string traderId)
	{
		if (!base.ContainsKey(traderId))
		{
			return null;
		}
		if (!base[traderId].ContainsKey(item))
		{
			return null;
		}
		return base[traderId][item];
	}

	// Token: 0x06010562 RID: 66914 RVA: 0x00625A84 File Offset: 0x00623C84
	public GClass3948 AddToItemCache(ItemClass item, string traderId)
	{
		if (base.ContainsKey(traderId) && base[traderId].ContainsKey(item))
		{
			return base[traderId][item];
		}
		GClass3948 gclass = new GClass3948
		{
			Loaded = false,
			Amount = -1
		};
		if (base.ContainsKey(traderId))
		{
			return base[traderId][item] = gclass;
		}
		GClass3949 value = new GClass3949
		{
			{
				item,
				gclass
			}
		};
		base.Add(traderId, value);
		return gclass;
	}
}
