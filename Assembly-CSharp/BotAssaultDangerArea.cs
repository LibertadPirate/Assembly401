using System;
using EFT;
using UnityEngine;

// Token: 0x02000278 RID: 632
public class BotAssaultDangerArea : GClass429
{
	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x060010CB RID: 4299 RVA: 0x00180D65 File Offset: 0x0017EF65
	// (set) Token: 0x060010CC RID: 4300 RVA: 0x00180D6D File Offset: 0x0017EF6D
	public MiniAssaultBotsGroup AssaultGroup { get; set; }

	// Token: 0x170003EB RID: 1003
	// (get) Token: 0x060010CD RID: 4301 RVA: 0x00180D76 File Offset: 0x0017EF76
	public bool HaveTarget
	{
		get
		{
			return this.AssaultGroup != null;
		}
	}

	// Token: 0x170003EC RID: 1004
	// (get) Token: 0x060010CE RID: 4302 RVA: 0x00180D81 File Offset: 0x0017EF81
	public EBotAssaultAreaStatus ShallAssault
	{
		get
		{
			return this.AssaultGroup.Status;
		}
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x00180D8E File Offset: 0x0017EF8E
	public BotAssaultDangerArea(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x00180D97 File Offset: 0x0017EF97
	public void AreaCompleted()
	{
		this.AssaultGroup = null;
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x002AAEAC File Offset: 0x002A90AC
	public void FindCover()
	{
		Vector3 a = GClass855.NormalizeFastSelf(this.AssaultGroup.AreaToAssaut.Point - this.BotOwner_0.Position);
		Vector3 pos = this.AssaultGroup.AreaToAssaut.Point - a * 20f;
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, null, false, 1000);
		this.PointToBeClose = closestPoint;
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x00180DA0 File Offset: 0x0017EFA0
	public void Activate()
	{
		this.AssaultGroup = null;
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x00180DA9 File Offset: 0x0017EFA9
	public void SetActivaArea(MiniAssaultBotsGroup botZoneDangerArea)
	{
		this.AssaultGroup = botZoneDangerArea;
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x00180DB2 File Offset: 0x0017EFB2
	public bool ShallEndHoldPosition()
	{
		if (this.LastEndHoldPos < Time.time)
		{
			this.LastEndHoldPos = Time.time + 3f;
			return true;
		}
		return false;
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x00180DD5 File Offset: 0x0017EFD5
	public CustomNavigationPoint GetCloseCover()
	{
		if (this.PointToBeClose == null && this.LastCHeckHoldPoint < Time.time)
		{
			this.LastCHeckHoldPoint = Time.time + 3f;
			this.FindCover();
		}
		return this.PointToBeClose;
	}

	// Token: 0x04000D65 RID: 3429
	[NonSerialized]
	public const float DIST_TO_COME_CLOSE = 20f;

	// Token: 0x04000D66 RID: 3430
	[NonSerialized]
	public CustomNavigationPoint PointToBeClose;

	// Token: 0x04000D67 RID: 3431
	[NonSerialized]
	public float LastEndHoldPos;

	// Token: 0x04000D68 RID: 3432
	[NonSerialized]
	public float LastCHeckHoldPoint;
}
