using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Screens;
using UnityEngine;

// Token: 0x02001FC5 RID: 8133
public class UserInterfaceClass<T> : GInterface496 where T : struct, Enum
{
	// Token: 0x14000418 RID: 1048
	// (add) Token: 0x0600FAB0 RID: 64176 RVA: 0x005F955C File Offset: 0x005F775C
	// (remove) Token: 0x0600FAB1 RID: 64177 RVA: 0x005F9594 File Offset: 0x005F7794
	public event Action<T> OnScreenChanged
	{
		[CompilerGenerated]
		add
		{
			Action<T> action = this.Action_0;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<T> action = this.Action_0;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170029D9 RID: 10713
	// (get) Token: 0x0600FAB2 RID: 64178 RVA: 0x002214FC File Offset: 0x0021F6FC
	public GInterface494<T> CurrentScreenController
	{
		get
		{
			return this.Ginterface495_0;
		}
	}

	// Token: 0x170029DA RID: 10714
	// (get) Token: 0x0600FAB3 RID: 64179 RVA: 0x005F95CC File Offset: 0x005F77CC
	public T RootScreenType
	{
		get
		{
			GInterface495<T> currentBaseScreenController = this.CurrentBaseScreenController;
			if (currentBaseScreenController == null)
			{
				return default(T);
			}
			return currentBaseScreenController.RootScreen.ScreenType;
		}
	}

	// Token: 0x170029DB RID: 10715
	// (get) Token: 0x0600FAB4 RID: 64180 RVA: 0x00221504 File Offset: 0x0021F704
	// (set) Token: 0x0600FAB5 RID: 64181 RVA: 0x005F95F8 File Offset: 0x005F77F8
	public virtual GInterface495<T> CurrentBaseScreenController
	{
		get
		{
			return this.Ginterface495_0;
		}
		set
		{
			if (this.Ginterface495_0 == value)
			{
				return;
			}
			this.Ginterface495_0 = value;
			Action<T> action_ = this.Action_0;
			if (action_ == null)
			{
				return;
			}
			GInterface495<T> ginterface495_ = this.Ginterface495_0;
			action_((ginterface495_ != null) ? ginterface495_.ScreenType : default(T));
		}
	}

	// Token: 0x170029DC RID: 10716
	// (get) Token: 0x0600FAB6 RID: 64182 RVA: 0x0022150C File Offset: 0x0021F70C
	public Enum CurrentScreenType
	{
		get
		{
			return this.Ginterface495_0.ScreenType;
		}
	}

	// Token: 0x0600FAB7 RID: 64183 RVA: 0x0022151E File Offset: 0x0021F71E
	public UserInterfaceClass()
	{
		UserInterfaceClass<T>.Gclass3858_0 = this;
		Singleton<GInterface496>.Create(this);
		this.method_0();
	}

	// Token: 0x0600FAB8 RID: 64184 RVA: 0x00221543 File Offset: 0x0021F743
	public void method_0()
	{
	}

	// Token: 0x0600FAB9 RID: 64185 RVA: 0x00221545 File Offset: 0x0021F745
	public Task<bool> CloseAllScreens(bool forced)
	{
		return this.method_3(forced);
	}

	// Token: 0x0600FABA RID: 64186 RVA: 0x0022154E File Offset: 0x0021F74E
	public void SetInputNode(InputNode inputNode)
	{
		this.InputNode_0 = inputNode;
	}

	// Token: 0x0600FABB RID: 64187 RVA: 0x005F9640 File Offset: 0x005F7840
	public void ReleaseScreen<TController, TScreen>(T screenType, BaseScreen<TController, TScreen, T> screen) where TController : UserInterfaceClass<T>.GClass3860<TController, TScreen> where TScreen : BaseScreen<TController, TScreen, T>
	{
		UIScreen uiscreen;
		if (this.Dictionary_0.TryGetValue(screenType, out uiscreen) && uiscreen == screen)
		{
			this.Dictionary_0.Remove(screenType);
		}
	}

	// Token: 0x0600FABC RID: 64188 RVA: 0x00221557 File Offset: 0x0021F757
	public void RegisterScreen<TController, TScreen>(T screenType, BaseScreen<TController, TScreen, T> screen) where TController : UserInterfaceClass<T>.GClass3860<TController, TScreen> where TScreen : BaseScreen<TController, TScreen, T>
	{
		this.Dictionary_0[screenType] = screen;
	}

	// Token: 0x0600FABD RID: 64189 RVA: 0x00221566 File Offset: 0x0021F766
	public bool method_1<U, V>(V screen) where U : UserInterfaceClass<T>.GClass3860<U, V> where V : BaseScreen<U, V, T>
	{
		if (this.InputNode_0 == null)
		{
			return false;
		}
		this.InputNode_0.Add(screen);
		return true;
	}

	// Token: 0x0600FABE RID: 64190 RVA: 0x0022158A File Offset: 0x0021F78A
	public bool method_2<U, V>(V screen) where U : UserInterfaceClass<T>.GClass3860<U, V> where V : BaseScreen<U, V, T>
	{
		if (this.InputNode_0 == null)
		{
			return false;
		}
		this.InputNode_0.Remove(screen);
		return true;
	}

	// Token: 0x0600FABF RID: 64191 RVA: 0x002215AE File Offset: 0x0021F7AE
	public Task<bool> TryCloseAllScreens()
	{
		return this.method_3(false);
	}

	// Token: 0x0600FAC0 RID: 64192 RVA: 0x002215B7 File Offset: 0x0021F7B7
	public void CloseAllScreensForced()
	{
		this.method_3(true).HandleExceptions();
	}

	// Token: 0x0600FAC1 RID: 64193 RVA: 0x002215C5 File Offset: 0x0021F7C5
	public void CloseCurrentScreenForced()
	{
		this.CurrentBaseScreenController.CloseScreenForced();
	}

	// Token: 0x0600FAC2 RID: 64194 RVA: 0x005F9670 File Offset: 0x005F7870
	public Task<bool> ShowScreenSequence(bool rootFirstScreen, bool queueLastScreen, params GInterface495<T>[] controllers)
	{
		UserInterfaceClass<T>.Struct1201 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass3858_0 = this;
		@struct.rootFirstScreen = rootFirstScreen;
		@struct.queueLastScreen = queueLastScreen;
		@struct.controllers = controllers;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<UserInterfaceClass<T>.Struct1201>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600FAC3 RID: 64195 RVA: 0x005F96CC File Offset: 0x005F78CC
	public void ToggleScreen(T screenType, Action showAction = null)
	{
		UserInterfaceClass<T>.Class3251 @class = new UserInterfaceClass<T>.Class3251();
		@class.gclass3858_0 = this;
		@class.screenType = screenType;
		@class.showAction = showAction;
		using (GClass4062.BeginSampleWithToken("ScreenManager.ToggleScreen", "ToggleScreen"))
		{
			@class.method_0().HandleExceptions();
		}
	}

	// Token: 0x0600FAC4 RID: 64196 RVA: 0x005F9730 File Offset: 0x005F7930
	public bool CheckCurrentScreen(T screenType)
	{
		if (this.CurrentBaseScreenController == null)
		{
			return false;
		}
		T screenType2 = this.CurrentBaseScreenController.ScreenType;
		return screenType2.Equals(screenType);
	}

	// Token: 0x0600FAC5 RID: 64197 RVA: 0x002215D2 File Offset: 0x0021F7D2
	public Task<bool> TryReturnToKeyScreen()
	{
		if (this.CurrentBaseScreenController != null)
		{
			return this.CurrentBaseScreenController.ShowPreviousKeyScreen();
		}
		return Task.FromResult<bool>(true);
	}

	// Token: 0x0600FAC6 RID: 64198 RVA: 0x002215EE File Offset: 0x0021F7EE
	public Task<bool> TryReturnToRootScreen()
	{
		if (this.CurrentBaseScreenController != null)
		{
			return this.CurrentBaseScreenController.ReturnToRootScreen();
		}
		return Task.FromResult<bool>(true);
	}

	// Token: 0x0600FAC7 RID: 64199 RVA: 0x005F9768 File Offset: 0x005F7968
	public Task<bool> method_3(bool forced)
	{
		UserInterfaceClass<T>.Struct1200 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass3858_0 = this;
		@struct.forced = forced;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<UserInterfaceClass<T>.Struct1200>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600FAC8 RID: 64200 RVA: 0x0022160A File Offset: 0x0021F80A
	private bool TryGetScreen(T screenType, out UIScreen screen)
	{
		return this.Dictionary_0.TryGetValue(screenType, out screen);
	}

	// Token: 0x0400C0AF RID: 49327
	[NonSerialized]
	public static UserInterfaceClass<T> Gclass3858_0;

	// Token: 0x0400C0B0 RID: 49328
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_0;

	// Token: 0x0400C0B1 RID: 49329
	[NonSerialized]
	public Dictionary<T, UIScreen> Dictionary_0 = GClass866<T>.GetDictWith<UIScreen>();

	// Token: 0x0400C0B2 RID: 49330
	[NonSerialized]
	public InputNode InputNode_0;

	// Token: 0x0400C0B3 RID: 49331
	[NonSerialized]
	public GInterface495<T> Ginterface495_0;

	// Token: 0x020036E9 RID: 14057
	public abstract class GClass3860<U, V> : GInterface495<T>, GInterface494<T> where U : UserInterfaceClass<T>.GClass3860<U, V> where V : BaseScreen<U, V, T>
	{
		// Token: 0x140004B0 RID: 1200
		// (add) Token: 0x06015312 RID: 86802 RVA: 0x0070DD10 File Offset: 0x0070BF10
		// (remove) Token: 0x06015313 RID: 86803 RVA: 0x0070DD48 File Offset: 0x0070BF48
		public event Action OnClose
		{
			[CompilerGenerated]
			add
			{
				Action action = this.Action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.Action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.Action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.Action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140004B1 RID: 1201
		// (add) Token: 0x06015314 RID: 86804 RVA: 0x0070DD80 File Offset: 0x0070BF80
		// (remove) Token: 0x06015315 RID: 86805 RVA: 0x0070DDB8 File Offset: 0x0070BFB8
		public event Action OnShow
		{
			[CompilerGenerated]
			add
			{
				Action action = this.Action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.Action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.Action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.Action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170034C4 RID: 13508
		// (get) Token: 0x06015316 RID: 86806 RVA: 0x0025E3BC File Offset: 0x0025C5BC
		public GInterface495<T> PreviousScreen
		{
			get
			{
				return this.GInterface495_1;
			}
		}

		// Token: 0x170034C5 RID: 13509
		// (get) Token: 0x06015317 RID: 86807 RVA: 0x0025E3C4 File Offset: 0x0025C5C4
		public GInterface495<T> RootScreen
		{
			get
			{
				return this.method_6(EScreenOrder.Root);
			}
		}

		// Token: 0x170034C6 RID: 13510
		// (get) Token: 0x06015318 RID: 86808 RVA: 0x0025E3CD File Offset: 0x0025C5CD
		public virtual bool KeyScreen
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170034C7 RID: 13511
		// (get) Token: 0x06015319 RID: 86809
		public abstract T ScreenType { get; }

		// Token: 0x170034C8 RID: 13512
		// (get) Token: 0x0601531A RID: 86810 RVA: 0x0025E3D0 File Offset: 0x0025C5D0
		// (set) Token: 0x0601531B RID: 86811 RVA: 0x0025E3D8 File Offset: 0x0025C5D8
		public bool Queued { get; set; }

		// Token: 0x170034C9 RID: 13513
		// (get) Token: 0x0601531C RID: 86812 RVA: 0x0025E3E1 File Offset: 0x0025C5E1
		// (set) Token: 0x0601531D RID: 86813 RVA: 0x0025E3E9 File Offset: 0x0025C5E9
		public bool Root { get; set; }

		// Token: 0x170034CA RID: 13514
		// (get) Token: 0x0601531E RID: 86814 RVA: 0x0025E3F2 File Offset: 0x0025C5F2
		public virtual bool QueuePreviousScreen
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170034CB RID: 13515
		// (get) Token: 0x0601531F RID: 86815 RVA: 0x0025E3F5 File Offset: 0x0025C5F5
		public GInterface495<T> GInterface495_0
		{
			get
			{
				return UserInterfaceClass<T>.Gclass3858_0.CurrentBaseScreenController;
			}
		}

		// Token: 0x170034CC RID: 13516
		// (get) Token: 0x06015320 RID: 86816 RVA: 0x0025E401 File Offset: 0x0025C601
		// (set) Token: 0x06015321 RID: 86817 RVA: 0x0025E409 File Offset: 0x0025C609
		public GInterface495<T> GInterface495_1 { get; set; }

		// Token: 0x170034CD RID: 13517
		// (set) Token: 0x06015322 RID: 86818 RVA: 0x0025E412 File Offset: 0x0025C612
		public bool Disabled
		{
			set
			{
				this.Bool_1 = value;
			}
		}

		// Token: 0x170034CE RID: 13518
		// (get) Token: 0x06015323 RID: 86819 RVA: 0x0025E41B File Offset: 0x0025C61B
		// (set) Token: 0x06015324 RID: 86820 RVA: 0x0025E423 File Offset: 0x0025C623
		public bool Closed
		{
			get
			{
				return this.Bool_0;
			}
			set
			{
				if (this.Bool_0 == value)
				{
					return;
				}
				this.Bool_0 = value;
				if (this.Bool_0)
				{
					Action action_ = this.Action_0;
					if (action_ == null)
					{
						return;
					}
					action_();
					return;
				}
				else
				{
					Action action_2 = this.Action_1;
					if (action_2 == null)
					{
						return;
					}
					action_2();
					return;
				}
			}
		}

		// Token: 0x170034CF RID: 13519
		// (get) Token: 0x06015325 RID: 86821 RVA: 0x0025E45F File Offset: 0x0025C65F
		public bool Boolean_0
		{
			get
			{
				return this == UserInterfaceClass<T>.Gclass3858_0.CurrentBaseScreenController;
			}
		}

		// Token: 0x06015326 RID: 86822 RVA: 0x0025E46E File Offset: 0x0025C66E
		public virtual void ShowScreen(EScreenState screenState)
		{
			this.ShowScreenAsync(screenState, false).HandleExceptions();
		}

		// Token: 0x06015327 RID: 86823 RVA: 0x0070DDF0 File Offset: 0x0070BFF0
		public virtual Task<bool> ShowScreenAsync(EScreenState screenState, bool forced = false)
		{
			UserInterfaceClass<T>.GClass3860<U, V>.Struct1197 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.gclass3860_0 = this;
			@struct.screenState = screenState;
			@struct.forced = forced;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<UserInterfaceClass<T>.GClass3860<U, V>.Struct1197>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06015328 RID: 86824 RVA: 0x0025E47D File Offset: 0x0025C67D
		public virtual void PrepareEnvironment()
		{
		}

		// Token: 0x06015329 RID: 86825 RVA: 0x0025E47F File Offset: 0x0025C67F
		public void CloseScreen()
		{
			this.TryCloseScreen().HandleExceptions();
		}

		// Token: 0x0601532A RID: 86826 RVA: 0x0025E48C File Offset: 0x0025C68C
		public void CloseScreenForced()
		{
			this.method_4(true, EScreenOrder.Any).HandleExceptions();
		}

		// Token: 0x0601532B RID: 86827 RVA: 0x0025E49B File Offset: 0x0025C69B
		public Task<bool> TryCloseScreen()
		{
			return this.method_4(false, EScreenOrder.Any);
		}

		// Token: 0x0601532C RID: 86828 RVA: 0x0025E4A5 File Offset: 0x0025C6A5
		public Task<bool> CloseSelf(bool forced)
		{
			return this.method_4(forced, EScreenOrder.None);
		}

		// Token: 0x0601532D RID: 86829 RVA: 0x0025E4AF File Offset: 0x0025C6AF
		public Task<bool> ShowPreviousKeyScreen()
		{
			if (!this.Root)
			{
				return this.method_4(false, EScreenOrder.Key);
			}
			return Task.FromResult<bool>(true);
		}

		// Token: 0x0601532E RID: 86830 RVA: 0x0025E4C8 File Offset: 0x0025C6C8
		public Task<bool> ReturnToRootScreen()
		{
			if (!this.Root)
			{
				return this.method_4(false, EScreenOrder.Root);
			}
			return Task.FromResult<bool>(true);
		}

		// Token: 0x0601532F RID: 86831 RVA: 0x0025E4E1 File Offset: 0x0025C6E1
		public virtual void CloseAction(bool moveForward)
		{
		}

		// Token: 0x06015330 RID: 86832 RVA: 0x0025E4E3 File Offset: 0x0025C6E3
		public virtual Task DisplayScreen()
		{
			this.Gparam_0.Show((U)((object)this));
			this.method_0();
			return Task.CompletedTask;
		}

		// Token: 0x06015331 RID: 86833 RVA: 0x0025E506 File Offset: 0x0025C706
		public void method_0()
		{
			UserInterfaceClass<T>.Gclass3858_0.method_1<U, V>(this.Gparam_0);
		}

		// Token: 0x06015332 RID: 86834 RVA: 0x0025E519 File Offset: 0x0025C719
		public virtual Task<bool> CloseScreenInterruption(bool moveForward)
		{
			return Task.FromResult<bool>(true);
		}

		// Token: 0x06015333 RID: 86835 RVA: 0x0070DE44 File Offset: 0x0070C044
		public virtual bool ShowScreenAsPrevious()
		{
			if (this.Boolean_0)
			{
				return false;
			}
			if (this.Bool_1)
			{
				this.GInterface495_1.ShowScreenAsPrevious();
				return false;
			}
			this.PrepareEnvironment();
			this.method_1();
			this.method_7();
			this.DisplayScreen().HandleExceptions();
			UserInterfaceClass<T>.Gclass3858_0.CurrentBaseScreenController = this;
			return true;
		}

		// Token: 0x06015334 RID: 86836 RVA: 0x0070DE9C File Offset: 0x0070C09C
		public void method_1()
		{
			UIScreen uiscreen;
			if (!UserInterfaceClass<T>.Gclass3858_0.TryGetScreen(this.ScreenType, out uiscreen))
			{
				UnityEngine.Debug.LogErrorFormat("Screen {0} not found.", new object[]
				{
					this.ScreenType
				});
				return;
			}
			this.Gparam_0 = (V)((object)uiscreen);
			this.Gparam_0.method_2((U)((object)this));
		}

		// Token: 0x06015335 RID: 86837 RVA: 0x0025E521 File Offset: 0x0025C721
		public virtual void ShowAction(V screen)
		{
		}

		// Token: 0x06015336 RID: 86838 RVA: 0x0070DF00 File Offset: 0x0070C100
		public virtual Task<bool> CloseCurrentScreen(bool forced)
		{
			GInterface495<T> currentBaseScreenController = UserInterfaceClass<T>.Gclass3858_0.CurrentBaseScreenController;
			if (this.Root && currentBaseScreenController == null)
			{
				return Task.FromResult<bool>(true);
			}
			if (!currentBaseScreenController.Closed)
			{
				return currentBaseScreenController.CloseSelf(forced);
			}
			return Task.FromResult<bool>(true);
		}

		// Token: 0x06015337 RID: 86839 RVA: 0x0070DF40 File Offset: 0x0070C140
		public Task<bool> method_2(EScreenState screenState, bool forced)
		{
			UserInterfaceClass<T>.GClass3860<U, V>.Struct1196 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.gclass3860_0 = this;
			@struct.screenState = screenState;
			@struct.forced = forced;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<UserInterfaceClass<T>.GClass3860<U, V>.Struct1196>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06015338 RID: 86840 RVA: 0x0070DF94 File Offset: 0x0070C194
		public void method_3(EScreenState screenState, bool simulate)
		{
			this.Root = (screenState == EScreenState.Root);
			this.Queued = (this.Root || screenState == EScreenState.Queued);
			GInterface495<T> ginterface = UserInterfaceClass<T>.Gclass3858_0.CurrentBaseScreenController;
			if (!this.Root)
			{
				if (!this.QueuePreviousScreen)
				{
					while (ginterface != null && !ginterface.Queued)
					{
						ginterface = ginterface.PreviousScreen;
					}
				}
				this.GInterface495_1 = ginterface;
				while (ginterface != null)
				{
					T screenType = ginterface.ScreenType;
					if (screenType.Equals(this.ScreenType))
					{
						ginterface.Disabled = true;
					}
					ginterface = ginterface.PreviousScreen;
				}
			}
			if (!simulate)
			{
				UserInterfaceClass<T>.Gclass3858_0.CurrentBaseScreenController = this;
			}
		}

		// Token: 0x06015339 RID: 86841 RVA: 0x0070E038 File Offset: 0x0070C238
		public Task<bool> method_4(bool forced, EScreenOrder order)
		{
			UserInterfaceClass<T>.GClass3860<U, V>.Struct1198 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.gclass3860_0 = this;
			@struct.forced = forced;
			@struct.order = order;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<UserInterfaceClass<T>.GClass3860<U, V>.Struct1198>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0601533A RID: 86842 RVA: 0x0070E08C File Offset: 0x0070C28C
		public virtual void CloseAllWindows()
		{
			ItemUiContext instance = ItemUiContext.Instance;
			if (instance != null)
			{
				instance.CloseAllWindows();
			}
		}

		// Token: 0x0601533B RID: 86843 RVA: 0x0070E0B0 File Offset: 0x0070C2B0
		public void method_5(EScreenOrder order)
		{
			if (order == EScreenOrder.None)
			{
				return;
			}
			if (this.Root)
			{
				UserInterfaceClass<T>.Gclass3858_0.CurrentBaseScreenController = null;
				return;
			}
			GInterface495<T> ginterface = this.method_6(order);
			if (ginterface != null)
			{
				ginterface.ShowScreenAsPrevious();
				return;
			}
			UserInterfaceClass<T>.Gclass3858_0.CurrentBaseScreenController = null;
		}

		// Token: 0x0601533C RID: 86844 RVA: 0x0070E0F4 File Offset: 0x0070C2F4
		public GInterface495<T> method_6(EScreenOrder order)
		{
			if (order == EScreenOrder.None)
			{
				return null;
			}
			if (this.Root)
			{
				return this;
			}
			GInterface495<T> ginterface = this.GInterface495_1;
			if (order == EScreenOrder.Any)
			{
				return ginterface;
			}
			for (;;)
			{
				if (order == EScreenOrder.Key)
				{
					if (ginterface.KeyScreen)
					{
						break;
					}
				}
				if (ginterface.Root)
				{
					break;
				}
				ginterface = ginterface.PreviousScreen;
			}
			return ginterface;
		}

		// Token: 0x0601533D RID: 86845 RVA: 0x0025E523 File Offset: 0x0025C723
		public void method_7()
		{
			this.Closed = false;
			this.ShowAction(this.Gparam_0);
		}

		// Token: 0x0601533E RID: 86846 RVA: 0x0025E538 File Offset: 0x0025C738
		public void QueueScreen(EScreenState screenState)
		{
			this.method_3(screenState, false);
		}

		// Token: 0x0601533F RID: 86847 RVA: 0x0025E542 File Offset: 0x0025C742
		public void RestoreScreen()
		{
			if (this.Boolean_0)
			{
				return;
			}
			this.CloseCurrentScreen(true);
			this.ShowScreenAsPrevious();
		}

		// Token: 0x06015340 RID: 86848 RVA: 0x0025E55C File Offset: 0x0025C75C
		public void ShowScreenAsPrevious_1()
		{
			this.ShowScreenAsPrevious();
		}

		// Token: 0x06015341 RID: 86849 RVA: 0x0025E565 File Offset: 0x0025C765
		public void method_8(EStateSwitcher switcher, Action<bool> action)
		{
			if (switcher == EStateSwitcher.Enabled)
			{
				if (action != null)
				{
					action(true);
				}
				return;
			}
			if (switcher != EStateSwitcher.Disabled)
			{
				return;
			}
			if (action != null)
			{
				action(false);
			}
		}

		// Token: 0x06015342 RID: 86850 RVA: 0x0025E585 File Offset: 0x0025C785
		public void method_9(EStateSwitcher switcher, Action<bool, string> action, string customTooltip = null)
		{
			if (switcher == EStateSwitcher.Enabled)
			{
				if (action != null)
				{
					action(true, customTooltip);
				}
				return;
			}
			if (switcher != EStateSwitcher.Disabled)
			{
				return;
			}
			if (action != null)
			{
				action(false, customTooltip);
			}
		}

		// Token: 0x06015343 RID: 86851 RVA: 0x0025E5A7 File Offset: 0x0025C7A7
		public GClass3860()
		{
		}

		// Token: 0x04011EDE RID: 73438
		[CompilerGenerated]
		[NonSerialized]
		public Action Action_0;

		// Token: 0x04011EDF RID: 73439
		[CompilerGenerated]
		[NonSerialized]
		public Action Action_1;

		// Token: 0x04011EE0 RID: 73440
		[NonSerialized]
		public V Gparam_0;

		// Token: 0x04011EE1 RID: 73441
		[NonSerialized]
		public bool Bool_0 = true;

		// Token: 0x04011EE2 RID: 73442
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x04011EE3 RID: 73443
		[NonSerialized]
		public TaskCompletionSource<bool> TaskCompletionSource_0;

		// Token: 0x04011EE4 RID: 73444
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_2;

		// Token: 0x04011EE5 RID: 73445
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_3;

		// Token: 0x04011EE6 RID: 73446
		[CompilerGenerated]
		[NonSerialized]
		public GInterface495<T> Ginterface495_0;
	}

	// Token: 0x020036EA RID: 14058
	[CompilerGenerated]
	public class Class3251
	{
		// Token: 0x06015345 RID: 86853 RVA: 0x0070E140 File Offset: 0x0070C340
		public Task method_0()
		{
			UserInterfaceClass<T>.Class3251.Struct1199 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class3251_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<UserInterfaceClass<T>.Class3251.Struct1199>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x04011EE7 RID: 73447
		public UserInterfaceClass<T> gclass3858_0;

		// Token: 0x04011EE8 RID: 73448
		public T screenType;

		// Token: 0x04011EE9 RID: 73449
		public Action showAction;

		// Token: 0x02003AEA RID: 15082
		[StructLayout(LayoutKind.Auto)]
		public struct Struct1199 : IAsyncStateMachine
		{
			// Token: 0x0601621D RID: 90653 RVA: 0x0073CF4C File Offset: 0x0073B14C
			public void MoveNext()
			{
				int num = this.int_0;
				UserInterfaceClass<T>.Class3251 @class = this.class3251_0;
				try
				{
					TaskAwaiter<bool> taskAwaiter_;
					if (num == 0)
					{
						taskAwaiter_ = this.TaskAwaiter_0;
						this.TaskAwaiter_0 = default(TaskAwaiter<bool>);
						this.int_0 = -1;
						goto IL_67;
					}
					bool flag = true;
					IL_35:
					if (!@class.gclass3858_0.CheckCurrentScreen(@class.screenType))
					{
						if (flag)
						{
							Action showAction = @class.showAction;
							if (showAction != null)
							{
								showAction();
							}
						}
						goto IL_C1;
					}
					taskAwaiter_ = @class.gclass3858_0.CurrentBaseScreenController.TryCloseScreen().GetAwaiter();
					if (!taskAwaiter_.IsCompleted)
					{
						this.int_0 = 0;
						this.TaskAwaiter_0 = taskAwaiter_;
						this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<bool>, UserInterfaceClass<T>.Class3251.Struct1199>(ref taskAwaiter_, ref this);
						return;
					}
					IL_67:
					if (taskAwaiter_.GetResult())
					{
						flag = false;
						goto IL_35;
					}
				}
				catch (Exception exception)
				{
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				IL_C1:
				this.int_0 = -2;
				this.asyncTaskMethodBuilder_0.SetResult();
			}

			// Token: 0x0601621E RID: 90654 RVA: 0x00269E80 File Offset: 0x00268080
			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
			}

			// Token: 0x04012CF6 RID: 77046
			public int int_0;

			// Token: 0x04012CF7 RID: 77047
			public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

			// Token: 0x04012CF8 RID: 77048
			public UserInterfaceClass<T>.Class3251 class3251_0;

			// Token: 0x04012CF9 RID: 77049
			[NonSerialized]
			public TaskAwaiter<bool> TaskAwaiter_0;
		}
	}
}
