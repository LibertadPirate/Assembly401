using System;

// Token: 0x0200175D RID: 5981
public abstract class GClass2901
{
	// Token: 0x0600BC07 RID: 48135 RVA: 0x001F4809 File Offset: 0x001F2A09
	public static GClass2900 GetInstance()
	{
		return GClass2901.Gclass1300_0.Get();
	}

	// Token: 0x0600BC08 RID: 48136 RVA: 0x0052E1EC File Offset: 0x0052C3EC
	public static void ReturnInstance(GClass2900 instance)
	{
		foreach (ICommandMessage commandMessage in instance)
		{
			GClass2902.ReturnCommand(commandMessage);
		}
		instance.Clear();
		GClass2901.Gclass1300_0.Return(instance);
	}

	// Token: 0x04009643 RID: 38467
	[NonSerialized]
	public const int Int_0 = 256;

	// Token: 0x04009644 RID: 38468
	[NonSerialized]
	public static GClass1300<GClass2900> Gclass1300_0 = new GClass1300<GClass2900>(new Func<GClass2900>(GClass2900.CreateInstance), 256);
}
