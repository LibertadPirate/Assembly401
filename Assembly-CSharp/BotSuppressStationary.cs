using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000440 RID: 1088
public class BotSuppressStationary : GClass429
{
	// Token: 0x170005BE RID: 1470
	// (get) Token: 0x06002364 RID: 9060 RVA: 0x0018E6BF File Offset: 0x0018C8BF
	// (set) Token: 0x06002365 RID: 9061 RVA: 0x0018E6C7 File Offset: 0x0018C8C7
	public Func<Vector3> PointToArtSuppress { get; set; }

	// Token: 0x170005BF RID: 1471
	// (get) Token: 0x06002366 RID: 9062 RVA: 0x0018E6D0 File Offset: 0x0018C8D0
	// (set) Token: 0x06002367 RID: 9063 RVA: 0x0018E6D8 File Offset: 0x0018C8D8
	public AbstractSuppressStationary CurUsingLogic { get; set; }

	// Token: 0x06002368 RID: 9064 RVA: 0x0018E6E1 File Offset: 0x0018C8E1
	public BotSuppressStationary(BotOwner owner) : base(owner)
	{
		this.NoSupress = new GClass518(this, owner);
		this.MgSuppress = new GClass517(this, owner);
		this.ArtillerySuppress = new GClass516(this, owner);
		this.CurUsingLogic = this.NoSupress;
	}

	// Token: 0x170005C0 RID: 1472
	// (get) Token: 0x06002369 RID: 9065 RVA: 0x0018E71D File Offset: 0x0018C91D
	// (set) Token: 0x0600236A RID: 9066 RVA: 0x0018E725 File Offset: 0x0018C925
	public float LastHitTargetTime { get; set; }

	// Token: 0x0600236B RID: 9067 RVA: 0x0018E72E File Offset: 0x0018C92E
	public void Activate()
	{
		this.BotOwner_0.WeaponManager.Stationary.OnLinkedWeaponChange += this.method_0;
	}

	// Token: 0x0600236C RID: 9068 RVA: 0x0018E751 File Offset: 0x0018C951
	public void method_0(StationaryWeaponLink obj)
	{
		if (obj == null)
		{
			this.CurUsingLogic = this.NoSupress;
			return;
		}
		if (obj.IsGrenade())
		{
			this.CurUsingLogic = this.ArtillerySuppress;
			return;
		}
		this.CurUsingLogic = this.MgSuppress;
	}

	// Token: 0x0600236D RID: 9069 RVA: 0x0018E78A File Offset: 0x0018C98A
	public void SetTargetGetter(Func<Vector3> pointToArtSuppress)
	{
		this.method_1();
		this.EnemyInfo = null;
		this.PointToArtSuppress = pointToArtSuppress;
	}

	// Token: 0x0600236E RID: 9070 RVA: 0x0018E7A0 File Offset: 0x0018C9A0
	public void SetTargetGetter(Func<Vector3> pointToArtSuppress, EnemyInfo enemyInfo)
	{
		this.method_1();
		this.EnemyInfo = enemyInfo;
		this.PointToArtSuppress = pointToArtSuppress;
	}

	// Token: 0x0600236F RID: 9071 RVA: 0x0018E7B6 File Offset: 0x0018C9B6
	public void method_1()
	{
		if (this.EnemyInfo != null)
		{
			Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.EnemyInfo.Person.ProfileId).BeingHitAction -= this.method_2;
		}
	}

	// Token: 0x06002370 RID: 9072 RVA: 0x0018E7EB File Offset: 0x0018C9EB
	public void Dispose()
	{
		this.method_1();
	}

	// Token: 0x06002371 RID: 9073 RVA: 0x0018E7F3 File Offset: 0x0018C9F3
	public void method_2(DamageInfoStruct damageInfo, EBodyPart arg2, float arg3)
	{
		if (damageInfo.Player != null && damageInfo.Player.iPlayer.Id == this.BotOwner_0.GetPlayer.Id)
		{
			this.LastHitTargetTime = Time.time;
		}
	}

	// Token: 0x06002372 RID: 9074 RVA: 0x0018E82A File Offset: 0x0018CA2A
	public bool HaveEnemy()
	{
		return this.EnemyInfo != null;
	}

	// Token: 0x0400192E RID: 6446
	[NonSerialized]
	public GClass518 NoSupress;

	// Token: 0x0400192F RID: 6447
	[NonSerialized]
	public GClass517 MgSuppress;

	// Token: 0x04001930 RID: 6448
	[NonSerialized]
	public GClass516 ArtillerySuppress;

	// Token: 0x04001931 RID: 6449
	[NonSerialized]
	public EnemyInfo EnemyInfo;
}
