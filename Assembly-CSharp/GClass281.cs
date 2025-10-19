using System;
using EFT;
using UnityEngine;

// Token: 0x0200019C RID: 412
public class GClass281 : GClass177<GClass27>
{
	// Token: 0x17000272 RID: 626
	// (get) Token: 0x060009BA RID: 2490 RVA: 0x0017BEEC File Offset: 0x0017A0EC
	public CustomNavigationPoint CustomNavigationPoint_0
	{
		get
		{
			return this.BotOwner_0.Memory.CurCustomCoverPoint;
		}
	}

	// Token: 0x060009BB RID: 2491 RVA: 0x0017BEFE File Offset: 0x0017A0FE
	public GClass281(BotOwner bot) : base(bot)
	{
		this.Gclass187_0 = new GClass187(bot);
	}

	// Token: 0x060009BC RID: 2492 RVA: 0x0028E204 File Offset: 0x0028C404
	public Vector3? GetPoint(GClass27 data)
	{
		if (data != null && data.PointToShoot != null)
		{
			return data.PointToShoot;
		}
		return this.BotOwner_0.SuppressShoot.GetPoint();
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x0028E23C File Offset: 0x0028C43C
	public override void UpdateNodeByBrain(GClass27 data)
	{
		Vector3? point = this.GetPoint(data);
		if (point == null)
		{
			return;
		}
		Vector3 value;
		bool flag = this.method_2(point.Value, out value);
		point = new Vector3?(value);
		BotUnderbarrelLauncherController underbarrelLauncherController = this.BotOwner_0.WeaponManager.UnderbarrelLauncherController;
		if (underbarrelLauncherController.IsActive)
		{
			if (underbarrelLauncherController.NeedToReload())
			{
				underbarrelLauncherController.TryReload(null);
				return;
			}
		}
		else
		{
			if (underbarrelLauncherController.CanSwitchInFight(this.BotOwner_0))
			{
				underbarrelLauncherController.TryEnable(null);
			}
			if (!this.BotOwner_0.WeaponManager.HaveBullets)
			{
				this.BotOwner_0.WeaponManager.Reload.TryReload();
				return;
			}
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (this.BotOwner_0.Memory.CurCustomCoverPoint.CoverLevel != CoverLevel.Stay)
			{
				this.BotOwner_0.StopMove();
				this.BotOwner_0.SetPose(1f);
				if (flag)
				{
					this.Gclass187_0.UpdateNodeByBrain(data);
				}
				return;
			}
			bool flag2 = Vector3.Dot(point.Value - this.BotOwner_0.Position, this.CustomNavigationPoint_0.ToWallVector) > 0f;
			if (flag2 && !flag)
			{
				this.method_0();
			}
			if (!flag2)
			{
				this.BotOwner_0.Tilt.Stop();
			}
			Vector3 firePosition = this.BotOwner_0.Memory.CurCustomCoverPoint.FirePosition;
			Vector3 vector = this.BotOwner_0.Position - firePosition;
			vector.y = 0f;
			if (vector.sqrMagnitude < 0.4f)
			{
				if (flag)
				{
					this.Gclass187_0.UpdateNodeByBrain(data);
				}
				return;
			}
		}
		else
		{
			this.BotOwner_0.DoorOpener.UpdateDoorInteractionStatus();
			if (flag)
			{
				this.Gclass187_0.UpdateNodeByBrain(data);
				return;
			}
		}
		this.BotOwner_0.Steering.LookToPoint(point.Value);
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x0028E410 File Offset: 0x0028C610
	public void method_0()
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			return;
		}
		if (this.Float_0 > Time.time)
		{
			return;
		}
		this.Float_0 = Time.time + 1f;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		CoverLevel coverLevel = this.CustomNavigationPoint_0.CoverLevel;
		if (coverLevel != CoverLevel.Stay)
		{
			if (coverLevel - CoverLevel.Sit <= 1)
			{
				if (this.method_1())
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
			if (this.CustomNavigationPoint_0.StrategyType == PointWithNeighborType.cover && goalEnemy != null)
			{
				Vector3 a = GClass855.NormalizeFastSelf(goalEnemy.CurrPosition - this.CustomNavigationPoint_0.Position);
				Vector3 toWallVector = this.CustomNavigationPoint_0.ToWallVector;
				if (GClass855.IsAngLessNormalized(a, toWallVector, 0.7071068f))
				{
					this.BotOwner_0.Tilt.Set(this.CustomNavigationPoint_0.TiltType);
				}
			}
			if (Time.time - this.BotOwner_0.Memory.BotCurrentCoverInfo.LastChangeCoverStatusTime > this.Float_1)
			{
				this.BotOwner_0.GoToPoint(firePosition2, true, 0.1f, false, true, true, false, false);
			}
			if (this.method_1())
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

	// Token: 0x060009BF RID: 2495 RVA: 0x0028E618 File Offset: 0x0028C818
	public bool method_1()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || !goalEnemy.CanShoot || !goalEnemy.IsVisible;
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x0028E650 File Offset: 0x0028C850
	public bool method_2(Vector3 toShoot, out Vector3 shootResult)
	{
		if (this.Float_2 > Time.time)
		{
			shootResult = this.Vector3_0;
			return this.Bool_0;
		}
		this.Float_2 = Time.time + 0.2f;
		float a = 0.1f;
		float b = 0.4f;
		float num = GClass856.Random(0.1f, b);
		float num2 = GClass856.Random(0.1f, b);
		float num3 = GClass856.Random(a, b);
		toShoot = new Vector3(toShoot.x + num, toShoot.y + num2, toShoot.z + num3);
		Vector3 v = toShoot - this.BotOwner_0.LookSensor.ShootStartPos;
		Vector3 a2 = GClass855.NormalizeFastSelf(v);
		float num4 = v.magnitude;
		if (num4 > 5f)
		{
			num4 *= 0.5f;
		}
		Vector3 start = this.BotOwner_0.LookSensor.ShootStartPos + this.Float_3 * a2;
		Vector3 vector = this.BotOwner_0.LookSensor.ShootStartPos + num4 * a2;
		this.Bool_0 = !Physics.Linecast(start, vector, LayerMaskClass.HighPolyWithTerrainMask);
		if (this.Bool_0)
		{
			this.Vector3_0 = vector;
		}
		else
		{
			this.Vector3_0 = toShoot;
		}
		shootResult = this.Vector3_0;
		if (this.Bool_0)
		{
			this.Float_2 = Time.time + 2.5f;
		}
		return this.Bool_0;
	}

	// Token: 0x04000824 RID: 2084
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000825 RID: 2085
	[NonSerialized]
	public float Float_1 = 0.6f;

	// Token: 0x04000826 RID: 2086
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000827 RID: 2087
	[NonSerialized]
	public float Float_2;

	// Token: 0x04000828 RID: 2088
	[NonSerialized]
	public float Float_3 = 0.1f;

	// Token: 0x04000829 RID: 2089
	[NonSerialized]
	public GClass187 Gclass187_0;

	// Token: 0x0400082A RID: 2090
	[NonSerialized]
	public Vector3 Vector3_0;
}
