using System;
using Comfort.Common;
using EFT;
using EFT.UI;
using EFT.UI.Screens;

// Token: 0x02001FBE RID: 8126
public class CurrentScreenSingletonClass : UserInterfaceClass<EEftScreenType>
{
	// Token: 0x170029CF RID: 10703
	// (get) Token: 0x0600FA9A RID: 64154 RVA: 0x00221485 File Offset: 0x0021F685
	public static CurrentScreenSingletonClass Instance
	{
		get
		{
			CurrentScreenSingletonClass result;
			if ((result = CurrentScreenSingletonClass.CurrentScreenSingletonClass) == null)
			{
				result = (CurrentScreenSingletonClass.CurrentScreenSingletonClass = new CurrentScreenSingletonClass());
			}
			return result;
		}
	}

	// Token: 0x170029D0 RID: 10704
	// (set) Token: 0x0600FA9C RID: 64156 RVA: 0x002214A3 File Offset: 0x0021F6A3
	public override GInterface495<EEftScreenType> CurrentBaseScreenController
	{
		set
		{
			base.CurrentBaseScreenController = value;
			if (this.CurrentBaseScreenController == null)
			{
				PreloaderUI instance = MonoBehaviourSingleton<PreloaderUI>.Instance;
				if (instance == null)
				{
					return;
				}
				instance.SetMenuTaskBarVisibility(false);
			}
		}
	}

	// Token: 0x0600FA9D RID: 64157 RVA: 0x002214C4 File Offset: 0x0021F6C4
	public void InitChatScreen(Action openChatAction)
	{
		this.Action_1 = openChatAction;
	}

	// Token: 0x0600FA9E RID: 64158 RVA: 0x002214CD File Offset: 0x0021F6CD
	public void OpenChatScreen()
	{
		if (MonoBehaviourSingleton<CommonUI>.Instantiated && !MonoBehaviourSingleton<CommonUI>.Instance.ChatScreen.gameObject.activeSelf)
		{
			Action action_ = this.Action_1;
			if (action_ == null)
			{
				return;
			}
			action_();
		}
	}

	// Token: 0x0400C09B RID: 49307
	[NonSerialized]
	public static CurrentScreenSingletonClass CurrentScreenSingletonClass;

	// Token: 0x0400C09C RID: 49308
	[NonSerialized]
	public Action Action_1;

	// Token: 0x020036E8 RID: 14056
	public abstract class GClass3861<T, U> : UserInterfaceClass<EEftScreenType>.GClass3860<T, U> where T : CurrentScreenSingletonClass.GClass3861<T, U> where U : BaseScreen<T, U, EEftScreenType>
	{
		// Token: 0x170034B8 RID: 13496
		// (get) Token: 0x06015303 RID: 86787 RVA: 0x0025E361 File Offset: 0x0025C561
		public virtual bool RotateEnvironment
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170034B9 RID: 13497
		// (get) Token: 0x06015304 RID: 86788 RVA: 0x0025E364 File Offset: 0x0025C564
		public virtual bool MainEnvironment
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170034BA RID: 13498
		// (get) Token: 0x06015305 RID: 86789 RVA: 0x0025E367 File Offset: 0x0025C567
		public virtual EShadingStateSwitcher ShadingType
		{
			get
			{
				return EShadingStateSwitcher.LastState;
			}
		}

		// Token: 0x170034BB RID: 13499
		// (get) Token: 0x06015306 RID: 86790 RVA: 0x0025E36A File Offset: 0x0025C56A
		public virtual EStateSwitcher MenuChatBarVisibility
		{
			get
			{
				return EStateSwitcher.Enabled;
			}
		}

		// Token: 0x170034BC RID: 13500
		// (get) Token: 0x06015307 RID: 86791 RVA: 0x0025E36D File Offset: 0x0025C56D
		public virtual EStateSwitcher TaskBarButtonsAvailability
		{
			get
			{
				return EStateSwitcher.LastState;
			}
		}

