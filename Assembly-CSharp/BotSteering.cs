using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003E9 RID: 1001
public class BotSteering : GClass429
{
	// Token: 0x1700056E RID: 1390
	// (get) Token: 0x06002095 RID: 8341 RVA: 0x0018C906 File Offset: 0x0018AB06
	// (set) Token: 0x06002096 RID: 8342 RVA: 0x0018C90E File Offset: 0x0018AB0E
	public float Speed { get; set; }

	// Token: 0x1700056F RID: 1391
	// (get) Token: 0x06002097 RID: 8343 RVA: 0x0018C917 File Offset: 0x0018AB17
	public Vector3 LookDirection
	{
		get
		{
			return this.LookDirection_1;
		}
	}

	// Token: 0x17000570 RID: 1392
	// (get) Token: 0x06002098 RID: 8344 RVA: 0x0018C91F File Offset: 0x0018AB1F
	// (set) Token: 0x06002099 RID: 8345 RVA: 0x0018C927 File Offset: 0x0018AB27
	public EBotSteering SteeringMode { get; set; }

	// Token: 0x0600209A RID: 8346 RVA: 0x0018C930 File Offset: 0x0018AB30
	public static BotSteering Create(BotOwner bot)
	{
		if (bot.Profile.Info.Settings.UseSimpleAnimator)
		{
			return new GClass498(bot);
		}
		return new BotSteering(bot);
	}

	// Token: 0x0600209B RID: 8347 RVA: 0x002F7C18 File Offset: 0x002F5E18
	public BotSteering([NotNull] BotOwner owner) : base(owner)
	{
		this.OwnerTransform = owner.Transform;
		this.Player = owner.GetPlayer;
		this.BlockSteering = this.BotOwner_0.Settings.FileSettings.Shoot.BLOCK_STEERING;
	}

	// Token: 0x0600209C RID: 8348 RVA: 0x002F7C90 File Offset: 0x002F5E90
	public void Activate()
	{
		this.FirstTurnSpeed = this.BotOwner_0.Settings.FileSettings.Move.FIRST_TURN_SPEED;
		this.FirstTurnBigSpeed = this.BotOwner_0.Settings.FileSettings.Move.FIRST_TURN_BIG_SPEED;
		this.TurnSpeedSprint = this.BotOwner_0.Settings.FileSettings.Move.TURN_SPEED_ON_SPRINT;
	}

	// Token: 0x0600209D RID: 8349 RVA: 0x0018C956 File Offset: 0x0018AB56
	public void ManualFixedUpdate()
	{
		this.Steering();
	}

	// Token: 0x0600209E RID: 8350 RVA: 0x002F7D00 File Offset: 0x002F5F00
	public void SetYAngle(float angle)
	{
		if (this.BlockSteering)
		{
			return;
		}
		float num = Mathf.DeltaAngle(this.Player.Rotation.y, angle);
		this.BotOwner_0.AimingManager.CurrentAiming.RotateY(num);
		this.Player.Rotate(new Vector2(0f, num), false);
	}

	// Token: 0x0600209F RID: 8351 RVA: 0x0018C95E File Offset: 0x0018AB5E
	public void LookToPoint(Vector3 point)
	{
		this.LookToPoint(point, this.BotOwner_0.Settings.FileSettings.Move.BASE_ROTATE_SPEED);
	}

	// Token: 0x060020A0 RID: 8352 RVA: 0x0018C981 File Offset: 0x0018AB81
	public void LookToPathDestPoint()
	{
		this.LookToPathDestPoint(this.BotOwner_0.Settings.FileSettings.Move.BASE_ROTATE_SPEED);
	}

	// Token: 0x060020A1 RID: 8353 RVA: 0x0018C9A3 File Offset: 0x0018ABA3
	public void LookToMovingDirection()
	{
		this.LookToMovingDirection(this.BotOwner_0.Settings.FileSettings.Move.BASE_ROTATE_SPEED);
	}

	// Token: 0x060020A2 RID: 8354 RVA: 0x0018C9C5 File Offset: 0x0018ABC5
	public void LookToPoint(Vector3 point, float rotateSpeed)
	{
		this.method_0(rotateSpeed);
		this.SteeringMode = EBotSteering.ToCustomPoint;
		this.CustomPoint = point;
	}

