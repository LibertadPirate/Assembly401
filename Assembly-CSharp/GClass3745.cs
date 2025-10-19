using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02001DC8 RID: 7624
public abstract class GClass3745 : IDisposable
{
	// Token: 0x17002818 RID: 10264
	// (get) Token: 0x0600E9B8 RID: 59832 RVA: 0x00214245 File Offset: 0x00212445
	// (set) Token: 0x0600E9B9 RID: 59833 RVA: 0x0021424D File Offset: 0x0021244D
	public virtual bool StateReady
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
			Action<bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.Bool_0);
		}
	}

	// Token: 0x140003C5 RID: 965
	// (add) Token: 0x0600E9BA RID: 59834 RVA: 0x005B7644 File Offset: 0x005B5844
	// (remove) Token: 0x0600E9BB RID: 59835 RVA: 0x005B767C File Offset: 0x005B587C
	public event Action<bool> OnStateReady
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002819 RID: 10265
	// (get) Token: 0x0600E9BC RID: 59836 RVA: 0x00214276 File Offset: 0x00212476
	public virtual float TransitionDuration
	{
		get
		{
			return 0.3f;
		}
	}

	// Token: 0x1700281A RID: 10266
	// (get) Token: 0x0600E9BD RID: 59837 RVA: 0x0021427D File Offset: 0x0021247D
	public virtual float PreviewAnimationDuration
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x1700281B RID: 10267
	// (get) Token: 0x0600E9BE RID: 59838 RVA: 0x00214284 File Offset: 0x00212484
	public CanvasGroup CanvasGroup_0
	{
		get
		{
			return this._stateCanvasGroup;
		}
	}

	// Token: 0x0600E9BF RID: 59839 RVA: 0x005B76B4 File Offset: 0x005B58B4
	public virtual Task ShowState()
	{
		GClass3745.Struct1021 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3745_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3745.Struct1021>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600E9C0 RID: 59840 RVA: 0x005B76F8 File Offset: 0x005B58F8
	public virtual Task HideState()
	{
		GClass3745.Struct1020 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3745_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3745.Struct1020>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600E9C1 RID: 59841 RVA: 0x005B773C File Offset: 0x005B593C
	public virtual Task ChangeState(bool enabled)
	{
		GClass3745.Struct1019 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3745_0 = this;
		@struct.enabled = enabled;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3745.Struct1019>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600E9C2 RID: 59842 RVA: 0x0021428C File Offset: 0x0021248C
	public virtual void Close()
	{
		this.Bool_0 = false;
		this.CompositeDisposableClass.Dispose();
		this._stateCanvasGroup.alpha = 0f;
		this._stateCanvasGroup.gameObject.SetActive(false);
	}

	// Token: 0x0600E9C3 RID: 59843 RVA: 0x002142C1 File Offset: 0x002124C1
	public void Dispose()
	{
		this.Close();
	}

	// Token: 0x0600E9C4 RID: 59844 RVA: 0x002142C9 File Offset: 0x002124C9
	public GClass3745()
	{
	}

	// Token: 0x0400B15F RID: 45407
	[SerializeField]
	public CanvasGroup _stateCanvasGroup;

	// Token: 0x0400B160 RID: 45408
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400B161 RID: 45409
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x0400B162 RID: 45410
	[CompilerGenerated]
	private Action<bool> action_0;
}
