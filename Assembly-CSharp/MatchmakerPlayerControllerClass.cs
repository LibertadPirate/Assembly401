using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Utils;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;

// Token: 0x02001FE8 RID: 8168
public class MatchmakerPlayerControllerClass : GClass3926<RaidSettings>
{
	// Token: 0x17002A25 RID: 10789
	// (get) Token: 0x0600FCA6 RID: 64678 RVA: 0x00222A6A File Offset: 0x00220C6A
	public override bool SupportsLookingForGroup
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17002A26 RID: 10790
	// (get) Token: 0x0600FCA7 RID: 64679 RVA: 0x00222A6D File Offset: 0x00220C6D
	public override bool CoopAvailableForGroup
	{
		get
		{
			return base.CoopAvailableForGroup && this.ISession.SessionMode == ESessionMode.Regular;
		}
	}

	// Token: 0x17002A27 RID: 10791
	// (get) Token: 0x0600FCA8 RID: 64680 RVA: 0x00222A87 File Offset: 0x00220C87
	// (set) Token: 0x0600FCA9 RID: 64681 RVA: 0x00222A8F File Offset: 0x00220C8F
	[TupleElementNames(new string[]
	{
		"status",
		"progress"
	})]
	public ValueTuple<string, float?> CurrentMatchingStatus
	{
		[return: TupleElementNames(new string[]
		{
			"status",
			"progress"
		})]
		get
		{
			return this.ValueTuple_0;
		}
		[param: TupleElementNames(new string[]
		{
			"status",
			"progress"
		})]
		set
		{
			this.ValueTuple_0 = value;
			AsyncWorker.RunInMainTread(new Action(this.method_51));
		}
	}

	// Token: 0x17002A28 RID: 10792
	// (get) Token: 0x0600FCAA RID: 64682 RVA: 0x00222AA9 File Offset: 0x00220CA9
	// (set) Token: 0x0600FCAB RID: 64683 RVA: 0x00222AB1 File Offset: 0x00220CB1
	public bool MatchingAbortAvailability
	{
		get
		{
			return this.Bool_9;
		}
		set
		{
			if (this.Bool_9 == value)
			{
				return;
			}
			this.Bool_9 = value;
			if (!this.Bool_9)
			{
				this.method_49();
			}
			AsyncWorker.RunInMainTread(new Action(this.method_52));
		}
	}

	// Token: 0x14000434 RID: 1076
	// (add) Token: 0x0600FCAC RID: 64684 RVA: 0x005FF5E0 File Offset: 0x005FD7E0
	// (remove) Token: 0x0600FCAD RID: 64685 RVA: 0x005FF618 File Offset: 0x005FD818
	public event Action OnReadyToStartRaid
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_17;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_17, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_17;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_17, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002A29 RID: 10793
	// (get) Token: 0x0600FCAE RID: 64686 RVA: 0x00222AE3 File Offset: 0x00220CE3
	public OnEventClass<bool> OnAbortAvailabilityChanged { get; } = new OnEventClass<bool>();

	// Token: 0x17002A2A RID: 10794
	// (get) Token: 0x0600FCAF RID: 64687 RVA: 0x00222AEB File Offset: 0x00220CEB
	public BindableStateClass<bool> IsProcessingReadyButtonPress { get; } = new BindableStateClass<bool>();

