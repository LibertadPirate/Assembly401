using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x0200119E RID: 4510
[GAttribute29]
public class GClass2215
{
	// Token: 0x06008E1F RID: 36383 RVA: 0x001D7580 File Offset: 0x001D5780
	public GClass2215()
	{
	}

	// Token: 0x06008E20 RID: 36384 RVA: 0x004A3EDC File Offset: 0x004A20DC
	public GClass2215(IEnumerable<GClass2200> bodyPartDamage)
	{
		this.DamageList.AddRange(bodyPartDamage.Select(new Func<GClass2200, GClass2217>(GClass2215.Class1416.class1416_0.method_0)));
	}

	// Token: 0x06008E21 RID: 36385 RVA: 0x001D7593 File Offset: 0x001D5793
	public GClass2215(IEnumerable<GClass2217> bodyPartDamage)
	{
		this.DamageList.AddRange(bodyPartDamage);
	}

	// Token: 0x040075D3 RID: 30163
	public List<GClass2217> DamageList = new List<GClass2217>();

	// Token: 0x02002A3F RID: 10815
	[CompilerGenerated]
	[Serializable]
	public class Class1416
	{
		// Token: 0x06012956 RID: 76118 RVA: 0x0024234E File Offset: 0x0024054E
		public GClass2217 method_0(GClass2200 damage)
		{
			return new GClass2217(damage);
		}

		// Token: 0x0400F04E RID: 61518
		public static readonly GClass2215.Class1416 class1416_0 = new GClass2215.Class1416();

		// Token: 0x0400F04F RID: 61519
		public static Func<GClass2200, GClass2217> func_0;
	}
}
