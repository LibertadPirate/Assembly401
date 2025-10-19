using System;
using System.Runtime.CompilerServices;
using EFT.Communications;

// Token: 0x0200150B RID: 5387
public class GClass2564 : GClass2563
{
	// Token: 0x170019E9 RID: 6633
	// (get) Token: 0x0600AB11 RID: 43793 RVA: 0x001E9E77 File Offset: 0x001E8077
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x170019EA RID: 6634
	// (get) Token: 0x0600AB12 RID: 43794 RVA: 0x001E9E7A File Offset: 0x001E807A
	public override string Description { get; }

	// Token: 0x0600AB13 RID: 43795 RVA: 0x001E9E82 File Offset: 0x001E8082
	public GClass2564(string description, ENotificationDurationType duration = ENotificationDurationType.Default)
	{
		this.Description = description;
		this.Duration = duration;
	}

	// Token: 0x040089CF RID: 35279
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
