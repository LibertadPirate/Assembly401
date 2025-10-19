using System;
using Comfort.Common;

// Token: 0x02000F59 RID: 3929
public class GClass720 : LoggerClass
{
	// Token: 0x06007AFE RID: 31486 RVA: 0x001CA583 File Offset: 0x001C8783
	public static void Setup(LoggerMode mode, bool logApplicationMessages = true)
	{
		Singleton<GClass720>.Create(new GClass720(mode, logApplicationMessages));
	}

	// Token: 0x06007AFF RID: 31487 RVA: 0x001CA591 File Offset: 0x001C8791
	public GClass720(LoggerMode mode, bool logApplicationMessages) : base("Default", mode, logApplicationMessages)
	{
	}

	// Token: 0x06007B00 RID: 31488 RVA: 0x001CA5A0 File Offset: 0x001C87A0
	public static void Release()
	{
		if (Singleton<GClass720>.Instantiated)
		{
			GClass720 instance = Singleton<GClass720>.Instance;
			Singleton<GClass720>.Release(instance);
			instance.Dispose();
		}
	}

	// Token: 0x04006770 RID: 26480
	[NonSerialized]
	public const string String_0 = "Default";
}
