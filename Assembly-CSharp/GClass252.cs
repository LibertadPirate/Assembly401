using System;
using EFT;
using UnityEngine;

// Token: 0x020001B4 RID: 436
public class GClass252 : GClass200<GClass26>
{
	// Token: 0x06000A11 RID: 2577 RVA: 0x0017C41D File Offset: 0x0017A61D
	public GClass252(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A12 RID: 2578 RVA: 0x0028F940 File Offset: 0x0028DB40
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.GetPlayer.Physical.Stamina.Current = 10000f;
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.SetPose(1f);
		if (this.Float_1 < Time.time)
		{
			this.Float_1 = Time.time + 15f;
			this.BotOwner_0.DebugMemory.DebugCoversChecker.SetNewPoint();
			if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
			{
				this.BotOwner_0.GoToPoint(this.BotOwner_0.Memory.CurCustomCoverPoint);
			}
		}
		this.BotOwner_0.Steering.LookToMovingDirection();
		this.method_5();
	}

	// Token: 0x06000A13 RID: 2579 RVA: 0x0017C426 File Offset: 0x0017A626
	public void method_5()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		}
	}

	// Token: 0x0400085D RID: 2141
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400085E RID: 2142
	[NonSerialized]
	public float Float_1;
}
