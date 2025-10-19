using System;
using System.Runtime.CompilerServices;
using EFT;
using NLog;

// Token: 0x020001D3 RID: 467
public class GClass710 : LoggerClass
{
	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0017CB3B File Offset: 0x0017AD3B
	public static GClass710 Instance { get; } = new GClass710();

	// Token: 0x06000AA7 RID: 2727 RVA: 0x0017CB42 File Offset: 0x0017AD42
	public GClass710() : base("botProfiles", LoggerMode.Add, false)
	{
	}

	// Token: 0x06000AA8 RID: 2728 RVA: 0x0017CB51 File Offset: 0x0017AD51
	public void method_3(Profile profile)
	{
		if (base.IsEnabled(LogLevel.Info))
		{
			base.LogInfo("Profile Activate:{0}", new object[]
			{
				new CompleteProfileDescriptorClass(profile, GClass2240.Instance)
			});
		}
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x0017CB7F File Offset: 0x0017AD7F
	public void method_4(Profile profile)
	{
		if (base.IsEnabled(LogLevel.Info))
		{
			base.LogInfo("ProfileAddedFromBackend:{0}", new object[]
			{
				new CompleteProfileDescriptorClass(profile, GClass2240.Instance)
			});
		}
	}

	// Token: 0x040008CB RID: 2251
	[CompilerGenerated]
	[NonSerialized]
	public static GClass710 Gclass710_0;
}
