using System;
using EFT;
using UnityEngine;

// Token: 0x0200042F RID: 1071
public class GClass515 : GClass429
{
	// Token: 0x060022DF RID: 8927 RVA: 0x0018DEB7 File Offset: 0x0018C0B7
	public GClass515(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x00303DCC File Offset: 0x00301FCC
	public bool Update()
	{
		if (this.Float_0 < Time.time)
		{
			this.method_1();
		}
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.SetTargetMoveSpeed(0.6f);
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		bool flag = false;
		if (!this.Bool_0 && this.BotOwner_0.Settings.FileSettings.Patrol.USE_PATROL_POINT_ACTION_MOVE_BY_RESERVE_WAY)
		{
			flag = true;
			Vector3 goTo = this.BotOwner_0.PatrollingData.CurPatrolPoint.ActionData.GoTo;
			this.BotOwner_0.GoToPoint(goTo, true, -1f, false, true, true, false, false);
			this.Bool_0 = true;
		}
		if (flag)
		{
			return false;
		}
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return false;
		}
		this.method_0();
		return true;
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x0018DEC0 File Offset: 0x0018C0C0
	public void method_0()
	{
		this.BotOwner_0.PatrollingData.ComeToPoint();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x0018DEDD File Offset: 0x0018C0DD
	public void method_1()
	{
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.Bool_0 = false;
	}

	// Token: 0x040018CB RID: 6347
	[NonSerialized]
	public float Float_0;

	// Token: 0x040018CC RID: 6348
	[NonSerialized]
	public bool Bool_0;
}
