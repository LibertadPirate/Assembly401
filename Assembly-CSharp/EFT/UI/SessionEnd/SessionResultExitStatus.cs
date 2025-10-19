using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.SessionEnd
{
	// Token: 0x02001FAD RID: 8109
	public class SessionResultExitStatus : EftScreen<SessionResultExitStatus.GClass3899, SessionResultExitStatus>
	{
		// Token: 0x0600FA4B RID: 64075 RVA: 0x005F8704 File Offset: 0x005F6904
		public void Awake()
		{
			this._showProfileButton.SetTooltipMessages(new Func<string>(SessionResultExitStatus.Class3245.class3245_0.method_0), null);
			this._nextButton.OnClick.AddListener(new UnityAction(this.ScreenController.ShowNextScreen));
			this._mainMenuButton.OnClick.AddListener(new UnityAction(this.ScreenController.GoToMainMenu));
		}

		// Token: 0x0600FA4C RID: 64076 RVA: 0x00220EF1 File Offset: 0x0021F0F1
		public override void Show(SessionResultExitStatus.GClass3899 controller)
		{
			this.Show(controller.ActiveProfile, controller.LastPlayerState, controller.PlayerSide, controller.ExitStatus, controller.RaidTime, controller.Session, controller.IsOnline);
		}

		// Token: 0x0600FA4D RID: 64077 RVA: 0x005F8780 File Offset: 0x005F6980
		public void Show(Profile activeProfile, LastPlayerStateClass lastPlayerState, ESideType side, ExitStatus exitStatus, TimeSpan raidTime, ISession session, bool isOnline)
		{
			GClass4062.ReleaseBeginSample("SessionResultExitStatus.Show", "Show");
			this.ShowGameObject(false);
			this.iSession = session;
			this.profile_0 = activeProfile;
			this._levelPanel.Set(this.profile_0.Info.Level, side);
			this._namePanel.Set(this.profile_0);
			GClass788 aggressor = this.profile_0.EftStats.Aggressor;
			bool flag = aggressor != null && exitStatus == ExitStatus.Killed;
			this._killerNamePanel.gameObject.SetActive(flag);
			this._bodyPartLabel.gameObject.SetActive(flag);
			if (flag)
			{
				string text = string.Empty;
				if (aggressor.ProfileId != this.profile_0.Id)
				{
					if (aggressor.ProfileId == "66f3fad50ec64d74847d049d")
					{
						text = aggressor.Name.Localized(null);
					}
					else
					{
						text = aggressor.GetCorrectedNickname();
					}
				}
				if (aggressor.Side == EPlayerSide.Savage && !string.IsNullOrEmpty(aggressor.MainProfileNickname))
				{
					string text2 = aggressor.MainProfileNickname;
					if (aggressor.Category == EMemberCategory.UniqueId)
					{
						Color iconColor = GClass861.Load<ChatSpecialIconSettings>("ChatSpecialIconSettings").GetDataByMemberCategory(aggressor.Category).IconColor;
						text2 = string.Concat(new string[]
						{
							"<color=#",
							ColorUtility.ToHtmlStringRGBA(iconColor),
							">",
							text2,
							"</color>"
						});
					}
					text = text + " (" + text2 + ")";
				}
				string str = string.Format("Collider Type {0}", aggressor.ColliderType).Localized(null).ToLower();
				this._bodyPartLabel.text = "(" + str + ")";
				this._killerNamePanel.Set(aggressor.Side != EPlayerSide.Savage, aggressor.Category, text, 23, aggressor.PrestigeLevel);
				if (this.iSession.ReportAvailable && !string.IsNullOrEmpty(aggressor.ProfileId) && aggressor.ProfileId != "66f3fad50ec64d74847d049d")
				{
					this._reportPanel.Show(this.iSession, aggressor.AccountId);
				}
				if (!string.IsNullOrEmpty(aggressor.ProfileId) && aggressor.ProfileId != "66f3fad50ec64d74847d049d")
				{
					this._showProfileButton.Show(new Action<bool>(this.method_4), null, null, true, 0);
				}
			}
			this._survivedPanel.SetActive(exitStatus == ExitStatus.Survived);
			this._leftPanel.SetActive(exitStatus == ExitStatus.Left);
			this._missingPanel.SetActive(exitStatus == ExitStatus.MissingInAction);
			this._killedPanel.SetActive(exitStatus == ExitStatus.Killed);
			this._runnerPanel.SetActive(exitStatus == ExitStatus.Runner);
			this._warningPanel.SetActive(exitStatus != ExitStatus.Survived && (isOnline || session.SessionMode == ESessionMode.Pve));
			switch (exitStatus)
			{
			case ExitStatus.Killed:
			case ExitStatus.MissingInAction:
				this._warningCaption.text = "Attention! All items, brought by you into the raid or found in it, have been lost.".Localized(null);
				this._warningDescription.text = "Insured items can be recovered, if they were not picked up or used by anyone else.".Localized(null);
				break;
			case ExitStatus.Left:
				this._warningCaption.text = "Attention! You’ve left the raid and lost everything you brought or found in it.".Localized(null);
				this._warningDescription.text = "When you leave the raid you don’t get anything and also receive Left the Action exit status.".Localized(null);
				break;
			case ExitStatus.Runner:
				this._warningCaption.text = "Attention! You’ve completed the raid way too early.".Localized(null);
				this._warningDescription.text = "Not enough experience gained. Therefore, you have received the Ran Through exit status.".Localized(null);
				break;
			}
			this._raidTime.text = string.Format("{0:D2}:{1:D2}:{2:D2}", raidTime.Hours, raidTime.Minutes, raidTime.Seconds);
			this._experience.text = activeProfile.EftStats.TotalSessionExperience.ToThousandsString();
			if (lastPlayerState != null)
			{
				this._playerModelView.Show(lastPlayerState, null, null, 0f, null, true).HandleExceptions();
			}
			else
			{
				this._playerModelView.Show(activeProfile, null, null, 0f, null, true).HandleExceptions();
			}
			this.UI.AddDisposable<PlayerModelView>(this._playerModelView);
			this.UI.AddDisposable(new Action(this._reportPanel.Close));
		}

		// Token: 0x0600FA4E RID: 64078 RVA: 0x00220F23 File Offset: 0x0021F123
		public void method_3()
		{
			ItemUiContext.Instance.ShowPlayerProfileScreen(this.profile_0.EftStats.Aggressor.AccountId, EItemViewType.OtherPlayerProfileSimple).HandleExceptions();
		}

		// Token: 0x0600FA4F RID: 64079 RVA: 0x00220F4B File Offset: 0x0021F14B
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FA51 RID: 64081 RVA: 0x00220F5B File Offset: 0x0021F15B
		[CompilerGenerated]
		public void method_4(bool arg)
		{
			this.method_3();
		}

		// Token: 0x0400C022 RID: 49186
		private const string string_0 = "WatchProfile";

		// Token: 0x0400C023 RID: 49187
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400C024 RID: 49188
		[SerializeField]
		private DefaultUIButton _mainMenuButton;

		// Token: 0x0400C025 RID: 49189
		[SerializeField]
		private PlayerLevelPanel _levelPanel;

		// Token: 0x0400C026 RID: 49190
		[SerializeField]
		private PlayerNamePanel _namePanel;

		// Token: 0x0400C027 RID: 49191
		[SerializeField]
		private PlayerNamePanel _killerNamePanel;

		// Token: 0x0400C028 RID: 49192
		[SerializeField]
		private CustomTextMeshProUGUI _bodyPartLabel;

		// Token: 0x0400C029 RID: 49193
		[SerializeField]
		private PlayerModelView _playerModelView;

		// Token: 0x0400C02A RID: 49194
		[SerializeField]
		private GameObject _survivedPanel;

		// Token: 0x0400C02B RID: 49195
		[SerializeField]
		private GameObject _leftPanel;

		// Token: 0x0400C02C RID: 49196
		[SerializeField]
		private GameObject _missingPanel;

		// Token: 0x0400C02D RID: 49197
		[SerializeField]
		private GameObject _killedPanel;

		// Token: 0x0400C02E RID: 49198
		[SerializeField]
		private GameObject _runnerPanel;

		// Token: 0x0400C02F RID: 49199
		[SerializeField]
		private GameObject _warningPanel;

		// Token: 0x0400C030 RID: 49200
		[SerializeField]
		private CustomTextMeshProUGUI _warningCaption;

		// Token: 0x0400C031 RID: 49201
		[SerializeField]
		private CustomTextMeshProUGUI _warningDescription;

		// Token: 0x0400C032 RID: 49202
		[SerializeField]
		private CustomTextMeshProUGUI _raidTime;

		// Token: 0x0400C033 RID: 49203
		[SerializeField]
		private CustomTextMeshProUGUI _experience;

		// Token: 0x0400C034 RID: 49204
		[SerializeField]
		private ReportPanel _reportPanel;

		// Token: 0x0400C035 RID: 49205
		[SerializeField]
		private ComplementaryButton _showProfileButton;

		// Token: 0x0400C036 RID: 49206
		private ISession iSession;

		// Token: 0x0400C037 RID: 49207
		private Profile profile_0;

		// Token: 0x020036DA RID: 14042
		public class GClass3899 : CurrentScreenSingletonClass.GClass3861<SessionResultExitStatus.GClass3899, SessionResultExitStatus>
		{
			// Token: 0x170034A2 RID: 13474
			// (get) Token: 0x060152CA RID: 86730 RVA: 0x0025E19A File Offset: 0x0025C39A
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.ExitStatus;
				}
			}

			// Token: 0x140004AE RID: 1198
			// (add) Token: 0x060152CB RID: 86731 RVA: 0x0070D650 File Offset: 0x0070B850
			// (remove) Token: 0x060152CC RID: 86732 RVA: 0x0070D688 File Offset: 0x0070B888
			public event Action OnShowNextScreen
			{
				[CompilerGenerated]
				add
				{
					Action action = this.action_2;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action action = this.action_2;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x140004AF RID: 1199
			// (add) Token: 0x060152CD RID: 86733 RVA: 0x0070D6C0 File Offset: 0x0070B8C0
			// (remove) Token: 0x060152CE RID: 86734 RVA: 0x0070D6F8 File Offset: 0x0070B8F8
			public event Action OnGoToMainMenu
			{
				[CompilerGenerated]
				add
				{
					Action action = this.action_3;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action action = this.action_3;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x170034A3 RID: 13475
			// (get) Token: 0x060152CF RID: 86735 RVA: 0x0025E19E File Offset: 0x0025C39E
			public override bool MainEnvironment
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170034A4 RID: 13476
			// (get) Token: 0x060152D0 RID: 86736 RVA: 0x0025E1A1 File Offset: 0x0025C3A1
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034A5 RID: 13477
			// (get) Token: 0x060152D1 RID: 86737 RVA: 0x0025E1A4 File Offset: 0x0025C3A4
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170034A6 RID: 13478
			// (get) Token: 0x060152D2 RID: 86738 RVA: 0x0025E1A7 File Offset: 0x0025C3A7
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x060152D3 RID: 86739 RVA: 0x0025E1AA File Offset: 0x0025C3AA
			public GClass3899(Profile activeProfile, LastPlayerStateClass lastPlayerState, ESideType side, ExitStatus exitStatus, TimeSpan raidTime, ISession session, bool isOnline)
			{
				this.ActiveProfile = activeProfile;
				this.LastPlayerState = lastPlayerState;
				this.PlayerSide = side;
				this.IsOnline = isOnline;
				this.ExitStatus = exitStatus;
				this.RaidTime = raidTime;
				this.Session = session;
			}

			// Token: 0x060152D4 RID: 86740 RVA: 0x0025E1E7 File Offset: 0x0025C3E7
			public void ShowNextScreen()
			{
				Action action = this.action_2;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x060152D5 RID: 86741 RVA: 0x0025E1F9 File Offset: 0x0025C3F9
			public void GoToMainMenu()
			{
				Action action = this.action_3;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04011EAF RID: 73391
			[CompilerGenerated]
			private Action action_2;

			// Token: 0x04011EB0 RID: 73392
			[CompilerGenerated]
			private Action action_3;

			// Token: 0x04011EB1 RID: 73393
			public readonly Profile ActiveProfile;

			// Token: 0x04011EB2 RID: 73394
			public readonly ESideType PlayerSide;

			// Token: 0x04011EB3 RID: 73395
			public readonly ExitStatus ExitStatus;

			// Token: 0x04011EB4 RID: 73396
			public readonly TimeSpan RaidTime;

			// Token: 0x04011EB5 RID: 73397
			public readonly bool IsOnline;

			// Token: 0x04011EB6 RID: 73398
			public readonly ISession Session;

			// Token: 0x04011EB7 RID: 73399
			public readonly LastPlayerStateClass LastPlayerState;
		}

		// Token: 0x020036DB RID: 14043
		[CompilerGenerated]
		[Serializable]
		public class Class3245
		{
			// Token: 0x060152D8 RID: 86744 RVA: 0x0025E21F File Offset: 0x0025C41F
			public string method_0()
			{
				return "WatchProfile";
			}

			// Token: 0x04011EB8 RID: 73400
			public static readonly SessionResultExitStatus.Class3245 class3245_0 = new SessionResultExitStatus.Class3245();

			// Token: 0x04011EB9 RID: 73401
			public static Func<string> func_0;
		}
	}
}
