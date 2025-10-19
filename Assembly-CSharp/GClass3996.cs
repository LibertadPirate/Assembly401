using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.Quests;

// Token: 0x0200217A RID: 8570
public class GClass3996 : QuestClass
{
	// Token: 0x1400046C RID: 1132
	// (add) Token: 0x06010A66 RID: 68198 RVA: 0x006375A8 File Offset: 0x006357A8
	// (remove) Token: 0x06010A67 RID: 68199 RVA: 0x006375E0 File Offset: 0x006357E0
	public event Action OnExpired
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002C22 RID: 11298
	// (get) Token: 0x06010A68 RID: 68200 RVA: 0x0022D2CE File Offset: 0x0022B4CE
	public override EQuestIconType IconType
	{
		get
		{
			return EQuestIconType.Daily;
		}
	}

	// Token: 0x17002C23 RID: 11299
	// (get) Token: 0x06010A69 RID: 68201 RVA: 0x0022D2D2 File Offset: 0x0022B4D2
	public override string QuestTypeName
	{
		get
		{
			return "Daily";
		}
	}

	// Token: 0x17002C24 RID: 11300
	// (get) Token: 0x06010A6A RID: 68202 RVA: 0x0022D2D9 File Offset: 0x0022B4D9
	public bool NeedCountdown
	{
		get
		{
			return base.QuestStatus != EQuestStatus.Fail && base.QuestStatus != EQuestStatus.MarkedAsFailed;
		}
	}

	// Token: 0x06010A6B RID: 68203 RVA: 0x0022D2F2 File Offset: 0x0022B4F2
	public GClass3996(GClass4054 template, QuestDataClass statusData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters, bool fromServer) : base(template, statusData, conditionCounters, fromServer)
	{
		this.ExpirationDate = template.ExpirationTime;
		this.method_9().HandleExceptions();
	}

	// Token: 0x06010A6C RID: 68204 RVA: 0x00637618 File Offset: 0x00635818
	public Task method_9()
	{
		GClass3996.Struct1284 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3996_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3996.Struct1284>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010A6D RID: 68205 RVA: 0x0022D316 File Offset: 0x0022B516
	public void SetExpired()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null && !cancellationTokenSource_.IsCancellationRequested)
		{
			this.CancellationTokenSource_0.Cancel();
		}
	}

	// Token: 0x06010A6E RID: 68206 RVA: 0x0022D33A File Offset: 0x0022B53A
	public new void Dispose()
	{
		this.action_2 = null;
		this.CancellationTokenSource_0.Cancel(false);
		this.CancellationTokenSource_0.Dispose();
	}

	// Token: 0x0400CC6C RID: 52332
	[NonSerialized]
	public const string String_2 = "Daily";

	// Token: 0x0400CC6D RID: 52333
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400CC6E RID: 52334
	public readonly int ExpirationDate;

	// Token: 0x0400CC6F RID: 52335
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;
}
