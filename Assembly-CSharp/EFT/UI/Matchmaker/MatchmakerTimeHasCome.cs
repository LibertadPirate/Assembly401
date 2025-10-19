using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using EFT.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FFF RID: 8191
	public class MatchmakerTimeHasCome : EftScreen<MatchmakerTimeHasCome.TimeHasComeScreenClass, MatchmakerTimeHasCome>
	{
		// Token: 0x0600FDBA RID: 64954 RVA: 0x00223B34 File Offset: 0x00221D34
		public void Awake()
		{
			this._cancelButton.OnClick.AddListener(new UnityAction(this.method_9));
		}

		// Token: 0x0600FDBB RID: 64955 RVA: 0x00223B52 File Offset: 0x00221D52
		public override void Show(MatchmakerTimeHasCome.TimeHasComeScreenClass controller)
		{
			this.Show(controller.Session, controller.RaidSettings, controller.Matchmaker);
		}

		// Token: 0x0600FDBC RID: 64956 RVA: 0x00603448 File Offset: 0x00601648
		public void Show(ISession session, RaidSettings raidSettings, MatchmakerPlayerControllerClass matchmaker)
		{
			ESideType side = raidSettings.Side;
			LocationSettingsClass.Location selectedLocation = raidSettings.SelectedLocation;
			this.eraidMode_0 = raidSettings.RaidMode;
			this.raidSettings_0 = raidSettings;
			this.matchmakerPlayerControllerClass = matchmaker;
			this.ShowGameObject(true);
			this._partyInfoPanel.Show(this.matchmakerPlayerControllerClass.GroupPlayers, session.Profile, this.ScreenController.IsReconnecting);
			this.UI.AddDisposable<PartyInfoPanel>(this._partyInfoPanel);
			this._subCaption.text = session.SessionMode.LocalizedEnum(null);
			if (selectedLocation != null)
			{
				this._bannersPanel.Show(selectedLocation, side, session.Profile.EftStats, session).HandleExceptions();
			}
			this.UI.AddDisposable<MatchmakerBannersPanel>(this._bannersPanel);
			this.dateTime_0 = this.matchmakerPlayerControllerClass.MatchingStartTime;
			this._locationName.text = ((selectedLocation != null) ? selectedLocation.LocalizedName : "RANDOM".Localized(null));
			this.matchmakerPlayerControllerClass.OnMatchingProgressChanged += this.method_7;
			this.matchmakerPlayerControllerClass.OnInventoryErrorDuringMatching += this.method_3;
			this.UI.AddDisposable(new Action(this.method_10));
			ValueTuple<string, float?> currentMatchingStatus = this.matchmakerPlayerControllerClass.CurrentMatchingStatus;
			string item = currentMatchingStatus.Item1;
			float? item2 = currentMatchingStatus.Item2;
			string status = item ?? ("<b>" + "Deploying in progress".Localized(null) + "</b>");
			this.method_7(status, item2);
			this.bool_1 = this.matchmakerPlayerControllerClass.MatchingAbortAvailability;
			this.matchmakerPlayerControllerClass.OnAbortAvailabilityChanged.Bind(new Action<bool>(this.method_6), this.bool_1);
			this.method_5(null).HandleExceptions();
			this._partyInfoPanel.OnPlayerClick += this.method_4;
			this.UI.AddDisposable(new Action(this.method_11));
			this.UI.AddDisposable<AddViewListClass>(this.addViewListClass);
		}

		// Token: 0x0600FDBD RID: 64957 RVA: 0x00223B6C File Offset: 0x00221D6C
		public void method_3()
		{
			MatchmakerTimeHasCome.TimeHasComeScreenClass screenController = this.ScreenController;
			if (screenController == null)
			{
				return;
			}
			screenController.SwitchTaskBarButtonsAvailability(false);
		}

		// Token: 0x0600FDBE RID: 64958 RVA: 0x00603640 File Offset: 0x00601840
		public void method_4(GroupPlayerViewModelClass raidPlayer)
		{
			LastPlayerStateClass playerVisualRepresentation = raidPlayer.PlayerVisualRepresentation;
			if (playerVisualRepresentation == null)
			{
				Debug.LogError("Can't find player visual representation for " + raidPlayer.Info.Nickname);
				return;
			}
			this.method_5(playerVisualRepresentation).HandleExceptions();
		}

		// Token: 0x0600FDBF RID: 64959 RVA: 0x00603680 File Offset: 0x00601880
		public Task method_5(LastPlayerStateClass playerVisual = null)
		{
			MatchmakerTimeHasCome.Struct1219 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchmakerTimeHasCome_0 = this;
			@struct.playerVisual = playerVisual;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchmakerTimeHasCome.Struct1219>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FDC0 RID: 64960 RVA: 0x006036CC File Offset: 0x006018CC
		public void method_6(bool available)
		{
			this.bool_1 = available;
			if (this._cancelButton != null)
			{
				this._cancelButton.gameObject.SetActive(this.bool_1);
			}
			MatchmakerTimeHasCome.TimeHasComeScreenClass screenController = this.ScreenController;
			if (screenController != null)
			{
				screenController.SwitchTaskBarButtonsAvailability(available);
			}
			if (available)
			{
				this._partyInfoPanel.SetEquipmentViewClicksAvailable(true);
			}
		}

		// Token: 0x0600FDC1 RID: 64961 RVA: 0x00603728 File Offset: 0x00601928
		public void method_7(string status, float? progress = null)
		{
			this.string_0 = ((progress != null) ? string.Format("<b>{0} ({1}%)</b>", status.Localized(null), Mathf.RoundToInt(progress.Value * 100f)) : ("<b>" + status.Localized(null) + "</b>"));
			this.method_8();
		}

		// Token: 0x0600FDC2 RID: 64962 RVA: 0x0060378C File Offset: 0x0060198C
		public void method_8()
		{
			string text = this.string_0 + string.Format(" ({0:D2}:{1:D2})", (int)this.timeSpan_1.TotalMinutes, this.timeSpan_1.Seconds);
			this._deployingText.SetMonospaceText(text, true);
		}

		// Token: 0x0600FDC3 RID: 64963 RVA: 0x006037E0 File Offset: 0x006019E0
		public void Update()
		{
			DateTime now = EFTDateTimeClass.Now;
			this.timeSpan_1 = now - this.dateTime_0;
			if ((now - this.dateTime_1).TotalSeconds < 1.0)
			{
				return;
			}
			this.dateTime_1 = now;
			this.method_8();
			if ((this.timeSpan_1 - this.timeSpan_0).TotalSeconds >= 5.0 && this.matchmakerPlayerControllerClass.IsSearchingForGame)
			{
				if (this.eraidMode_0 == ERaidMode.Coop)
				{
					this.timeSpan_0 = this.timeSpan_1;
					this.string_0 = (this.ScreenController.LimitedServersAvailability ? ("<b>" + "CoopMode/HighServerLoadTimeHasCome".Localized(null) + "</b>") : ("<b>" + "Matching...".Localized(null) + "</b>"));
					return;
				}
			}
		}

		// Token: 0x0600FDC4 RID: 64964 RVA: 0x00223B7F File Offset: 0x00221D7F
		public void method_9()
		{
			this.matchmakerPlayerControllerClass.MatchingAbort();
		}

		// Token: 0x0600FDC5 RID: 64965 RVA: 0x00223B8C File Offset: 0x00221D8C
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FDC6 RID: 64966 RVA: 0x00223B94 File Offset: 0x00221D94
		public override void OnDestroy()
		{
			if (base.gameObject.activeSelf)
			{
				Debug.LogError("Error: Destroying MatchmakerTimeHasCome screen while it's still shown");
			}
			base.OnDestroy();
		}

		// Token: 0x0600FDC8 RID: 64968 RVA: 0x00223BC6 File Offset: 0x00221DC6
		[CompilerGenerated]
		public void method_10()
		{
			this.matchmakerPlayerControllerClass.OnMatchingProgressChanged -= this.method_7;
			this.matchmakerPlayerControllerClass.OnInventoryErrorDuringMatching -= this.method_3;
		}

		// Token: 0x0600FDC9 RID: 64969 RVA: 0x00223BF6 File Offset: 0x00221DF6
		[CompilerGenerated]
		public void method_11()
		{
			this._partyInfoPanel.OnPlayerClick -= this.method_4;
		}

		// Token: 0x0400C2E8 RID: 49896
		private const int int_0 = 5;

		// Token: 0x0400C2E9 RID: 49897
		private const float float_0 = 1f;

		// Token: 0x0400C2EA RID: 49898
		[SerializeField]
		private PlayerModelView _playerModelView;

		// Token: 0x0400C2EB RID: 49899
		[SerializeField]
		private XCoordRotation _rotator;

		// Token: 0x0400C2EC RID: 49900
		[SerializeField]
		private DragTrigger _dragTrigger;

		// Token: 0x0400C2ED RID: 49901
		[SerializeField]
		private TextMeshProUGUI _locationName;

		// Token: 0x0400C2EE RID: 49902
		[SerializeField]
		private MatchmakerBannersPanel _bannersPanel;

		// Token: 0x0400C2EF RID: 49903
		[SerializeField]
		private PartyInfoPanel _partyInfoPanel;

		// Token: 0x0400C2F0 RID: 49904
		[SerializeField]
		private TextMeshProUGUI _subCaption;

		// Token: 0x0400C2F1 RID: 49905
		[SerializeField]
		private TextMeshProUGUI _deployingText;

		// Token: 0x0400C2F2 RID: 49906
		[SerializeField]
		private DefaultUIButton _cancelButton;

		// Token: 0x0400C2F3 RID: 49907
		private DateTime dateTime_0;

		// Token: 0x0400C2F4 RID: 49908
		private string string_0;

		// Token: 0x0400C2F5 RID: 49909
		private bool bool_1;

		// Token: 0x0400C2F6 RID: 49910
		private readonly AddViewListClass addViewListClass = new AddViewListClass();

		// Token: 0x0400C2F7 RID: 49911
		private TimeSpan timeSpan_0;

		// Token: 0x0400C2F8 RID: 49912
		private ERaidMode eraidMode_0;

		// Token: 0x0400C2F9 RID: 49913
		private RaidSettings raidSettings_0;

		// Token: 0x0400C2FA RID: 49914
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0400C2FB RID: 49915
		private DateTime dateTime_1;

		// Token: 0x0400C2FC RID: 49916
		private TimeSpan timeSpan_1;

		// Token: 0x0400C2FD RID: 49917
		private string string_1;

		// Token: 0x02003754 RID: 14164
		public class GClass3925 : MatchmakerTimeHasCome.TimeHasComeScreenClass
		{
			// Token: 0x06015477 RID: 87159 RVA: 0x0025F4D7 File Offset: 0x0025D6D7
			public GClass3925(ISession session, RaidSettings raidSettings, MatchmakerPlayerControllerClass matchmaker) : base(session, raidSettings, matchmaker)
			{
			}

			// Token: 0x170034EB RID: 13547
			// (get) Token: 0x06015478 RID: 87160 RVA: 0x0025F4E2 File Offset: 0x0025D6E2
			public override bool IsReconnecting
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034EC RID: 13548
			// (get) Token: 0x06015479 RID: 87161 RVA: 0x0025F4E5 File Offset: 0x0025D6E5
			public override string TaskBarButtonCustomTooltip
			{
				get
				{
					return null;
				}
			}

			// Token: 0x0601547A RID: 87162 RVA: 0x0025F4E8 File Offset: 0x0025D6E8
			public override void SwitchTaskBarButtonsAvailability(bool interactable)
			{
			}
		}

		// Token: 0x02003755 RID: 14165
		public class TimeHasComeScreenClass : CurrentScreenSingletonClass.GClass3861<MatchmakerTimeHasCome.TimeHasComeScreenClass, MatchmakerTimeHasCome>
		{
			// Token: 0x0601547B RID: 87163 RVA: 0x0025F4EA File Offset: 0x0025D6EA
			public TimeHasComeScreenClass(ISession session, RaidSettings raidSettings, MatchmakerPlayerControllerClass matchmaker)
			{
				this.Session = session;
				this.RaidSettings = raidSettings;
				this.Matchmaker = matchmaker;
			}

			// Token: 0x170034ED RID: 13549
			// (get) Token: 0x0601547C RID: 87164 RVA: 0x0025F527 File Offset: 0x0025D727
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.TimeHasCome;
				}
			}

			// Token: 0x170034EE RID: 13550
			// (get) Token: 0x0601547D RID: 87165 RVA: 0x0025F52B File Offset: 0x0025D72B
			public virtual bool IsReconnecting
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170034EF RID: 13551
			// (get) Token: 0x0601547E RID: 87166 RVA: 0x0025F52E File Offset: 0x0025D72E
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170034F0 RID: 13552
			// (get) Token: 0x0601547F RID: 87167 RVA: 0x0025F531 File Offset: 0x0025D731
			public override string TaskBarButtonCustomTooltip
			{
				get
				{
					return "UnavailableDuringMatching";
				}
			}

			// Token: 0x170034F1 RID: 13553
			// (get) Token: 0x06015480 RID: 87168 RVA: 0x0025F538 File Offset: 0x0025D738
			public Dictionary<EMenuType, EStateSwitcher> Dictionary_0 { get; } = new Dictionary<EMenuType, EStateSwitcher>(GClass866<EMenuType>.EqualityComparer)
			{
				{
					EMenuType.Player,
					EStateSwitcher.Enabled
				},
				{
					EMenuType.Settings,
					EStateSwitcher.Enabled
				}
			};

			// Token: 0x170034F2 RID: 13554
			// (get) Token: 0x06015481 RID: 87169 RVA: 0x0025F540 File Offset: 0x0025D740
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170034F3 RID: 13555
			// (get) Token: 0x06015482 RID: 87170 RVA: 0x0025F543 File Offset: 0x0025D743
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034F4 RID: 13556
			// (get) Token: 0x06015483 RID: 87171 RVA: 0x0025F546 File Offset: 0x0025D746
			public bool LimitedServersAvailability
			{
				get
				{
					return this.RaidSettings.RaidMode == ERaidMode.Coop && this.Session.LimitedServersAvailability;
				}
			}

			// Token: 0x06015484 RID: 87172 RVA: 0x00710CC4 File Offset: 0x0070EEC4
			public virtual void SwitchTaskBarButtonsAvailability(bool interactable)
			{
				PreloaderUI instance = MonoBehaviourSingleton<PreloaderUI>.Instance;
				if (instance == null)
				{
					return;
				}
				if (interactable)
				{
					MonoBehaviourSingleton<PreloaderUI>.Instance.MenuTaskBar.SetCustomButtonsAvailability(this.Dictionary_0, null);
					return;
				}
				base.method_9(this.TaskBarButtonsAvailability, new Action<bool, string>(instance.MenuTaskBar.SetButtonsInteractable), this.TaskBarButtonCustomTooltip);
			}

			// Token: 0x04012037 RID: 73783
			[CompilerGenerated]
			[NonSerialized]
			public Dictionary<EMenuType, EStateSwitcher> Dictionary_0_1;

			// Token: 0x04012038 RID: 73784
			public readonly ISession Session;

			// Token: 0x04012039 RID: 73785
			public readonly RaidSettings RaidSettings;

			// Token: 0x0401203A RID: 73786
			public readonly MatchmakerPlayerControllerClass Matchmaker;
		}

		// Token: 0x02003756 RID: 14166
		[CompilerGenerated]
		public class Class3326
		{
			// Token: 0x06015486 RID: 87174 RVA: 0x00710D20 File Offset: 0x0070EF20
			public bool method_0()
			{
				return Singleton<PoolManagerClass>.Instance.IsPoolReady(PoolManagerClass.PoolsCategory.Raid) || (this.matchmakerTimeHasCome_0._playerModelView != null && this.matchmakerTimeHasCome_0._playerModelView.LoadingComplete) || this.matchmakerTimeHasCome_0.ScreenController.Closed;
			}

			// Token: 0x06015487 RID: 87175 RVA: 0x00710D74 File Offset: 0x0070EF74
			public void method_1()
			{
				if (this.matchmakerTimeHasCome_0._playerModelView == null)
				{
					return;
				}
				this.matchmakerTimeHasCome_0._rotator.Init(this.matchmakerTimeHasCome_0._playerModelView.ModelPlayerPoser.transform);
				this.matchmakerTimeHasCome_0._dragTrigger.onDrag += this.method_3;
				CompositeDisposableClass addViewListClass = this.matchmakerTimeHasCome_0.addViewListClass;
				Action destroy;
				if ((destroy = this.action_0) == null)
				{
					destroy = (this.action_0 = new Action(this.method_2));
				}
				addViewListClass.AddDisposable(destroy);
				this.matchmakerTimeHasCome_0.string_1 = this.playerVisual.Info.Nickname;
			}

			// Token: 0x06015488 RID: 87176 RVA: 0x0025F56B File Offset: 0x0025D76B
			public void method_2()
			{
				this.matchmakerTimeHasCome_0._dragTrigger.onDrag -= this.method_3;
			}

			// Token: 0x06015489 RID: 87177 RVA: 0x0025F589 File Offset: 0x0025D789
			public void method_3(PointerEventData pointerData)
			{
				this.matchmakerTimeHasCome_0._rotator.Rotate(pointerData.delta.x);
			}

			// Token: 0x0401203B RID: 73787
			public MatchmakerTimeHasCome matchmakerTimeHasCome_0;

			// Token: 0x0401203C RID: 73788
			public LastPlayerStateClass playerVisual;

			// Token: 0x0401203D RID: 73789
			public Action action_0;
		}
	}
}
