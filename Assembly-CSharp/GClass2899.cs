using System;

// Token: 0x0200175A RID: 5978
public abstract class GClass2899
{
	// Token: 0x0600BBF9 RID: 48121 RVA: 0x001F478D File Offset: 0x001F298D
	public static GClass2897 smethod_0()
	{
		return new GClass2897(64);
	}

	// Token: 0x0600BBFA RID: 48122 RVA: 0x001F4796 File Offset: 0x001F2996
	public static GClass2897 Get()
	{
		return GClass2899.Gclass1300_0.Get();
	}

	// Token: 0x0600BBFB RID: 48123 RVA: 0x001F47A2 File Offset: 0x001F29A2
	public static void Return(GClass2897 instance)
	{
		instance.Clear();
		GClass2899.Gclass1300_0.Return(instance);
	}

	// Token: 0x0400963E RID: 38462
	[NonSerialized]
	public const int Int_0 = 256;

	// Token: 0x0400963F RID: 38463
	[NonSerialized]
	public const int Int_1 = 64;

	// Token: 0x04009640 RID: 38464
	[NonSerialized]
	public static GClass1300<GClass2897> Gclass1300_0 = new GClass1300<GClass2897>(new Func<GClass2897>(GClass2899.smethod_0), 256);
}
