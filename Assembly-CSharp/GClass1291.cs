using System;
using System.Runtime.CompilerServices;

// Token: 0x02000CA1 RID: 3233
public abstract class GClass1291
{
	// Token: 0x06006469 RID: 25705 RVA: 0x001BAD32 File Offset: 0x001B8F32
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GClass1288 Get()
	{
		GClass1288 gclass = GClass1291.Gclass1300_0.Get();
		gclass.Reset();
		return gclass;
	}

	// Token: 0x0600646A RID: 25706 RVA: 0x001BAD44 File Offset: 0x001B8F44
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Return(GClass1288 writer)
	{
		GClass1291.Gclass1300_0.Return(writer);
	}

	// Token: 0x0400590D RID: 22797
	[NonSerialized]
	public static GClass1300<GClass1288> Gclass1300_0 = new GClass1300<GClass1288>(new Func<GClass1288>(GClass1291.Class904.class904_0.method_0), 1000);

	// Token: 0x0200275F RID: 10079
	[CompilerGenerated]
	[Serializable]
	public class Class904
	{
		// Token: 0x06011C2B RID: 72747 RVA: 0x00238D42 File Offset: 0x00236F42
		public GClass1288 method_0()
		{
			return new GClass1288();
		}

		// Token: 0x0400E47C RID: 58492
		public static readonly GClass1291.Class904 class904_0 = new GClass1291.Class904();
	}
}
