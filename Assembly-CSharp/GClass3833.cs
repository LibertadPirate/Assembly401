using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

// Token: 0x02001F63 RID: 8035
public abstract class GClass3833<T> : GClass3829
{
	// Token: 0x1400040B RID: 1035
	// (add) Token: 0x0600F7B1 RID: 63409 RVA: 0x005EDD64 File Offset: 0x005EBF64
	// (remove) Token: 0x0600F7B2 RID: 63410 RVA: 0x005EDD9C File Offset: 0x005EBF9C
	public event Action OnAccept
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400040C RID: 1036
	// (add) Token: 0x0600F7B3 RID: 63411 RVA: 0x005EDDD4 File Offset: 0x005EBFD4
	// (remove) Token: 0x0600F7B4 RID: 63412 RVA: 0x005EDE0C File Offset: 0x005EC00C
	public event Action OnDecline
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400040D RID: 1037
	// (add) Token: 0x0600F7B5 RID: 63413 RVA: 0x005EDE44 File Offset: 0x005EC044
	// (remove) Token: 0x0600F7B6 RID: 63414 RVA: 0x005EDE7C File Offset: 0x005EC07C
	public event Action OnCloseSilent
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700297F RID: 10623
	// (get) Token: 0x0600F7B7 RID: 63415 RVA: 0x0021F1E0 File Offset: 0x0021D3E0
	public Task<T> AcceptResult
	{
		get
		{
			return this.TaskCompletionSource_1.Task;
		}
	}

	// Token: 0x17002980 RID: 10624
	// (get) Token: 0x0600F7B8 RID: 63416 RVA: 0x0021F1ED File Offset: 0x0021D3ED
	public Task<T> WindowResult
	{
		get
		{
			return this.TaskCompletionSource_0.Task;
		}
	}

	// Token: 0x17002981 RID: 10625
	// (get) Token: 0x0600F7B9 RID: 63417 RVA: 0x005EDEB4 File Offset: 0x005EC0B4
	public TaskCompletionSource<T> TaskCompletionSource_0
	{
		get
		{
			TaskCompletionSource<T> result;
			if ((result = this.TaskCompletionSource_0_1) == null)
			{
				result = (this.TaskCompletionSource_0_1 = new TaskCompletionSource<T>());
			}
			return result;
		}
	}

	// Token: 0x17002982 RID: 10626
	// (get) Token: 0x0600F7BA RID: 63418 RVA: 0x005EDEDC File Offset: 0x005EC0DC
	public TaskCompletionSource<T> TaskCompletionSource_1
	{
		get
		{
			TaskCompletionSource<T> result;
			if ((result = this.TaskCompletionSource_1_1) == null)
			{
				result = (this.TaskCompletionSource_1_1 = new TaskCompletionSource<T>());
			}
			return result;
		}
	}

	// Token: 0x0600F7BB RID: 63419 RVA: 0x0021F1FA File Offset: 0x0021D3FA
	public void method_0(T value)
	{
		if (!this.Bool_0)
		{
			return;
		}
		this.Gparam_0 = value;
		TaskCompletionSource<T> taskCompletionSource_1_ = this.TaskCompletionSource_1_1;
		if (taskCompletionSource_1_ != null)
		{
			taskCompletionSource_1_.SetResult(value);
		}
		this.TaskCompletionSource_1_1 = null;
		Action action_ = this.Action_2;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600F7BC RID: 63420 RVA: 0x0021F235 File Offset: 0x0021D435
	public void method_1(T value)
	{
		if (!this.Bool_0)
		{
			return;
		}
		this.method_0(value);
		this.method_2(value);
	}

	// Token: 0x0600F7BD RID: 63421 RVA: 0x005EDF04 File Offset: 0x005EC104
	public void Decline()
	{
		if (!this.Bool_0)
		{
			return;
		}
		Action action_ = this.Action_3;
		if (action_ != null)
		{
			action_();
		}
		this.method_2(default(T));
	}

	// Token: 0x0600F7BE RID: 63422 RVA: 0x0021F24E File Offset: 0x0021D44E
	public void CloseSilent()
	{
		if (!this.Bool_0)
		{
			return;
		}
		Action action_ = this.Action_4;
		if (action_ != null)
		{
			action_();
		}
		this.method_2(this.Gparam_0);
	}

	// Token: 0x0600F7BF RID: 63423 RVA: 0x0021F276 File Offset: 0x0021D476
	public override void Close()
	{
		this.Decline();
	}

	// Token: 0x0600F7C0 RID: 63424 RVA: 0x005EDF3C File Offset: 0x005EC13C
	public void method_2(T result)
	{
		this.Bool_0 = false;
		this.Gparam_0 = result;
		TaskCompletionSource<T> taskCompletionSource_0_ = this.TaskCompletionSource_0_1;
		if (taskCompletionSource_0_ != null && !taskCompletionSource_0_.Task.IsCompleted)
		{
			this.TaskCompletionSource_0_1.SetResult(result);
		}
		TaskCompletionSource<T> taskCompletionSource_1_ = this.TaskCompletionSource_1_1;
		if (taskCompletionSource_1_ != null && !taskCompletionSource_1_.Task.IsCompleted)
		{
			this.TaskCompletionSource_1_1.SetCanceled();
		}
		base.Close();
	}

	// Token: 0x0600F7C1 RID: 63425 RVA: 0x0021F27E File Offset: 0x0021D47E
	public GClass3833()
	{
	}

	// Token: 0x0400BDCF RID: 48591
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_2;

	// Token: 0x0400BDD0 RID: 48592
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_3;

	// Token: 0x0400BDD1 RID: 48593
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_4;

	// Token: 0x0400BDD2 RID: 48594
	[NonSerialized]
	public TaskCompletionSource<T> TaskCompletionSource_0_1;

	// Token: 0x0400BDD3 RID: 48595
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x0400BDD4 RID: 48596
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400BDD5 RID: 48597
	[NonSerialized]
	public TaskCompletionSource<T> TaskCompletionSource_1_1;
}
