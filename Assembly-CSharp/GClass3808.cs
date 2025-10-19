using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using JetBrains.Annotations;

// Token: 0x02001ED8 RID: 7896
public class GClass3808
{
	// Token: 0x170028FE RID: 10494
	// (get) Token: 0x0600F2EB RID: 62187 RVA: 0x0021B4C7 File Offset: 0x002196C7
	public int SelectedTabIndex
	{
		get
		{
			return this.Tab_0.IndexOf(this.Tab_2);
		}
	}

	// Token: 0x0600F2EC RID: 62188 RVA: 0x005DDA14 File Offset: 0x005DBC14
	public GClass3808(Tab[] tabs, Tab initialTab, bool setAsLastSibling = true)
	{
		this.Tab_0 = tabs;
		this.Tab_1 = initialTab;
		this.Tab_2 = this.Tab_1;
		this.Bool_0 = setAsLastSibling;
		Tab[] tab_ = this.Tab_0;
		for (int i = 0; i < tab_.Length; i++)
		{
			tab_[i].OnSelectionChanged += this.method_0;
		}
	}

	// Token: 0x0600F2ED RID: 62189 RVA: 0x005DDA74 File Offset: 0x005DBC74
	public void method_0(Tab tab, bool isSelected)
	{
		GClass3808.Class3068 @class = new GClass3808.Class3068();
		@class.gclass3808_0 = this;
		@class.tab = tab;
		if (isSelected && !this.Bool_1)
		{
			this.Bool_1 = true;
			@class.method_0().HandleExceptions();
			return;
		}
	}

	// Token: 0x0600F2EE RID: 62190 RVA: 0x0021B4DA File Offset: 0x002196DA
	public void Show([CanBeNull] Tab tab, bool sendCallback = true)
	{
		this.SelectTab(tab ? tab : this.Tab_2, sendCallback);
	}

	// Token: 0x0600F2EF RID: 62191 RVA: 0x005DDAB4 File Offset: 0x005DBCB4
	public virtual void SelectTab(Tab tab, bool sendCallback = true)
	{
		this.Tab_2 = tab;
		tab.Select(sendCallback, false);
		if (!this.Bool_0)
		{
			return;
		}
		foreach (Tab tab2 in this.Tab_0.Reverse<Tab>())
		{
			tab2.transform.SetAsLastSibling();
		}
		tab.transform.SetAsLastSibling();
	}

	// Token: 0x0600F2F0 RID: 62192 RVA: 0x005DDB30 File Offset: 0x005DBD30
	public virtual void Reset()
	{
		Tab[] tab_ = this.Tab_0;
		for (int i = 0; i < tab_.Length; i++)
		{
			tab_[i].Deselect().HandleExceptions();
		}
	}

	// Token: 0x0600F2F1 RID: 62193 RVA: 0x0021B4F4 File Offset: 0x002196F4
	public Task<bool> TryHide()
	{
		return this.Tab_2.Deselect();
	}

	// Token: 0x0600F2F2 RID: 62194 RVA: 0x005DDB60 File Offset: 0x005DBD60
	public void Close()
	{
		this.TryHide();
		this.Tab_2 = this.Tab_1;
		Tab[] tab_ = this.Tab_0;
		for (int i = 0; i < tab_.Length; i++)
		{
			tab_[i].OnSelectionChanged -= this.method_0;
		}
	}

	// Token: 0x0400B9C6 RID: 47558
	[NonSerialized]
	public Tab[] Tab_0;

	// Token: 0x0400B9C7 RID: 47559
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400B9C8 RID: 47560
	[NonSerialized]
	public Tab Tab_1;

	// Token: 0x0400B9C9 RID: 47561
	[NonSerialized]
	public Tab Tab_2;

	// Token: 0x0400B9CA RID: 47562
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x020035CA RID: 13770
	[CompilerGenerated]
	public class Class3068
	{
		// Token: 0x06014FA0 RID: 85920 RVA: 0x007045A0 File Offset: 0x007027A0
		public Task method_0()
		{
			GClass3808.Class3068.Struct1121 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class3068_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GClass3808.Class3068.Struct1121>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x04011B10 RID: 72464
		public GClass3808 gclass3808_0;

		// Token: 0x04011B11 RID: 72465
		public Tab tab;

		// Token: 0x02003AD4 RID: 15060
		[StructLayout(LayoutKind.Auto)]
		public struct Struct1121 : IAsyncStateMachine
		{
			// Token: 0x060161EC RID: 90604 RVA: 0x0073BAF0 File Offset: 0x00739CF0
			public void MoveNext()
			{
				int num = this.int_0;
				GClass3808.Class3068 @class = this.class3068_0;
				try
				{
					TaskAwaiter<bool> taskAwaiter_;
					if (num != 0)
					{
						taskAwaiter_ = @class.gclass3808_0.TryHide().GetAwaiter();
						if (!taskAwaiter_.IsCompleted)
						{
							this.int_0 = 0;
							this.TaskAwaiter_0 = taskAwaiter_;
							this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<bool>, GClass3808.Class3068.Struct1121>(ref taskAwaiter_, ref this);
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
						@class.gclass3808_0.SelectTab(@class.tab, true);
					}
					@class.gclass3808_0.Bool_1 = false;
				}
				catch (Exception exception)
				{
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				this.int_0 = -2;
				this.asyncTaskMethodBuilder_0.SetResult();
			}

			// Token: 0x060161ED RID: 90605 RVA: 0x00269CFC File Offset: 0x00267EFC
			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
			}

			// Token: 0x04012C95 RID: 76949
			public int int_0;

			// Token: 0x04012C96 RID: 76950
			public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

			// Token: 0x04012C97 RID: 76951
			public GClass3808.Class3068 class3068_0;

			// Token: 0x04012C98 RID: 76952
			[NonSerialized]
			public TaskAwaiter<bool> TaskAwaiter_0;
		}
	}
}
