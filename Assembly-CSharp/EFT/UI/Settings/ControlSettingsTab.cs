using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Gestures;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Settings
{
	// Token: 0x02001FA0 RID: 8096
	public class ControlSettingsTab : SettingsTab
	{
		// Token: 0x170029C9 RID: 10697
		// (get) Token: 0x0600F99A RID: 63898 RVA: 0x002207AB File Offset: 0x0021E9AB
		// (set) Token: 0x0600F99B RID: 63899 RVA: 0x002207B3 File Offset: 0x0021E9B3
		public bool CanPressEscape { get; set; }

		// Token: 0x0600F99C RID: 63900 RVA: 0x002207BC File Offset: 0x0021E9BC
		public void Awake()
		{
			this._controlButton.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_8));
		}

		// Token: 0x0600F99D RID: 63901 RVA: 0x005F410C File Offset: 0x005F230C
		public virtual void Show(ControlSettingsClass controlSettings, SoundSettingsControllerClass soundSettings, GClass3936 gesturesStorage, InfoClass profileInfo, GClass2197 customization, bool isUiBlockersActive)
		{
			this.controlSettingsClass = controlSettings;
			this.soundSettingsControllerClass = soundSettings;
			this.gclass3936_0 = gesturesStorage;
			this.infoClass = profileInfo;
			this.gclass2197_0 = customization;
			this.bool_1 = isUiBlockersActive;
			this._controlButton.SpawnedObject.isOn = true;
			this._gesturesButton.SpawnedObject.isOn = false;
			this.bool_0 = false;
			SettingsTab.BindToggleToSetting(this._invertedXAxis, this.controlSettingsClass.InvertedXAxis, null);
			SettingsTab.BindToggleToSetting(this._invertedYAxis, this.controlSettingsClass.InvertedYAxis, null);
			SettingsTab.BindNumberSliderToSetting(this._mouseSensitivity, this.controlSettingsClass.MouseSensitivity, 0.1f, 5f, "F3");
			SettingsTab.BindNumberSliderToSetting(this._mouseSensitivityAiming, this.controlSettingsClass.MouseAimingSensitivity, 0.1f, 5f, "F3");
			SettingsTab.BindNumberSliderToSetting(this._doubleClickTimeout, this.controlSettingsClass.DoubleClickTimeout, 0.3f, 1f, "F2");
			SettingsTab.BindNumberSliderToSetting(this._opticSensitivity, this.controlSettingsClass.OpticSensitivity, 1f, 5f, "F2");
			this.ShowBindings();
			this.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.ShowBindings)));
			this._controlButton.Boolean_0 = true;
			this._gesturesButton.SpawnedObject.interactable = !isUiBlockersActive;
			this.UI.SubscribeEvent<bool>(this._gesturesButton.SpawnedObject.onValueChanged, new UnityAction<bool>(this.method_0));
		}

		// Token: 0x0600F99E RID: 63902 RVA: 0x002207DF File Offset: 0x0021E9DF
		public void method_0(bool isOn)
		{
			this._gesturesPanel.SetActive(isOn);
			if (isOn)
			{
				this.method_5().HandleExceptions();
			}
		}

		// Token: 0x0600F99F RID: 63903 RVA: 0x005F42A4 File Offset: 0x005F24A4
		public virtual void ShowBindings()
		{
			this.CanPressEscape = true;
			this.method_4();
			AxisGroup[] array = this.controlSettingsClass.UserAxisBindings.Value.Where(new Func<AxisGroup, bool>(this.method_9)).ToArray<AxisGroup>();
			this._axisControls = new List<CommandAxisPair>(array.Length);
			foreach (AxisGroup axis in array)
			{
				this.method_1(axis, true);
				this.method_1(axis, false);
			}
			Dictionary<string, EPressType> pressTypes = GClass866<EPressType>.Values.ToDictionary(new Func<EPressType, string>(ControlSettingsTab.Class3209.class3209_0.method_0), new Func<EPressType, EPressType>(ControlSettingsTab.Class3209.class3209_0.method_1));
			KeyGroup[] array3 = this.controlSettingsClass.UserKeyBindings.Value.Where(new Func<KeyGroup, bool>(this.method_10)).ToArray<KeyGroup>();
			this._keyControls = new List<CommandKeyPair>(array3.Length);
			foreach (KeyGroup keyGroup in array3)
			{
				CommandKeyPair commandKeyPair = UnityEngine.Object.Instantiate<CommandKeyPair>(this._commandKeyPairTemplate, this._commandsContainer, false);
				commandKeyPair.name = keyGroup.keyName.ToStringNoBox<EGameKey>();
				commandKeyPair.gameObject.SetActive(true);
				commandKeyPair.Show(keyGroup, pressTypes, !this.egameKey_1.Contains(keyGroup.keyName));
				CommandKeyPair commandKeyPair2 = commandKeyPair;
				commandKeyPair2.action_0 = (Action)Delegate.Combine(commandKeyPair2.action_0, new Action(this.method_11));
				CommandKeyPair commandKeyPair3 = commandKeyPair;
				commandKeyPair3.func_0 = (Func<KeyGroup, InputSource, bool, bool>)Delegate.Combine(commandKeyPair3.func_0, new Func<KeyGroup, InputSource, bool, bool>(this.method_2));
				this.list_2.Add(commandKeyPair.gameObject);
				this._keyControls.Add(commandKeyPair);
			}
		}

		// Token: 0x0600F9A0 RID: 63904 RVA: 0x002207FB File Offset: 0x0021E9FB
		public override Task TakeSettingsFrom(SharedGameSettingsClass settingsManager)
		{
			this.controlSettingsClass.TakeSettingsFrom(settingsManager.Control.Default);
			this.gclass3936_0.Reset();
			return Task.CompletedTask;
		}

		// Token: 0x0600F9A1 RID: 63905 RVA: 0x005F4478 File Offset: 0x005F2678
		public override void OnTabSelected()
		{
			foreach (CommandKeyPair commandKeyPair in this._keyControls)
			{
				EGameKey keyName = commandKeyPair.KeyGroup.keyName;
				if (keyName - EGameKey.PushToTalk <= 1)
				{
					ControlSettingsTab.smethod_1(commandKeyPair.gameObject, !this.soundSettingsControllerClass.VoipEnabled, "Voip/DisabledNotification");
				}
			}
		}

		// Token: 0x0600F9A2 RID: 63906 RVA: 0x005F44FC File Offset: 0x005F26FC
		public void method_1(AxisGroup axis, bool positive)
		{
			CommandAxisPair commandAxisPair = UnityEngine.Object.Instantiate<CommandAxisPair>(this._commandAxisPairTemplate, this._commandsContainer, false);
			commandAxisPair.name = axis.axisName.ToStringNoBox<EAxis>();
			commandAxisPair.gameObject.SetActive(true);
			commandAxisPair.Show(axis, positive);
			CommandAxisPair commandAxisPair2 = commandAxisPair;
			commandAxisPair2.action_0 = (Action)Delegate.Combine(commandAxisPair2.action_0, new Action(this.method_12));
			CommandAxisPair commandAxisPair3 = commandAxisPair;
			commandAxisPair3.action_1 = (Action<AxisGroup, InputSource, bool>)Delegate.Combine(commandAxisPair3.action_1, new Action<AxisGroup, InputSource, bool>(this.method_3));
			this.list_2.Add(commandAxisPair.gameObject);
			this._axisControls.Add(commandAxisPair);
		}

		// Token: 0x0600F9A3 RID: 63907 RVA: 0x005F45A4 File Offset: 0x005F27A4
		public bool method_2(KeyGroup keyGroup, InputSource input, bool full)
		{
			if (input.IsEmpty)
			{
				return true;
			}
			bool flag = true;
			foreach (CommandKeyPair commandKeyPair in this._keyControls)
			{
				if (!commandKeyPair.KeyGroup.Equals(keyGroup))
				{
					int num = commandKeyPair.ConflictIndex(input);
					if (num >= 0)
					{
						if (!keyGroup.keyName.IsPressTypeSelectionAllowed())
						{
							goto IL_81;
						}
						if (keyGroup.variants.Any(new Func<InputSource, bool>(ControlSettingsTab.Class3209.class3209_0.method_2)))
						{
							goto IL_81;
						}
						bool flag2 = commandKeyPair.DropdownAvailable;
						IL_82:
						bool flag3;
						if ((flag3 = flag2) && keyGroup.pressType != commandKeyPair.KeyGroup.pressType)
						{
							continue;
						}
						flag = !flag3;
						if (full || !flag3)
						{
							commandKeyPair.ResetInput(num);
							continue;
						}
						continue;
						IL_81:
						flag2 = false;
						goto IL_82;
					}
				}
			}
			if (full)
			{
				foreach (CommandAxisPair commandAxisPair in this._axisControls)
				{
					int num2 = commandAxisPair.ConflictIndex(input);
					if (num2 >= 0)
					{
						commandAxisPair.ResetInput(num2);
					}
				}
			}
			if (full || flag)
			{
				this.CanPressEscape = true;
			}
			return flag;
		}

		// Token: 0x0600F9A4 RID: 63908 RVA: 0x005F46F4 File Offset: 0x005F28F4
		public void method_3(AxisGroup axisGroup, InputSource input, bool positive)
		{
			if (input.IsEmpty)
			{
				return;
			}
			foreach (CommandAxisPair commandAxisPair in this._axisControls)
			{
				if (!commandAxisPair.AxisGroup.Equals(axisGroup) || positive != commandAxisPair.Positive)
				{
					int num = commandAxisPair.ConflictIndex(input);
					if (num >= 0)
					{
						commandAxisPair.ResetInput(num);
					}
				}
			}
			foreach (CommandKeyPair commandKeyPair in this._keyControls)
			{
				int num2 = commandKeyPair.ConflictIndex(input);
				if (num2 >= 0)
				{
					commandKeyPair.ResetInput(num2);
				}
			}
			this.CanPressEscape = true;
		}

		// Token: 0x0600F9A5 RID: 63909 RVA: 0x005F47D0 File Offset: 0x005F29D0
		public override void Close()
		{
			foreach (CommandKeyPair commandKeyPair in this._keyControls)
			{
				commandKeyPair.Close();
			}
			if (this.phraseSpeakerClass != null)
			{
				this.phraseSpeakerClass.OnPhraseTold -= ControlSettingsTab.smethod_0;
				this.phraseSpeakerClass = null;
			}
			this._gesturesMenu.Close();
			this.method_4();
			base.Close();
		}

		// Token: 0x0600F9A6 RID: 63910 RVA: 0x005F4860 File Offset: 0x005F2A60
		public void method_4()
		{
			foreach (GameObject obj in this.list_2)
			{
				UnityEngine.Object.Destroy(obj);
			}
			this.list_2.Clear();
		}

		// Token: 0x0600F9A7 RID: 63911 RVA: 0x005F48BC File Offset: 0x005F2ABC
		public Task method_5()
		{
			ControlSettingsTab.Struct1178 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.controlSettingsTab_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ControlSettingsTab.Struct1178>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F9A8 RID: 63912 RVA: 0x005F4900 File Offset: 0x005F2B00
		public Task method_6(PhraseSpeakerClass speaker, string voice)
		{
			ControlSettingsTab.Struct1179 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.controlSettingsTab_0 = this;
			@struct.speaker = speaker;
			@struct.voice = voice;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ControlSettingsTab.Struct1179>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F9A9 RID: 63913 RVA: 0x00220823 File Offset: 0x0021EA23
		public static void smethod_0(EPhraseTrigger arg1, TaggedClip clip, TagBank arg3, PhraseSpeakerClass arg4)
		{
			if (Singleton<GUISounds>.Instantiated)
			{
				Singleton<GUISounds>.Instance.ForcePlaySound(clip.Clip).HandleExceptions();
			}
		}

		// Token: 0x0600F9AA RID: 63914 RVA: 0x005F4954 File Offset: 0x005F2B54
		public void method_7(int item)
		{
			if (!this.bool_0)
			{
				return;
			}
			EPhraseTrigger ephraseTrigger = (EPhraseTrigger)item;
			if (ephraseTrigger == EPhraseTrigger.MumblePhrase)
			{
				ephraseTrigger = ((UnityEngine.Random.value > 0.5f) ? EPhraseTrigger.OnFight : EPhraseTrigger.OnMutter);
			}
			this.phraseSpeakerClass.PlayDirectRandom(ephraseTrigger);
		}

		// Token: 0x0600F9AB RID: 63915 RVA: 0x00220841 File Offset: 0x0021EA41
		public static void smethod_1(GameObject objectToLock, bool locked, string reason)
		{
			objectToLock.GetOrAddComponent<CanvasGroup>();
			HoverTooltipArea orAddComponent = objectToLock.GetOrAddComponent<HoverTooltipArea>();
			orAddComponent.SetUnlockStatus(!locked);
			orAddComponent.SetMessageText(reason, false);
		}

		// Token: 0x0600F9AD RID: 63917 RVA: 0x00220861 File Offset: 0x0021EA61
		[CompilerGenerated]
		public void method_8(bool isOn)
		{
			this._controlPanel.SetActive(isOn);
		}

		// Token: 0x0600F9AE RID: 63918 RVA: 0x0022086F File Offset: 0x0021EA6F
		[CompilerGenerated]
		public bool method_9(AxisGroup x)
		{
			return !this.eaxis_0.Contains(x.axisName);
		}

		// Token: 0x0600F9AF RID: 63919 RVA: 0x00220885 File Offset: 0x0021EA85
		[CompilerGenerated]
		public bool method_10(KeyGroup x)
		{
			return !this.egameKey_0.Contains(x.keyName);
		}

		// Token: 0x0600F9B0 RID: 63920 RVA: 0x0022089B File Offset: 0x0021EA9B
		[CompilerGenerated]
		public void method_11()
		{
			this.CanPressEscape = false;
		}

		// Token: 0x0600F9B1 RID: 63921 RVA: 0x002208A4 File Offset: 0x0021EAA4
		[CompilerGenerated]
		public void method_12()
		{
			this.CanPressEscape = false;
		}

		// Token: 0x0600F9B2 RID: 63922 RVA: 0x002208AD File Offset: 0x0021EAAD
		[CompilerGenerated]
		public void method_13([TupleElementNames(new string[]
		{
			"actionId",
			"aggressive"
		})] ValueTuple<int, bool> x)
		{
			this.method_7(x.Item1);
		}

		// Token: 0x0400BF28 RID: 48936
		[SerializeField]
		private CommandKeyPair _commandKeyPairTemplate;

		// Token: 0x0400BF29 RID: 48937
		[SerializeField]
		private CommandAxisPair _commandAxisPairTemplate;

		// Token: 0x0400BF2A RID: 48938
		[SerializeField]
		private RectTransform _commandsContainer;

		// Token: 0x0400BF2B RID: 48939
		[SerializeField]
		private NumberSlider _mouseSensitivity;

		// Token: 0x0400BF2C RID: 48940
		[SerializeField]
		private NumberSlider _mouseSensitivityAiming;

		// Token: 0x0400BF2D RID: 48941
		[SerializeField]
		private NumberSlider _doubleClickTimeout;

		// Token: 0x0400BF2E RID: 48942
		[SerializeField]
		private NumberSlider _opticSensitivity;

		// Token: 0x0400BF2F RID: 48943
		[SerializeField]
		private UpdatableToggle _invertedXAxis;

		// Token: 0x0400BF30 RID: 48944
		[SerializeField]
		private UpdatableToggle _invertedYAxis;

		// Token: 0x0400BF31 RID: 48945
		[SerializeField]
		[Space]
		private UIAnimatedToggleSpawner _controlButton;

		// Token: 0x0400BF32 RID: 48946
		[SerializeField]
		private UIAnimatedToggleSpawner _gesturesButton;

		// Token: 0x0400BF33 RID: 48947
		[SerializeField]
		[Space]
		private GameObject _controlPanel;

		// Token: 0x0400BF34 RID: 48948
		[SerializeField]
		private GameObject _gesturesPanel;

		// Token: 0x0400BF35 RID: 48949
		[SerializeField]
		private GesturesMenu _gesturesMenu;

		// Token: 0x0400BF36 RID: 48950
		private readonly List<GameObject> list_2 = new List<GameObject>();

		// Token: 0x0400BF37 RID: 48951
		protected List<CommandKeyPair> _keyControls;

		// Token: 0x0400BF38 RID: 48952
		protected List<CommandAxisPair> _axisControls;

		// Token: 0x0400BF39 RID: 48953
		private ControlSettingsClass controlSettingsClass;

		// Token: 0x0400BF3A RID: 48954
		private SoundSettingsControllerClass soundSettingsControllerClass;

		// Token: 0x0400BF3B RID: 48955
		private readonly EGameKey[] egameKey_0 = new EGameKey[]
		{
			EGameKey.F1,
			EGameKey.F2,
			EGameKey.F3,
			EGameKey.F4,
			EGameKey.F5,
			EGameKey.F6,
			EGameKey.F7,
			EGameKey.F8,
			EGameKey.F9,
			EGameKey.F10,
			EGameKey.F11,
			EGameKey.F12,
			EGameKey.DoubleF1,
			EGameKey.DoubleF2,
			EGameKey.DoubleF3,
			EGameKey.DoubleF4,
			EGameKey.DoubleF5,
			EGameKey.DoubleF6,
			EGameKey.DoubleF7,
			EGameKey.DoubleF8,
			EGameKey.DoubleF9,
			EGameKey.DoubleF10,
			EGameKey.DoubleF11,
			EGameKey.DoubleF12,
			EGameKey.Escape,
			EGameKey.Enter,
			EGameKey.HighThrow,
			EGameKey.LowThrow,
			EGameKey.PressSlot4,
			EGameKey.PressSlot5,
			EGameKey.PressSlot6,
			EGameKey.PressSlot7,
			EGameKey.PressSlot8,
			EGameKey.PressSlot9,
			EGameKey.PressSlot0,
			EGameKey.PressThrowGrenade,
			EGameKey.ReleaseTactical,
			EGameKey.ChangePointOfView
		};

		// Token: 0x0400BF3C RID: 48956
		private readonly EGameKey[] egameKey_1 = new EGameKey[0];

		// Token: 0x0400BF3D RID: 48957
		private readonly EAxis[] eaxis_0 = new EAxis[]
		{
			EAxis.LookX,
			EAxis.LookY,
			EAxis.TurnX,
			EAxis.TurnY
		};

		// Token: 0x0400BF3E RID: 48958
		private GClass3936 gclass3936_0;

		// Token: 0x0400BF3F RID: 48959
		private PhraseSpeakerClass phraseSpeakerClass;

		// Token: 0x0400BF40 RID: 48960
		private bool bool_0;

		// Token: 0x0400BF41 RID: 48961
		private InfoClass infoClass;

		// Token: 0x0400BF42 RID: 48962
		private GClass2197 gclass2197_0;

		// Token: 0x0400BF43 RID: 48963
		private bool bool_1;

		// Token: 0x0400BF44 RID: 48964
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x020036A8 RID: 13992
		[CompilerGenerated]
		[Serializable]
		public class Class3209
		{
			// Token: 0x060151F7 RID: 86519 RVA: 0x0025D7EF File Offset: 0x0025B9EF
			public string method_0(EPressType pressType)
			{
				return pressType.Localized(EStringCase.None);
			}

			// Token: 0x060151F8 RID: 86520 RVA: 0x0025D7F8 File Offset: 0x0025B9F8
			public EPressType method_1(EPressType pressType)
			{
				return pressType;
			}

			// Token: 0x060151F9 RID: 86521 RVA: 0x0025D7FB File Offset: 0x0025B9FB
			public bool method_2(InputSource variant)
			{
				return variant.isAxis;
			}

			// Token: 0x04011E05 RID: 73221
			public static readonly ControlSettingsTab.Class3209 class3209_0 = new ControlSettingsTab.Class3209();

			// Token: 0x04011E06 RID: 73222
			public static Func<EPressType, string> func_0;

			// Token: 0x04011E07 RID: 73223
			public static Func<EPressType, EPressType> func_1;

			// Token: 0x04011E08 RID: 73224
			public static Func<InputSource, bool> func_2;
		}

		// Token: 0x020036A9 RID: 13993
		[CompilerGenerated]
		public class Class3210
		{
			// Token: 0x060151FB RID: 86523 RVA: 0x0025D80B File Offset: 0x0025BA0B
			public void method_0()
			{
				this.token.Release();
			}

			// Token: 0x04011E09 RID: 73225
			public DependencyGraphClass<IEasyBundle>.GClass1661 token;
		}
	}
}
