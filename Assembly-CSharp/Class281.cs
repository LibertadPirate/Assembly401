using System;
using EFT;
using UnityEngine;

// Token: 0x02000490 RID: 1168
public class Class281 : BotRequest
{
	// Token: 0x060026F6 RID: 9974 RVA: 0x00190A64 File Offset: 0x0018EC64
	public Class281(Player requester) : base(requester, BotRequestType.wait)
	{
		this.EndIfCantExecute = true;
	}

	// Token: 0x170006A3 RID: 1699
	// (get) Token: 0x060026F7 RID: 9975 RVA: 0x00190A81 File Offset: 0x0018EC81
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Fight;
		}
	}

	// Token: 0x060026F8 RID: 9976 RVA: 0x00190A84 File Offset: 0x0018EC84
	public override bool CanRequest(BotOwner requester)
	{
		return !requester.Memory.HaveEnemy || !requester.Memory.GoalEnemy.IsVisible;
	}

	// Token: 0x060026F9 RID: 9977 RVA: 0x00190AA8 File Offset: 0x0018ECA8
	public override void Take(BotOwner executor)
	{
		this.Float_0 = Time.time + 5f;
		base.Take(executor);
	}

	// Token: 0x060026FA RID: 9978 RVA: 0x0030EE90 File Offset: 0x0030D090
	public override bool CanProceed()
	{
		return (!base.Taken || this.Float_0 >= Time.time || this.Float_0 <= 0f) && (!this.Executor.Memory.HaveEnemy || !this.Executor.Memory.GoalEnemy.IsVisible);
	}

	// Token: 0x060026FB RID: 9979 RVA: 0x00190AC2 File Offset: 0x0018ECC2
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return new AICoreActionEndStruct(false);
	}

	// Token: 0x04001B05 RID: 6917
	[NonSerialized]
	public float Float_0 = -1f;

	// Token: 0x04001B06 RID: 6918
	[NonSerialized]
	public const float Float_1 = 5f;
}
