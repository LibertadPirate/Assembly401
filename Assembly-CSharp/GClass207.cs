using System;
using EFT;
using UnityEngine;

// Token: 0x02000158 RID: 344
public class GClass207 : GClass200<GClass26>
{
	// Token: 0x060008CB RID: 2251 RVA: 0x0017B38F File Offset: 0x0017958F
	public GClass207(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00289AB0 File Offset: 0x00287CB0
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 4f;
			this.method_5();
		}
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		this.BotOwner_0.Steering.LookToMovingDirection();
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return;
		}
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x00289B5C File Offset: 0x00287D5C
	public void method_5()
	{
		this.BotOwner_0.BotLay.TryLay();
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == null || this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			CustomNavigationPoint value = this.BotOwner_0.BotAttackManager.PointToGo();
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(value, true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
		{
			this.BotOwner_0.GoToPoint(this.BotOwner_0.Memory.CurCustomCoverPoint.Position, false, -1f, false, true, false, false, false);
		}
	}

	// Token: 0x040007B2 RID: 1970
	[NonSerialized]
	public float Float_0;
}
