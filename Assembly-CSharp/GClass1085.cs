using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.Settings;
using UnityEngine;

// Token: 0x0200133B RID: 4923
public class GClass1085 : GClass1081<GClass1085>
{
	// Token: 0x06009E01 RID: 40449 RVA: 0x004DBA94 File Offset: 0x004D9C94
	public GClass1085()
	{
		this.Language = base.method_2<string>("Settings/Game/Language", LocaleManagerClass.DefaultLanguage, null);
		this.SelectedMemberCategory = base.method_4<EMemberCategory>("Settings/Game/SelectedMemberCategory", EMemberCategory.Default, null);
		this.QuickSlotsVisibility = base.method_4<EVisibilityMode>("Settings/Game/QuickSlotsVisibility", EVisibilityMode.Autohide, null);
		this.StaminaVisibility = base.method_4<EVisibilityMode>("Settings/Game/StaminaVisibility", EVisibilityMode.Autohide, null);
		this.HealthVisibility = base.method_4<EVisibilityMode>("Settings/Game/HealthVisibility", EVisibilityMode.Autohide, null);
		this.HealthColor = base.method_4<EHealthColorScheme>("Settings/Game/HealthColor", EHealthColorScheme.WhiteToRed, null);
		this.NotificationTransportType = base.method_4<ENotificationTransportType>("Settings/Game/NotificationTransportType", ENotificationTransportType.Default, null);
		this.ConnectionType = base.method_4<GClass651.EConnectionType>("Settings/Game/ConnectionType", GClass651.EConnectionType.Default, null);
		this.HighlightScope = base.method_4<EHighlightScope>("Settings/Game/HighlightScope", EHighlightScope.All, null);
		this.ItemQuickUseMode = base.method_4<GClass1085.EItemQuickUseMode>("Settings/Game/ItemQuickUseMode", GClass1085.EItemQuickUseMode.InRaidAndInLobby, null);
		this.PriorityWindowMode = base.method_4<GClass1085.EPriorityWindowMode>("Settings/Game/PriorityWindowMode", GClass1085.EPriorityWindowMode.Auto, null);
		this.AutoVaultingMode = base.method_4<GClass1085.EAutoVaultingUseMode>("Settings/Game/AutoVaultingMode", GClass1085.EAutoVaultingUseMode.Hotkey, null);
		this.ContinuousHealMode = base.method_4<GClass1085.EContinuousHealMode>("Settings/Game/ContinuousHealMode", GClass1085.EContinuousHealMode.Disabled, null);
		this.QuestItemNotificationMode = base.method_4<GClass1085.EQuestItemNotificationMode>("Settings/Game/QuestItemNotificationMode", GClass1085.EQuestItemNotificationMode.Enabled, null);
		this.WishlistNotificationsType = base.method_4<GClass1085.EWishlistNotificationsType>("Settings/Game/WishlistNotificationsType", GClass1085.EWishlistNotificationsType.All, null);
		this.AutoAddToWishlist = base.method_4<GClass1085.EAutoAddToWishlist>("Settings/Game/AutoAddToWishlist", GClass1085.EAutoAddToWishlist.AllHideout, null);
		this.TacticalInputMode = base.method_4<GClass1085.ETacticalInputMode>("Settings/Game/TacticalInputMode", GClass1085.ETacticalInputMode.Press, null);
		this.FieldOfView = base.method_2<int>("Settings/Game/FieldOfView", 50, new Func<int, int>(GClass1085.Class1841.class1841_0.method_0));
		this.HeadBobbing = base.method_2<float>("Settings/Game/HeadBobbing", 0.2f, new Func<float, float>(GClass1085.Class1841.class1841_0.method_1));
		this.AutoEmptyWorkingSet = base.method_2<bool>("Settings/Game/AutoEmptyWorkingSet", false, null);
		this.SetAffinityToLogicalCores = base.method_2<bool>("Settings/Game/SetAffinityToLogicalCores", true, null);
		this.EnableHideoutPreload = base.method_2<bool>("Settings/Game/EnableHideoutPreload", false, null);
		this.StreamerModeEnabled = base.method_2<bool>("Settings/Game/StreamerModeEnabled", false, null);
		this.BlockGroupInvites = base.method_2<bool>("Settings/Game/BlockGroupInvites", false, null);
		this.MalfunctionVisability = base.method_2<bool>("Ui/Settings/MalfunctionVisability", true, null);
		this.TradingIntermediateScreen = base.method_2<bool>("Ui/Settings/TradingIntermediateScreen", false, null);
		this.RagfairLinesCount = base.method_2<int>("Settings/Game/RagfairLinesCount", 15, new Func<int, int>(GClass1085.Class1841.class1841_0.method_2));
		this.EnvironmentUiType = base.method_4<EEnvironmentUIType>("Settings/Game/EnvironmentUiType", EEnvironmentUIType.WoodEnvironmentUiType, null);
	}

