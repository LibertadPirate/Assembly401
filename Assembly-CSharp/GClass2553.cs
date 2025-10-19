using System;
using System.Runtime.CompilerServices;
using EFT.Communications;

// Token: 0x02001502 RID: 5378
public class GClass2553 : NotificationAbstractClass
{
	// Token: 0x170019DE RID: 6622
	// (get) Token: 0x0600AAF3 RID: 43763 RVA: 0x001E9CA3 File Offset: 0x001E7EA3
	public override string Description { get; }

	// Token: 0x170019DF RID: 6623
	// (get) Token: 0x0600AAF4 RID: 43764 RVA: 0x001E9CAB File Offset: 0x001E7EAB
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAF5 RID: 43765 RVA: 0x001E9CAE File Offset: 0x001E7EAE
	public static string GetLocalizedDescription()
	{
		return string.Format("Notification/ContainUnremovableItem".Localized(null), Array.Empty<object>());
	}

	// Token: 0x0600AAF6 RID: 43766 RVA: 0x001E9CC5 File Offset: 0x001E7EC5
	public GClass2553()
	{
		this.Description = GClass2553.GetLocalizedDescription();
		this.Duration = ENotificationDurationType.Default;
	}

	// Token: 0x040089BE RID: 35262
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
