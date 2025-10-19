using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Communications;
using EFT.InputSystem;

// Token: 0x020014F6 RID: 5366
public class GClass2541 : NotificationAbstractClass
{
	// Token: 0x170019C5 RID: 6597
	// (get) Token: 0x0600AACB RID: 43723 RVA: 0x001E9AE1 File Offset: 0x001E7CE1
	public override string Description { get; }

	// Token: 0x170019C6 RID: 6598
	// (get) Token: 0x0600AACC RID: 43724 RVA: 0x001E9AE9 File Offset: 0x001E7CE9
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AACD RID: 43725 RVA: 0x004FE100 File Offset: 0x004FC300
	public static string GetLocalizedDescription(bool withKey = true)
	{
		string text = "Notification/MalfunctionExaminationRequired".Localized(null);
		if (!withKey)
		{
			return text;
		}
		string keyName = Singleton<SharedGameSettingsClass>.Instance.Control.Settings.GetKeyName(EGameKey.ExamineWeapon);
		return text + " - " + (keyName ?? "Settings/NotSet".Localized(null));
	}

	// Token: 0x0600AACE RID: 43726 RVA: 0x001E9AEC File Offset: 0x001E7CEC
	public GClass2541()
	{
		this.Description = GClass2541.GetLocalizedDescription(true);
		this.Duration = ENotificationDurationType.Default;
	}

	// Token: 0x040089B7 RID: 35255
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
