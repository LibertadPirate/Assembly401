using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000165 RID: 357
public class GClass217 : GClass200<GClass26>
{
	// Token: 0x17000258 RID: 600
	// (get) Token: 0x060008FF RID: 2303 RVA: 0x0017B61F File Offset: 0x0017981F
	public GClass593 GClass593_0
	{
		get
		{
			return this.BotOwner_0.BotRequestController.CurRequest as GClass593;
		}
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x0017B636 File Offset: 0x00179836
	public GClass217(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000901 RID: 2305 RVA: 0x0028AB48 File Offset: 0x00288D48
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.Mover.Sprint(false, true);
		if (this.Float_0 < Time.time)
		{
			this.method_7();
		}
		this.method_5();
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return;
		}
		this.method_6();
	}

	// Token: 0x06000902 RID: 2306 RVA: 0x0017B63F File Offset: 0x0017983F
	public void method_5()
	{
		this.BotOwner_0.Memory.botObserveData.SetVector(false);
		this.BotOwner_0.Memory.botObserveData.Update();
	}

	// Token: 0x06000903 RID: 2307 RVA: 0x0017B66C File Offset: 0x0017986C
	public void method_6()
	{
		this.GClass593_0.Complete();
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x06000904 RID: 2308 RVA: 0x0028ABC0 File Offset: 0x00288DC0
	public void method_7()
	{
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		this.BotOwner_0.Mover.SetPose(1f);
		if (this.BotOwner_0.GoToPoint(this.GClass593_0.Position, true, -1f, false, true, true, false, false) != NavMeshPathStatus.PathComplete)
		{
			this.GClass593_0.Dispose();
		}
	}

	// Token: 0x040007CC RID: 1996
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007CD RID: 1997
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040007CE RID: 1998
	[NonSerialized]
	public bool Bool_0;
}