	// Token: 0x060020A3 RID: 8355 RVA: 0x0018C9DC File Offset: 0x0018ABDC
	public void LookToMovingDirection(float rotateSpeed)
	{
		this.method_0(rotateSpeed);
		this.SteeringMode = EBotSteering.ToMovingDirection;
	}

	// Token: 0x060020A4 RID: 8356 RVA: 0x0018C9EC File Offset: 0x0018ABEC
	public void LookToDirection(Vector3 dir)
	{
		this.LookToDirection(dir, this.BotOwner_0.Settings.FileSettings.Move.BASE_ROTATE_SPEED);
	}

	// Token: 0x060020A5 RID: 8357 RVA: 0x0018CA0F File Offset: 0x0018AC0F
	public void LookToDirection(Vector3 dir, float rotateSpeed)
	{
		this.method_0(rotateSpeed);
		this.SteeringMode = EBotSteering.Direction;
		if (dir.sqrMagnitude > 0f)
		{
			this.CustomDirection = dir;
		}
	}

	// Token: 0x060020A6 RID: 8358 RVA: 0x0018CA34 File Offset: 0x0018AC34
	public void LookToPathDestPoint(float rotateSpeed)
	{
		this.method_0(rotateSpeed);
		this.SteeringMode = EBotSteering.ToDestPoint;
	}

	// Token: 0x060020A7 RID: 8359 RVA: 0x0018CA44 File Offset: 0x0018AC44
	public void SetYByDir(Vector3 dir)
	{
		this.SetYAngle(this.CalcYByDir(dir));
	}

	// Token: 0x060020A8 RID: 8360 RVA: 0x002F7D5C File Offset: 0x002F5F5C
	public float CalcYByDir(Vector3 dir)
	{
		float magnitude = dir.magnitude;
		float num = -dir.y / magnitude;
		num = Mathf.Clamp(num, -1f, 1f);
		num = 57.29578f * Mathf.Asin(num);
		return -Mathf.Abs(num) * Mathf.Sign(dir.y);
	}

	// Token: 0x060020A9 RID: 8361 RVA: 0x0018CA53 File Offset: 0x0018AC53
	public void method_0(float rotateSpeed)
	{
		this.Speed = rotateSpeed;
	}

	// Token: 0x060020AA RID: 8362 RVA: 0x002F7DAC File Offset: 0x002F5FAC
	public virtual void SetXAngle(float degPerSec)
	{
		if (this.BlockSteering)
		{
			return;
		}
		float target;
		if (this.BotOwner_0.LookedTransform != null)
		{
			Vector3 normalized = (this.BotOwner_0.LookedTransform.position - this.BotOwner_0.WeaponRoot.position).normalized;
			target = 57.29578f * Mathf.Atan2(normalized.x, normalized.z);
		}
		else
		{
			target = 57.29578f * Mathf.Atan2(this.LookDirection_1.x, this.LookDirection_1.z);
		}
		float num = Mathf.DeltaAngle(this.Player.Rotation.x, target);
		if (this.BotOwner_0.BotLay.IsLay && num > this.BotOwner_0.Settings.FileSettings.Look.ANGLE_FOR_GETUP)
		{
			this.BotOwner_0.BotLay.GetUp(true);
		}
		float num2 = degPerSec * Time.deltaTime;
		float num3;
		if (num > 0f)
		{
			num3 = Mathf.Clamp(num, 0f, num2);
		}
		else
		{
			num3 = Mathf.Clamp(num, -num2, 0f);
		}
		this.BotOwner_0.AimingManager.CurrentAiming.RotateX(num3);
		this.Player.Rotate(new Vector2(num3, 0f), true);
	}

