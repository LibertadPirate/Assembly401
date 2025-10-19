using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FFB RID: 8187
	public class MatchmakerOfflineRaidScreen : MatchmakerEftScreen<MatchmakerOfflineRaidScreen.CreateRaidSettingsForProfileClass, MatchmakerOfflineRaidScreen>
	{
		// Token: 0x0600FD75 RID: 64885 RVA: 0x00601F98 File Offset: 0x00600198
		public void Awake()
		{
			this._offlineModeToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_9));
			this._nextButtonSpawner.OnClick.AddListener(new UnityAction(this.method_5));
			this._backButtonSpawner.OnClick.AddListener(new UnityAction(this.method_7));
			this._readyButton.OnClick.AddListener(new UnityAction(this.method_6));
			this._changeSettingsButton.OnClick.AddListener(new UnityAction(this.method_8));
		}

		// Token: 0x0600FD76 RID: 64886 RVA: 0x002236FA File Offset: 0x002218FA
		public override void Show(MatchmakerOfflineRaidScreen.CreateRaidSettingsForProfileClass controller)
		{
			base.Show(controller);
			this.Show(controller.ProfileInfo, controller.RaidSettings, controller.OfflineRaidSettings);
		}

		// Token: 0x0600FD77 RID: 64887 RVA: 0x00602034 File Offset: 0x00600234
		public void Show(InfoClass profileInfo, RaidSettings raidSettings, RaidSettings offlineRaidSettings)
		{
			this.infoClass = profileInfo;
			this.raidSettings_0 = raidSettings;
			this.raidSettings_1 = offlineRaidSettings;
			this.ShowGameObject(false);
			this.infoClass.OnBanChanged += this.method_13;
			this.method_13(EBanType.Online);
			this.UI.BindEvent(this.MatchmakerPlayersController.GroupPlayers.ItemsChanged, new Action(this.method_10));
			this.UI.SubscribeEvent(this._raidSettingsWindow.OnRaidSettingsChanged, new UnityAction(this.method_11));
			this.method_11();
			this.UI.AddDisposable(new Action(this.method_14));
			this.UI.AddDisposable(new Action(this._raidSettingsWindow.Close));
		}

		// Token: 0x0600FD78 RID: 64888 RVA: 0x0022371B File Offset: 0x0022191B
		public void method_5()
		{
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FD79 RID: 64889 RVA: 0x00223728 File Offset: 0x00221928
		public void method_6()
		{
			this.raidSettings_0.RaidMode = this.raidSettings_1.RaidMode;
			this.ScreenController.method_11();
		}

		// Token: 0x0600FD7A RID: 64890 RVA: 0x0022374B File Offset: 0x0022194B
		public void method_7()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FD7B RID: 64891 RVA: 0x00223758 File Offset: 0x00221958
		public void method_8()
		{
			this._raidSettingsWindow.Show(this.raidSettings_1, this.infoClass, this.MatchmakerPlayersController);
		}

		// Token: 0x0600FD7C RID: 64892 RVA: 0x00602100 File Offset: 0x00600300
		public void method_9(bool isToggleOn)
		{
			bool flag = this.raidSettings_1.RaidMode == ERaidMode.Coop;
			this.raidSettings_1.RaidMode = ((this.MatchmakerPlayersController.GroupPlayers.Count != 1 || flag) ? (isToggleOn ? ERaidMode.Coop : ERaidMode.Online) : (isToggleOn ? ERaidMode.Local : ERaidMode.Online));
			this.method_12(isToggleOn);
		}

		// Token: 0x0600FD7D RID: 64893 RVA: 0x00602154 File Offset: 0x00600354
		public void method_10()
		{
			if (this.MatchmakerPlayersController.GroupPlayers.Count == 1)
			{
				this._onlineBlocker.RemoveBlock();
				this.method_9(this._offlineModeToggle.isOn);
				return;
			}
			ECoopBlock ecoopBlock;
			bool coopBlockReason = this.MatchmakerPlayersController.GetCoopBlockReason(out ecoopBlock);
			string reasonKey = (ecoopBlock == ECoopBlock.NoBlock) ? string.Empty : ecoopBlock.LocalizedEnum(null);
			if (!coopBlockReason)
			{
				this._offlineModeToggle.UpdateValue(false, true, null, null);
			}
			this.method_9(this._offlineModeToggle.isOn);
			this.method_12(coopBlockReason);
			this._onlineBlocker.SetBlock(!coopBlockReason, reasonKey);
		}

		// Token: 0x0600FD7E RID: 64894 RVA: 0x00223777 File Offset: 0x00221977
		public void method_11()
		{
			this._raidSettingsSummaryView.Show(this.raidSettings_1);
			this._readyButton.gameObject.SetActive(this.raidSettings_1.RaidMode != ERaidMode.Coop);
		}

		// Token: 0x0600FD7F RID: 64895 RVA: 0x002237AB File Offset: 0x002219AB
		public void method_12(bool value)
		{
			this._changeSettingsButton.Interactable = value;
			if (!value && this._raidSettingsWindow.IsActive)
			{
				this._raidSettingsWindow.Close();
			}
			this.method_11();
		}

		// Token: 0x0600FD80 RID: 64896 RVA: 0x006021FC File Offset: 0x006003FC
		public void method_13(EBanType banType = EBanType.Online)
		{
			if (banType != EBanType.Online)
			{
				return;
			}
			this.vOIPBanDataClass = this.infoClass.GetBan(EBanType.Online);
			if (this.vOIPBanDataClass == null)
			{
				return;
			}
			this._offlineModeToggle.UpdateValue(true, true, null, null);
			this.method_12(true);
			this._onlineBlocker.StartBlock("Exhibition/BlockedMessage");
		}

		// Token: 0x0600FD81 RID: 64897 RVA: 0x00602260 File Offset: 0x00600460
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			if (this._raidSettingsWindow.IsActive)
			{
				this._raidSettingsWindow.Close();
				return InputNode.ETranslateResult.BlockAll;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
			this.ScreenController.CloseScreen();
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600FD82 RID: 64898 RVA: 0x002237DA File Offset: 0x002219DA
		public override void Close()
		{
			this.raidSettings_0.RaidMode = this.raidSettings_1.RaidMode;
			base.Close();
		}

		// Token: 0x0600FD84 RID: 64900 RVA: 0x00223800 File Offset: 0x00221A00
		[CompilerGenerated]
		public void method_14()
		{
			this.infoClass.OnBanChanged -= this.method_13;
		}

		// Token: 0x0400C2A5 RID: 49829
		[SerializeField]
		private UpdatableToggle _offlineModeToggle;

		// Token: 0x0400C2A6 RID: 49830
		[SerializeField]
		private UiElementBlocker _onlineBlocker;

		// Token: 0x0400C2A7 RID: 49831
		[SerializeField]
		private RaidSettingsWindow _raidSettingsWindow;

		// Token: 0x0400C2A8 RID: 49832
		[SerializeField]
		private MatchmakerRaidSettingsSummaryView _raidSettingsSummaryView;

		// Token: 0x0400C2A9 RID: 49833
		[SerializeField]
		private DefaultUIButton _changeSettingsButton;

		// Token: 0x0400C2AA RID: 49834
		[SerializeField]
		private DefaultUIButton _nextButtonSpawner;

		// Token: 0x0400C2AB RID: 49835
		[SerializeField]
		private DefaultUIButton _backButtonSpawner;

		// Token: 0x0400C2AC RID: 49836
		[SerializeField]
		private DefaultUIButton _readyButton;

		// Token: 0x0400C2AD RID: 49837
		private InfoClass infoClass;

		// Token: 0x0400C2AE RID: 49838
		private RaidSettings raidSettings_0;

		// Token: 0x0400C2AF RID: 49839
		private RaidSettings raidSettings_1;

		// Token: 0x0400C2B0 RID: 49840
		private VOIPBanDataClass vOIPBanDataClass;

		// Token: 0x0200374D RID: 14157
		public class CreateRaidSettingsForProfileClass : GClass3912<MatchmakerOfflineRaidScreen.CreateRaidSettingsForProfileClass, MatchmakerOfflineRaidScreen>
		{
			// Token: 0x170034E5 RID: 13541
			// (get) Token: 0x0601544A RID: 87114 RVA: 0x0025F205 File Offset: 0x0025D405
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.OfflineRaid;
				}
			}

			// Token: 0x170034E6 RID: 13542
			// (get) Token: 0x0601544B RID: 87115 RVA: 0x0025F209 File Offset: 0x0025D409
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0601544C RID: 87116 RVA: 0x0025F20C File Offset: 0x0025D40C
			public CreateRaidSettingsForProfileClass(InfoClass profileInfo, ref RaidSettings raidSettings, ref RaidSettings offlineRaidSettings, MatchmakerPlayerControllerClass matchmakerPlayersController, ESessionMode sessionMode) : base(matchmakerPlayersController, sessionMode)
			{
				this.ProfileInfo = profileInfo;
				this.RaidSettings = raidSettings;
				this.OfflineRaidSettings = offlineRaidSettings;
			}

			// Token: 0x0401200E RID: 73742
			public readonly InfoClass ProfileInfo;

			// Token: 0x0401200F RID: 73743
			public readonly RaidSettings RaidSettings;

			// Token: 0x04012010 RID: 73744
			public readonly RaidSettings OfflineRaidSettings;
		}
	}
}
