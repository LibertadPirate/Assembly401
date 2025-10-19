using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;

// Token: 0x02001C66 RID: 7270
public class GClass3669 : GInterface462, IDisposable
{
	// Token: 0x0600DC35 RID: 56373 RVA: 0x00209AF2 File Offset: 0x00207CF2
	public GClass3669(GClass3619 dialogController, GInterface221 imageLoader)
	{
		this.DialogController = dialogController;
		this.Ginterface221_0 = imageLoader;
		this.DialogController.OnDialogChanged += this.method_0;
	}

	// Token: 0x1400039C RID: 924
	// (add) Token: 0x0600DC36 RID: 56374 RVA: 0x00583A08 File Offset: 0x00581C08
	// (remove) Token: 0x0600DC37 RID: 56375 RVA: 0x00583A40 File Offset: 0x00581C40
	public event Action<string> OnSpriteChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.action_0;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.action_0;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400039D RID: 925
	// (add) Token: 0x0600DC38 RID: 56376 RVA: 0x00583A78 File Offset: 0x00581C78
	// (remove) Token: 0x0600DC39 RID: 56377 RVA: 0x00583AB0 File Offset: 0x00581CB0
	public event Action<string> OnMusicChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.action_1;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.action_1;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400039E RID: 926
	// (add) Token: 0x0600DC3A RID: 56378 RVA: 0x00583AE8 File Offset: 0x00581CE8
	// (remove) Token: 0x0600DC3B RID: 56379 RVA: 0x00583B20 File Offset: 0x00581D20
	public event Action<string> OnSoundChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.action_2;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.action_2;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400039F RID: 927
	// (add) Token: 0x0600DC3C RID: 56380 RVA: 0x00583B58 File Offset: 0x00581D58
	// (remove) Token: 0x0600DC3D RID: 56381 RVA: 0x00583B90 File Offset: 0x00581D90
	public event Action OnSkipTypeWriter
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

	// Token: 0x140003A0 RID: 928
	// (add) Token: 0x0600DC3E RID: 56382 RVA: 0x00583BC8 File Offset: 0x00581DC8
	// (remove) Token: 0x0600DC3F RID: 56383 RVA: 0x00583C00 File Offset: 0x00581E00
	public event Action<string> OnStartTypeWriter
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.action_4;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.action_4;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140003A1 RID: 929
	// (add) Token: 0x0600DC40 RID: 56384 RVA: 0x00583C38 File Offset: 0x00581E38
	// (remove) Token: 0x0600DC41 RID: 56385 RVA: 0x00583C70 File Offset: 0x00581E70
	public event Action OnCompleteTypeWriter
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002636 RID: 9782
	// (get) Token: 0x0600DC42 RID: 56386 RVA: 0x00209B2A File Offset: 0x00207D2A
	public NPCObject Animator
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002637 RID: 9783
	// (get) Token: 0x0600DC43 RID: 56387 RVA: 0x00209B2D File Offset: 0x00207D2D
	public GClass3617 DialogController { get; }

	// Token: 0x0600DC44 RID: 56388 RVA: 0x00583CA8 File Offset: 0x00581EA8
	public void method_0(GClass3620 newDialog)
	{
		if (this.Bool_0 || newDialog == null)
		{
			return;
		}
		bool flag;
		if (this.Dictionary_0.TryGetValue(newDialog.Id, out flag) && flag)
		{
			return;
		}
		this.Dictionary_0[newDialog.Id] = true;
		newDialog.Template.DownloadDialogImages(this.Ginterface221_0).HandleExceptions();
	}

	// Token: 0x0600DC45 RID: 56389 RVA: 0x00583D04 File Offset: 0x00581F04
	public Task ExecuteDialogOption(GClass4067 animationData)
	{
		GClass3669.Struct955 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3669_0 = this;
		@struct.animationData = animationData;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3669.Struct955>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC46 RID: 56390 RVA: 0x00209B35 File Offset: 0x00207D35
	public void SkipAnimation()
	{
		Action action = this.action_3;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600DC47 RID: 56391 RVA: 0x00209B47 File Offset: 0x00207D47
	public void CompleteTypeWriter()
	{
		if (this.Bool_0)
		{
			return;
		}
		TaskCompletionSource<bool> taskCompletionSource_ = this.TaskCompletionSource_0;
		if (taskCompletionSource_ != null)
		{
			taskCompletionSource_.TrySetResult(true);
		}
		this.TaskCompletionSource_0 = null;
		Action action = this.action_5;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600DC48 RID: 56392 RVA: 0x00583D50 File Offset: 0x00581F50
	public void Dispose()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		this.DialogController.OnDialogChanged -= this.method_0;
		TaskCompletionSource<bool> taskCompletionSource_ = this.TaskCompletionSource_0;
		if (taskCompletionSource_ != null)
		{
			taskCompletionSource_.TrySetResult(false);
		}
		this.TaskCompletionSource_0 = null;
	}

	// Token: 0x0400A7CE RID: 42958
	[CompilerGenerated]
	private Action<string> action_0;

	// Token: 0x0400A7CF RID: 42959
	[CompilerGenerated]
	private Action<string> action_1;

	// Token: 0x0400A7D0 RID: 42960
	[CompilerGenerated]
	private Action<string> action_2;

	// Token: 0x0400A7D1 RID: 42961
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x0400A7D2 RID: 42962
	[CompilerGenerated]
	private Action<string> action_4;

	// Token: 0x0400A7D3 RID: 42963
	[CompilerGenerated]
	private Action action_5;

	// Token: 0x0400A7D4 RID: 42964
	[CompilerGenerated]
	[NonSerialized]
	public GClass3617 Gclass3617_0;

	// Token: 0x0400A7D5 RID: 42965
	[NonSerialized]
	public TaskCompletionSource<bool> TaskCompletionSource_0;

	// Token: 0x0400A7D6 RID: 42966
	[NonSerialized]
	public GInterface221 Ginterface221_0;

	// Token: 0x0400A7D7 RID: 42967
	[NonSerialized]
	public Dictionary<MongoID, bool> Dictionary_0 = new Dictionary<MongoID, bool>();

	// Token: 0x0400A7D8 RID: 42968
	[NonSerialized]
	public bool Bool_0;
}
