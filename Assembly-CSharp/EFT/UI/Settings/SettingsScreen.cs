using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Settings
{
	// Token: 0x02001FA9 RID: 8105
	public class SettingsScreen : EftScreen<SettingsScreen.GClass3895, SettingsScreen>
	{
		// Token: 0x0600FA27 RID: 64039 RVA: 0x005F7D6C File Offset: 0x005F5F6C
		public void Awake()
		{
			this._backButton.OnClick.AddListener(new UnityAction(this.method_13));
			this._saveButton.OnClick.AddListener(new UnityAction(this.method_12));
			this._defaultButton.OnClick.AddListener(new UnityAction(this.method_10));
			SettingsScreen.dictionary_0.Clear();
			SettingsScreen.dictionary_0.Add(SettingsScreen.ESettingsGroup.Game, new SettingsScreen.Struct1190(this._gameSettingsScreen, this._gameButton));
			SettingsScreen.dictionary_0.Add(SettingsScreen.ESettingsGroup.Screen, new SettingsScreen.Struct1190(this._graphicsSettingsScreen, this._graphicsButton));
			SettingsScreen.dictionary_0.Add(SettingsScreen.ESettingsGroup.PostFX, new SettingsScreen.Struct1190(this._postFXSettingsScreen, this._postFXButton));
			SettingsScreen.dictionary_0.Add(SettingsScreen.ESettingsGroup.Sound, new SettingsScreen.Struct1190(this._soundSettingsScreen, this._soundButton));
			SettingsScreen.dictionary_0.Add(SettingsScreen.ESettingsGroup.Control, new SettingsScreen.Struct1190(this._controlsSettingsTabScreen, this._controlsButton));
			using (Dictionary<SettingsScreen.ESettingsGroup, SettingsScreen.Struct1190>.Enumerator enumerator = SettingsScreen.dictionary_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SettingsScreen.Class3241 @class = new SettingsScreen.Class3241();
					@class.settingsScreen_0 = this;
					KeyValuePair<SettingsScreen.ESettingsGroup, SettingsScreen.Struct1190> keyValuePair = enumerator.Current;
					SettingsScreen.ESettingsGroup key;
					SettingsScreen.Struct1190 value;
					keyValuePair.Deconstruct(out key, out value);
					@class.key = key;
					@class.value = value;
					@class.value.Toggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(@class.method_0));
					@class.value.Tab.OnLoadingInProgress += this.method_5;
					this.UI.AddDisposable(new Action(@class.method_1));
				}
			}
		}

		// Token: 0x0600FA28 RID: 64040 RVA: 0x00220CC7 File Offset: 0x0021EEC7
		public override void Show(SettingsScreen.GClass3895 controller)
		{
			this.ScreenController.InitSettings(Singleton<SharedGameSettingsClass>.Instance);
			this.Show();
			this.method_9(true);
			this.method_7(this.ScreenController.CurrentGroup);
		}

		// Token: 0x0600FA29 RID: 64041 RVA: 0x005F7F28 File Offset: 0x005F6128
		public void Show()
		{
			this.ShowGameObject(false);
			ISession backEndSession = this.ScreenController.BackEndSession;
			InfoClass info = backEndSession.Profile.Info;
			GClass2197 customization = backEndSession.Profile.Customization;
			this._gameSettingsScreen.Show(this.ScreenController.TempSettings.Game, backEndSession, this.ScreenController.IsUiBlockersActive);
			this._graphicsSettingsScreen.Show(this.ScreenController.TempSettings.Graphics, this.ScreenController.IsUiBlockersActive);
			this._postFXSettingsScreen.Show(this.ScreenController.TempSettings.PostFx, this.ScreenController);
			this._soundSettingsScreen.Show(this.ScreenController.TempSettings.Sound, info, customization, backEndSession, this.ScreenController.IsUiBlockersActive);
			this._controlsSettingsTabScreen.Show(this.ScreenController.TempSettings.Control, this.ScreenController.TempSettings.Sound, this.ScreenController.GesturesStorage, info, customization, this.ScreenController.IsUiBlockersActive);
			this.UI.AddDisposable(this.ScreenController.OriginalSettings.Game.Settings.BlockGroupInvites.Subscribe(new Action<bool>(this.method_3)));
			this.UI.AddDisposable(this.ScreenController.OriginalSettings.Game.Settings.SelectedMemberCategory.Subscribe(new Action<EMemberCategory>(this.method_4)));
		}

		// Token: 0x0600FA2A RID: 64042 RVA: 0x005F80A8 File Offset: 0x005F62A8
		public void method_3(bool toggleEnabled)
		{
			SettingsScreen.Class3242 @class = new SettingsScreen.Class3242();
			@class.toggleEnabled = toggleEnabled;
			@class.profileInfo = this.ScreenController.BackEndSession.Profile.Info;
			this.ScreenController.BackEndSession.SendClientProfileSettings(new bool?(this.ScreenController.OriginalSettings.Game.Settings.BlockGroupInvites.Value), null, new Callback(@class.method_0));
		}

		// Token: 0x0600FA2B RID: 64043 RVA: 0x005F8128 File Offset: 0x005F6328
		public void method_4(EMemberCategory value)
		{
			SettingsScreen.Class3243 @class = new SettingsScreen.Class3243();
			@class.value = value;
			@class.profileInfo = this.ScreenController.BackEndSession.Profile.Info;
			this.ScreenController.BackEndSession.SendClientProfileSettings(null, new EMemberCategory?(this.ScreenController.OriginalSettings.Game.Settings.SelectedMemberCategory.Value), new Callback(@class.method_0));
		}

		// Token: 0x0600FA2C RID: 64044 RVA: 0x00220CF7 File Offset: 0x0021EEF7
		public void method_5(bool inProgress)
		{
			this.method_9(!inProgress);
		}

		// Token: 0x0600FA2D RID: 64045 RVA: 0x00220D03 File Offset: 0x0021EF03
		public void method_6()
		{
			this._gameSettingsScreen.Close();
			this._graphicsSettingsScreen.Close();
			this._postFXSettingsScreen.Close();
			this._soundSettingsScreen.Close();
			this._controlsSettingsTabScreen.Close();
		}

		// Token: 0x0600FA2E RID: 64046 RVA: 0x00220D3C File Offset: 0x0021EF3C
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape) && this._controlsSettingsTabScreen.CanPressEscape)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FA2F RID: 64047 RVA: 0x00220D74 File Offset: 0x0021EF74
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600FA30 RID: 64048 RVA: 0x00220D79 File Offset: 0x0021EF79
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600FA31 RID: 64049 RVA: 0x00220D7C File Offset: 0x0021EF7C
		public override void Close()
		{
			this._gameSettingsScreen.Close();
			this._graphicsSettingsScreen.Close();
			this._postFXSettingsScreen.Close();
			this._soundSettingsScreen.Close();
			this._controlsSettingsTabScreen.Close();
			base.Close();
		}

		// Token: 0x0600FA32 RID: 64050 RVA: 0x005F81A8 File Offset: 0x005F63A8
		public void method_7(SettingsScreen.ESettingsGroup desiredGroup)
		{
			SettingsScreen.Struct1190 @struct;
			(SettingsScreen.dictionary_0.TryGetValue(desiredGroup, out @struct) ? @struct.Toggle : this._gameButton).Boolean_0 = true;
			this.method_8(desiredGroup);
		}

		// Token: 0x0600FA33 RID: 64051 RVA: 0x005F81E0 File Offset: 0x005F63E0
		public void method_8(SettingsScreen.ESettingsGroup group)
		{
			if (this.settingsTab_0 != null)
			{
				this.settingsTab_0.IsSelected = false;
			}
			this.ScreenController.CurrentGroup = group;
			this.settingsTab_0 = SettingsScreen.dictionary_0[group].Tab;
			this.settingsTab_0.IsSelected = true;
		}

		// Token: 0x0600FA34 RID: 64052 RVA: 0x00220DBB File Offset: 0x0021EFBB
		public void method_9(bool status)
		{
			this._loader.SetActive(!status);
			this._saveButton.Interactable = status;
		}

		// Token: 0x0600FA35 RID: 64053 RVA: 0x005F8238 File Offset: 0x005F6438
		public void method_10()
		{
			ItemUiContext.Instance.ShowMessageWindow("Revert your settings to default?".Localized(null), new Action(this.method_14), new Action(SettingsScreen.Class3240.class3240_0.method_0), null, 0f, true, TextAlignmentOptions.Center);
		}

		// Token: 0x0600FA36 RID: 64054 RVA: 0x00220DD8 File Offset: 0x0021EFD8
		public void method_11(Action accept, Action cancel)
		{
			ItemUiContext.Instance.ShowMessageWindow("Settings/Settings have been changed".Localized(null), accept, cancel, null, 0f, true, TextAlignmentOptions.Center);
		}

		// Token: 0x0600FA37 RID: 64055 RVA: 0x005F8294 File Offset: 0x005F6494
		public void method_12()
		{
			SettingsScreen.Struct1191 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.settingsScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<SettingsScreen.Struct1191>(ref @struct);
		}

		// Token: 0x0600FA3A RID: 64058 RVA: 0x00220E18 File Offset: 0x0021F018
		[CompilerGenerated]
		public void method_13()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FA3B RID: 64059 RVA: 0x00220E25 File Offset: 0x0021F025
		[CompilerGenerated]
		public void method_14()
		{
			this.method_6();
			this.ScreenController.TakeFromDefault();
			this.Show();
			this.method_7(this.ScreenController.CurrentGroup);
		}

		// Token: 0x0400BFFC RID: 49148
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400BFFD RID: 49149
		[SerializeField]
		private DefaultUIButton _saveButton;

		// Token: 0x0400BFFE RID: 49150
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400BFFF RID: 49151
		[SerializeField]
		private DefaultUIButton _defaultButton;

		// Token: 0x0400C000 RID: 49152
		[SerializeField]
		[Space]
		private UIAnimatedToggleSpawner _gameButton;

		// Token: 0x0400C001 RID: 49153
		[SerializeField]
		private UIAnimatedToggleSpawner _graphicsButton;

		// Token: 0x0400C002 RID: 49154
		[SerializeField]
		private UIAnimatedToggleSpawner _postFXButton;

		// Token: 0x0400C003 RID: 49155
		[SerializeField]
		private UIAnimatedToggleSpawner _soundButton;

		// Token: 0x0400C004 RID: 49156
		[SerializeField]
		private UIAnimatedToggleSpawner _controlsButton;

		// Token: 0x0400C005 RID: 49157
		[SerializeField]
		[Space]
		private GameSettingsTab _gameSettingsScreen;

		// Token: 0x0400C006 RID: 49158
		[SerializeField]
		private GraphicsSettingsTab _graphicsSettingsScreen;

		// Token: 0x0400C007 RID: 49159
		[SerializeField]
		private PostFXSettingsTab _postFXSettingsScreen;

		// Token: 0x0400C008 RID: 49160
		[SerializeField]
		private SoundSettingsTab _soundSettingsScreen;

		// Token: 0x0400C009 RID: 49161
		[SerializeField]
		private ControlSettingsTab _controlsSettingsTabScreen;

		// Token: 0x0400C00A RID: 49162
		private SettingsTab settingsTab_0;

		// Token: 0x0400C00B RID: 49163
		private static readonly Dictionary<SettingsScreen.ESettingsGroup, SettingsScreen.Struct1190> dictionary_0 = new Dictionary<SettingsScreen.ESettingsGroup, SettingsScreen.Struct1190>(5, GClass866<SettingsScreen.ESettingsGroup>.EqualityComparer);

		// Token: 0x020036CE RID: 14030
		public enum ESettingsGroup
		{
			// Token: 0x04011E8B RID: 73355
			Screen,
			// Token: 0x04011E8C RID: 73356
			Game,
			// Token: 0x04011E8D RID: 73357
			Sound,
			// Token: 0x04011E8E RID: 73358
			Control,
			// Token: 0x04011E8F RID: 73359
			PostFX
		}

		// Token: 0x020036CF RID: 14031
		public class GClass3895 : CurrentScreenSingletonClass.GClass3861<SettingsScreen.GClass3895, SettingsScreen>
		{
			// Token: 0x17003492 RID: 13458
			// (get) Token: 0x06015297 RID: 86679 RVA: 0x0025DFA5 File Offset: 0x0025C1A5
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Settings;
				}
			}

			// Token: 0x17003493 RID: 13459
			// (get) Token: 0x06015298 RID: 86680 RVA: 0x0025DFA9 File Offset: 0x0025C1A9
			public SharedGameSettingsClass OriginalSettings
			{
				get
				{
					return this.SharedGameSettingsClass;
				}
			}

			// Token: 0x17003494 RID: 13460
			// (get) Token: 0x06015299 RID: 86681 RVA: 0x0025DFB1 File Offset: 0x0025C1B1
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.LastState;
				}
			}

			// Token: 0x17003495 RID: 13461
			// (get) Token: 0x0601529A RID: 86682 RVA: 0x0025DFB4 File Offset: 0x0025C1B4
			public virtual bool IsUiBlockersActive
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0601529B RID: 86683 RVA: 0x0025DFB7 File Offset: 0x0025C1B7
			public GClass3895(ISession backEndSession)
			{
				this.BackEndSession = backEndSession;
				this.CurrentGroup = SettingsScreen.ESettingsGroup.Game;
			}

			// Token: 0x0601529C RID: 86684 RVA: 0x0025DFCD File Offset: 0x0025C1CD
			public void InitSettings(SharedGameSettingsClass settingsManager)
			{
				this.SharedGameSettingsClass = settingsManager;
				this.method_12();
			}

			// Token: 0x0601529D RID: 86685 RVA: 0x0070D2A4 File Offset: 0x0070B4A4
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				SettingsScreen.GClass3895.Struct1188 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3895_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<SettingsScreen.GClass3895.Struct1188>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x0601529E RID: 86686 RVA: 0x0070D2F0 File Offset: 0x0070B4F0
			public Task SaveSettings()
			{
				SettingsScreen.GClass3895.Struct1189 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass3895_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<SettingsScreen.GClass3895.Struct1189>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x0601529F RID: 86687 RVA: 0x0025DFDC File Offset: 0x0025C1DC
			public void TakeFromDefault()
			{
				SettingsScreen.dictionary_0[this.CurrentGroup].Tab.TakeSettingsFrom(this.SharedGameSettingsClass);
			}

			// Token: 0x060152A0 RID: 86688 RVA: 0x0070D334 File Offset: 0x0070B534
			public void method_11()
			{
				if (this.TempSettings == null)
				{
					return;
				}
				if (this.SharedGameSettingsClass.Game.Settings.TryForceApplyDiff(this.TempSettings.Game))
				{
					LocaleManagerClass.LocaleManagerClass.UpdateApplicationLanguage();
				}
				this.SharedGameSettingsClass.Sound.Settings.TryForceApplyDiff(this.TempSettings.Sound);
				this.SharedGameSettingsClass.PostFx.Settings.TryForceApplyDiff(this.TempSettings.PostFx);
				this.SharedGameSettingsClass.Graphics.Settings.TryForceApplyDiff(this.TempSettings.Graphics);
				this.SharedGameSettingsClass.Control.Settings.TryForceApplyDiff(this.TempSettings.Control);
				this.GesturesStorage.Rollback();
			}

			// Token: 0x060152A1 RID: 86689 RVA: 0x0070D408 File Offset: 0x0070B608
			public void method_12()
			{
				if (this.TempSettings == null)
				{
					this.TempSettings = SettingsScreen.GClass3895.GClass3853.CopyFromManager(this.SharedGameSettingsClass);
				}
				if (this.GesturesStorage == null)
				{
					this.GesturesStorage = new GClass3936(false, this.BackEndSession.Profile.Info.Side);
				}
			}

			// Token: 0x060152A2 RID: 86690 RVA: 0x0025DFFF File Offset: 0x0025C1FF
			[CompilerGenerated]
			public void method_13()
			{
				this.SaveSettings().HandleExceptions();
				base.CloseScreenForced();
			}

			// Token: 0x060152A3 RID: 86691 RVA: 0x0025E012 File Offset: 0x0025C212
			[CompilerGenerated]
			public void method_14()
			{
				this.method_11();
				base.CloseScreenForced();
			}

			// Token: 0x060152A4 RID: 86692 RVA: 0x0025E020 File Offset: 0x0025C220
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_15(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x04011E90 RID: 73360
			public readonly ISession BackEndSession;

			// Token: 0x04011E91 RID: 73361
			public SettingsScreen.GClass3895.GClass3853 TempSettings;

			// Token: 0x04011E92 RID: 73362
			public GClass3936 GesturesStorage;

			// Token: 0x04011E93 RID: 73363
			public SettingsScreen.ESettingsGroup CurrentGroup;

			// Token: 0x04011E94 RID: 73364
			public bool IgnoreScreenInterruptionCheck;

			// Token: 0x04011E95 RID: 73365
			[NonSerialized]
			public SharedGameSettingsClass SharedGameSettingsClass;

			// Token: 0x02003AE3 RID: 15075
			public class GClass3853
			{
				// Token: 0x0601620D RID: 90637 RVA: 0x0073C624 File Offset: 0x0073A824
				public static SettingsScreen.GClass3895.GClass3853 CopyFromManager(SharedGameSettingsClass manager)
				{
					return new SettingsScreen.GClass3895.GClass3853
					{
						Game = manager.Game.Settings.Clone(),
						Sound = manager.Sound.Settings.Clone(),
						PostFx = manager.PostFx.Settings.Clone(),
						Graphics = manager.Graphics.Settings.Clone(),
						Control = manager.Control.Settings.Clone()
					};
				}

				// Token: 0x0601620E RID: 90638 RVA: 0x0073C6A4 File Offset: 0x0073A8A4
				public bool HasSameSettings(SharedGameSettingsClass manager)
				{
					return manager.Game.Settings.HasSameSettings(this.Game) && manager.Sound.Settings.HasSameSettings(this.Sound) && manager.PostFx.Settings.HasSameSettings(this.PostFx) && manager.Graphics.Settings.HasSameSettings(this.Graphics) && manager.Control.Settings.HasSameSettings(this.Control);
				}

				// Token: 0x0601620F RID: 90639 RVA: 0x0073C72C File Offset: 0x0073A92C
				public Task ApplyTo(SharedGameSettingsClass manager)
				{
					SettingsScreen.GClass3895.GClass3853.Struct1187 @struct;
					@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
					@struct.gclass3853_0 = this;
					@struct.manager = manager;
					@struct.int_0 = -1;
					@struct.asyncTaskMethodBuilder_0.Start<SettingsScreen.GClass3895.GClass3853.Struct1187>(ref @struct);
					return @struct.asyncTaskMethodBuilder_0.Task;
				}

				// Token: 0x04012CCE RID: 77006
				public GClass1085 Game;

				// Token: 0x04012CCF RID: 77007
				public SoundSettingsControllerClass Sound;

				// Token: 0x04012CD0 RID: 77008
				public GClass1083 PostFx;

				// Token: 0x04012CD1 RID: 77009
				public GraphicsSettingsClass Graphics;

				// Token: 0x04012CD2 RID: 77010
				public ControlSettingsClass Control;
			}
		}

		// Token: 0x020036D0 RID: 14032
		public class GClass3896 : SettingsScreen.GClass3895
		{
			// Token: 0x17003496 RID: 13462
			// (get) Token: 0x060152A5 RID: 86693 RVA: 0x0025E029 File Offset: 0x0025C229
			public override EShadingStateSwitcher ShadingType
			{
				get
				{
					return EShadingStateSwitcher.Default;
				}
			}

			// Token: 0x17003497 RID: 13463
			// (get) Token: 0x060152A6 RID: 86694 RVA: 0x0025E02C File Offset: 0x0025C22C
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003498 RID: 13464
			// (get) Token: 0x060152A7 RID: 86695 RVA: 0x0025E02F File Offset: 0x0025C22F
			public override EStateSwitcher ShowEnvironment
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003499 RID: 13465
			// (get) Token: 0x060152A8 RID: 86696 RVA: 0x0025E032 File Offset: 0x0025C232
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x1700349A RID: 13466
			// (get) Token: 0x060152A9 RID: 86697 RVA: 0x0025E035 File Offset: 0x0025C235
			public override EStateSwitcher ShowEnvironmentCamera
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x1700349B RID: 13467
			// (get) Token: 0x060152AA RID: 86698 RVA: 0x0025E038 File Offset: 0x0025C238
			public override bool IsUiBlockersActive
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060152AB RID: 86699 RVA: 0x0025E03B File Offset: 0x0025C23B
			public GClass3896(ISession backEndSession) : base(backEndSession)
			{
			}
		}

		// Token: 0x020036D1 RID: 14033
		public class GClass3897 : SettingsScreen.GClass3895
		{
			// Token: 0x060152AC RID: 86700 RVA: 0x0025E044 File Offset: 0x0025C244
			public GClass3897(ISession backEndSession) : base(backEndSession)
			{
			}

			// Token: 0x1700349C RID: 13468
			// (get) Token: 0x060152AD RID: 86701 RVA: 0x0025E04D File Offset: 0x0025C24D
			public override bool IsUiBlockersActive
			{
				get
				{
					return true;
				}
			}
		}

		// Token: 0x020036D2 RID: 14034
		public readonly struct Struct1190
		{
			// Token: 0x060152AE RID: 86702 RVA: 0x0025E050 File Offset: 0x0025C250
			public Struct1190(SettingsTab tab, UIAnimatedToggleSpawner toggle)
			{
				this.Tab = tab;
				this.Toggle = toggle;
			}

			// Token: 0x04011E96 RID: 73366
			public readonly SettingsTab Tab;

			// Token: 0x04011E97 RID: 73367
			public readonly UIAnimatedToggleSpawner Toggle;
		}

		// Token: 0x020036D3 RID: 14035
		[CompilerGenerated]
		[Serializable]
		public class Class3240
		{
			// Token: 0x060152B1 RID: 86705 RVA: 0x0025E074 File Offset: 0x0025C274
			public void method_0()
			{
			}

			// Token: 0x04011E98 RID: 73368
			public static readonly SettingsScreen.Class3240 class3240_0 = new SettingsScreen.Class3240();

			// Token: 0x04011E99 RID: 73369
			public static Action action_0;
		}

		// Token: 0x020036D4 RID: 14036
		[CompilerGenerated]
		public class Class3241
		{
			// Token: 0x060152B3 RID: 86707 RVA: 0x0025E07E File Offset: 0x0025C27E
			public void method_0(bool isOn)
			{
				if (isOn)
				{
					this.settingsScreen_0.method_8(this.key);
				}
			}

			// Token: 0x060152B4 RID: 86708 RVA: 0x0025E094 File Offset: 0x0025C294
			public void method_1()
			{
				this.value.Tab.OnLoadingInProgress -= this.settingsScreen_0.method_5;
			}

			// Token: 0x04011E9A RID: 73370
			public SettingsScreen.ESettingsGroup key;

			// Token: 0x04011E9B RID: 73371
			public SettingsScreen.Struct1190 value;

			// Token: 0x04011E9C RID: 73372
			public SettingsScreen settingsScreen_0;
		}

		// Token: 0x020036D5 RID: 14037
		[CompilerGenerated]
		public class Class3242
		{
			// Token: 0x060152B6 RID: 86710 RVA: 0x0025E0BF File Offset: 0x0025C2BF
			public void method_0(IResult result)
			{
				if (result.Succeed)
				{
					this.profileInfo.GroupInviteRestriction = this.toggleEnabled;
				}
			}

			// Token: 0x04011E9D RID: 73373
			public InfoClass profileInfo;

			// Token: 0x04011E9E RID: 73374
			public bool toggleEnabled;
		}

		// Token: 0x020036D6 RID: 14038
		[CompilerGenerated]
		public class Class3243
		{
			// Token: 0x060152B8 RID: 86712 RVA: 0x0025E0E2 File Offset: 0x0025C2E2
			public void method_0(IResult result)
			{
				if (result.Succeed)
				{
					this.profileInfo.SelectedMemberCategory = this.value;
				}
			}

			// Token: 0x04011E9F RID: 73375
			public InfoClass profileInfo;

			// Token: 0x04011EA0 RID: 73376
			public EMemberCategory value;
		}
	}
}
