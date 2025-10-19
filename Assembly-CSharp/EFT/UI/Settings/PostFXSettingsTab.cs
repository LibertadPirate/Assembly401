using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Settings
{
	// Token: 0x02001FA6 RID: 8102
	public class PostFXSettingsTab : SettingsTab
	{
		// Token: 0x0600F9F5 RID: 63989 RVA: 0x005F6FF0 File Offset: 0x005F51F0
		public void Show(GClass1083 settings, SettingsScreen.GClass3895 screenController = null)
		{
			PostFXSettingsTab.Class3229 @class = new PostFXSettingsTab.Class3229();
			@class.screenController = screenController;
			this._postFXSettingsGroup = settings;
			this.method_0(this._postFXSettingsGroup);
			this._visualizeButton.gameObject.SetActive(GClass2340.InRaid && @class.screenController != null);
			if (@class.screenController == null)
			{
				return;
			}
			if (GClass2340.InRaid)
			{
				this._visualizeButton.OnClick.AddListener(new UnityAction(@class.method_0));
				this.UI.AddDisposable(new Action(this._visualizeButton.OnClick.RemoveAllListeners));
			}
		}

		// Token: 0x0600F9F6 RID: 63990 RVA: 0x005F7090 File Offset: 0x005F5290
		public void method_0(GClass1083 settings)
		{
			SettingsTab.BindNumberSliderToSetting(this._clarity, settings.Clarity, -100f, 100f);
			SettingsTab.BindNumberSliderToSetting(this._brightness, settings.Brightness, -100f, 100f);
			SettingsTab.BindNumberSliderToSetting(this._saturation, settings.Saturation, -100f, 100f);
			SettingsTab.BindNumberSliderToSetting(this._colorfulness, settings.Colorfulness, 0f, 100f);
			SettingsTab.BindNumberSliderToSetting(this._lumaSharpen, settings.LumaSharpen, 0f, 100f);
			SettingsTab.BindNumberSliderToSetting(this._adaptiveSharpen, settings.AdaptiveSharpen, 0f, 100f);
			SettingsTab.BindNumberSliderToSetting(this._filterIntensity, settings.Intensity, 0f, 100f);
			SettingsTab.BindNumberSliderToSetting(this._colorblindnessIntensity, settings.ColorBlindnessIntensity, 0f, 100f);
			base.ShowEnumDropDown<CC_Vintage.Filter>(this._colorGrading, settings.ColorFilterType, "colorgrading/", null);
			base.ShowEnumDropDown<GradingPostFX.ColorBlindMode>(this._colorblindnessType, settings.ColorBlindnessType, "colorblind/", null);
			SettingsTab.BindToggleToSetting(this._overallToggle, settings.EnablePostFx, null);
			this.UI.BindState<bool>(settings.EnablePostFx, new Action<bool>(this.method_1));
		}

		// Token: 0x0600F9F7 RID: 63991 RVA: 0x00220AC0 File Offset: 0x0021ECC0
		public override Task TakeSettingsFrom(SharedGameSettingsClass settingsManager)
		{
			this._postFXSettingsGroup.TakeSettingsFrom(settingsManager.PostFx.Default);
			return Task.CompletedTask;
		}

		// Token: 0x0600F9F8 RID: 63992 RVA: 0x005F71D4 File Offset: 0x005F53D4
		public void method_1(bool value)
		{
			CanvasGroup[] toggleRelatedCanvases = this._toggleRelatedCanvases;
			for (int i = 0; i < toggleRelatedCanvases.Length; i++)
			{
				toggleRelatedCanvases[i].SetUnlockStatus(value, true);
			}
		}

		// Token: 0x0400BFD1 RID: 49105
		[SerializeField]
		private UpdatableToggle _overallToggle;

		// Token: 0x0400BFD2 RID: 49106
		[SerializeField]
		private NumberSlider _brightness;

		// Token: 0x0400BFD3 RID: 49107
		[SerializeField]
		private NumberSlider _saturation;

		// Token: 0x0400BFD4 RID: 49108
		[SerializeField]
		private NumberSlider _clarity;

		// Token: 0x0400BFD5 RID: 49109
		[SerializeField]
		private NumberSlider _colorfulness;

		// Token: 0x0400BFD6 RID: 49110
		[SerializeField]
		private NumberSlider _lumaSharpen;

		// Token: 0x0400BFD7 RID: 49111
		[SerializeField]
		private NumberSlider _adaptiveSharpen;

		// Token: 0x0400BFD8 RID: 49112
		[SerializeField]
		private NumberSlider _filterIntensity;

		// Token: 0x0400BFD9 RID: 49113
		[SerializeField]
		private NumberSlider _colorblindnessIntensity;

		// Token: 0x0400BFDA RID: 49114
		[SerializeField]
		private DropDownBox _colorGrading;

		// Token: 0x0400BFDB RID: 49115
		[SerializeField]
		private DropDownBox _colorblindnessType;

		// Token: 0x0400BFDC RID: 49116
		[SerializeField]
		protected DefaultUIButton _visualizeButton;

		// Token: 0x0400BFDD RID: 49117
		[SerializeField]
		private CanvasGroup[] _toggleRelatedCanvases;

		// Token: 0x0400BFDE RID: 49118
		protected GClass1083 _postFXSettingsGroup;

		// Token: 0x020036C1 RID: 14017
		[CompilerGenerated]
		public class Class3229
		{
			// Token: 0x06015276 RID: 86646 RVA: 0x0070D0E4 File Offset: 0x0070B2E4
			public void method_0()
			{
				PostFXSettingsTab.Class3229.Struct1185 @struct;
				@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
				@struct.class3229_0 = this;
				@struct.int_0 = -1;
				@struct.asyncVoidMethodBuilder_0.Start<PostFXSettingsTab.Class3229.Struct1185>(ref @struct);
			}

			// Token: 0x04011E69 RID: 73321
			public SettingsScreen.GClass3895 screenController;

			// Token: 0x02003AE2 RID: 15074
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1185 : IAsyncStateMachine
			{
				// Token: 0x0601620B RID: 90635 RVA: 0x0073C548 File Offset: 0x0073A748
				public void MoveNext()
				{
					int num = this.int_0;
					PostFXSettingsTab.Class3229 @class = this.class3229_0;
					try
					{
						TaskAwaiter<bool> taskAwaiter_;
						if (num != 0)
						{
							@class.screenController.IgnoreScreenInterruptionCheck = true;
							taskAwaiter_ = CurrentScreenSingletonClass.Instance.TryReturnToRootScreen().GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								this.int_0 = 0;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<bool>, PostFXSettingsTab.Class3229.Struct1185>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter<bool>);
							this.int_0 = -1;
						}
						if (taskAwaiter_.GetResult())
						{
							MonoBehaviourSingleton<GameUI>.Instance.PostFXPreview.Show(@class.screenController);
						}
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncVoidMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncVoidMethodBuilder_0.SetResult();
				}

				// Token: 0x0601620C RID: 90636 RVA: 0x00269E16 File Offset: 0x00268016
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncVoidMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012CCA RID: 77002
				public int int_0;

				// Token: 0x04012CCB RID: 77003
				public AsyncVoidMethodBuilder asyncVoidMethodBuilder_0;

				// Token: 0x04012CCC RID: 77004
				public PostFXSettingsTab.Class3229 class3229_0;

				// Token: 0x04012CCD RID: 77005
				[NonSerialized]
				public TaskAwaiter<bool> TaskAwaiter_0;
			}
		}
	}
}
