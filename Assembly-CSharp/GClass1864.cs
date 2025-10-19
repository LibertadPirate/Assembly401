using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000FDC RID: 4060
public class GClass1864<T> : List<string>, ISerializer<T>
{
	// Token: 0x06007DB8 RID: 32184 RVA: 0x0046DC58 File Offset: 0x0046BE58
	public T Deserialize()
	{
		return this.Aggregate(0, new Func<int, string, int>(GClass1864<T>.Class1148.class1148_0.method_0), new Func<int, T>(GClass1864<T>.Class1148.class1148_0.method_1));
	}

	// Token: 0x06007DB9 RID: 32185 RVA: 0x0046DCAC File Offset: 0x0046BEAC
	public object Serialize(T t)
	{
		GClass1864<T>.Class1149 @class = new GClass1864<T>.Class1149();
		@class.intValue = Convert.ToInt32(t);
		return ((T[])Enum.GetValues(typeof(T))).Where(new Func<T, bool>(@class.method_0)).Select(new Func<T, string>(GClass1864<T>.Class1148.class1148_0.method_2)).ToList<string>();
	}

	// Token: 0x0200292D RID: 10541
	[CompilerGenerated]
	[Serializable]
	public class Class1148
	{
		// Token: 0x06012225 RID: 74277 RVA: 0x0023D359 File Offset: 0x0023B559
		public int method_0(int acc, string side)
		{
			return Convert.ToInt32(Enum.Parse(typeof(T), side)) | acc;
		}

		// Token: 0x06012226 RID: 74278 RVA: 0x0023D372 File Offset: 0x0023B572
		public T method_1(int acc)
		{
			return (T)((object)acc);
		}

		// Token: 0x06012227 RID: 74279 RVA: 0x0023D37F File Offset: 0x0023B57F
		public string method_2(T x)
		{
			return x.ToString();
		}

		// Token: 0x0400EC3C RID: 60476
		public static readonly GClass1864<T>.Class1148 class1148_0 = new GClass1864<T>.Class1148();

		// Token: 0x0400EC3D RID: 60477
		public static Func<int, string, int> func_0;

		// Token: 0x0400EC3E RID: 60478
		public static Func<int, T> func_1;

		// Token: 0x0400EC3F RID: 60479
		public static Func<T, string> func_2;
	}

	// Token: 0x0200292E RID: 10542
	[CompilerGenerated]
	public class Class1149
	{
		// Token: 0x06012229 RID: 74281 RVA: 0x0023D396 File Offset: 0x0023B596
		public bool method_0(T x)
		{
			return (Convert.ToInt32(x) & this.intValue) != 0;
		}

		// Token: 0x0400EC40 RID: 60480
		public int intValue;
	}
}