		// Token: 0x170034BD RID: 13501
		// (get) Token: 0x06015308 RID: 86792 RVA: 0x0025E370 File Offset: 0x0025C570
		public virtual string TaskBarButtonCustomTooltip
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170034BE RID: 13502
		// (get) Token: 0x06015309 RID: 86793 RVA: 0x0025E373 File Offset: 0x0025C573
		public virtual EStateSwitcher IgnorePlayerInput
		{
			get
			{
				return EStateSwitcher.Enabled;
			}
		}

		// Token: 0x170034BF RID: 13503
		// (get) Token: 0x0601530A RID: 86794 RVA: 0x0025E376 File Offset: 0x0025C576
		public virtual EStateSwitcher CameraBlur
		{
			get
			{
				return EStateSwitcher.Enabled;
			}
		}

		// Token: 0x170034C0 RID: 13504
		// (get) Token: 0x0601530B RID: 86795 RVA: 0x0025E379 File Offset: 0x0025C579
		public virtual EStateSwitcher ShowEnvironment
		{
			get
			{
				return EStateSwitcher.LastState;
			}
		}

		// Token: 0x170034C1 RID: 13505
		// (get) Token: 0x0601530C RID: 86796 RVA: 0x0025E37C File Offset: 0x0025C57C
		public virtual EStateSwitcher EnvironmentOverlay
		{
			get
			{
				return EStateSwitcher.Enabled;
			}
		}

		// Token: 0x170034C2 RID: 13506
		// (get) Token: 0x0601530D RID: 86797 RVA: 0x0025E37F File Offset: 0x0025C57F
		public virtual EStateSwitcher ShowEnvironmentCamera
		{
			get
			{
				return EStateSwitcher.LastState;
			}
		}

		// Token: 0x170034C3 RID: 13507
		// (get) Token: 0x0601530E RID: 86798 RVA: 0x0025E382 File Offset: 0x0025C582
		public virtual EStateSwitcher UnrestrictedFrameRate
		{
			get
			{
				return EStateSwitcher.Disabled;
			}
		}

		// Token: 0x0601530F RID: 86799 RVA: 0x0070DC14 File Offset: 0x0070BE14
		public override void PrepareEnvironment()
		{
			this.method_10();
			base.method_8(this.IgnorePlayerInput, new Action<bool>(GamePlayerOwner.SetIgnoreInput));
			PreloaderUI instance = MonoBehaviourSingleton<PreloaderUI>.Instance;
			if (instance != null)
			{
				base.method_8(this.MenuChatBarVisibility, new Action<bool>(instance.SetMenuTaskBarVisibility));
				base.method_9(this.TaskBarButtonsAvailability, new Action<bool, string>(instance.MenuTaskBar.SetButtonsInteractable), this.TaskBarButtonCustomTooltip);
			}
			if (!MonoBehaviourSingleton<EnvironmentUI>.Instantiated)
			{
				return;
			}
			EnvironmentUI instance2 = MonoBehaviourSingleton<EnvironmentUI>.Instance;
			base.method_8(this.ShowEnvironmentCamera, new Action<bool>(instance2.ShowCameraContainer));
			base.method_8(this.ShowEnvironment, new Action<bool>(instance2.ShowEnvironment));
			if (this.ShadingType != EShadingStateSwitcher.LastState)
			{
				instance2.ChangeShading((EShadingType)this.ShadingType);
			}
			base.method_8(this.EnvironmentOverlay, new Action<bool>(instance2.EnableOverlay));
			if (!instance2.IsActive)
			{
				return;
			}
			instance2.SetAsMain(this.MainEnvironment, this.RotateEnvironment);
		}

		// Token: 0x06015310 RID: 86800 RVA: 0x0025E385 File Offset: 0x0025C585
		public void method_10()
		{
			if (Singleton<SharedGameSettingsClass>.Instantiated)
			{
				base.method_8(this.UnrestrictedFrameRate, new Action<bool>(Singleton<SharedGameSettingsClass>.Instance.Graphics.Controller.ChangeFramerate));
			}
		}

		// Token: 0x06015311 RID: 86801 RVA: 0x0025E3B4 File Offset: 0x0025C5B4
		public GClass3861()
		{
		}
	}
}