	// Token: 0x06009E02 RID: 40450 RVA: 0x001E0FCA File Offset: 0x001DF1CA
	public override GClass1085 Clone()
	{
		GClass1085 gclass = new GClass1085();
		gclass.TakeSettingsFrom(this);
		return gclass;
	}

	// Token: 0x0400805A RID: 32858
	public const int MIN_FIELD_OF_VIEW = 50;

	// Token: 0x0400805B RID: 32859
	public const int MAX_FIELD_OF_VIEW = 75;

	// Token: 0x0400805C RID: 32860
	public readonly GameSetting<string> Language;

	// Token: 0x0400805D RID: 32861
	public readonly GameSetting<EMemberCategory> SelectedMemberCategory;

	// Token: 0x0400805E RID: 32862
	public readonly GameSetting<EVisibilityMode> QuickSlotsVisibility;

	// Token: 0x0400805F RID: 32863
	public readonly GameSetting<EVisibilityMode> StaminaVisibility;

	// Token: 0x04008060 RID: 32864
	public readonly GameSetting<EVisibilityMode> HealthVisibility;

	// Token: 0x04008061 RID: 32865
	public readonly GameSetting<EHealthColorScheme> HealthColor;

	// Token: 0x04008062 RID: 32866
	public readonly GameSetting<ENotificationTransportType> NotificationTransportType;

	// Token: 0x04008063 RID: 32867
	public readonly GameSetting<GClass651.EConnectionType> ConnectionType;

	// Token: 0x04008064 RID: 32868
	public readonly GameSetting<EHighlightScope> HighlightScope;

	// Token: 0x04008065 RID: 32869
	public readonly GameSetting<int> FieldOfView;

	// Token: 0x04008066 RID: 32870
	public readonly GameSetting<float> HeadBobbing;

	// Token: 0x04008067 RID: 32871
	public readonly GameSetting<bool> AutoEmptyWorkingSet;

	// Token: 0x04008068 RID: 32872
	public readonly GameSetting<bool> SetAffinityToLogicalCores;

	// Token: 0x04008069 RID: 32873
	public readonly GameSetting<bool> EnableHideoutPreload;

	// Token: 0x0400806A RID: 32874
	public readonly GameSetting<bool> StreamerModeEnabled;

	// Token: 0x0400806B RID: 32875
	public readonly GameSetting<bool> BlockGroupInvites;

	// Token: 0x0400806C RID: 32876
	public readonly GameSetting<GClass1085.EItemQuickUseMode> ItemQuickUseMode;

	// Token: 0x0400806D RID: 32877
	public readonly GameSetting<GClass1085.EPriorityWindowMode> PriorityWindowMode;

	// Token: 0x0400806E RID: 32878
	public readonly GameSetting<GClass1085.EAutoVaultingUseMode> AutoVaultingMode;

	// Token: 0x0400806F RID: 32879
	public readonly GameSetting<GClass1085.EContinuousHealMode> ContinuousHealMode;

	// Token: 0x04008070 RID: 32880
	public readonly GameSetting<GClass1085.EQuestItemNotificationMode> QuestItemNotificationMode;

	// Token: 0x04008071 RID: 32881
	public readonly GameSetting<GClass1085.EWishlistNotificationsType> WishlistNotificationsType;

	// Token: 0x04008072 RID: 32882
	public readonly GameSetting<GClass1085.EAutoAddToWishlist> AutoAddToWishlist;

