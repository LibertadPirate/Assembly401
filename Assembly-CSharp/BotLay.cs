using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200029B RID: 667
public class BotLay : GClass429
{
	// Token: 0x14000030 RID: 48
	// (add) Token: 0x06001233 RID: 4659 RVA: 0x002B1740 File Offset: 0x002AF940
	// (remove) Token: 0x06001234 RID: 4660 RVA: 0x002B1778 File Offset: 0x002AF978
	public event Action<bool> OnLay;

	// Token: 0x17000436 RID: 1078
	// (get) Token: 0x06001235 RID: 4661 RVA: 0x00181D42 File Offset: 0x0017FF42
	// (set) Token: 0x06001236 RID: 4662 RVA: 0x002B17B0 File Offset: 0x002AF9B0
	public bool IsLay
	{
		get
		{
			return this.MovementContext.IsInPronePose;
		}
		set
		{
			if (this.IsLay == value)
			{
				return;
			}
			if (value)
			{
				this.LayTime = Time.time;
				this.BotOwner_0.Mover.SetPose(0f);
				this.BotOwner_0.Mover.DoProne(true);
				this.BotOwner_0.GetPlayer.MovementContext.OnCantRotate += this.method_0;
				this.BotOwner_0.ShootData.NullShootsBetween();
				this.BotOwner_0.BotRun.StopRunAnyway();
				this.NextPosibleGetUp = Time.time + this.BotOwner_0.Settings.FileSettings.Lay.DELTA_GETUP;
			}
			else
			{
				this.BotOwner_0.GetPlayer.MovementContext.OnCantRotate -= this.method_0;
				if (this.MovementContext.IsInPronePose)
				{
					this.NextPosibleCheckCanLay = Time.time + this.BotOwner_0.Settings.FileSettings.Lay.DELTA_AFTER_GETUP;
					this.NextPosibleGetUp = Time.time + this.BotOwner_0.Settings.FileSettings.Lay.DELTA_GETUP;
				}
				if (this.BotOwner_0.Mover.TargetPose <= 0f)
				{
					this.BotOwner_0.Mover.SetPose(0.4f);
				}
				this.BotOwner_0.Mover.DoProne(false);
			}
			Action<bool> onLay = this.OnLay;
			if (onLay == null)
			{
				return;
			}
			onLay(value);
		}
	}

