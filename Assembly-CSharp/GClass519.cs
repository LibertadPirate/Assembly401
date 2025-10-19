using System;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200043D RID: 1085
public abstract class GClass519 : GClass429
{
	// Token: 0x170005BC RID: 1468
	// (get) Token: 0x06002348 RID: 9032 RVA: 0x0018E4BB File Offset: 0x0018C6BB
	// (set) Token: 0x06002349 RID: 9033 RVA: 0x0018E4C3 File Offset: 0x0018C6C3
	public bool Complete { get; set; }

	// Token: 0x170005BD RID: 1469
	// (get) Token: 0x0600234A RID: 9034 RVA: 0x0018E4CC File Offset: 0x0018C6CC
	public CustomNavigationPoint PointToSuppressFrom
	{
		get
		{
			return this.CustomNavigationPoint_0;
		}
	}

	// Token: 0x0600234B RID: 9035 RVA: 0x0018E4D4 File Offset: 0x0018C6D4
	public GClass519([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600234C RID: 9036 RVA: 0x0018E4DD File Offset: 0x0018C6DD
	public float DeltaLastSupperss()
	{
		return Time.time - this.Float_0;
	}

	// Token: 0x0600234D RID: 9037
	public abstract void Activate();

	// Token: 0x0600234E RID: 9038 RVA: 0x0018E4EB File Offset: 0x0018C6EB
	public bool method_0(EnemyInfo enemyToSupress, CustomNavigationPoint pos = null)
	{
		this.CustomNavigationPoint_0 = pos;
		this.Bool_0 = true;
		this.Complete = false;
		this.Float_1 = Time.time + 15f;
		this.EnemyInfo_0 = enemyToSupress;
		this.Nullable_0 = null;
		return true;
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x0018E527 File Offset: 0x0018C727
	public bool method_1(Vector3 posToShoot, CustomNavigationPoint pos = null)
	{
		this.CustomNavigationPoint_0 = pos;
		this.Bool_0 = true;
		this.Float_1 = Time.time + 15f;
		this.Complete = false;
		this.EnemyInfo_0 = null;
		this.Nullable_0 = new Vector3?(posToShoot);
		return true;
	}

	// Token: 0x06002350 RID: 9040 RVA: 0x003056B4 File Offset: 0x003038B4
	public virtual Vector3? GetPoint()
	{
		if (this.Nullable_0 != null)
		{
			return new Vector3?(this.Nullable_0.Value);
		}
		BotUnderbarrelLauncherController underbarrelLauncherController = this.BotOwner_0.WeaponManager.UnderbarrelLauncherController;
		if (this.EnemyInfo_0 != null)
		{
			return new Vector3?(underbarrelLauncherController.IsActive ? this.EnemyInfo_0.EnemyLastPositionReal : (this.EnemyInfo_0.EnemyLastPositionReal + BotOwner.STAY_HEIGHT));
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			return new Vector3?(underbarrelLauncherController.IsActive ? goalEnemy.EnemyLastPositionReal : (goalEnemy.EnemyLastPositionReal + BotOwner.STAY_HEIGHT));
		}
		EnemyInfo lastEnemy = this.BotOwner_0.Memory.LastEnemy;
		if (lastEnemy != null)
		{
			return new Vector3?(underbarrelLauncherController.IsActive ? lastEnemy.EnemyLastPositionReal : (lastEnemy.EnemyLastPositionReal + BotOwner.STAY_HEIGHT));
		}
		return null;
	}

	// Token: 0x06002351 RID: 9041 RVA: 0x0018E563 File Offset: 0x0018C763
	public void method_2(float delta)
	{
		this.Complete = true;
		this.Float_0 = Time.time;
		EnemyInfo enemyInfo_ = this.EnemyInfo_0;
		if (enemyInfo_ != null)
		{
			enemyInfo_.SetSuppressEndTime(this.Float_0 + delta);
		}
		this.Bool_0 = false;
	}

	// Token: 0x06002352 RID: 9042
	public abstract void Dispose();

	// Token: 0x0400191E RID: 6430
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400191F RID: 6431
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001920 RID: 6432
	[NonSerialized]
	public EnemyInfo EnemyInfo_0;

	// Token: 0x04001921 RID: 6433
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001922 RID: 6434
	[NonSerialized]
	public Vector3? Nullable_0;

	// Token: 0x04001923 RID: 6435
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001924 RID: 6436
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
