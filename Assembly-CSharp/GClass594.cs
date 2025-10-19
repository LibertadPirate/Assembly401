using System;
using EFT;
using UnityEngine;

// Token: 0x02000487 RID: 1159
public class GClass594 : BotRequest
{
	// Token: 0x060026A6 RID: 9894 RVA: 0x001906A4 File Offset: 0x0018E8A4
	public GClass594(Player requester) : base(requester, BotRequestType.hide)
	{
	}

	// Token: 0x060026A7 RID: 9895 RVA: 0x001906AE File Offset: 0x0018E8AE
	public override void PlayerDestroy(Player player)
	{
	}

	// Token: 0x17000696 RID: 1686
	// (get) Token: 0x060026A8 RID: 9896 RVA: 0x001906B0 File Offset: 0x0018E8B0
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Fight;
		}
	}

	// Token: 0x060026A9 RID: 9897 RVA: 0x001906B3 File Offset: 0x0018E8B3
	public override void Take(BotOwner executor)
	{
		base.Take(executor);
		base.SetEndTimeOnTake(LocalBotSettingsProviderClass.Core.HOLD_REQUEST_TIME_SEC);
	}

	// Token: 0x060026AA RID: 9898 RVA: 0x0030E0F4 File Offset: 0x0030C2F4
	public override bool CanProceed()
	{
		return this.Executor.Memory.GoalEnemy == null || (!this.Executor.Memory.GoalEnemy.IsVisible && Time.time - this.Executor.Memory.GoalEnemy.TimeLastSeen >= 10f);
	}

	// Token: 0x060026AB RID: 9899 RVA: 0x001906CC File Offset: 0x0018E8CC
	public override bool CanRequest(BotOwner requester)
	{
		return true;
	}

	// Token: 0x060026AC RID: 9900 RVA: 0x001906CF File Offset: 0x0018E8CF
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.ContinueNodeLogic;
	}
}
