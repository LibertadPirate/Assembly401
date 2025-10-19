using System;
using System.Linq;
using EFT;
using EFT.Hideout;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200142A RID: 5162
public class GClass2452
{
	// Token: 0x0600A5B8 RID: 42424 RVA: 0x004F27BC File Offset: 0x004F09BC
	public static void SaveGlobalEvents(EEventType[] events)
	{
		if (events.Contains(EEventType.HalloweenIllumination) && !PlayerPrefs.HasKey(EEventType.HalloweenIllumination.LocalizationKey<EEventType>()))
		{
			GClass2452.GlobalLightingLevel = ELightingLevel.HalloweenLights;
		}
		foreach (EEventType value in GClass866<EEventType>.Values)
		{
			PlayerPrefs.DeleteKey(value.LocalizationKey<EEventType>());
		}
		foreach (EEventType value2 in events)
		{
			PlayerPrefHelperClass.SetInt(value2.LocalizationKey<EEventType>(), (int)value2);
		}
	}

	// Token: 0x170018B5 RID: 6325
	// (get) Token: 0x0600A5B9 RID: 42425 RVA: 0x001E5FCC File Offset: 0x001E41CC
	// (set) Token: 0x0600A5BA RID: 42426 RVA: 0x001E5FDE File Offset: 0x001E41DE
	public static ELightingLevel GlobalLightingLevel
	{
		get
		{
			return GClass866<ELightingLevel>.GetValue(PlayerPrefHelperClass.GetInt(PlayerPrefHelperClass.HideoutLightLevel, 0));
		}
		set
		{
			PlayerPrefHelperClass.SetInt(PlayerPrefHelperClass.HideoutLightLevel, (int)value);
		}
	}

	// Token: 0x170018B6 RID: 6326
	// (get) Token: 0x0600A5BB RID: 42427 RVA: 0x001E5FEB File Offset: 0x001E41EB
	// (set) Token: 0x0600A5BC RID: 42428 RVA: 0x001E5FF8 File Offset: 0x001E41F8
	public static bool InfoIconsStatus
	{
		get
		{
			return PlayerPrefHelperClass.GetBool("HideoutFirstPersonInfo", false);
		}
		set
		{
			PlayerPrefHelperClass.SetBool("HideoutFirstPersonInfo", value);
		}
	}

	// Token: 0x0600A5BD RID: 42429 RVA: 0x001E6005 File Offset: 0x001E4205
	public static void SaveStatus(Appliance appliance)
	{
		PlayerPrefHelperClass.SetBool(GClass2452.smethod_0(appliance), appliance.Enabled);
	}

	// Token: 0x0600A5BE RID: 42430 RVA: 0x001E6018 File Offset: 0x001E4218
	public static bool GetStatus(Appliance appliance, bool defaultValue)
	{
		return PlayerPrefHelperClass.GetBool(GClass2452.smethod_0(appliance), defaultValue);
	}

	// Token: 0x0600A5BF RID: 42431 RVA: 0x001E6026 File Offset: 0x001E4226
	public static string smethod_0(Appliance appliance)
	{
		return "HIDEOUT_AMBIANCE_OBJECT_STATUS : " + appliance.ObjectId;
	}

	// Token: 0x0400862F RID: 34351
	[NonSerialized]
	public const string String_0 = "HIDEOUT_AMBIANCE_OBJECT_STATUS";
}
