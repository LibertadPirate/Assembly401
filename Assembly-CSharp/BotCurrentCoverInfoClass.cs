using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000242 RID: 578
public class BotCurrentCoverInfoClass
{
	// Token: 0x1700037F RID: 895
	// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0017F199 File Offset: 0x0017D399
	// (set) Token: 0x06000E2A RID: 3626 RVA: 0x0017F1A1 File Offset: 0x0017D3A1
	public float ComeToCoverTime { get; set; }

	// Token: 0x17000380 RID: 896
	// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0017F1AA File Offset: 0x0017D3AA
	// (set) Token: 0x06000E2C RID: 3628 RVA: 0x0017F1B2 File Offset: 0x0017D3B2
	public CustomNavigationPoint LastCover { get; set; }

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x06000E2D RID: 3629 RVA: 0x0017F1BB File Offset: 0x0017D3BB
	// (set) Token: 0x06000E2E RID: 3630 RVA: 0x0017F1C3 File Offset: 0x0017D3C3
	public float LeaveCoverTime { get; set; }

	// Token: 0x17000382 RID: 898
	// (get) Token: 0x06000E2F RID: 3631 RVA: 0x0017F1CC File Offset: 0x0017D3CC
	// (set) Token: 0x06000E30 RID: 3632 RVA: 0x0017F1D4 File Offset: 0x0017D3D4
	public float LastChangeCoverStatusTime { get; set; }

