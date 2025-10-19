using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000486 RID: 1158
public class GClass593 : BotRequest
{
	// Token: 0x17000694 RID: 1684
	// (get) Token: 0x0600269F RID: 9887 RVA: 0x001905F4 File Offset: 0x0018E7F4
	public Vector3 Position { get; }

	// Token: 0x060026A0 RID: 9888 RVA: 0x001905FC File Offset: 0x0018E7FC
	public GClass593(Player requester, Vector3 pos, Action completeCallback, Action disposeCallback) : base(requester, BotRequestType.goToPoint)
	{
		this.Action_0 = completeCallback;
		this.Action_1 = disposeCallback;
		this.Position = pos;
		base.CanExecuteByMyself = false;
		this.EndIfCantExecute = true;
	}

	// Token: 0x060026A1 RID: 9889 RVA: 0x0019062A File Offset: 0x0018E82A
	public override bool CanProceed()
	{
		return !(this.Executor != null) || this.Executor.Memory.GoalEnemy == null || !this.Executor.Memory.GoalEnemy.IsVisible;
	}

	// Token: 0x060026A2 RID: 9890 RVA: 0x00190668 File Offset: 0x0018E868
	public override void Complete()
	{
		base.Complete();
		if (this.Action_0 != null)
		{
			this.Action_0();
		}
	}

	// Token: 0x17000695 RID: 1685
	// (get) Token: 0x060026A3 RID: 9891 RVA: 0x00190683 File Offset: 0x0018E883
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Peace;
		}
	}

	// Token: 0x060026A4 RID: 9892 RVA: 0x00190686 File Offset: 0x0018E886
	public override bool CanRequest(BotOwner requester)
	{
		return true;
	}

	// Token: 0x060026A5 RID: 9893 RVA: 0x00190689 File Offset: 0x0018E889
	public override void Dispose()
	{
		base.Dispose();
		if (this.Action_1 != null)
		{
			this.Action_1();
		}
	}

	// Token: 0x04001AE4 RID: 6884
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04001AE5 RID: 6885
	[NonSerialized]
	public Action Action_1;

	// Token: 0x04001AE6 RID: 6886
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;
}
