using System;
using EFT;
using UnityEngine;

// Token: 0x02000164 RID: 356
public class GClass216 : GClass200<GClass26>
{
	// Token: 0x17000257 RID: 599
	// (get) Token: 0x060008FA RID: 2298 RVA: 0x0017B5E1 File Offset: 0x001797E1
	public GClass598 GClass598_0
	{
		get
		{
			return this.BotOwner_0.BotRequestController.CurRequest as GClass598;
		}
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x0017B5F8 File Offset: 0x001797F8
	public GClass216(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x0028AA44 File Offset: 0x00288C44
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.Mover.Sprint(false, true);
		if (this.Float_0 < Time.time)
		{
			this.method_6();
		}
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return;
		}
		this.method_5();
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x0017B601 File Offset: 0x00179801
	public void method_5()
	{
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x0028AAD4 File Offset: 0x00288CD4
	public void method_6()
	{
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		this.BotOwner_0.GoToPoint(this.GClass598_0.ThrowFromPos.Value, true, -1f, false, true, true, false, false);
	}

	// Token: 0x040007CB RID: 1995
	[NonSerialized]
	public float Float_0;
}