	// Token: 0x17000383 RID: 899
	// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0017F1DD File Offset: 0x0017D3DD
	// (set) Token: 0x06000E32 RID: 3634 RVA: 0x002A08B8 File Offset: 0x0029EAB8
	public ShootCoverStatus CoverStatus
	{
		get
		{
			return this.ShootCoverStatus_0;
		}
		set
		{
			if (this.ShootCoverStatus_0 == value)
			{
				return;
			}
			this.ShootsFromCover = 0;
			this.LastChangeCoverStatusTime = Time.time;
			this.ShootCoverStatus_0 = value;
			switch (this.ShootCoverStatus_0)
			{
			case ShootCoverStatus.covered:
				break;
			case ShootCoverStatus.changingToShot:
				this.Float_5 = Time.time + this.BotOwner_0.Settings.FileSettings.Cover.HIDE_TO_COVER_TIME;
				break;
			case ShootCoverStatus.changingToCover:
				this.Float_4 = Time.time + this.BotOwner_0.Settings.FileSettings.Cover.HIDE_TO_COVER_TIME;
				return;
			case ShootCoverStatus.shooting:
				this.AttackFromCoverType_0 = AttackFromCoverType.shoot;
				if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenade)
				{
					this.AttackFromCoverType_0 = AttackFromCoverType.grenade;
				}
				this.nextToLookTime = this.BotOwner_0.Settings.Current.WaitInCoverBetweenShotsSecCurrent + Time.time;
				return;
			default:
				return;
			}
		}
	}

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x06000E33 RID: 3635 RVA: 0x0017F1E5 File Offset: 0x0017D3E5
	// (set) Token: 0x06000E34 RID: 3636 RVA: 0x0017F1ED File Offset: 0x0017D3ED
	public CustomNavigationPoint CovPoint { get; set; }

	// Token: 0x17000385 RID: 901
	// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0017F1F6 File Offset: 0x0017D3F6
	public bool IsCoveringComplete
	{
		get
		{
			return this.Float_4 < Time.time;
		}
	}

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x06000E36 RID: 3638 RVA: 0x0017F205 File Offset: 0x0017D405
	public bool IsOutOfCoverComplete
	{
		get
		{
			return this.Float_5 < Time.time;
		}
	}

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x06000E37 RID: 3639 RVA: 0x0017F214 File Offset: 0x0017D414
	public bool HaveCover
	{
		get
		{
			return this.CovPoint != null;
		}
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x0017F21F File Offset: 0x0017D41F
	public BotCurrentCoverInfoClass(BotOwner player)
	{
		this.BotOwner_0 = player;
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x0017F239 File Offset: 0x0017D439
	public float CalcSit()
	{
		if (this.Float_6 > 0f)
		{
			this.Float_6 -= Time.deltaTime * 2f;
		}
		return Mathf.Clamp(this.Float_6, 0f, 1.2f);
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0017F275 File Offset: 0x0017D475
	public void TryCheckSafe()
	{
		if (this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + this.BotOwner_0.Settings.FileSettings.Cover.TIME_CHECK_SAFE;
			this.method_1();
		}
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x002A099C File Offset: 0x0029EB9C
	public void ComeToCover()
	{
		if (this.CovPoint == null)
		{
			return;
		}
		this.BotOwner_0.BotLight.TurnOff(true, false);
		this.BotOwner_0.ShootData.NullShootsBetween();
		this.BotOwner_0.BotRun.StopRunAnyway();
		this.CoverStatus = ShootCoverStatus.shooting;
		this.Float_4 = 0f;
		this.Float_5 = 0f;
		this.ComeToCoverTime = Time.time;
		this.BotOwner_0.BotPersonalStats.CoverTaken();
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0017F2B0 File Offset: 0x0017D4B0
	public void Leaved()
	{
		this.Int_0 = 0;
		this.Int_1 = 0;
		this.Int_2 = 0;
		this.LeaveCoverTime = Time.time;
		this.SetCover(null, true);
		this.ShootCoverStatus_0 = ShootCoverStatus.shooting;
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x002A0A1C File Offset: 0x0029EC1C
	public bool ShouldGoToCover()
	{
		bool flag = false;
		AttackFromCoverType attackFromCoverType_ = this.AttackFromCoverType_0;
		if (attackFromCoverType_ != AttackFromCoverType.shoot)
		{
			if (attackFromCoverType_ == AttackFromCoverType.grenade)
			{
				flag = (this.nextToLookTime < Time.time || this.BotOwner_0.WeaponManager.Grenades.NearLastThrow);
			}
		}
		else
		{
			flag = (this.ShootsFromCover > this.BotOwner_0.Settings.FileSettings.Shoot.SHOOT_FROM_COVER || this.nextToLookTime < Time.time || this.BotOwner_0.WeaponManager.Reload.BulletCount == 0);
		}
		if (flag)
		{
			this.CoverStatus = ShootCoverStatus.changingToCover;
			this.Float_6 = 1.2f;
			return true;
		}
		return false;
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x002A0AC8 File Offset: 0x0029ECC8
	public bool CanChangeWayByDist()
	{
		return this.CovPoint == null || (this.CovPoint.Position - this.BotOwner_0.Transform.position).sqrMagnitude > this.BotOwner_0.Settings.FileSettings.Cover.DIST_CANT_CHANGE_WAY_SQR;
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x0017F2E1 File Offset: 0x0017D4E1
	public void Spotted()
	{
		this.SetCover(null, true);
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x002A0B24 File Offset: 0x0029ED24
	public void SetCover(CustomNavigationPoint value, bool withSetOwner = true)
	{
		if (this.CovPoint != null)
		{
			this.LastCover = this.CovPoint;
		}
		if (this.CovPoint != null)
		{
			if (this.CovPoint == value)
			{
				return;
			}
			this.CovPoint.SetFree();
		}
		if (value != null && !value.IsFreeById(this.BotOwner_0.Id))
		{
			bool flag = GClass398.Instance.IsTraceEnable();
			bool flag2 = false;
			if (flag)
			{
				BotLogicDecision? botLogicDecision;
				string message = string.Format("Set target point to bot{0}.  pointId:{1}   prev:{2}  withSetOwner:{3} Layer:{4} Decision:{5}", new object[]
				{
					this.BotOwner_0.Id,
					value.Id,
					(this.CovPoint != null) ? this.CovPoint.Id.ToString() : "null",
					withSetOwner,
					this.BotOwner_0.Brain.ActiveLayerName(),
					(this.BotOwner_0.Brain.LastDecision != null) ? botLogicDecision.GetValueOrDefault().ToString() : null
				});
				if (flag2)
				{
					Debug.LogError(message);
				}
			}
			int connectionGroupId = value.CorePointInGame.ConnectionGroupId;
			int connectionGroupId2 = this.BotOwner_0.StartCorePoint.ConnectionGroupId;
		}
		this.CovPoint = value;
		if (withSetOwner)
		{
			CustomNavigationPoint covPoint = this.CovPoint;
			if (covPoint == null)
			{
				return;
			}
			covPoint.SetOwner(this.BotOwner_0);
		}
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x002A0C80 File Offset: 0x0029EE80
	public void HitInCoverByEnemy(Vector3 position)
	{
		this.Int_1++;
		if (this.Int_1 >= this.BotOwner_0.Settings.FileSettings.Cover.HITS_TO_LEAVE_COVER)
		{
			this.BotOwner_0.Memory.Spotted(true, new Vector3?(position), null);
		}
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x002A0CE0 File Offset: 0x0029EEE0
	public void HitInCoverByUnknown(Vector3 position)
	{
		this.Int_2++;
		if (this.Int_2 >= this.BotOwner_0.Settings.FileSettings.Cover.HITS_TO_LEAVE_COVER_UNKNOWN)
		{
			this.BotOwner_0.Memory.Spotted(true, new Vector3?(position), null);
		}
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x002A0D40 File Offset: 0x0029EF40
	public void AddShootDirection()
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + this.BotOwner_0.Settings.FileSettings.Cover.SHOOT_NEAR_SEC_PERIOD;
			this.Int_0++;
			if (this.Int_0 >= this.BotOwner_0.Settings.FileSettings.Cover.SHOOT_NEAR_TO_LEAVE)
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
			}
		}
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x0017F2EB File Offset: 0x0017D4EB
	public bool UseDogFight(float delta)
	{
		if (this.Bool_0)
		{
			bool flag = Time.time - this.LeaveCoverTime < delta;
			if (!flag)
			{
				this.Bool_0 = false;
			}
			return flag;
		}
		return false;
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x0017F310 File Offset: 0x0017D510
	public void SetPathToCover(CustomNavigationPoint resultPoint)
	{
		this.CoverWithPath.ResultPoint = resultPoint;
		this.CoverWithPath.SetTime = Time.time;
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x0017F32E File Offset: 0x0017D52E
	public void method_0()
	{
		this.Bool_0 = true;
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x002A0DD4 File Offset: 0x0029EFD4
	public void method_1()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Cover.CHECK_COVER_ENEMY_LOOK)
		{
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || !goalEnemy.IsVisible)
		{
			return;
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.ENEMY_DIST_TO_GO_OUT)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.UseDogFightOut();
			return;
		}
		if (this.BotOwner_0.IsEnemyLookingAtMe(goalEnemy))
		{
			Vector3 direction = this.BotOwner_0.Transform.position - goalEnemy.CurrPosition;
			float magnitude = direction.magnitude;
			if (magnitude < this.BotOwner_0.Settings.FileSettings.Cover.DIST_CHECK_SFETY && !Physics.Raycast(new Ray(goalEnemy.Person.WeaponRoot.position, direction), magnitude, LayerMaskClass.HighPolyWithTerrainMask))
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				this.BotOwner_0.Memory.UseDogFightOut();
			}
		}
	}

	// Token: 0x04000C24 RID: 3108
	[NonSerialized]
	public const float Float_0 = 2f;

	// Token: 0x04000C25 RID: 3109
	[NonSerialized]
	public const float Float_1 = 1.2f;

	// Token: 0x04000C26 RID: 3110
	public float nextToLookTime;

	// Token: 0x04000C27 RID: 3111
	public int ShootsFromCover;

	// Token: 0x04000C28 RID: 3112
	public GClass423 CoverWithPath = new GClass423();

	// Token: 0x04000C29 RID: 3113
	[NonSerialized]
	public ShootCoverStatus ShootCoverStatus_0;

	// Token: 0x04000C2A RID: 3114
	[NonSerialized]
	public float Float_2;

	// Token: 0x04000C2B RID: 3115
	[NonSerialized]
	public AttackFromCoverType AttackFromCoverType_0;

	// Token: 0x04000C2C RID: 3116
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04000C2D RID: 3117
	[NonSerialized]
	public int Int_0;

	// Token: 0x04000C2E RID: 3118
	[NonSerialized]
	public int Int_1;

	// Token: 0x04000C2F RID: 3119
	[NonSerialized]
	public int Int_2;

	// Token: 0x04000C30 RID: 3120
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000C31 RID: 3121
	[NonSerialized]
	public float Float_3;

	// Token: 0x04000C32 RID: 3122
	[NonSerialized]
	public float Float_4;

	// Token: 0x04000C33 RID: 3123
	[NonSerialized]
	public float Float_5;

	// Token: 0x04000C34 RID: 3124
	[NonSerialized]
	public float Float_6;

	// Token: 0x04000C35 RID: 3125
	[CompilerGenerated]
	[NonSerialized]
	public float Float_7;

	// Token: 0x04000C36 RID: 3126
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04000C37 RID: 3127
	[CompilerGenerated]
	[NonSerialized]
	public float Float_8;

	// Token: 0x04000C38 RID: 3128
	[CompilerGenerated]
	[NonSerialized]
	public float Float_9;

	// Token: 0x04000C39 RID: 3129
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;
}
