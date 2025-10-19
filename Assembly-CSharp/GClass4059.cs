using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x0200219E RID: 8606
public class GClass4059
{
	// Token: 0x14000470 RID: 1136
	// (add) Token: 0x06010B68 RID: 68456 RVA: 0x00639B3C File Offset: 0x00637D3C
	// (remove) Token: 0x06010B69 RID: 68457 RVA: 0x00639B74 File Offset: 0x00637D74
	public event Action<IEnumerable<DailyQuestClass>, bool> OnDailyQuestsUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<DailyQuestClass>, bool> action = this.action_0;
			Action<IEnumerable<DailyQuestClass>, bool> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<DailyQuestClass>, bool> value2 = (Action<IEnumerable<DailyQuestClass>, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<DailyQuestClass>, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<DailyQuestClass>, bool> action = this.action_0;
			Action<IEnumerable<DailyQuestClass>, bool> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<DailyQuestClass>, bool> value2 = (Action<IEnumerable<DailyQuestClass>, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<DailyQuestClass>, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06010B6A RID: 68458 RVA: 0x0022DCA8 File Offset: 0x0022BEA8
	public GClass4059(IQuestActions session)
	{
		Application.quitting += this.method_2;
		this.IQuestActions = session;
	}

	// Token: 0x06010B6B RID: 68459 RVA: 0x0022DCD3 File Offset: 0x0022BED3
	public Task Run()
	{
		this.method_0().HandleExceptions();
		return this.TaskCompletionSource_0.Task;
	}

	// Token: 0x06010B6C RID: 68460 RVA: 0x00639BAC File Offset: 0x00637DAC
	public Task method_0()
	{
		GClass4059.Struct1302 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass4059_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4059.Struct1302>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B6D RID: 68461 RVA: 0x00639BF0 File Offset: 0x00637DF0
	public Task<int> method_1()
	{
		GClass4059.Struct1301 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<int>.Create();
		@struct.gclass4059_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4059.Struct1301>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B6E RID: 68462 RVA: 0x0022DCEB File Offset: 0x0022BEEB
	public void StopUpdating()
	{
		if (this.CancellationTokenSource_0 != null)
		{
			this.CancellationTokenSource_0.Cancel(false);
			this.CancellationTokenSource_0.Dispose();
			this.CancellationTokenSource_0 = null;
		}
		Application.quitting -= this.method_2;
	}

	// Token: 0x06010B6F RID: 68463 RVA: 0x0022DD24 File Offset: 0x0022BF24
	public void method_2()
	{
		this.StopUpdating();
	}

	// Token: 0x0400CD04 RID: 52484
	[NonSerialized]
	public const int Int_0 = 30;

	// Token: 0x0400CD05 RID: 52485
	[CompilerGenerated]
	private Action<IEnumerable<DailyQuestClass>, bool> action_0;

	// Token: 0x0400CD06 RID: 52486
	[NonSerialized]
	public IQuestActions IQuestActions;

	// Token: 0x0400CD07 RID: 52487
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x0400CD08 RID: 52488
	[NonSerialized]
	public TaskCompletionSource<bool> TaskCompletionSource_0 = new TaskCompletionSource<bool>();

	// Token: 0x020038F2 RID: 14578
	[CompilerGenerated]
	[Serializable]
	public class Class3630
	{
		// Token: 0x060159A3 RID: 88483 RVA: 0x002634C1 File Offset: 0x002616C1
		public int method_0(DailyQuestClass questRange)
		{
			return questRange.UpdateTime;
		}

		// Token: 0x040125EB RID: 75243
		public static readonly GClass4059.Class3630 class3630_0 = new GClass4059.Class3630();

		// Token: 0x040125EC RID: 75244
		public static Func<DailyQuestClass, int> func_0;
	}
}
