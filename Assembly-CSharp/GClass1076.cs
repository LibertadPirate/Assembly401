using System;
using Comfort.Common;
using EFT;
using EFT.UI;

// Token: 0x0200133A RID: 4922
public class GClass1076 : GClass1071<GClass1085>
{
	// Token: 0x17001760 RID: 5984
	// (get) Token: 0x06009DF5 RID: 40437 RVA: 0x001E0F23 File Offset: 0x001DF123
	public bool IsStreamerModeActive
	{
		get
		{
			return this.Gparam_0.StreamerModeEnabled && !string.IsNullOrEmpty(this.String_0);
		}
	}

	// Token: 0x06009DF6 RID: 40438 RVA: 0x001E0F47 File Offset: 0x001DF147
	public override GClass1085 SettingsGroupFactory()
	{
		return new GClass1085();
	}

	// Token: 0x06009DF7 RID: 40439 RVA: 0x004DB950 File Offset: 0x004D9B50
	public override void CreateBindings()
	{
		base.method_0<string>(this.Gparam_0.Language, new Action<string>(GClass1076.smethod_2));
		base.method_0<bool>(this.Gparam_0.StreamerModeEnabled, new Action<bool>(this.method_3));
		if (this.Bool_0)
		{
			return;
		}
		base.method_0<GClass651.EConnectionType>(this.Gparam_0.ConnectionType, new Action<GClass651.EConnectionType>(GClass1076.smethod_1));
		base.method_0<ENotificationTransportType>(this.Gparam_0.NotificationTransportType, new Action<ENotificationTransportType>(GClass1076.smethod_0));
		base.method_0<bool>(this.Gparam_0.SetAffinityToLogicalCores, new Action<bool>(GClass1076.smethod_3));
	}

	// Token: 0x06009DF8 RID: 40440 RVA: 0x004DB9F8 File Offset: 0x004D9BF8
	public void SetLocalProfile(Profile profile)
	{
		this.Gparam_0.BlockGroupInvites.Value = profile.Info.GroupInviteRestriction;
		this.Gparam_0.SelectedMemberCategory.Value = profile.Info.SelectedMemberCategory;
		ConsoleScreen.IAmDevShowMeLogs = profile.Info.MemberCategory.Is(EMemberCategory.Developer);
		if (!profile.Info.IsStreamerModeAvailable)
		{
			this.Gparam_0.StreamerModeEnabled.Value = false;
			return;
		}
		this.String_0 = profile.Id;
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.SetStreamMode(this.IsStreamerModeActive);
		}
	}

	// Token: 0x06009DF9 RID: 40441 RVA: 0x001E0F4E File Offset: 0x001DF14E
	public bool IsLocalStreamer(string profileId)
	{
		return this.IsStreamerModeActive && this.String_0 == profileId;
	}

	// Token: 0x06009DFA RID: 40442 RVA: 0x001E0F66 File Offset: 0x001DF166
	public string GetCorrectedProfileNickname(string id, string originalNickname)
	{
		if (!this.IsLocalStreamer(id))
		{
			return originalNickname;
		}
		return "<Streamer>";
	}

	// Token: 0x06009DFB RID: 40443 RVA: 0x001E0F78 File Offset: 0x001DF178
	public static void smethod_0(ENotificationTransportType value)
	{
		if (Singleton<NotificationManagerClass>.Instantiated)
		{
			Singleton<NotificationManagerClass>.Instance.ChangeTransport(value);
		}
	}

	// Token: 0x06009DFC RID: 40444 RVA: 0x001E0F8C File Offset: 0x001DF18C
	public static void smethod_1(GClass651.EConnectionType value)
	{
		GClass651.SetSenderType(value);
	}

	// Token: 0x06009DFD RID: 40445 RVA: 0x001E0F94 File Offset: 0x001DF194
	public static void smethod_2(string value)
	{
		LocaleManagerClass.LocaleManagerClass.String_0 = value;
	}

	// Token: 0x06009DFE RID: 40446 RVA: 0x001E0FA1 File Offset: 0x001DF1A1
	public static void smethod_3(bool value)
	{
		GClass2644.SetAffinityToLogicalCoresEnabled(value);
	}

	// Token: 0x06009DFF RID: 40447 RVA: 0x001E0FA9 File Offset: 0x001DF1A9
	public void method_3(bool value)
	{
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.SetStreamMode(this.IsStreamerModeActive);
		}
	}

	// Token: 0x04008059 RID: 32857
	[NonSerialized]
	public string String_0;
}
