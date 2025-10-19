using System;
using EFT;
using UnityEngine;

// Token: 0x0200016A RID: 362
public class GClass220 : GClass200<GClass26>
{
	// Token: 0x0600090F RID: 2319 RVA: 0x0017B733 File Offset: 0x00179933
	public GClass220(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0028ADEC File Offset: 0x00288FEC
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.Mover.Sprint(false, true);
		if (this.BotOwner_0.SuppressShoot.PointToSuppressFrom == null)
		{
			this.BotOwner_0.StopMove();
			return;
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, true, null))
		{
			return;
		}
		if (this.Float_0 > Time.time)
		{
			this.Float_0 = Time.time + 1f;
			this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
			this.BotOwner_0.GoToPoint(this.BotOwner_0.SuppressShoot.PointToSuppressFrom);
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		this.method_5();
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0017B73C File Offset: 0x0017993C
	public void method_5()
	{
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x040007D1 RID: 2001
	[NonSerialized]
	public float Float_0;
}