	// Token: 0x060020AB RID: 8363 RVA: 0x002F7EF4 File Offset: 0x002F60F4
	public virtual void Steering()
	{
		Vector3 lookDirection_ = this.LookDirection_1;
		bool flag = false;
		bool flag2 = false;
		if (this.BotOwner_0.Mover.Sprinting && this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			this.LookDirection_1 = this.BotOwner_0.Mover.DirCurPoint;
			if (this.BotOwner_0.Mover.ShallSlowAtStart && !this.BotOwner_0.Mover.FirstTurnComplete)
			{
				if (this.BotOwner_0.Mover.FirstTurnBigSpeed)
				{
					this.method_0(this.FirstTurnBigSpeed);
				}
				else
				{
					this.method_0(this.FirstTurnSpeed);
				}
			}
			else if (this.BotOwner_0.Mover.IsMoving)
			{
				this.method_0(this.TurnSpeedSprint);
			}
		}
		else
		{
			EBotSteering steeringMode = this.SteeringMode;
			if (this.BotOwner_0.Mover.CurrentState != EBotMoverState.NearDoor)
			{
				switch (steeringMode)
				{
				case EBotSteering.ToDestPoint:
				{
					if (this.BotOwner_0.Destination == null)
					{
						goto IL_1E5;
					}
					Vector3 lookDirection_2 = this.BotOwner_0.Destination.Value - this.OwnerTransform.position;
					if (lookDirection_2.sqrMagnitude > 0f)
					{
						this.LookDirection_1 = lookDirection_2;
					}
					if (Mathf.Abs(this.LookDirection_1.y) < 0.001f)
					{
						flag = true;
						goto IL_1E5;
					}
					goto IL_1E5;
				}
				case EBotSteering.ToMovingDirection:
					if (!this.CanSteerToMovingDirection())
					{
						return;
					}
					flag = true;
					this.LookDirection_1 = this.BotOwner_0.Mover.DirCurPoint;
					goto IL_1E5;
				case EBotSteering.ToCustomPoint:
					break;
				case EBotSteering.Direction:
					this.LookDirection_1 = this.CustomDirection;
					if (Mathf.Abs(this.LookDirection_1.y) < 0.001f)
					{
						flag = true;
						goto IL_1E5;
					}
					goto IL_1E5;
				default:
					goto IL_1E5;
				}
			}
			flag2 = true;
			this.LookDirection_1 = this.CustomPoint - this.BotOwner_0.WeaponRoot.position;
		}
		IL_1E5:
		Vector3 lookDirection_3 = this.LookDirection_1;
		if (Mathf.Abs(lookDirection_3.x) <= Mathf.Epsilon && Mathf.Abs(lookDirection_3.z) <= Mathf.Epsilon)
		{
			if (!this.IsErrorLogged)
			{
				this.IsErrorLogged = true;
			}
			this.LookDirection_1 = lookDirection_;
		}
		this.SetXAngle(this.Speed);
		if (flag)
		{
			this.SetYAngle(0f);
			return;
		}
		if (flag2)
		{
			this.SetYByDir(this.LookDirection_1);
			return;
		}
		this.SetYByDir(this.LookDirection_1);
	}

	// Token: 0x060020AC RID: 8364 RVA: 0x002F8160 File Offset: 0x002F6360
	public virtual bool CanSteerToMovingDirection()
	{
		return this.Player.MovementContext.Velocity.magnitude >= 0.04f;
	}

	// Token: 0x04001748 RID: 5960
	public float FirstTurnSpeed = 160f;

	// Token: 0x04001749 RID: 5961
	public float FirstTurnBigSpeed = 320f;

	// Token: 0x0400174A RID: 5962
	public float TurnSpeedSprint = 200f;

	// Token: 0x0400174B RID: 5963
	[NonSerialized]
	public Vector3 LookDirection_1 = Vector3.one;

	// Token: 0x0400174C RID: 5964
	[NonSerialized]
	public Player Player;

	// Token: 0x0400174D RID: 5965
	[NonSerialized]
	public Vector3 CustomPoint;

	// Token: 0x0400174E RID: 5966
	[NonSerialized]
	public Vector3 CustomDirection;

	// Token: 0x0400174F RID: 5967
	[NonSerialized]
	public BifacialTransform OwnerTransform;

	// Token: 0x04001750 RID: 5968
	[NonSerialized]
	public bool BlockSteering;

	// Token: 0x04001751 RID: 5969
	[NonSerialized]
	public bool IsErrorLogged;

	// Token: 0x04001752 RID: 5970
	[NonSerialized]
	public bool IsErrorDirectionLog;
}
