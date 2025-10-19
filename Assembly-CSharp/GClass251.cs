using System;
using EFT;
using UnityEngine;

// Token: 0x020001A7 RID: 423
public class GClass251 : GClass200<GClass26>
{
	// Token: 0x17000278 RID: 632
	// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0017C16A File Offset: 0x0017A36A
	public WarnPlayerRequest WarnPlayerRequest_0
	{
		get
		{
			return this.BotOwner_0.WarnData.WarnPlayerRequest;
		}
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x0017C17C File Offset: 0x0017A37C
	public GClass251(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x0017C185 File Offset: 0x0017A385
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.BotOwner_0.CanSprintPlayer)
		{
			this.method_6();
			return;
		}
		this.method_5();
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x0028ED38 File Offset: 0x0028CF38
	public void method_5()
	{
		base.method_0(true);
		this.method_7();
		this.BotOwner_0.Mover.Sprint(false, true);
		if (this.method_10())
		{
			this.BotOwner_0.Mover.IsComeTo(3f, false, null);
			return;
		}
		this.method_8();
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x0028ED8C File Offset: 0x0028CF8C
	public void method_6()
	{
		base.method_0(true);
		this.BotOwner_0.SetPose(1f);
		bool flag = this.BotOwner_0.MoveToEnemyData.TryMoveToEnemy(this.WarnPlayerRequest_0.playerToWarn.Position);
		if (!this.Bool_0)
		{
			this.Bool_0 = true;
			this.Float_3 = Time.time;
		}
		if (flag)
		{
			if (this.BotOwner_0.Mover.IsComeTo(3f, false, null))
			{
				this.method_8();
				return;
			}
		}
		else if (Time.time - this.Float_3 > 15f)
		{
			this.WarnPlayerRequest_0.Dispose();
		}
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x0017C1A1 File Offset: 0x0017A3A1
	public void method_7()
	{
		this.BotOwner_0.Steering.LookToPoint(this.WarnPlayerRequest_0.playerToWarn.Position);
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x0017C1C3 File Offset: 0x0017A3C3
	public void method_8()
	{
		this.method_9();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x0017C1D6 File Offset: 0x0017A3D6
	public void method_9()
	{
		this.WarnPlayerRequest_0.NextState();
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x0028EE2C File Offset: 0x0028D02C
	public bool method_10()
	{
		if (this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
			this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
			this.BotOwner_0.Mover.SetPose(1f);
			if (this.BotOwner_0.MoveToEnemyData.TryMoveToEnemy(this.WarnPlayerRequest_0.playerToWarn.Position))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000839 RID: 2105
	[NonSerialized]
	public const float Float_0 = 15f;

	// Token: 0x0400083A RID: 2106
	[NonSerialized]
	public const float Float_1 = 3f;

	// Token: 0x0400083B RID: 2107
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400083C RID: 2108
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400083D RID: 2109
	[NonSerialized]
	public float Float_3;
}
