using System;
using System.Collections.Generic;

// Token: 0x02001757 RID: 5975
public abstract class GClass2898
{
	// Token: 0x0600BBEF RID: 48111 RVA: 0x001F4710 File Offset: 0x001F2910
	public static GClass2895 smethod_0()
	{
		return new GClass2895(64);
	}

	// Token: 0x0600BBF0 RID: 48112 RVA: 0x001F4719 File Offset: 0x001F2919
	public static GClass2895 Get()
	{
		return GClass2898.Gclass1300_0.Get();
	}

	// Token: 0x0600BBF1 RID: 48113 RVA: 0x0052D930 File Offset: 0x0052BB30
	public static void Return(GClass2895 instance)
	{
		foreach (KeyValuePair<byte, GClass2900> keyValuePair in instance)
		{
			byte b;
			GClass2900 instance2;
			keyValuePair.Deconstruct(out b, out instance2);
			GClass2901.ReturnInstance(instance2);
		}
		instance.Clear();
		GClass2898.Gclass1300_0.Return(instance);
	}

	// Token: 0x0400963A RID: 38458
	[NonSerialized]
	public const int Int_0 = 256;

	// Token: 0x0400963B RID: 38459
	[NonSerialized]
	public const int Int_1 = 64;

	// Token: 0x0400963C RID: 38460
	[NonSerialized]
	public static GClass1300<GClass2895> Gclass1300_0 = new GClass1300<GClass2895>(new Func<GClass2895>(GClass2898.smethod_0), 256);
}
