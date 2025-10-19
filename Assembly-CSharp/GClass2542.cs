using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;

// Token: 0x020014F7 RID: 5367
public class GClass2542 : NotificationAbstractClass
{
	// Token: 0x170019C7 RID: 6599
	// (get) Token: 0x0600AACF RID: 43727 RVA: 0x001E9B07 File Offset: 0x001E7D07
	public override string Description { get; }

	// Token: 0x170019C8 RID: 6600
	// (get) Token: 0x0600AAD0 RID: 43728 RVA: 0x001E9B0F File Offset: 0x001E7D0F
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAD1 RID: 43729 RVA: 0x001E9B12 File Offset: 0x001E7D12
	public static string smethod_0(Weapon.EMalfunctionState state)
	{
		return string.Format("Notification/MalfunctionOccurred".Localized(null), state.Localized(EStringCase.None));
	}

	// Token: 0x0600AAD2 RID: 43730 RVA: 0x001E9B2B File Offset: 0x001E7D2B
	public GClass2542(Weapon.EMalfunctionState state)
	{
		this.Description = GClass2542.smethod_0(state);
		this.Duration = ENotificationDurationType.Default;
	}

	// Token: 0x040089B8 RID: 35256
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
