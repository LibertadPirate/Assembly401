using System;
using EFT;
using UnityEngine;

// Token: 0x02000160 RID: 352
public class GClass214 : GClass200<GClass26>
{
	// Token: 0x17000256 RID: 598
	// (get) Token: 0x060008EC RID: 2284 RVA: 0x0017B517 File Offset: 0x00179717
	public GClass596 GClass596_0
	{
		get
		{
			return this.BotOwner_0.BotRequestController.CurRequest as GClass596;
		}
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x0017B52E File Offset: 0x0017972E
	public GClass214(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x0028A4D8 File Offset: 0x002886D8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		if (this.Float_0 < Time.time)
		{
			this.method_6();
		}
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.SetTargetMoveSpeed(0.6f);
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		this.BotOwner_0.Sprint(false, true);
		if (!this.Bool_0)
		{
			Vector3 position = this.GClass596_0.Door.transform.position;
			this.BotOwner_0.GoToPoint(position, true, -1f, false, true, true, false, false);
			this.Bool_0 = true;
		}
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return;
		}
		this.method_5();
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0017B537 File Offset: 0x00179737
	public void method_5()
	{
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0017B544 File Offset: 0x00179744
	public void method_6()
	{
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.Bool_0 = false;
	}

	// Token: 0x040007C5 RID: 1989
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007C6 RID: 1990
	[NonSerialized]
	public bool Bool_0;
}