	// Token: 0x04008073 RID: 32883
	public readonly GameSetting<bool> MalfunctionVisability;

	// Token: 0x04008074 RID: 32884
	public readonly GameSetting<bool> TradingIntermediateScreen;

	// Token: 0x04008075 RID: 32885
	public readonly GameSetting<int> RagfairLinesCount;

	// Token: 0x04008076 RID: 32886
	public readonly GameSetting<EEnvironmentUIType> EnvironmentUiType;

	// Token: 0x04008077 RID: 32887
	public readonly GameSetting<GClass1085.ETacticalInputMode> TacticalInputMode;

	// Token: 0x02002CE0 RID: 11488
	public enum EItemQuickUseMode
	{
		// Token: 0x0400FBF7 RID: 64503
		Disabled,
		// Token: 0x0400FBF8 RID: 64504
		InRaidOnly,
		// Token: 0x0400FBF9 RID: 64505
		InRaidAndInLobby
	}

	// Token: 0x02002CE1 RID: 11489
	public enum EPriorityWindowMode
	{
		// Token: 0x0400FBFB RID: 64507
		Disabled,
		// Token: 0x0400FBFC RID: 64508
		Auto,
		// Token: 0x0400FBFD RID: 64509
		Manual
	}

	// Token: 0x02002CE2 RID: 11490
	public enum EAutoVaultingUseMode
	{
		// Token: 0x0400FBFF RID: 64511
		Automatic,
		// Token: 0x0400FC00 RID: 64512
		Hotkey
	}

	// Token: 0x02002CE3 RID: 11491
	public enum EQuestItemNotificationMode
	{
		// Token: 0x0400FC02 RID: 64514
		Disabled,
		// Token: 0x0400FC03 RID: 64515
		Enabled
	}

	// Token: 0x02002CE4 RID: 11492
	public enum EContinuousHealMode
	{
		// Token: 0x0400FC05 RID: 64517
		Disabled,
		// Token: 0x0400FC06 RID: 64518
		Enabled
	}

	// Token: 0x02002CE5 RID: 11493
	public enum EWishlistNotificationsType
	{
		// Token: 0x0400FC08 RID: 64520
		Disabled,
		// Token: 0x0400FC09 RID: 64521
		RaidOnly,
		// Token: 0x0400FC0A RID: 64522
		MenuOnly,
		// Token: 0x0400FC0B RID: 64523
		All
	}

	// Token: 0x02002CE6 RID: 11494
	public enum EAutoAddToWishlist
	{
		// Token: 0x0400FC0D RID: 64525
		Disabled,
		// Token: 0x0400FC0E RID: 64526
		Recipes,
		// Token: 0x0400FC0F RID: 64527
		Zones,
		// Token: 0x0400FC10 RID: 64528
		AllHideout
	}

	// Token: 0x02002CE7 RID: 11495
	public enum ETacticalInputMode
	{
		// Token: 0x0400FC12 RID: 64530
		Press,
		// Token: 0x0400FC13 RID: 64531
		Hold
	}

	// Token: 0x02002CE8 RID: 11496
	[CompilerGenerated]
	[Serializable]
	public class Class1841
	{
		// Token: 0x06013220 RID: 78368 RVA: 0x00247D8F File Offset: 0x00245F8F
		public int method_0(int x)
		{
			return Mathf.Clamp(x, 50, 75);
		}

		// Token: 0x06013221 RID: 78369 RVA: 0x00247D9B File Offset: 0x00245F9B
		public float method_1(float x)
		{
			return Mathf.Clamp(x, 0.2f, 1f);
		}

		// Token: 0x06013222 RID: 78370 RVA: 0x00247DAD File Offset: 0x00245FAD
		public int method_2(int x)
		{
			return Mathf.Clamp(x, 5, 100);
		}

		// Token: 0x0400FC14 RID: 64532
		public static readonly GClass1085.Class1841 class1841_0 = new GClass1085.Class1841();

		// Token: 0x0400FC15 RID: 64533
		public static Func<int, int> func_0;

		// Token: 0x0400FC16 RID: 64534
		public static Func<float, float> func_1;

		// Token: 0x0400FC17 RID: 64535
		public static Func<int, int> func_2;
	}
}
