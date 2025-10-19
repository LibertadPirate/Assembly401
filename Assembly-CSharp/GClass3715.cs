using System;
using EFT.Interactive;

// Token: 0x02001D06 RID: 7430
public abstract class GClass3715
{
	// Token: 0x0600E3B1 RID: 58289 RVA: 0x0020F680 File Offset: 0x0020D880
	public static string LocalizedName(this LootPointMode mode)
	{
		if (mode == LootPointMode.LootSets)
		{
			return "Наборы лута";
		}
		if (mode != LootPointMode.Filters)
		{
			throw new ArgumentOutOfRangeException("mode", mode, null);
		}
		return "Фильтры";
	}
}
