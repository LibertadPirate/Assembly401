using System;
using EFT;
using UnityEngine;

// Token: 0x0200015C RID: 348
public class GClass211 : GClass200<GClass26>
{
	// Token: 0x060008D6 RID: 2262 RVA: 0x0017B3DD File Offset: 0x001795DD
	public GClass211(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x0028A1A8 File Offset: 0x002883A8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		if (this.BotOwner_0.DeadBodyData.IsNear)
		{
			return;
		}
		this.Float_0 -= Time.deltaTime;
		if (this.Float_0 < 0f)
		{
			this.method_6();
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		if (!this.Bool_0)
		{
			this.Vector3_0 = this.BotOwner_0.DeadBodyData.TargetDeadBody.Position;
			this.BotOwner_0.GoToPoint(this.Vector3_0, true, -1f, false, true, true, false, false);
			this.Bool_0 = true;
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return;
		}
		this.method_5();
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x0017B3E6 File Offset: 0x001795E6
	public void method_5()
	{
		this.BotOwner_0.DeadBodyData.Come();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x0017B403 File Offset: 0x00179603
	public void method_6()
	{
		this.Float_0 = this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.Bool_0 = false;
	}

	// Token: 0x040007BE RID: 1982
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007BF RID: 1983
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040007C0 RID: 1984
	[NonSerialized]
	public Vector3 Vector3_0;
}
