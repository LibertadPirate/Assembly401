using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.Communications;
using EFT.InputSystem;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FF3 RID: 8179
	public class MatchMakerAcceptScreen : MatchmakerEftScreen<MatchMakerAcceptScreen.GClass3914, MatchMakerAcceptScreen>
	{
		// Token: 0x17002A35 RID: 10805
		// (get) Token: 0x0600FD22 RID: 64802 RVA: 0x00223199 File Offset: 0x00221399
		public static int Int32_0
		{
			get
			{
				if (!Singleton<GClass1706>.Instantiated)
				{
					return 20;
				}
				return Math.Max(Singleton<GClass1706>.Instance.GroupStatusInterval, 20);
			}
		}

		// Token: 0x17002A36 RID: 10806
		// (get) Token: 0x0600FD23 RID: 64803 RVA: 0x002231B6 File Offset: 0x002213B6
		public static int Int32_1
		{
			get
			{
				if (!Singleton<GClass1706>.Instantiated)
				{
					return 7;
				}
				return Math.Max(Singleton<GClass1706>.Instance.GroupStatusButtonInterval, 7);
			}
		}

		// Token: 0x0600FD24 RID: 64804 RVA: 0x00600C50 File Offset: 0x005FEE50
		public void Awake()
		{
			this._acceptButton.OnClick.AddListener(new UnityAction(this.method_26));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_27));
			this._updateListButton.onClick.AddListener(new UnityAction(this.method_29));
			this._coopSettingsButton.onClick.AddListener(new UnityAction(this.method_12));
		}

		// Token: 0x0600FD25 RID: 64805 RVA: 0x002231D1 File Offset: 0x002213D1
		public override void Show(MatchMakerAcceptScreen.GClass3914 controller)
		{
			this.UI.Dispose();
			base.Show(controller);
			this.Show(controller.Session, controller.RaidSettings, controller.OfflineRaidSettings);
		}

		// Token: 0x0600FD26 RID: 64806 RVA: 0x002231FD File Offset: 0x002213FD
		public void ShowContextMenu(GroupPlayerViewModelClass player, Vector2 position)
		{
			if (this.eraidMode_0 == ERaidMode.Local)
			{
				return;
			}
			this._contextMenu.Show<ERaidPlayerButton>(position, this.MatchmakerPlayersController.GetContextInteractions(player, true, true), null, null);
		}

		// Token: 0x0600FD27 RID: 64807 RVA: 0x00600CD0 File Offset: 0x005FEED0
		public void Show(ISession session, RaidSettings raidSettings, RaidSettings offlineRaidSettings)
		{
			this.ShowGameObject(false);
			this.MatchmakerPlayersController.UpdateMaxGroupCount();
			this.eraidMode_0 = raidSettings.RaidMode;
			this.raidSettings_0 = raidSettings;
			this.raidSettings_1 = offlineRaidSettings;
			this.method_7();
			this._coopSettingsButton.gameObject.SetActive(this.eraidMode_0 == ERaidMode.Coop);
			this.iSession = session;
			Profile profile = this.iSession.Profile;
			this.profile_0 = (raidSettings.IsScav ? this.iSession.ProfileOfPet : profile);
			this.string_2 = profile.AccountId;
			if (!this.MatchmakerPlayersController.CurrentPlayer.IsReady)
			{
				this.method_8();
			}
			LocationSettingsClass.Location selectedLocation = raidSettings.SelectedLocation;
			this._locationName.text = selectedLocation.LocalizedName;
			this._conditions.Set(this.iSession, raidSettings, false);
			if (this.eraidMode_0 == ERaidMode.Local)
			{
				this._acceptButton.Interactable = true;
				this._playersRaidReadyPanel.Close();
				this._groupPreview.Close();
				this.method_13(false);
			}
			else
			{
				this.MatchmakerPlayersController.OnLookingForGroupStatusChanged += this.method_20;
				this.MatchmakerPlayersController.OnMatchingAvailabilityChanged += this.method_16;
				this.MatchmakerPlayersController.OnLimitedServersAvailability += this.method_13;
				this.MatchmakerPlayersController.OnPlayerContextRequest += this.ShowContextMenu;
				this.MatchmakerPlayersController.OnRaidReadyStatusChanged += this.method_10;
				this.MatchmakerPlayersController.OnPreTransferLeadership += this.method_11;
				this.method_16(this.MatchmakerPlayersController.MatchingStatus);
				this.method_13(this.MatchmakerPlayersController.LimitedServersAvailability);
				this.method_14(this.MatchmakerPlayersController.CurrentProfileMatchingStatus);
				this.UI.AddDisposable(new Action(this.method_30));
				this.UI.AddDisposable(this.MatchmakerPlayersController.GroupPlayers.ItemsChanged.Subscribe(new Action(this.method_7)));
				this.UI.BindEvent(this.MatchmakerPlayersController.GroupPlayers.ItemsChanged, new Action(this.method_31));
				this.UI.AddDisposable<MatchMakerGroupPreview>(this._groupPreview);
				this.UI.AddDisposable<PlayersRaidReadyPanel>(this._playersRaidReadyPanel);
				this._updateListButton.interactable = false;
				this.method_23().HandleExceptions();
				if (GClass3926<RaidSettings>.StartLookingForGroupByDefault)
				{
					this.MatchmakerPlayersController.StartLookingForGroup().HandleExceptions();
				}
			}
			MatchmakerPlayerControllerClass matchmakerPlayersController = this.MatchmakerPlayersController;
			GroupPlayerViewModelClass player = (matchmakerPlayersController != null) ? matchmakerPlayersController.CurrentPlayer : null;
			this.UI.AddDisposable<MatchMakerPlayerPreview>(this._playerModelView);
			this._playerModelView.Show(this.MatchmakerPlayersController, this.raidSettings_0, player, this.MatchmakerPlayersController.GetContextInteractions(player, false, true)).HandleExceptions();
			this._canvasGroup.blocksRaycasts = true;
			if (!this._questItemsButton)
			{
				return;
			}
			bool flag = this.method_5();
			this._questItemsButton.gameObject.SetActive(flag);
			this._questItemsButton.SetAvailability(flag, null);
			this.UI.AddDisposable(this._questItemsButton.OnClick.Subscribe(new Action(this.method_32)));
			this.UI.AddDisposable(new Action(this.method_33));
		}

		// Token: 0x0600FD28 RID: 64808 RVA: 0x00223225 File Offset: 0x00221425
		public bool method_5()
		{
			return this.raidSettings_0.IsPmc && this.raidSettings_0.RaidMode != ERaidMode.Local && ItemUiContext.Instance.CanShowUnloadItemsWindow();
		}

		// Token: 0x0600FD29 RID: 64809 RVA: 0x00601024 File Offset: 0x005FF224
		public Task method_6()
		{
			MatchMakerAcceptScreen.Struct1212 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchMakerAcceptScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchMakerAcceptScreen.Struct1212>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD2A RID: 64810 RVA: 0x00601068 File Offset: 0x005FF268
		public void method_7()
		{
			if (this.raidSettings_0.IsScav)
			{
				return;
			}
			if ((this.raidSettings_0.SelectedLocation != null && this.raidSettings_0.SelectedLocation.Id != "Sandbox" && this.raidSettings_0.SelectedLocation.Id != "Sandbox_high") || this.MatchmakerPlayersController.GroupPlayers.Count <= 0)
			{
				return;
			}
			int num = this.MatchmakerPlayersController.GroupPlayers.Min(new Func<GroupPlayerViewModelClass, int>(MatchMakerAcceptScreen.Class3318.class3318_0.method_0));
			int num2 = this.MatchmakerPlayersController.GroupPlayers.Max(new Func<GroupPlayerViewModelClass, int>(MatchMakerAcceptScreen.Class3318.class3318_0.method_1));
			LocationSettingsClass.Location location = this.ScreenController.Session.LocationSettings.locations.Values.FirstOrDefault(new Func<LocationSettingsClass.Location, bool>(MatchMakerAcceptScreen.Class3318.class3318_0.method_2));
			LocationSettingsClass.Location location2 = this.ScreenController.Session.LocationSettings.locations.Values.FirstOrDefault(new Func<LocationSettingsClass.Location, bool>(MatchMakerAcceptScreen.Class3318.class3318_0.method_3));
			if (location != null && location2 != null)
			{
				if (this.raidSettings_0.SelectedLocation == location && num <= location.RequiredPlayerLevelMax && num2 > location.RequiredPlayerLevelMax)
				{
					this.raidSettings_0.SelectedLocation = location2;
				}
				else if (this.raidSettings_0.SelectedLocation == location2 && num2 <= location.RequiredPlayerLevelMax)
				{
					this.raidSettings_0.SelectedLocation = location;
				}
				this._locationName.text = this.raidSettings_0.SelectedLocation.LocalizedName;
				if (this.raidSettings_0.SelectedLocation.Id == "Sandbox_high" && this.MatchmakerPlayersController.GroupPlayers.Count > 1 && num <= location.RequiredPlayerLevelMax && num2 > location.RequiredPlayerLevelMax)
				{
					NotificationManagerClass.DisplayMessageNotification("Notification/HighLevelQueue".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
				}
				return;
			}
		}

		// Token: 0x0600FD2B RID: 64811 RVA: 0x00601290 File Offset: 0x005FF490
		public Task method_8()
		{
			MatchMakerAcceptScreen.Struct1214 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchMakerAcceptScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchMakerAcceptScreen.Struct1214>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD2C RID: 64812 RVA: 0x00223250 File Offset: 0x00221450
		public override void InviteAcceptedHandler()
		{
			if (this.MatchmakerPlayersController.LeaderRaidReadyStatus && !this.raidSettings_0.Local)
			{
				return;
			}
			this.method_9();
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FD2D RID: 64813 RVA: 0x0022327E File Offset: 0x0022147E
		public override void MatchingTypeUpdateHandler(EMatchingType matchingType)
		{
			this.method_14(matchingType);
		}

		// Token: 0x0600FD2E RID: 64814 RVA: 0x006012D4 File Offset: 0x005FF4D4
		public void method_9()
		{
			GInterface495<EEftScreenType> previousScreen = ((GInterface495<EEftScreenType>)this.ScreenController).PreviousScreen;
			while (!previousScreen.Root)
			{
				if (previousScreen.ScreenType == EEftScreenType.Insurance)
				{
					previousScreen.Disabled = true;
				}
				previousScreen = previousScreen.PreviousScreen;
			}
		}

		// Token: 0x0600FD2F RID: 64815 RVA: 0x00223287 File Offset: 0x00221487
		public void method_10(GroupPlayerViewModelClass player, bool status)
		{
			if (!(player.AccountId == this.string_2) && !this.MatchmakerPlayersController.LeaderRaidReadyStatus)
			{
				this.method_9();
				this.ScreenController.CloseScreen();
				return;
			}
		}

		// Token: 0x0600FD30 RID: 64816 RVA: 0x002232BB File Offset: 0x002214BB
		public void method_11()
		{
			this._acceptButton.Interactable = false;
		}

		// Token: 0x0600FD31 RID: 64817 RVA: 0x002232C9 File Offset: 0x002214C9
		public void method_12()
		{
			if (this._coopSettingsWindow.gameObject.activeSelf)
			{
				this._coopSettingsWindow.Close();
			}
			this._coopSettingsWindow.Show(this.raidSettings_0);
		}

		// Token: 0x0600FD32 RID: 64818 RVA: 0x002232F9 File Offset: 0x002214F9
		public void method_13(bool maxPveExceeded)
		{
			if (this.eraidMode_0 != ERaidMode.Coop)
			{
				this._coopHighLoadPanel.SetActive(false);
				return;
			}
			this._coopHighLoadPanel.SetActive(maxPveExceeded);
		}

		// Token: 0x0600FD33 RID: 64819 RVA: 0x00601310 File Offset: 0x005FF510
		public void method_14(EMatchingType matchingType)
		{
			if (matchingType == EMatchingType.GroupPlayer && !this.MatchmakerPlayersController.LeaderRaidReadyStatus)
			{
				this.method_9();
				this.ScreenController.CloseScreen();
				return;
			}
			this._updateListButton.gameObject.SetActive(matchingType != EMatchingType.GroupPlayer);
			switch (matchingType)
			{
			case EMatchingType.Single:
				this.bool_2 = true;
				this._groupPreview.Close();
				this.method_21(this.MatchmakerPlayersController.IsLookingForGroup, false);
				this.MatchmakerPlayersController.SetCurrentPlayerReadyStatus(true, null);
				break;
			case EMatchingType.GroupPlayer:
				this.method_17().HandleExceptions();
				this._groupPreview.Show(this.string_2, this.MatchmakerPlayersController, this.raidSettings_0, new Func<GroupPlayerViewModelClass, bool, bool, ContextInteractionsClass>(this.MatchmakerPlayersController.GetContextInteractions));
				this._playersRaidReadyPanel.Show(this.string_2, this.iSession.SocialNetwork.FriendsList, this.MatchmakerPlayersController, false);
				this._updateListButton.interactable = false;
				break;
			case EMatchingType.GroupLeader:
				this.method_17().HandleExceptions();
				this._groupPreview.Show(this.string_2, this.MatchmakerPlayersController, this.raidSettings_0, new Func<GroupPlayerViewModelClass, bool, bool, ContextInteractionsClass>(this.MatchmakerPlayersController.GetContextInteractions));
				this._playersRaidReadyPanel.Show(this.string_2, this.iSession.SocialNetwork.FriendsList, this.MatchmakerPlayersController, true);
				break;
			default:
				throw new ArgumentOutOfRangeException("matchingType", matchingType, null);
			}
			this.method_15();
		}

		// Token: 0x0600FD34 RID: 64820 RVA: 0x0022331D File Offset: 0x0022151D
		public void method_15()
		{
			if (this.eraidMode_0 == ERaidMode.Coop && this.raidSettings_0.PlayersSpawnPlace != EPlayersSpawnPlace.SamePlace)
			{
				this._groupPreview.Close();
			}
		}

		// Token: 0x0600FD35 RID: 64821 RVA: 0x00223340 File Offset: 0x00221540
		public void method_16(EMatchingStatus matchingStatus)
		{
			this._acceptButton.SetDisabledTooltip(matchingStatus.LocalizedEnum(null), false);
			this._acceptButton.Interactable = (matchingStatus == EMatchingStatus.Ready);
		}

		// Token: 0x0600FD36 RID: 64822 RVA: 0x0060148C File Offset: 0x005FF68C
		public Task method_17()
		{
			MatchMakerAcceptScreen.Struct1213 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchMakerAcceptScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchMakerAcceptScreen.Struct1213>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD37 RID: 64823 RVA: 0x006014D0 File Offset: 0x005FF6D0
		public Task method_18()
		{
			MatchMakerAcceptScreen.Struct1211 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchMakerAcceptScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchMakerAcceptScreen.Struct1211>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD38 RID: 64824 RVA: 0x00223364 File Offset: 0x00221564
		public Task method_19()
		{
			this.method_18().HandleExceptions();
			return this.MatchmakerPlayersController.UpdateStatus();
		}

		// Token: 0x0600FD39 RID: 64825 RVA: 0x0022337C File Offset: 0x0022157C
		public void method_20(bool isLooking)
		{
			this.method_21(isLooking, true);
		}

		// Token: 0x0600FD3A RID: 64826 RVA: 0x00601514 File Offset: 0x005FF714
		public void method_21(bool isLooking, bool notify)
		{
			if (!this.MatchmakerPlayersController.Disposed && notify)
			{
				NotificationManagerClass.DisplayMessageNotification((isLooking ? "Looking for group..." : "Stop looking for group").Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
			}
			if (isLooking)
			{
				this.method_17().HandleExceptions();
				this._playersRaidReadyPanel.Show(this.string_2, this.iSession.SocialNetwork.FriendsList, this.MatchmakerPlayersController, true);
				return;
			}
			this.bool_2 = true;
			if (this.MatchmakerPlayersController.CurrentProfileMatchingStatus == EMatchingType.Single)
			{
				this._playersRaidReadyPanel.Close();
			}
		}

		// Token: 0x0600FD3B RID: 64827 RVA: 0x006015B0 File Offset: 0x005FF7B0
		public Task method_22()
		{
			MatchMakerAcceptScreen.Struct1210 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchMakerAcceptScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchMakerAcceptScreen.Struct1210>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD3C RID: 64828 RVA: 0x006015F4 File Offset: 0x005FF7F4
		public Task method_23()
		{
			MatchMakerAcceptScreen.Struct1216 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchMakerAcceptScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchMakerAcceptScreen.Struct1216>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD3D RID: 64829 RVA: 0x00223386 File Offset: 0x00221586
		public void method_24()
		{
			this.ScreenController.NavigateToRoot();
		}

		// Token: 0x0600FD3E RID: 64830 RVA: 0x00601638 File Offset: 0x005FF838
		public Task method_25(Action callback = null)
		{
			MatchMakerAcceptScreen.Struct1215 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchMakerAcceptScreen_0 = this;
			@struct.callback = callback;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchMakerAcceptScreen.Struct1215>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FD3F RID: 64831 RVA: 0x00601684 File Offset: 0x005FF884
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			if (this._coopSettingsWindow.gameObject.activeSelf)
			{
				this._coopSettingsWindow.Close();
				return InputNode.ETranslateResult.Block;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
			this.method_25(new Action(this.ScreenController.CloseScreen)).HandleExceptions();
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600FD40 RID: 64832 RVA: 0x00223393 File Offset: 0x00221593
		public override void Close()
		{
			this._coopSettingsWindow.Close();
			base.Close();
		}

		// Token: 0x0600FD42 RID: 64834 RVA: 0x002233AE File Offset: 0x002215AE
		[CompilerGenerated]
		public void method_26()
		{
			this.method_22().HandleExceptions();
		}

		// Token: 0x0600FD43 RID: 64835 RVA: 0x002233BB File Offset: 0x002215BB
		[CompilerGenerated]
		public void method_27()
		{
			this.method_25(new Action(this.method_28)).HandleExceptions();
		}

		// Token: 0x0600FD44 RID: 64836 RVA: 0x002233D4 File Offset: 0x002215D4
		[CompilerGenerated]
		public void method_28()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FD45 RID: 64837 RVA: 0x002233E1 File Offset: 0x002215E1
		[CompilerGenerated]
		public void method_29()
		{
			this.bool_1 = true;
			this.method_18().HandleExceptions();
		}

		// Token: 0x0600FD46 RID: 64838 RVA: 0x006016EC File Offset: 0x005FF8EC
		[CompilerGenerated]
		public void method_30()
		{
			this.MatchmakerPlayersController.OnLookingForGroupStatusChanged -= this.method_20;
			this.MatchmakerPlayersController.OnMatchingAvailabilityChanged -= this.method_16;
			this.MatchmakerPlayersController.OnLimitedServersAvailability -= this.method_13;
			this.MatchmakerPlayersController.OnPlayerContextRequest -= this.ShowContextMenu;
			this.MatchmakerPlayersController.OnRaidReadyStatusChanged -= this.method_10;
			this.MatchmakerPlayersController.OnPreTransferLeadership -= this.method_11;
		}

		// Token: 0x0600FD47 RID: 64839 RVA: 0x00601784 File Offset: 0x005FF984
		[CompilerGenerated]
		public void method_31()
		{
			this._groupMembersCountLabel.text = string.Format("{0}<color=#C7C5B4FF>/{1}</color>", this.MatchmakerPlayersController.GroupPlayers.Count, this.MatchmakerPlayersController.MaxGroupCount.Value);
		}

		// Token: 0x0600FD48 RID: 64840 RVA: 0x002233F5 File Offset: 0x002215F5
		[CompilerGenerated]
		public void method_32()
		{
			this.method_6().HandleExceptions();
		}

		// Token: 0x0600FD49 RID: 64841 RVA: 0x00223402 File Offset: 0x00221602
		[CompilerGenerated]
		public void method_33()
		{
			GClass3834 gclass = this.gclass3834_0;
			if (gclass == null)
			{
				return;
			}
			gclass.Close();
		}

		// Token: 0x0400C254 RID: 49748
		private const string string_0 = "Looking for group...";

		// Token: 0x0400C255 RID: 49749
		private const string string_1 = "Stop looking for group";

		// Token: 0x0400C256 RID: 49750
		[SerializeField]
		private PlayersRaidReadyPanel _playersRaidReadyPanel;

		// Token: 0x0400C257 RID: 49751
		[SerializeField]
		private DefaultUIButton _acceptButton;

		// Token: 0x0400C258 RID: 49752
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400C259 RID: 49753
		[SerializeField]
		private TextMeshProUGUI _locationName;

		// Token: 0x0400C25A RID: 49754
		[SerializeField]
		private TextMeshProUGUI _groupMembersCountLabel;

		// Token: 0x0400C25B RID: 49755
		[SerializeField]
		private GameObject _coopHighLoadPanel;

		// Token: 0x0400C25C RID: 49756
		[SerializeField]
		private Button _updateListButton;

		// Token: 0x0400C25D RID: 49757
		[SerializeField]
		private Button _coopSettingsButton;

		// Token: 0x0400C25E RID: 49758
		[SerializeField]
		private MatchMakerPlayerPreview _playerModelView;

		// Token: 0x0400C25F RID: 49759
		[SerializeField]
		private MatchMakerGroupPreview _groupPreview;

		// Token: 0x0400C260 RID: 49760
		[SerializeField]
		private LocationConditionsPanel _conditions;

		// Token: 0x0400C261 RID: 49761
		[SerializeField]
		private SimpleContextMenu _contextMenu;

		// Token: 0x0400C262 RID: 49762
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C263 RID: 49763
		[SerializeField]
		private CoopSettingsWindow _coopSettingsWindow;

		// Token: 0x0400C264 RID: 49764
		[SerializeField]
		private DefaultUiButtonNewStyle _questItemsButton;

		// Token: 0x0400C265 RID: 49765
		private ISession iSession;

		// Token: 0x0400C266 RID: 49766
		private Profile profile_0;

		// Token: 0x0400C267 RID: 49767
		private ERaidMode eraidMode_0;

		// Token: 0x0400C268 RID: 49768
		private bool bool_1;

		// Token: 0x0400C269 RID: 49769
		private bool bool_2;

		// Token: 0x0400C26A RID: 49770
		private RaidSettings raidSettings_0;

		// Token: 0x0400C26B RID: 49771
		private RaidSettings raidSettings_1;

		// Token: 0x0400C26C RID: 49772
		private string string_2;

		// Token: 0x0400C26D RID: 49773
		private GClass3834 gclass3834_0;

		// Token: 0x0200373C RID: 14140
		public class GClass3914 : GClass3912<MatchMakerAcceptScreen.GClass3914, MatchMakerAcceptScreen>
		{
			// Token: 0x170034DA RID: 13530
			// (get) Token: 0x06015416 RID: 87062 RVA: 0x0025F029 File Offset: 0x0025D229
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.MatchMakerAccept;
				}
			}

			// Token: 0x140004B2 RID: 1202
			// (add) Token: 0x06015417 RID: 87063 RVA: 0x0070FA44 File Offset: 0x0070DC44
			// (remove) Token: 0x06015418 RID: 87064 RVA: 0x0070FA7C File Offset: 0x0070DC7C
			public event Action OnReadyToStartRaid
			{
				[CompilerGenerated]
				add
				{
					Action action = this.action_4;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action action = this.action_4;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x170034DB RID: 13531
			// (get) Token: 0x06015419 RID: 87065 RVA: 0x0025F02D File Offset: 0x0025D22D
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034DC RID: 13532
			// (get) Token: 0x0601541A RID: 87066 RVA: 0x0025F030 File Offset: 0x0025D230
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170034DD RID: 13533
			// (get) Token: 0x0601541B RID: 87067 RVA: 0x0025F033 File Offset: 0x0025D233
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170034DE RID: 13534
			// (get) Token: 0x0601541C RID: 87068 RVA: 0x0025F036 File Offset: 0x0025D236
			public override EStateSwitcher ShowEnvironment
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170034DF RID: 13535
			// (get) Token: 0x0601541D RID: 87069 RVA: 0x0025F039 File Offset: 0x0025D239
			public override EStateSwitcher ShowEnvironmentCamera
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x0601541E RID: 87070 RVA: 0x0025F03C File Offset: 0x0025D23C
			public GClass3914(ISession session, ref RaidSettings raidSettings, ref RaidSettings offlineRaidSettings, MatchmakerPlayerControllerClass matchmakerPlayersController) : base(matchmakerPlayersController, session.SessionMode)
			{
				this.Session = session;
				this.RaidSettings = raidSettings;
				this.OfflineRaidSettings = offlineRaidSettings;
			}

			// Token: 0x0601541F RID: 87071 RVA: 0x0025F063 File Offset: 0x0025D263
			public new void ShowNextScreen()
			{
				Action action = this.action_4;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06015420 RID: 87072 RVA: 0x0070FAB4 File Offset: 0x0070DCB4
			public void NavigateToRoot()
			{
				MatchMakerAcceptScreen.GClass3914.Class3317 @class = new MatchMakerAcceptScreen.GClass3914.Class3317();
				if (!(this.Gparam_0 == null) && !base.Closed)
				{
					@class.previousScreen = base.GInterface495_1;
					while (@class.previousScreen.ScreenType != EEftScreenType.SelectRaidSide && !@class.previousScreen.Root)
					{
						@class.previousScreen = @class.previousScreen.PreviousScreen;
					}
					this.Gparam_0.method_25(new Action(@class.method_0)).HandleExceptions();
					return;
				}
			}

			// Token: 0x06015421 RID: 87073 RVA: 0x0070FB38 File Offset: 0x0070DD38
			public override void CloseAction(bool moveForward)
			{
				if (!moveForward)
				{
					this.MatchmakerPlayersController.SetCurrentPlayerReadyStatus(false, null);
					this.MatchmakerPlayersController.StopLookingForGroup().HandleExceptions();
				}
				if (this.MatchmakerPlayersController.GroupPlayers.Count == 1)
				{
					this.MatchmakerPlayersController.ExitFromMatchMaker().HandleExceptions();
				}
				this.MatchmakerPlayersController.ResetMaxGroupCount();
				base.CloseAction(moveForward);
			}

			// Token: 0x04011FC3 RID: 73667
			[CompilerGenerated]
			private Action action_4;

			// Token: 0x04011FC4 RID: 73668
			public readonly ISession Session;

			// Token: 0x04011FC5 RID: 73669
			public readonly RaidSettings RaidSettings;

			// Token: 0x04011FC6 RID: 73670
			public readonly RaidSettings OfflineRaidSettings;

			// Token: 0x02003AEC RID: 15084
			[CompilerGenerated]
			public class Class3317
			{
				// Token: 0x06016222 RID: 90658 RVA: 0x00269EA4 File Offset: 0x002680A4
				public void method_0()
				{
					this.previousScreen.RestoreScreen();
					MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("Timeout".Localized(null), "You were disconnected for inactivity".Localized(null), null);
				}

				// Token: 0x04012D00 RID: 77056
				public GInterface495<EEftScreenType> previousScreen;
			}
		}

		// Token: 0x0200373D RID: 14141
		[CompilerGenerated]
		[Serializable]
		public class Class3318
		{
			// Token: 0x06015424 RID: 87076 RVA: 0x0025F089 File Offset: 0x0025D289
			public int method_0(GroupPlayerViewModelClass p)
			{
				return p.Info.Level;
			}

			// Token: 0x06015425 RID: 87077 RVA: 0x0025F096 File Offset: 0x0025D296
			public int method_1(GroupPlayerViewModelClass p)
			{
				return p.Info.Level;
			}

			// Token: 0x06015426 RID: 87078 RVA: 0x0025F0A3 File Offset: 0x0025D2A3
			public bool method_2(LocationSettingsClass.Location x)
			{
				return x.Id == "Sandbox";
			}

			// Token: 0x06015427 RID: 87079 RVA: 0x0025F0B5 File Offset: 0x0025D2B5
			public bool method_3(LocationSettingsClass.Location x)
			{
				return x.Id == "Sandbox_high";
			}

			// Token: 0x04011FC7 RID: 73671
			public static readonly MatchMakerAcceptScreen.Class3318 class3318_0 = new MatchMakerAcceptScreen.Class3318();

			// Token: 0x04011FC8 RID: 73672
			public static Func<GroupPlayerViewModelClass, int> func_0;

			// Token: 0x04011FC9 RID: 73673
			public static Func<GroupPlayerViewModelClass, int> func_1;

			// Token: 0x04011FCA RID: 73674
			public static Func<LocationSettingsClass.Location, bool> func_2;

			// Token: 0x04011FCB RID: 73675
			public static Func<LocationSettingsClass.Location, bool> func_3;
		}

		// Token: 0x0200373E RID: 14142
		[CompilerGenerated]
		public class Class3319
		{
			// Token: 0x06015429 RID: 87081 RVA: 0x0025F0CF File Offset: 0x0025D2CF
			public bool method_0()
			{
				return this.matchMakerAcceptScreen_0.bool_1 || this.screenController.Closed;
			}

			// Token: 0x04011FCC RID: 73676
			public MatchMakerAcceptScreen matchMakerAcceptScreen_0;

			// Token: 0x04011FCD RID: 73677
			public MatchMakerAcceptScreen.GClass3914 screenController;

			// Token: 0x04011FCE RID: 73678
			public Func<bool> func_0;
		}

		// Token: 0x0200373F RID: 14143
		[CompilerGenerated]
		public class Class3320
		{
			// Token: 0x0601542B RID: 87083 RVA: 0x0025F0F3 File Offset: 0x0025D2F3
			public void method_0()
			{
				this.tween.Kill(false);
			}

			// Token: 0x04011FCF RID: 73679
			public TweenerCore<Quaternion, Vector3, QuaternionOptions> tween;
		}

		// Token: 0x02003740 RID: 14144
		[CompilerGenerated]
		public class Class3321
		{
			// Token: 0x0601542D RID: 87085 RVA: 0x0025F109 File Offset: 0x0025D309
			public bool method_0()
			{
				return this.screenController.Closed;
			}

			// Token: 0x04011FD0 RID: 73680
			public MatchMakerAcceptScreen.GClass3914 screenController;
		}
	}
}
