using System;
using EFT;
using UnityEngine;

// Token: 0x02000198 RID: 408
public class GClass277 : GClass276
{
	// Token: 0x17000271 RID: 625
	// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0017BE5F File Offset: 0x0017A05F
	public CustomNavigationPoint CustomNavigationPoint_0
	{
		get
		{
			return this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint;
		}
	}

	// Token: 0x060009A5 RID: 2469 RVA: 0x0017BE76 File Offset: 0x0017A076
	public GClass277(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x0028D2A8 File Offset: 0x0028B4A8
	public override void UpdateNodeByBrain(GClass28 data)
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			base.method_1(data);
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.UpdateUseCover(data);
			return;
		}
		if (Vector3.Dot(goalEnemy.Direction, this.CustomNavigationPoint_0.ToWallVector) > 0f)
		{
			this.UpdateUseCover(data);
			return;
		}
		base.method_1(data);
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x0028D310 File Offset: 0x0028B510
	public void UpdateUseCover(GClass26 data)
	{
		if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.CanSwitchInFight(this.BotOwner_0))
		{
			this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryEnable(null);
		}
		bool flag = this.method_4(true);
		this.method_10();
		if (flag)
		{
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
		}
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x0028D374 File Offset: 0x0028B574
	public bool method_4(bool updateVisibility)
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			return false;
		}
		this.BotOwner_0.BotLight.TurnOn(false);
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.Memory.BotCurrentCoverInfo.TryCheckSafe();
		if (updateVisibility)
		{
			if (this.BotOwner_0.Memory.GoalEnemy != null)
			{
				if (this.BotOwner_0.Memory.GoalEnemy.IsVisible)
				{
					if (this.BotOwner_0.Memory.GoalEnemy.LastPartToShoot != null)
					{
						this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.Memory.GoalEnemy.LastPartToShoot.Position);
					}
					else
					{
						this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.Memory.GoalEnemy.GetBodyPartPosition());
					}
				}
				else
				{
					this.BotOwner_0.LookData.SetLookPointByHearing(null);
				}
			}
			else
			{
				this.BotOwner_0.Steering.LookToDirection(this.BotOwner_0.Memory.CurCustomCoverPoint.ToWallVector);
			}
		}
		switch (this.BotOwner_0.Memory.BotCurrentCoverInfo.CoverStatus)
		{
		case ShootCoverStatus.covered:
			this.method_9();
			if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
			{
				if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.NeedToReload())
				{
					this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryReload(null);
				}
			}
			else if (!this.BotOwner_0.WeaponManager.HaveBullets)
			{
				this.BotOwner_0.WeaponManager.Reload.TryReload();
			}
			if (this.method_11())
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.CoverStatus = ShootCoverStatus.changingToShot;
				this.Bool_0 = false;
			}
			break;
		case ShootCoverStatus.changingToShot:
			if (this.method_8())
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.CoverStatus = ShootCoverStatus.shooting;
				return false;
			}
			this.method_6();
			break;
		case ShootCoverStatus.changingToCover:
			this.method_5();
			break;
		case ShootCoverStatus.shooting:
			this.method_9();
			if (this.Gclass274_0.UpdateTryThrow())
			{
				return false;
			}
			if (this.BotOwner_0.Memory.BotCurrentCoverInfo.ShouldGoToCover() || this.BotOwner_0.WeaponManager.Reload.Reloading)
			{
				this.Bool_0 = false;
			}
			if (this.method_8())
			{
				return true;
			}
			if (this.BotOwner_0.Memory.GoalEnemy != null)
			{
				this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
			}
			break;
		}
		return false;
	}

	// Token: 0x060009A9 RID: 2473 RVA: 0x0028D628 File Offset: 0x0028B828
	public void method_5()
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			return;
		}
		CoverLevel coverLevel = this.CustomNavigationPoint_0.CoverLevel;
		if (coverLevel != CoverLevel.Stay)
		{
			if (coverLevel - CoverLevel.Sit <= 1)
			{
				float pose = this.BotOwner_0.Memory.BotCurrentCoverInfo.CalcSit();
				this.BotOwner_0.SetPose(pose);
			}
		}
		else if (this.BotOwner_0.Memory.BotCurrentCoverInfo.CoverStatus != ShootCoverStatus.covered)
		{
			if (this.BotOwner_0.WeaponManager.Grenades.ThrowindNow)
			{
				this.BotOwner_0.StopMove();
				return;
			}
			this.BotOwner_0.Tilt.Stop();
			Vector3 position = this.CustomNavigationPoint_0.Position;
			if (!this.Bool_0)
			{
				this.Bool_0 = true;
				this.BotOwner_0.GoToPoint(position, true, 0.1f, false, true, true, false, false);
			}
		}
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo.IsCoveringComplete)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.CoverStatus = ShootCoverStatus.covered;
		}
	}

	// Token: 0x060009AA RID: 2474 RVA: 0x0028D724 File Offset: 0x0028B924
	public void method_6()
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		CoverLevel coverLevel = this.CustomNavigationPoint_0.CoverLevel;
		if (coverLevel != CoverLevel.Stay)
		{
			if (coverLevel - CoverLevel.Sit <= 1)
			{
				if (base.method_2())
				{
					this.BotOwner_0.SetPose(1f);
				}
				Vector3 firePosition = this.CustomNavigationPoint_0.FirePosition;
				firePosition.y = this.CustomNavigationPoint_0.Position.y;
				if ((double)(firePosition - this.BotOwner_0.Position).sqrMagnitude > 0.01)
				{
					this.BotOwner_0.GoToPoint(firePosition, true, 0.3f, false, true, true, false, false);
					this.BotOwner_0.Mover.SetTargetMoveSpeed(0.2f);
				}
			}
		}
		else
		{
			this.BotOwner_0.Mover.SetTargetMoveSpeed(0.001f);
			Vector3 firePosition2 = this.CustomNavigationPoint_0.FirePosition;
			firePosition2.y = this.CustomNavigationPoint_0.Position.y;
			if (this.CustomNavigationPoint_0.StrategyType == PointWithNeighborType.cover && goalEnemy != null)
			{
				Vector3 a = GClass855.NormalizeFastSelf(goalEnemy.CurrPosition - this.CustomNavigationPoint_0.Position);
				Vector3 toWallVector = this.CustomNavigationPoint_0.ToWallVector;
				if (GClass855.IsAngLessNormalized(a, toWallVector, 0.7071068f))
				{
					this.BotOwner_0.Tilt.Set(this.CustomNavigationPoint_0.TiltType);
				}
			}
			if (Time.time - this.BotOwner_0.Memory.BotCurrentCoverInfo.LastChangeCoverStatusTime > 0.6f)
			{
				this.BotOwner_0.GoToPoint(firePosition2, true, 0.1f, false, true, true, false, false);
			}
			if (base.method_2())
			{
				this.BotOwner_0.SetPose(1f);
			}
		}
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo.IsOutOfCoverComplete)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.CoverStatus = ShootCoverStatus.shooting;
			this.BotOwner_0.StopMove();
		}
	}

	// Token: 0x060009AB RID: 2475 RVA: 0x0028D924 File Offset: 0x0028BB24
	public bool method_7()
	{
		if (!this.CustomNavigationPoint_0.AlwaysGood)
		{
			return false;
		}
		if (this.BotOwner_0.BotLay.IsLay)
		{
			return false;
		}
		if (this.Float_9 < Time.time)
		{
			this.Float_9 = Time.time + 6f;
			if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.BotLay.CanShootPos(this.BotOwner_0.Memory.GoalEnemy.EnemyLastPosition, this.CustomNavigationPoint_0.AlwaysGood, false))
			{
				this.BotOwner_0.BotLay.TryLay();
				return true;
			}
		}
		return false;
	}

	// Token: 0x060009AC RID: 2476 RVA: 0x0028D9CC File Offset: 0x0028BBCC
	public bool method_8()
	{
		ShootFromCoverType shootType = this.ShootType;
		if (shootType != ShootFromCoverType.ToPlayer)
		{
			return shootType != ShootFromCoverType.ToPoint || this.BotOwner_0.Memory.BotCurrentCoverInfo.IsOutOfCoverComplete;
		}
		return this.BotOwner_0.Memory.GoalEnemy != null && (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive || (this.BotOwner_0.Memory.GoalEnemy.IsVisible && this.BotOwner_0.Memory.GoalEnemy.CanShoot));
	}

	// Token: 0x060009AD RID: 2477 RVA: 0x0017BE7F File Offset: 0x0017A07F
	public void method_9()
	{
		this.BotOwner_0.Mover.Stop();
		this.BotOwner_0.SetTargetMoveSpeed(0f);
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x0028DA5C File Offset: 0x0028BC5C
	public void method_10()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Cover.SHALL_CHANGE_COVER_IF_CAN_SHOOT)
		{
			return;
		}
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo.CoverStatus != ShootCoverStatus.shooting)
		{
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		if (Time.time - goalEnemy.PersonalLastSeenTime < 3f && Time.time - this.BotOwner_0.Memory.BotCurrentCoverInfo.LastChangeCoverStatusTime > 0.5f && this.BotOwner_0.ShootData.LastTriggerPressd - this.BotOwner_0.Memory.ComeToCoverTime > this.BotOwner_0.Settings.FileSettings.Cover.CHANGE_COVER_IF_CANT_SHOOT_SEC)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
		}
	}

	// Token: 0x060009AF RID: 2479 RVA: 0x0028DB4C File Offset: 0x0028BD4C
	public bool method_11()
	{
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo == null)
		{
			return false;
		}
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy.IsVisible && goalEnemy.CanShoot && goalEnemy.Distance < 32f)
			{
				this.BotOwner_0.WeaponManager.Reload.TryStopReload();
			}
			return false;
		}
		BotUnderbarrelLauncherController underbarrelLauncherController = this.BotOwner_0.WeaponManager.UnderbarrelLauncherController;
		LauncherItemClass launcher;
		return (this.BotOwner_0.WeaponManager.Reload.BulletCount > 0 || !underbarrelLauncherController.TryGetUnderbarrelWeapon(out launcher) || underbarrelLauncherController.AmmoQuery(launcher).Count != 0) && this.BotOwner_0.Memory.BotCurrentCoverInfo.nextToLookTime < Time.time;
	}

	// Token: 0x0400080F RID: 2063
	public const float WAIT_FOR_TILT = 0.6f;

	// Token: 0x04000810 RID: 2064
	public const float BOT_CLOSE = 0.14f;

	// Token: 0x04000811 RID: 2065
	public const float LAY_CHECK_DELTA = 6f;

	// Token: 0x04000812 RID: 2066
	[NonSerialized]
	public const float Float_6 = 32f;

	// Token: 0x04000813 RID: 2067
	[NonSerialized]
	public const float Float_7 = 0.5f;

	// Token: 0x04000814 RID: 2068
	[NonSerialized]
	public const float Float_8 = 3f;

	// Token: 0x04000815 RID: 2069
	public ShootFromCoverType ShootType;

	// Token: 0x04000816 RID: 2070
	[NonSerialized]
	public float Float_9;

	// Token: 0x04000817 RID: 2071
	[NonSerialized]
	public bool Bool_0;
}
