using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x020012DF RID: 4831
public class CustomizationClass : List<GClass2362>
{
	// Token: 0x06009C1A RID: 39962 RVA: 0x001DF877 File Offset: 0x001DDA77
	public CustomizationClass()
	{
	}

	// Token: 0x06009C1B RID: 39963 RVA: 0x004D46CC File Offset: 0x004D28CC
	public CustomizationClass(CustomizationClass purchases)
	{
		foreach (GClass2362 item in purchases)
		{
			base.Add(item);
		}
	}

	// Token: 0x06009C1C RID: 39964 RVA: 0x004D4724 File Offset: 0x004D2924
	public new void Add(GClass2362 commodity)
	{
		CustomizationClass.Class1809 @class = new CustomizationClass.Class1809();
		@class.commodity = commodity;
		GClass2362 gclass = this.FirstOrDefault(new Func<GClass2362, bool>(@class.method_0));
		if (gclass != null)
		{
			gclass.Items.AddRange(@class.commodity.Items);
			return;
		}
		base.Add(@class.commodity);
	}

	// Token: 0x02002CA8 RID: 11432
	[CompilerGenerated]
	public class Class1809
	{
		// Token: 0x0601318B RID: 78219 RVA: 0x002477D6 File Offset: 0x002459D6
		public bool method_0(GClass2362 x)
		{
			return x.Exchangeable == this.commodity.Exchangeable;
		}

		// Token: 0x0400FB26 RID: 64294
		public GClass2362 commodity;
	}
}
