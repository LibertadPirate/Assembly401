using System;
using System.Collections.Generic;

// Token: 0x02001F07 RID: 7943
public class GClass3814 : IComparer<EntityNodeClass>
{
	// Token: 0x0600F446 RID: 62534 RVA: 0x005E3A30 File Offset: 0x005E1C30
	public int Compare(EntityNodeClass x, EntityNodeClass y)
	{
		if (x != null && y != null)
		{
			if (x.IsDummy && y.IsDummy)
			{
				int num = (x.OriginalChildren.Count > 0) ? 1 : -1;
				int num2 = (y.OriginalChildren.Count > 0) ? 1 : -1;
				if (num2 != num)
				{
					return num2 - num;
				}
				int num3 = (x.OriginalDepth > 1) ? 1 : -1;
				int num4 = (y.OriginalDepth > 1) ? 1 : -1;
				if (num3 != num4)
				{
					return num3 - num4;
				}
			}
			else
			{
				int order = x.Data.Order;
				int order2 = y.Data.Order;
				if (order != order2)
				{
					return order2 - order;
				}
			}
			return string.CompareOrdinal(x.Data.Name.Localized(null), y.Data.Name.Localized(null));
		}
		return -1;
	}

	// Token: 0x0400BB19 RID: 47897
	public static readonly GClass3814 Instance = new GClass3814();
}
