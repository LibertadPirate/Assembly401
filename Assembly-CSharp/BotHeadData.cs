using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200029A RID: 666
public class BotHeadData : GClass429
{
	// Token: 0x17000433 RID: 1075
	// (get) Token: 0x06001224 RID: 4644 RVA: 0x00181C90 File Offset: 0x0017FE90
	// (set) Token: 0x06001225 RID: 4645 RVA: 0x00181C98 File Offset: 0x0017FE98
	public BotHeadData.EHeadState EHeadState_0 { get; set; }

	// Token: 0x17000434 RID: 1076
	// (get) Token: 0x06001226 RID: 4646 RVA: 0x00181CA1 File Offset: 0x0017FEA1
	public BotGlobalPatrolSettings BotGlobalPatrolSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Patrol;
		}
	}

	// Token: 0x17000435 RID: 1077
	// (get) Token: 0x06001227 RID: 4647 RVA: 0x00181CB8 File Offset: 0x0017FEB8
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.GetPlayer.HeadRotation.y;
		}
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x00181CCF File Offset: 0x0017FECF
	public BotHeadData([NotNull] BotOwner owner) : base(owner)
	{
		this.EHeadState_0 = BotHeadData.EHeadState.Disabled;
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x00181CDF File Offset: 0x0017FEDF
	public void ManualUpdate()
	{
		this.method_1();
		this.method_3();
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x002B138C File Offset: 0x002AF58C
	public void method_0(Vector3 target)
	{
		Vector3 to = target - this.BotOwner_0.LookSensor.HeadPoint;
		this.TargetHorizontalRotation = Vector3.SignedAngle(this.BotOwner_0.LookDirection, to, Vector3.up);
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x002B13CC File Offset: 0x002AF5CC
	public void method_1()
	{
		switch (this.EHeadState_0)
		{
		case BotHeadData.EHeadState.Disabled:
			this.method_4();
			return;
		case BotHeadData.EHeadState.Patrol:
			this.method_8();
			return;
		case BotHeadData.EHeadState.EnemyVisibility:
			this.method_6();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x00181CED File Offset: 0x0017FEED
	public void method_2(BotHeadData.EHeadState newState)
	{
		if (this.EHeadState_0 == newState)
		{
			return;
		}
		this.EHeadState_0 = newState;
		switch (newState)
		{
		case BotHeadData.EHeadState.Disabled:
			break;
		case BotHeadData.EHeadState.Patrol:
			this.method_7();
			return;
		case BotHeadData.EHeadState.EnemyVisibility:
			this.method_5();
			break;
		default:
			return;
		}
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x002B1408 File Offset: 0x002AF608
	public void method_3()
	{
		float num = Time.deltaTime * this.RotationSpeed;
		if (Math.Abs(this.TargetHorizontalRotation - this.Single_0) < num)
		{
			return;
		}
		float num2 = (this.TargetHorizontalRotation != 0f) ? Mathf.Sign(this.TargetHorizontalRotation) : Mathf.Sign(this.Single_0);
		num *= num2;
		this.BotOwner_0.GetPlayer.Look(num, 0f, false);
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x002B147C File Offset: 0x002AF67C
	public void method_4()
	{
		if (this.BotOwner_0.Memory.IsPeace)
		{
			this.method_2(BotHeadData.EHeadState.Patrol);
			return;
		}
		if (this.BotOwner_0.EnemiesController.BestObservedEnemy != null && this.BotOwner_0.EnemiesController.BestObservedEnemy.VisibilityLevel >= this.BotOwner_0.Settings.FileSettings.Look.VISIBILITY_LEVEL_TO_TURN_HEAD)
		{
			this.method_2(BotHeadData.EHeadState.EnemyVisibility);
			return;
		}
		this.TargetHorizontalRotation = 0f;
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x00181D20 File Offset: 0x0017FF20
	public void method_5()
	{
		this.RotationSpeed = this.BotOwner_0.Settings.FileSettings.Look.HEAD_ROTATE_SPEED;
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x002B14FC File Offset: 0x002AF6FC
	public void method_6()
	{
		EnemyInfo bestObservedEnemy = this.BotOwner_0.EnemiesController.BestObservedEnemy;
		if (bestObservedEnemy == null)
		{
			this.TargetHorizontalRotation = 0f;
			this.method_2(this.BotOwner_0.Memory.IsPeace ? BotHeadData.EHeadState.Patrol : BotHeadData.EHeadState.Disabled);
			return;
		}
		if (bestObservedEnemy.VisibilityLevel >= this.BotOwner_0.Settings.FileSettings.Look.VISIBILITY_LEVEL_TO_TURN_HEAD)
		{
			this.method_0(bestObservedEnemy.CurrPosition);
		}
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x002B1574 File Offset: 0x002AF774
	public void method_7()
	{
		this.RotationSpeed = this.BotOwner_0.Settings.FileSettings.Patrol.HEAD_TURN_SPEED;
		this.DirType = BotHeadData.EBotHeadDirection.Turn;
		this.NextHeadChange = Time.time + GClass856.GreateRandom(this.BotOwner_0.Settings.FileSettings.Patrol.HEAD_FRONT_PERIOD_TIME);
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x002B15D4 File Offset: 0x002AF7D4
	public void method_8()
	{
		if (!this.BotOwner_0.Memory.IsPeace)
		{
			this.method_2(BotHeadData.EHeadState.Disabled);
			return;
		}
		EnemyInfo bestObservedEnemy = this.BotOwner_0.EnemiesController.BestObservedEnemy;
		if (bestObservedEnemy != null && bestObservedEnemy.VisibilityLevel >= this.BotOwner_0.Settings.FileSettings.Look.VISIBILITY_LEVEL_TO_TURN_HEAD)
		{
			this.method_2(BotHeadData.EHeadState.EnemyVisibility);
			return;
		}
		BotHeadData.EBotHeadDirection dirType = this.DirType;
		if (dirType != BotHeadData.EBotHeadDirection.Turn)
		{
			if (dirType != BotHeadData.EBotHeadDirection.LookStraight)
			{
				return;
			}
			this.TargetHorizontalRotation = 0f;
			if (this.NextHeadChange < Time.time)
			{
				this.NextHeadChange = Time.time + GClass856.GreateRandom(this.BotGlobalPatrolSettings_0.HEAD_FRONT_PERIOD_TIME);
				this.DirType = BotHeadData.EBotHeadDirection.Turn;
				Debug.Log("[head] patrol bot go to turn state");
			}
		}
		else
		{
			if (this.UpdatePointTimer < Time.time)
			{
				this.UpdatePointTimer = Time.time + GClass856.GreateRandom(this.BotGlobalPatrolSettings_0.HEAD_TURN_PERIOD_TIME);
				if (!this.BotOwner_0.AimingManager.CurrentAiming.HardAim)
				{
					float num = GClass856.IsTrue100(50f) ? GClass856.GreateRandom(this.BotGlobalPatrolSettings_0.HEAD_ANG_ROTATE) : (-GClass856.GreateRandom(this.BotGlobalPatrolSettings_0.HEAD_ANG_ROTATE));
					this.TargetHorizontalRotation = -num;
				}
			}
			if (this.NextHeadChange < Time.time)
			{
				this.NextHeadChange = Time.time + GClass856.GreateRandom(this.BotGlobalPatrolSettings_0.HEAD_FRONT_PERIOD_TIME);
				this.DirType = BotHeadData.EBotHeadDirection.LookStraight;
				return;
			}
		}
	}

	// Token: 0x04000E3A RID: 3642
	[NonSerialized]
	public float RotationSpeed;

	// Token: 0x04000E3B RID: 3643
	[NonSerialized]
	public float TargetHorizontalRotation;

	// Token: 0x04000E3C RID: 3644
	[NonSerialized]
	public BotHeadData.EBotHeadDirection DirType;

	// Token: 0x04000E3D RID: 3645
	[NonSerialized]
	public float NextHeadChange;

	// Token: 0x04000E3E RID: 3646
	[NonSerialized]
	public float UpdatePointTimer;

	// Token: 0x02002270 RID: 8816
	public enum EHeadState
	{
		// Token: 0x0400D0C4 RID: 53444
		Disabled,
		// Token: 0x0400D0C5 RID: 53445
		Patrol,
		// Token: 0x0400D0C6 RID: 53446
		EnemyVisibility
	}

	// Token: 0x02002271 RID: 8817
	public enum EBotHeadDirection
	{
		// Token: 0x0400D0C8 RID: 53448
		Turn,
		// Token: 0x0400D0C9 RID: 53449
		LookStraight
	}
}