	// Token: 0x14000435 RID: 1077
	// (add) Token: 0x0600FCB0 RID: 64688 RVA: 0x005FF650 File Offset: 0x005FD850
	// (remove) Token: 0x0600FCB1 RID: 64689 RVA: 0x005FF688 File Offset: 0x005FD888
	public event Action<string, float?> OnMatchingProgressChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string, float?> action = this.action_18;
			Action<string, float?> action2;
			do
			{
				action2 = action;
				Action<string, float?> value2 = (Action<string, float?>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string, float?>>(ref this.action_18, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, float?> action = this.action_18;
			Action<string, float?> action2;
			do
			{
				action2 = action;
				Action<string, float?> value2 = (Action<string, float?>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string, float?>>(ref this.action_18, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000436 RID: 1078
	// (add) Token: 0x0600FCB2 RID: 64690 RVA: 0x005FF6C0 File Offset: 0x005FD8C0
	// (remove) Token: 0x0600FCB3 RID: 64691 RVA: 0x005FF6F8 File Offset: 0x005FD8F8
	public event Action OnInventoryErrorDuringMatching
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_19;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_19, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_19;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_19, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600FCB4 RID: 64692 RVA: 0x00222AF3 File Offset: 0x00220CF3
	public MatchmakerPlayerControllerClass(ISession session, RaidSettings raidSettings, SocialNetworkClass socialNetwork, bool notificationsEnabled) : base(session, raidSettings, socialNetwork, notificationsEnabled)
	{
		this.ISession = session;
	}

	// Token: 0x0600FCB5 RID: 64693 RVA: 0x00222B1D File Offset: 0x00220D1D
	public override GClass3834 ShowInviteInGroupWindow(GClass1413 groupInvite)
	{
		return this.ItemUiContext_0.ShowInviteInGroupWindow(groupInvite);
	}

	// Token: 0x0600FCB6 RID: 64694 RVA: 0x005FF730 File Offset: 0x005FD930
	public override GClass1410 CreateRaidPlayerInfo(Profile mainProfile, Profile profileOfPet)
	{
		InfoClass info = mainProfile.Info;
		return new GClass1410
		{
			Level = info.Level,
			PrestigeLevel = info.PrestigeLevel,
			MemberCategory = info.MemberCategory,
			SelectedMemberCategory = info.SelectedMemberCategory,
			Nickname = mainProfile.GetCorrectedNickname(),
			Side = info.Side,
			SavageLockTime = profileOfPet.Info.SavageLockTime,
			SavageNickname = profileOfPet.Info.Nickname,
			GameVersion = info.GameVersion,
			HasCoopExtension = info.HasCoopExtension
		};
	}

	// Token: 0x0600FCB7 RID: 64695 RVA: 0x005FF7CC File Offset: 0x005FD9CC
	public override void NotificationReceivedHandler(NotificationAbstractClass notification)
	{
		base.NotificationReceivedHandler(notification);
		GClass2525 gclass = notification as GClass2525;
		if (gclass != null)
		{
			this.method_50(gclass);
			return;
		}
		if (!(notification is GClass2524))
		{
			return;
		}
		if (!base.IsOwner)
		{
			Action action = this.action_17;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600FCB8 RID: 64696 RVA: 0x00222B2B File Offset: 0x00220D2B
	public override void ShowInviteInRaidWindow()
	{
		GClass3834 gclass3834_ = this.Gclass3834_0;
		if (gclass3834_ != null)
		{
			gclass3834_.Close();
		}
		base.method_18();
	}

	// Token: 0x0600FCB9 RID: 64697 RVA: 0x00222B44 File Offset: 0x00220D44
	public override ContextInteractionsClass GetContextInteractions(GroupPlayerDataClass player, bool canShowProfile, bool inLobby = false)
	{
		Profile profile = this.Ginterface225_0.Profile;
		return new ContextInteractionsClass((profile != null) ? profile.AccountId : null, player, this, inLobby, canShowProfile, new Action<ERaidPlayerButton, Action>(base.method_20));
	}

	// Token: 0x0600FCBA RID: 64698 RVA: 0x005FF818 File Offset: 0x005FDA18
	public bool GetCoopBlockReason(out ECoopBlock reason)
	{
		reason = ECoopBlock.NoBlock;
		if (this.ISession.SessionMode == ESessionMode.Pve)
		{
			reason = ECoopBlock.PveGameMode;
			return false;
		}
		if (!this.Gparam_1.SelectedLocation.EnableCoop)
		{
			reason = ECoopBlock.LocationUnavailable;
			return false;
		}
		if (!this.method_48())
		{
			reason = ECoopBlock.GameVersionUnavailable;
			return false;
		}
		if (!this.CoopAvailableForGroup)
		{
			reason = ECoopBlock.GroupPlayerWrongVersion;
			return false;
		}
		return true;
	}

	// Token: 0x0600FCBB RID: 64699 RVA: 0x005FF870 File Offset: 0x005FDA70
	public bool method_48()
	{
		BackendConfigSettingsClass.GClass1744 coopSettings = Singleton<BackendConfigSettingsClass>.Instance.CoopSettings;
		string gameVersion = this.CurrentPlayer.Info.GameVersion;
		return this.CurrentPlayer.Info.HasCoopExtension | coopSettings.AvailableVersions.Contains(gameVersion);
	}

	// Token: 0x0600FCBC RID: 64700 RVA: 0x005FF8B8 File Offset: 0x005FDAB8
	public override void OpenPlayerProfile(string accountId)
	{
		EItemViewType viewType = this.CurrentPlayer.IsReady ? EItemViewType.OtherPlayerProfileSimple : EItemViewType.OtherPlayerProfile;
		this.ItemUiContext_0.ShowPlayerProfileScreen(accountId, viewType).ContinueWith(new Action<Task<OtherPlayerProfileScreen.GClass3883>>(this.method_53)).HandleExceptions();
	}

	// Token: 0x0600FCBD RID: 64701 RVA: 0x00222B72 File Offset: 0x00220D72
	public void UpdateMatchingStatus(string status, float? progress = null)
	{
		this.CurrentMatchingStatus = new ValueTuple<string, float?>(status, progress);
	}

	// Token: 0x0600FCBE RID: 64702 RVA: 0x00222B81 File Offset: 0x00220D81
	public void InvokeInventoryErrorDuringMatching()
	{
		this.method_49();
		Action action = this.action_19;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600FCBF RID: 64703 RVA: 0x005FF8FC File Offset: 0x005FDAFC
	public void method_49()
	{
		CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
		GInterface494<EEftScreenType> currentScreenController = instance.CurrentScreenController;
		if (currentScreenController == null)
		{
			return;
		}
		if (currentScreenController.ScreenType == EEftScreenType.TimeHasCome)
		{
			return;
		}
		while (!instance.TryReturnToRootScreen().Result)
		{
			instance.CloseCurrentScreenForced();
		}
	}

	// Token: 0x0600FCC0 RID: 64704 RVA: 0x00222B99 File Offset: 0x00220D99
	public void SetProcessingReadyButtonPress(bool value)
	{
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.SetLoaderStatus(value);
		}
		this.IsProcessingReadyButtonPress.Value = value;
	}

	// Token: 0x0600FCC1 RID: 64705 RVA: 0x00222BB9 File Offset: 0x00220DB9
	public void method_50(GClass2525 notificationMatchRaidSettings)
	{
		base.method_3(notificationMatchRaidSettings.RaidSettings);
	}

	// Token: 0x0600FCC2 RID: 64706 RVA: 0x00222BC7 File Offset: 0x00220DC7
	[CompilerGenerated]
	public void method_51()
	{
		Action<string, float?> action = this.action_18;
		if (action == null)
		{
			return;
		}
		action(this.ValueTuple_0.Item1, this.ValueTuple_0.Item2);
	}

	// Token: 0x0600FCC3 RID: 64707 RVA: 0x00222BEF File Offset: 0x00220DEF
	[CompilerGenerated]
	public void method_52()
	{
		OnEventClass<bool> onAbortAvailabilityChanged = this.OnAbortAvailabilityChanged;
		if (onAbortAvailabilityChanged == null)
		{
			return;
		}
		onAbortAvailabilityChanged.Invoke(this.Bool_9);
	}

	// Token: 0x0600FCC4 RID: 64708 RVA: 0x005FF938 File Offset: 0x005FDB38
	[CompilerGenerated]
	public void method_53(Task<OtherPlayerProfileScreen.GClass3883> result)
	{
		MatchmakerPlayerControllerClass.Class3308 @class = new MatchmakerPlayerControllerClass.Class3308();
		@class.MatchmakerPlayerControllerClass = this;
		@class.screenController = result.Result;
		if (@class.screenController == null)
		{
			return;
		}
		@class.screenController.OnClose += @class.method_0;
	}

	// Token: 0x0400C1FE RID: 49662
	[NonSerialized]
	public ISession ISession;

	// Token: 0x0400C1FF RID: 49663
	[TupleElementNames(new string[]
	{
		"status",
		"progress"
	})]
	[NonSerialized]
	public ValueTuple<string, float?> ValueTuple_0;

	// Token: 0x0400C200 RID: 49664
	[NonSerialized]
	public bool Bool_9;

	// Token: 0x0400C201 RID: 49665
	[CompilerGenerated]
	private Action action_17;

	// Token: 0x0400C202 RID: 49666
	[CompilerGenerated]
	[NonSerialized]
	public OnEventClass<bool> Gclass1626_0;

	// Token: 0x0400C203 RID: 49667
	[CompilerGenerated]
	[NonSerialized]
	public BindableStateClass<bool> Gclass1643_2;

	// Token: 0x0400C204 RID: 49668
	[CompilerGenerated]
	private Action<string, float?> action_18;

	// Token: 0x0400C205 RID: 49669
	[CompilerGenerated]
	private Action action_19;

	// Token: 0x02003730 RID: 14128
	[CompilerGenerated]
	public class Class3308
	{
		// Token: 0x060153F2 RID: 87026 RVA: 0x0025EE6A File Offset: 0x0025D06A
		public void method_0(bool moveForward)
		{
			if (moveForward)
			{
				this.MatchmakerPlayerControllerClass.SetCurrentPlayerReadyStatus(false, null);
			}
			this.screenController.OnClose -= this.method_0;
		}

		// Token: 0x04011FA2 RID: 73634
		public OtherPlayerProfileScreen.GClass3883 screenController;

		// Token: 0x04011FA3 RID: 73635
		public MatchmakerPlayerControllerClass MatchmakerPlayerControllerClass;
	}
}
