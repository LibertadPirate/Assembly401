using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E59 RID: 7769
	public class MenuScreen : EftScreen<MenuScreen.GClass3877, MenuScreen>
	{
		// Token: 0x0600EF04 RID: 61188 RVA: 0x005CD408 File Offset: 0x005CB608
		public void method_3(bool reconnectAvailable)
		{
			this.bool_1 = reconnectAvailable;
			this._tradeButton.gameObject.SetActive(!this.bool_1);
			this._hideoutButton.gameObject.SetActive(!this.bool_1);
			this._playerButton.gameObject.SetActive(!this.bool_1);
			this._toggleGameModeButton.gameObject.SetActive(!this.bool_1);
			this._alphaWarningGameObject.SetActive(!this.bool_1);
			this._warningGameObject.SetActive(this.bool_1);
		}

		// Token: 0x0600EF05 RID: 61189 RVA: 0x005CD4A8 File Offset: 0x005CB6A8
		public void Awake()
		{
			this._playButton.OnClick.AddListener(new UnityAction(this.method_10));
			this._playerButton.OnClick.AddListener(new UnityAction(this.method_11));
			this._disconnectButton.OnClick.AddListener(new UnityAction(this.method_12));
			this._tradeButton.OnClick.AddListener(new UnityAction(this.method_13));
			this._hideoutButton.OnClick.AddListener(new UnityAction(this.method_14));
			this._exitButton.OnClick.AddListener(new UnityAction(this.method_15));
			this._logoutButton.onClick.AddListener(new UnityAction(this.method_16));
			this._hideScreenButton.OnClick.AddListener(new UnityAction(this.method_17));
			this._logoutButton.gameObject.SetActive(false);
		}

		// Token: 0x0600EF06 RID: 61190 RVA: 0x002182FF File Offset: 0x002164FF
		public override void Show(MenuScreen.GClass3877 controller)
		{
			this.Show(controller.Profile, controller.Matchmaker, controller.SessionMode);
		}

		// Token: 0x0600EF07 RID: 61191 RVA: 0x005CD5A8 File Offset: 0x005CB7A8
		public void Show(Profile profile, MatchmakerPlayerControllerClass matchmaker, ESessionMode sessionMode)
		{
			this.ShowGameObject(false);
			this.matchmakerPlayerControllerClass = matchmaker;
			this.esessionMode_0 = sessionMode;
			this.WaitFrames(3, new Action(MenuScreen.Class2948.class2948_0.method_0));
			this._playButton.Interactable = true;
			if (this.matchmakerPlayerControllerClass != null)
			{
				this.matchmakerPlayerControllerClass.OnMatchingTypeUpdate += this.method_6;
				this.method_6(this.matchmakerPlayerControllerClass.CurrentProfileMatchingStatus);
				this.UI.AddDisposable(new Action(this.method_18));
			}
			this._toggleGameModeButton.Interactable = true;
			this._toggleGameModeButton.Show(sessionMode, profile);
			this.UI.SubscribeEvent(this._toggleGameModeButton.OnClick, new Action(this.method_19));
		}

		// Token: 0x0600EF08 RID: 61192 RVA: 0x00218319 File Offset: 0x00216519
		public void Init(EnvironmentUI environment)
		{
			this.environmentUI_0 = environment;
		}

		// Token: 0x0600EF09 RID: 61193 RVA: 0x005CD680 File Offset: 0x005CB880
		public Task<bool> method_4()
		{
			MenuScreen.Class2949 @class = new MenuScreen.Class2949();
			@class.setResult = new TaskCompletionSource<bool>();
			string id = (this.esessionMode_0 == ESessionMode.Pve) ? "GameMode/Confirmation/PVP" : "GameMode/Confirmation/PVE";
			ItemUiContext.Instance.ShowMessageWindow(id.Localized(null), new Action(@class.method_0), new Action(@class.method_1), "CONFIRMATION".Localized(null), 0f, false, TextAlignmentOptions.Center);
			return @class.setResult.Task;
		}

		// Token: 0x0600EF0A RID: 61194 RVA: 0x005CD700 File Offset: 0x005CB900
		public Task method_5()
		{
			MenuScreen.Struct1088 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.menuScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MenuScreen.Struct1088>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EF0B RID: 61195 RVA: 0x005CD744 File Offset: 0x005CB944
		public void method_6(EMatchingType matchingType)
		{
			bool interactable;
			if (!(interactable = (matchingType != EMatchingType.GroupPlayer || this.bool_1 || this.bool_2)))
			{
				this._playButton.SetDisabledTooltip(EMatchingStatus.GroupPlayer.LocalizedEnum(null), false);
			}
			this._playButton.Interactable = interactable;
		}

		// Token: 0x0600EF0C RID: 61196 RVA: 0x00218322 File Offset: 0x00216522
		public void method_7()
		{
			this.environmentUI_0.ResetRotation();
			this.method_9(true);
		}

		// Token: 0x0600EF0D RID: 61197 RVA: 0x00218336 File Offset: 0x00216536
		public void method_8(EMenuType menuType)
		{
			this.ScreenController.SelectMenuItem(menuType);
		}

		// Token: 0x0600EF0E RID: 61198 RVA: 0x005CD78C File Offset: 0x005CB98C
		public void method_9(bool minimized)
		{
			this.bool_2 = minimized;
			this._playButton.gameObject.SetActive(!minimized);
			this._playerButton.gameObject.SetActive(!minimized);
			this._toggleGameModeButton.gameObject.SetActive(!minimized);
			this._tradeButton.gameObject.SetActive(!minimized);
			this._hideoutButton.gameObject.SetActive(!minimized);
			this._exitButton.gameObject.SetActive(!minimized);
			this._disconnectButton.gameObject.SetActive(minimized);
			this._hideScreenButton.gameObject.SetActive(minimized);
		}

		// Token: 0x0600EF0F RID: 61199 RVA: 0x005CD83C File Offset: 0x005CBA3C
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.ToggleInventory))
			{
				if (!this.bool_2 && !this.bool_1)
				{
					this.method_8(EMenuType.Player);
				}
				return InputNode.ETranslateResult.BlockAll;
			}
			if (command.IsCommand(ECommand.Escape) && this.bool_2)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600EF10 RID: 61200 RVA: 0x00218344 File Offset: 0x00216544
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600EF11 RID: 61201 RVA: 0x00218349 File Offset: 0x00216549
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600EF13 RID: 61203 RVA: 0x00218354 File Offset: 0x00216554
		[CompilerGenerated]
		public void method_10()
		{
			this.method_8((!this.bool_1) ? EMenuType.Play : EMenuType.Reconnect);
		}

		// Token: 0x0600EF14 RID: 61204 RVA: 0x00218369 File Offset: 0x00216569
		[CompilerGenerated]
		public void method_11()
		{
			this.method_8(EMenuType.Player);
		}

		// Token: 0x0600EF15 RID: 61205 RVA: 0x00218372 File Offset: 0x00216572
		[CompilerGenerated]
		public void method_12()
		{
			MenuScreen.GClass3880 gclass = this.ScreenController as MenuScreen.GClass3880;
			if (gclass == null)
			{
				return;
			}
			gclass.Leave();
		}

		// Token: 0x0600EF16 RID: 61206 RVA: 0x00218389 File Offset: 0x00216589
		[CompilerGenerated]
		public void method_13()
		{
			this.method_8(EMenuType.Trade);
		}

		// Token: 0x0600EF17 RID: 61207 RVA: 0x00218392 File Offset: 0x00216592
		[CompilerGenerated]
		public void method_14()
		{
			this.method_8(EMenuType.Hideout);
		}

		// Token: 0x0600EF18 RID: 61208 RVA: 0x0021839C File Offset: 0x0021659C
		[CompilerGenerated]
		public void method_15()
		{
			this.method_8(EMenuType.Exit);
		}

		// Token: 0x0600EF19 RID: 61209 RVA: 0x002183A5 File Offset: 0x002165A5
		[CompilerGenerated]
		public void method_16()
		{
			this.method_8(EMenuType.Logout);
		}

		// Token: 0x0600EF1A RID: 61210 RVA: 0x002183AE File Offset: 0x002165AE
		[CompilerGenerated]
		public void method_17()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600EF1B RID: 61211 RVA: 0x002183BB File Offset: 0x002165BB
		[CompilerGenerated]
		public void method_18()
		{
			this.matchmakerPlayerControllerClass.OnMatchingTypeUpdate -= this.method_6;
		}

		// Token: 0x0600EF1C RID: 61212 RVA: 0x002183D4 File Offset: 0x002165D4
		[CompilerGenerated]
		public void method_19()
		{
			this.method_5().HandleExceptions();
		}

		// Token: 0x0400B5FA RID: 46586
		[SerializeField]
		private DefaultUIButton _playButton;

		// Token: 0x0400B5FB RID: 46587
		[SerializeField]
		private DefaultUIButton _playerButton;

		// Token: 0x0400B5FC RID: 46588
		[SerializeField]
		private DefaultUIButton _tradeButton;

		// Token: 0x0400B5FD RID: 46589
		[SerializeField]
		private DefaultUIButton _exitButton;

		// Token: 0x0400B5FE RID: 46590
		[SerializeField]
		private DefaultUIButton _disconnectButton;

		// Token: 0x0400B5FF RID: 46591
		[SerializeField]
		private DefaultUIButton _hideoutButton;

		// Token: 0x0400B600 RID: 46592
		[SerializeField]
		private Button _logoutButton;

		// Token: 0x0400B601 RID: 46593
		[SerializeField]
		private ChangeGameModeButton _toggleGameModeButton;

		// Token: 0x0400B602 RID: 46594
		[SerializeField]
		private DefaultUIButton _hideScreenButton;

		// Token: 0x0400B603 RID: 46595
		[SerializeField]
		private GameObject _warningGameObject;

		// Token: 0x0400B604 RID: 46596
		[SerializeField]
		private GameObject _alphaWarningGameObject;

		// Token: 0x0400B605 RID: 46597
		private bool bool_1;

		// Token: 0x0400B606 RID: 46598
		private EnvironmentUI environmentUI_0;

		// Token: 0x0400B607 RID: 46599
		private bool bool_2;

		// Token: 0x0400B608 RID: 46600
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0400B609 RID: 46601
		private ESessionMode esessionMode_0;

		// Token: 0x0200351B RID: 13595
		public abstract class GClass3877 : CurrentScreenSingletonClass.GClass3861<MenuScreen.GClass3877, MenuScreen>
		{
			// Token: 0x140004A5 RID: 1189
			// (add) Token: 0x06014D98 RID: 85400 RVA: 0x006FFC84 File Offset: 0x006FDE84
			// (remove) Token: 0x06014D99 RID: 85401 RVA: 0x006FFCBC File Offset: 0x006FDEBC
			public event Action<EMenuType, bool> OnMenuItemSelected
			{
				[CompilerGenerated]
				add
				{
					Action<EMenuType, bool> action = this.action_2;
					Action<EMenuType, bool> action2;
					do
					{
						action2 = action;
						Action<EMenuType, bool> value2 = (Action<EMenuType, bool>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<EMenuType, bool>>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<EMenuType, bool> action = this.action_2;
					Action<EMenuType, bool> action2;
					do
					{
						action2 = action;
						Action<EMenuType, bool> value2 = (Action<EMenuType, bool>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<EMenuType, bool>>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x1700342B RID: 13355
			// (get) Token: 0x06014D9A RID: 85402 RVA: 0x0025A5E9 File Offset: 0x002587E9
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.MainMenu;
				}
			}

			// Token: 0x1700342C RID: 13356
			// (get) Token: 0x06014D9B RID: 85403 RVA: 0x0025A5EC File Offset: 0x002587EC
			public override EShadingStateSwitcher ShadingType
			{
				get
				{
					return EShadingStateSwitcher.Default;
				}
			}

			// Token: 0x1700342D RID: 13357
			// (get) Token: 0x06014D9C RID: 85404 RVA: 0x0025A5EF File Offset: 0x002587EF
			public override bool MainEnvironment
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700342E RID: 13358
			// (get) Token: 0x06014D9D RID: 85405 RVA: 0x0025A5F2 File Offset: 0x002587F2
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700342F RID: 13359
			// (get) Token: 0x06014D9E RID: 85406 RVA: 0x0025A5F5 File Offset: 0x002587F5
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003430 RID: 13360
			// (get) Token: 0x06014D9F RID: 85407 RVA: 0x0025A5F8 File Offset: 0x002587F8
			public override EStateSwitcher ShowEnvironmentCamera
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003431 RID: 13361
			// (get) Token: 0x06014DA0 RID: 85408 RVA: 0x0025A5FB File Offset: 0x002587FB
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003432 RID: 13362
			// (get) Token: 0x06014DA1 RID: 85409 RVA: 0x0025A5FE File Offset: 0x002587FE
			public override EStateSwitcher ShowEnvironment
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003433 RID: 13363
			// (get) Token: 0x06014DA2 RID: 85410 RVA: 0x0025A601 File Offset: 0x00258801
			public override EStateSwitcher CameraBlur
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014DA3 RID: 85411 RVA: 0x0025A604 File Offset: 0x00258804
			public GClass3877(Profile profile = null, MatchmakerPlayerControllerClass matchmaker = null, ESessionMode sessionMode = ESessionMode.Regular)
			{
				this.Matchmaker = matchmaker;
				this.SessionMode = sessionMode;
				this.Profile = profile;
			}

			// Token: 0x06014DA4 RID: 85412 RVA: 0x0025A621 File Offset: 0x00258821
			public override void ShowAction(MenuScreen screen)
			{
				base.ShowAction(screen);
				screen.method_9(false);
				GUISounds instance = Singleton<GUISounds>.Instance;
				instance.method_9(true);
				instance.method_11(false);
			}

			// Token: 0x06014DA5 RID: 85413 RVA: 0x0025A643 File Offset: 0x00258843
			public void SelectMenuItem(EMenuType itemType)
			{
				Action<EMenuType, bool> action = this.action_2;
				if (action == null)
				{
					return;
				}
				action(itemType, true);
			}

			// Token: 0x040118E8 RID: 71912
			public readonly MatchmakerPlayerControllerClass Matchmaker;

			// Token: 0x040118E9 RID: 71913
			public readonly ESessionMode SessionMode;

			// Token: 0x040118EA RID: 71914
			public readonly Profile Profile;

			// Token: 0x040118EB RID: 71915
			[CompilerGenerated]
			private Action<EMenuType, bool> action_2;
		}

		// Token: 0x0200351C RID: 13596
		public class GClass3878 : MenuScreen.GClass3877
		{
			// Token: 0x06014DA6 RID: 85414 RVA: 0x0025A657 File Offset: 0x00258857
			public GClass3878(Profile profile, MatchmakerPlayerControllerClass matchmaker, ESessionMode sessionSessionMode) : base(profile, matchmaker, sessionSessionMode)
			{
			}

			// Token: 0x17003434 RID: 13364
			// (get) Token: 0x06014DA7 RID: 85415 RVA: 0x0025A662 File Offset: 0x00258862
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x06014DA8 RID: 85416 RVA: 0x0025A665 File Offset: 0x00258865
			public override void ShowAction(MenuScreen screen)
			{
				base.ShowAction(screen);
				this.Gparam_0.method_3(false);
			}
		}

		// Token: 0x0200351D RID: 13597
		public class GClass3879 : MenuScreen.GClass3877
		{
			// Token: 0x17003435 RID: 13365
			// (get) Token: 0x06014DA9 RID: 85417 RVA: 0x0025A67A File Offset: 0x0025887A
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014DAA RID: 85418 RVA: 0x0025A67D File Offset: 0x0025887D
			public override void ShowAction(MenuScreen screen)
			{
				base.ShowAction(screen);
				this.Gparam_0.method_3(true);
			}

			// Token: 0x06014DAB RID: 85419 RVA: 0x0025A692 File Offset: 0x00258892
			public GClass3879() : base(null, null, ESessionMode.Regular)
			{
			}
		}

		// Token: 0x0200351E RID: 13598
		public class GClass3880 : MenuScreen.GClass3877
		{
			// Token: 0x140004A6 RID: 1190
			// (add) Token: 0x06014DAC RID: 85420 RVA: 0x006FFCF4 File Offset: 0x006FDEF4
			// (remove) Token: 0x06014DAD RID: 85421 RVA: 0x006FFD2C File Offset: 0x006FDF2C
			public event Action OnLeave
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

			// Token: 0x17003436 RID: 13366
			// (get) Token: 0x06014DAE RID: 85422 RVA: 0x0025A69D File Offset: 0x0025889D
			public override EStateSwitcher UnrestrictedFrameRate
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003437 RID: 13367
			// (get) Token: 0x06014DAF RID: 85423 RVA: 0x0025A6A0 File Offset: 0x002588A0
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014DB0 RID: 85424 RVA: 0x0025A6A3 File Offset: 0x002588A3
			public override void ShowAction(MenuScreen screen)
			{
				this.Gparam_0.method_3(false);
				screen.method_7();
			}

			// Token: 0x06014DB1 RID: 85425 RVA: 0x0025A6B7 File Offset: 0x002588B7
			public void Leave()
			{
				Action action = this.action_3;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06014DB2 RID: 85426 RVA: 0x0025A6C9 File Offset: 0x002588C9
			public GClass3880() : base(null, null, ESessionMode.Regular)
			{
			}

			// Token: 0x040118EC RID: 71916
			[CompilerGenerated]
			private Action action_3;
		}

		// Token: 0x0200351F RID: 13599
		[CompilerGenerated]
		[Serializable]
		public class Class2948
		{
			// Token: 0x06014DB5 RID: 85429 RVA: 0x006FFD64 File Offset: 0x006FDF64
			public void method_0()
			{
				if (GClass2340.InRaid)
				{
					MemoryControllerClass.Collect(false);
				}
				else
				{
					MemoryControllerClass.GCEnabled = true;
					MemoryControllerClass.Collect(false);
				}
				if (MemoryControllerClass.Settings.OverrideRamCleanerSettings ? MemoryControllerClass.Settings.RamCleanerEnabled : Singleton<SharedGameSettingsClass>.Instance.Game.Settings.AutoEmptyWorkingSet)
				{
					MemoryControllerClass.EmptyWorkingSet();
				}
			}

			// Token: 0x040118ED RID: 71917
			public static readonly MenuScreen.Class2948 class2948_0 = new MenuScreen.Class2948();

			// Token: 0x040118EE RID: 71918
			public static Action action_0;
		}

		// Token: 0x02003520 RID: 13600
		[CompilerGenerated]
		public class Class2949
		{
			// Token: 0x06014DB7 RID: 85431 RVA: 0x0025A6F0 File Offset: 0x002588F0
			public void method_0()
			{
				this.setResult.SetResult(true);
			}

			// Token: 0x06014DB8 RID: 85432 RVA: 0x0025A6FE File Offset: 0x002588FE
			public void method_1()
			{
				this.setResult.SetResult(false);
			}

			// Token: 0x040118EF RID: 71919
			public TaskCompletionSource<bool> setResult;
		}
	}
}
