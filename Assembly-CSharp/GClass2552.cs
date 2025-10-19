using System;
using System.Runtime.CompilerServices;
using EFT.Communications;

// Token: 0x02001501 RID: 5377
public class GClass2552 : NotificationAbstractClass
{
	// Token: 0x170019DC RID: 6620
	// (get) Token: 0x0600AAEF RID: 43759 RVA: 0x001E9C67 File Offset: 0x001E7E67
	public override string Description { get; }

	// Token: 0x170019DD RID: 6621
	// (get) Token: 0x0600AAF0 RID: 43760 RVA: 0x001E9C6F File Offset: 0x001E7E6F
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAF1 RID: 43761 RVA: 0x001E9C72 File Offset: 0x001E7E72
	public static string GetLocalizedDescription()
	{
		return string.Format("Notification/UnremovableItem".Localized(null), Array.Empty<object>());
	}

	// Token: 0x0600AAF2 RID: 43762 RVA: 0x001E9C89 File Offset: 0x001E7E89
	public GClass2552()
	{
		this.Description = GClass2552.GetLocalizedDescription();
		this.Duration = ENotificationDurationType.Default;
	}

	// Token: 0x040089BD RID: 35261
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
