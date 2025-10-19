using System;
using System.Runtime.CompilerServices;
using EFT.Communications;

// Token: 0x0200150C RID: 5388
public class GClass2565 : GClass2563
{
	// Token: 0x170019EB RID: 6635
	// (get) Token: 0x0600AB14 RID: 43796 RVA: 0x001E9E98 File Offset: 0x001E8098
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Default;
		}
	}

	// Token: 0x170019EC RID: 6636
	// (get) Token: 0x0600AB15 RID: 43797 RVA: 0x001E9E9B File Offset: 0x001E809B
	public override string Description { get; }

	// Token: 0x0600AB16 RID: 43798 RVA: 0x001E9EA3 File Offset: 0x001E80A3
	public GClass2565(string description, ENotificationDurationType duration = ENotificationDurationType.Default)
	{
		this.Description = description;
		this.Duration = duration;
	}

	// Token: 0x040089D0 RID: 35280
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
