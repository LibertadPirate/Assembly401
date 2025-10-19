using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001907 RID: 6407
public abstract class GClass3119
{
	// Token: 0x0600C785 RID: 51077 RVA: 0x00551AC4 File Offset: 0x0054FCC4
	[CanBeNull]
	public static GClass3393 FindLocationForItem(this IEnumerable<StashGridClass> grids, Item item)
	{
		GClass3119.Class2316 @class = new GClass3119.Class2316();
		@class.item = item;
		return grids.Select(new Func<StashGridClass, GClass3393>(@class.method_0)).FirstOrDefault(new Func<GClass3393, bool>(@class.method_1));
	}

	// Token: 0x02003102 RID: 12546
	[CompilerGenerated]
	public class Class2316
	{
		// Token: 0x06013E76 RID: 81526 RVA: 0x002502D7 File Offset: 0x0024E4D7
		public GClass3393 method_0(StashGridClass x)
		{
			return x.FindLocationForItem(this.item);
		}

		// Token: 0x06013E77 RID: 81527 RVA: 0x002502E5 File Offset: 0x0024E4E5
		public bool method_1(GClass3393 x)
		{
			return x != null && !this.item.Parent.Equals(x);
		}

		// Token: 0x040109B8 RID: 68024
		public Item item;
	}
}