	// Token: 0x17000437 RID: 1079
	// (get) Token: 0x06001237 RID: 4663 RVA: 0x00181D4F File Offset: 0x0017FF4F
	public bool CanProne
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Lay.SHALL_LAY_WITHOUT_CHECK || this.BotOwner_0.GetPlayer.MovementContext.CanProne;
		}
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x002B1934 File Offset: 0x002AFB34
	public BotLay(BotOwner owner) : base(owner)
	{
		this.MovementContext = this.BotOwner_0.GetPlayer.MovementContext;
		this.Tan = Mathf.Tan(Player.PlayerMovementConstantsClass.PRONE_POSE_ROTATION_PITCH_RANGE.y * 0.017453292f);
		this.NextPosibleCheckCanLay = Time.time + 10f;
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x00181D84 File Offset: 0x0017FF84
	public void Activate()
	{
		this.NextPosibleCheckCanLay = Time.time + 8f;
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x00181D97 File Offset: 0x0017FF97
	public void DelayPosibleLayFor(float period)
	{
		this.NextPosibleCheckCanLay = Time.time + period;
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x00181DA6 File Offset: 0x0017FFA6
	public bool CanLayByPeriod()
	{
		return this.NextPosibleCheckCanLay < Time.time;
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x002B198C File Offset: 0x002AFB8C
	public bool TryLay()
	{
		if (this.BotOwner_0.ArtilleryDangerPlace.IsActive)
		{
			this.IsLay = true;
			this.BotOwner_0.BotsGroup.GroupLaying.StartLay();
			return true;
		}
		bool haveEnemy;
		if (!(haveEnemy = this.BotOwner_0.Memory.HaveEnemy) && !this.BotOwner_0.Settings.FileSettings.Lay.IF_NO_ENEMY)
		{
			return false;
		}
		if (haveEnemy && this.BotOwner_0.Memory.GoalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Lay.DIST_LAY_CHECK)
		{
			return false;
		}
		if (this.CanLayByPeriod())
		{
			this.DelayPosibleLayFor(this.BotOwner_0.Settings.FileSettings.Lay.DELTA_LAY_CHECK);
			if (this.CanProne && this.CheckDistGood())
			{
				this.IsLay = true;
				this.BotOwner_0.BotsGroup.GroupLaying.StartLay();
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x002B1A88 File Offset: 0x002AFC88
	public bool CanShootPos([CanBeNull] EnemyInfo goalEnemy, bool withCheckShoot, bool withFriendlyFire)
	{
		if (goalEnemy == null)
		{
			return false;
		}
		if (!withCheckShoot)
		{
			return true;
		}
		Vector3 partToShoot = goalEnemy.GetPartToShoot();
		return this.CanShootPos(partToShoot, true, withFriendlyFire);
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x002B1AB0 File Offset: 0x002AFCB0
	public bool CanShootPos(Vector3 goalEnemy, bool withCheckShoot, bool withFriendlyFire)
	{
		if (!withCheckShoot)
		{
			return true;
		}
		Vector3 vector = this.BotOwner_0.Transform.position + Vector3.up * 0.14f;
		Vector3 vector2 = goalEnemy + Vector3.up - vector;
		Vector3 from = vector2;
		from.y = vector.y;
		float num = Vector3.Angle(from, vector2);
		float lay_DOWN_ANG_SHOOT = LocalBotSettingsProviderClass.Core.LAY_DOWN_ANG_SHOOT;
		return num <= Mathf.Abs(lay_DOWN_ANG_SHOOT) && GClass369.CanShootToTarget(new ShootPointClass(goalEnemy, 1f), vector, this.BotOwner_0.LookSensor.Mask, true) && (!withFriendlyFire || !this.BotOwner_0.ShootData.CheckFriendlyFire(vector, goalEnemy));
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x00181DB5 File Offset: 0x0017FFB5
	public void GetUp(bool withCheck)
	{
		if (this.NextPosibleGetUp > Time.time)
		{
			return;
		}
		this.IsLay = false;
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x00181DCC File Offset: 0x0017FFCC
	public void CheckGetUp()
	{
		if (this.method_1())
		{
			this.GetUp(true);
		}
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x00181DDD File Offset: 0x0017FFDD
	public void Damaged()
	{
		this.DamageTimes++;
		if (this.DamageTimes > this.BotOwner_0.Settings.FileSettings.Lay.DAMAGE_TIME_TO_GETUP)
		{
			this.GetUp(true);
		}
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x002B1B64 File Offset: 0x002AFD64
	public bool CheckDistGood()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || goalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Lay.DIST_ENEMY_GETUP_LAY;
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x00181E16 File Offset: 0x00180016
	public bool CanLayWithoutCheck()
	{
		return this.BotOwner_0.Settings.FileSettings.Lay.SHALL_LAY_WITHOUT_CHECK;
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x00181E32 File Offset: 0x00180032
	public void method_0(ECantRotate cause)
	{
		if (this.BotOwner_0.Settings.FileSettings.Lay.SHALL_GETUP_ON_ROTATE && cause == ECantRotate.NotGround)
		{
			this.GetUp(false);
		}
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x002B1BAC File Offset: 0x002AFDAC
	public bool method_1()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			Vector3 vector = this.BotOwner_0.Memory.GoalEnemy.CurrPosition - this.BotOwner_0.Transform.position;
			float sqrMagnitude = vector.sqrMagnitude;
			if (goalEnemy.IsVisible)
			{
				Vector3 lookDirection = this.BotOwner_0.LookDirection;
				float num = Vector3.Dot(vector, lookDirection);
				float num2 = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
				if (Mathf.Abs(vector.y) / num2 > this.Tan)
				{
					this.GetUp(false);
					return false;
				}
				if (num < 0f)
				{
					this.BotOwner_0.DangerPointsData.SetAllDangerNull();
					this.GetUp(false);
					return false;
				}
				if (sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Lay.DIST_ENEMY_NULL_DANGER_LAY_SQRT)
				{
					this.BotOwner_0.DangerPointsData.SetAllDangerNull();
				}
			}
			if (sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Lay.DIST_ENEMY_GETUP_LAY_SQRT)
			{
				this.GetUp(false);
				return false;
			}
		}
		float num3 = Time.time - this.LayTime;
		if (num3 > this.BotOwner_0.Settings.FileSettings.Lay.CLEAR_POINTS_OF_SCARE_SEC)
		{
			this.BotOwner_0.DangerPointsData.SetAllDangerNull();
		}
		return num3 > this.BotOwner_0.Settings.FileSettings.Lay.MAX_LAY_TIME;
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x00181E5B File Offset: 0x0018005B
	public void Dispose()
	{
		this.BotOwner_0.GetPlayer.MovementContext.OnCantRotate -= this.method_0;
	}

	// Token: 0x04000E3F RID: 3647
	public const float LAY_SHOOT_HEIGHT = 0.14f;

	// Token: 0x04000E40 RID: 3648
	[NonSerialized]
	public int DamageTimes;

	// Token: 0x04000E41 RID: 3649
	[NonSerialized]
	public float LayTime;

	// Token: 0x04000E42 RID: 3650
	[NonSerialized]
	public float NextAttackCheckCanLay;

	// Token: 0x04000E43 RID: 3651
	[NonSerialized]
	public float NextPosibleCheckCanLay;

	// Token: 0x04000E44 RID: 3652
	[NonSerialized]
	public float NextPosibleGetUp;

	// Token: 0x04000E45 RID: 3653
	[NonSerialized]
	public float Tan;

	// Token: 0x04000E46 RID: 3654
	[NonSerialized]
	public MovementContext MovementContext;

	// Token: 0x04000E47 RID: 3655
	[NonSerialized]
	public float EndPeriodNoCheck;
}
