using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200043F RID: 1087
public class BotSuppressShoot : GClass519
{
	// Token: 0x0600235C RID: 9052 RVA: 0x0018E612 File Offset: 0x0018C812
	public BotSuppressShoot([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600235D RID: 9053 RVA: 0x0018E61B File Offset: 0x0018C81B
	public bool Init(EnemyInfo enemyToSupress, CustomNavigationPoint pos = null)
	{
		this.Shoots = 0;
		bool result = base.method_0(enemyToSupress, pos);
		this.Points = null;
		return result;
	}

	// Token: 0x0600235E RID: 9054 RVA: 0x0018E633 File Offset: 0x0018C833
	public bool InitToPoint(Vector3 point, CustomNavigationPoint pos = null)
	{
		this.Shoots = 0;
		bool result = base.method_1(point, pos);
		this.Points = null;
		return result;
	}

	// Token: 0x0600235F RID: 9055 RVA: 0x003059B4 File Offset: 0x00303BB4
	public bool InitToPoints(List<Vector3> point, CustomNavigationPoint pos = null)
	{
		if (point.Count == 0)
		{
			return false;
		}
		this.LimitShots = Mathf.Min(this.BotOwner_0.Settings.FileSettings.Shoot.SUPPRESS_TRIGGERS_DOWN_AS_LIST, point.Count * 2);
		this.ShootIndex = 0;
		this.Points = point;
		return this.InitToPoint(point[this.ShootIndex], pos);
	}

	// Token: 0x06002360 RID: 9056 RVA: 0x0018E64B File Offset: 0x0018C84B
	public override void Activate()
	{
		this.BotOwner_0.ShootData.OnTriggerPressed += this.method_3;
	}

	// Token: 0x06002361 RID: 9057 RVA: 0x0018E669 File Offset: 0x0018C869
	public void ManualUpdate()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (this.Float_1 < Time.time)
		{
			base.method_2(this.BotOwner_0.Settings.FileSettings.Shoot.SUPPRESS_BY_SHOOT_TIME);
		}
	}

	// Token: 0x06002362 RID: 9058 RVA: 0x00305A1C File Offset: 0x00303C1C
	public void method_3()
	{
		if (this.Bool_0)
		{
			this.Shoots++;
			if (this.Points != null)
			{
				this.ShootIndex++;
				if (this.ShootIndex >= this.Points.Count)
				{
					this.ShootIndex = 0;
				}
				this.InitToPoint(this.Points[this.ShootIndex], null);
				if (this.ShootIndex > this.LimitShots)
				{
					base.method_2(this.BotOwner_0.Settings.FileSettings.Shoot.SUPPRESS_BY_SHOOT_TIME);
				}
				return;
			}
			if (this.Shoots > this.BotOwner_0.Settings.FileSettings.Shoot.SUPPRESS_TRIGGERS_DOWN)
			{
				base.method_2(this.BotOwner_0.Settings.FileSettings.Shoot.SUPPRESS_BY_SHOOT_TIME);
			}
		}
	}

	// Token: 0x06002363 RID: 9059 RVA: 0x0018E6A1 File Offset: 0x0018C8A1
	public override void Dispose()
	{
		this.BotOwner_0.ShootData.OnTriggerPressed -= this.method_3;
	}

	// Token: 0x04001926 RID: 6438
	[NonSerialized]
	public int Shoots;

	// Token: 0x04001927 RID: 6439
	[NonSerialized]
	public bool CanShootLastTime;

	// Token: 0x04001928 RID: 6440
	[NonSerialized]
	public float NextShootTimeCheck;

	// Token: 0x04001929 RID: 6441
	[NonSerialized]
	public List<Vector3> Points;

	// Token: 0x0400192A RID: 6442
	[NonSerialized]
	public int ShootIndex;

	// Token: 0x0400192B RID: 6443
	[NonSerialized]
	public int LimitShots;
}
