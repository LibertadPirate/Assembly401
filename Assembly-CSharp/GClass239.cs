using System;
using EFT;
using UnityEngine;

// Token: 0x02000166 RID: 358
public class GClass239 : GClass236
{
	// Token: 0x06000905 RID: 2309 RVA: 0x0017B695 File Offset: 0x00179895
	public GClass239(BotOwner bot) : base(bot, 70f, 30f)
	{
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x0017B6A8 File Offset: 0x001798A8
	public override void LookSimple()
	{
		this.BotObserveDataClass.SetVectorToLook(this.BotOwner_0.Position - this.BotOwner_0.Mover.CurrentCornerPoint);
		this.BotObserveDataClass.Update();
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x0028AC4C File Offset: 0x00288E4C
	public override void MoveToMainTarget()
	{
		bool flag = this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, true, null);
		this.BotOwner_0.SetPose(1f);
		if (flag && !this.BotOwner_0.Memory.ComeToPoint())
		{
			this.BotOwner_0.BotAttackManager.UpdateNextTick();
		}
		if (!this.BotOwner_0.HasPathAndNotComplete && this.BotOwner_0.GoToSomePointData.HaveTarget())
		{
			if ((this.BotOwner_0.Position - this.MainTargetPosition).sqrMagnitude > 1f)
			{
				this.BotOwner_0.GoToPoint(this.MainTargetPosition, true, -1f, false, true, true, false, false);
				return;
			}
			if (!this.BotOwner_0.Memory.ComeToPoint())
			{
				this.BotOwner_0.BotAttackManager.UpdateNextTick();
			}
		}
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x0028AD40 File Offset: 0x00288F40
	public override void MoverToMainTarget(CustomNavigationPoint navigationPoint)
	{
		if (!base.method_6(this.MainTargetPosition))
		{
			this.BotOwner_0.GoToPoint(this.MainTargetPosition, true, -1f, false, true, true, false, false);
		}
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x06000909 RID: 2313 RVA: 0x0017B6E0 File Offset: 0x001798E0
	public override Vector3 MainTargetPosition
	{
		get
		{
			return this.BotOwner_0.GoToSomePointData.Point;
		}
	}
}
