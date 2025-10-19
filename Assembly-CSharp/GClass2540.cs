using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InputSystem;
using EFT.InventoryLogic;

// Token: 0x020014F5 RID: 5365
public class GClass2540 : NotificationAbstractClass
{
	// Token: 0x170019C3 RID: 6595
	// (get) Token: 0x0600AAC7 RID: 43719 RVA: 0x001E9ABA File Offset: 0x001E7CBA
	public override string Description { get; }

	// Token: 0x170019C4 RID: 6596
	// (get) Token: 0x0600AAC8 RID: 43720 RVA: 0x001E9AC2 File Offset: 0x001E7CC2
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAC9 RID: 43721 RVA: 0x004FE0A4 File Offset: 0x004FC2A4
	public static string GetLocalizedDescription(Weapon.EMalfunctionState state, bool withKey = true)
	{
		string text = string.Format("Notification/MalfunctionRepairRequired".Localized(null), state.Localized(EStringCase.None));
		if (!withKey)
		{
			return text;
		}
		string keyName = Singleton<SharedGameSettingsClass>.Instance.Control.Settings.GetKeyName(EGameKey.CheckChamber);
		return text + " - " + (keyName ?? "Settings/NotSet".Localized(null));
	}

	// Token: 0x0600AACA RID: 43722 RVA: 0x001E9AC5 File Offset: 0x001E7CC5
	public GClass2540(Weapon.EMalfunctionState state)
	{
		this.Description = GClass2540.GetLocalizedDescription(state, true);
		this.Duration = ENotificationDurationType.Default;
	}

	// Token: 0x040089B6 RID: 35254
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
