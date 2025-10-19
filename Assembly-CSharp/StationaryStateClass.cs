using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200115D RID: 4445
public class StationaryStateClass : IdleStateClass
{
	// Token: 0x06008C89 RID: 35977 RVA: 0x001D60E8 File Offset: 0x001D42E8
	public StationaryStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x17001562 RID: 5474
	// (get) Token: 0x06008C8A RID: 35978 RVA: 0x001D60F1 File Offset: 0x001D42F1
	public virtual bool OutOfOperationRange
	{
		get
		{
			return Vector3.Distance(this.StationaryWeapon.OperatorPosition, this.MovementContext.TransformPosition) > 0.1f;
		}
	}

	// Token: 0x06008C8B RID: 35979 RVA: 0x004A01F8 File Offset: 0x0049E3F8
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.StationaryWeapon = this.MovementContext.StationaryWeapon;
		if (this.OutOfOperationRange)
		{
			this.MovementContext.DropStationary(StationaryPacketStruct.EStationaryCommand.Denied);
			return;
		}
		this.Bool_2 = false;
		this.Vector2_0 = new Vector2(this.StationaryWeapon.Yaw, this.StationaryWeapon.Pitch);
		this.Float_5 = 0.5f;
		if (isFromSameState)
		{
			return;
		}
		this.Stage = StationaryStateClass.EStationaryStage.In;
		this.MovementContext.StateLocksInventory = true;
		this.MovementContext.SetRotationLimit(this.MovementContext.StationaryWeapon.YawLimit, this.MovementContext.StationaryWeapon.PitchLimit);
		this.MovementContext.SetStationaryWeapon(new Action<Player.AbstractHandsController, Player.AbstractHandsController>(this.method_1));
		this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
	}

	// Token: 0x06008C8C RID: 35980 RVA: 0x004A02D0 File Offset: 0x0049E4D0
	public void method_1(Player.AbstractHandsController arg1, Player.AbstractHandsController newContoller)
	{
		StationaryStateClass.Class1402 @class = new StationaryStateClass.Class1402();
		@class.StationaryStateClass = this;
		this.MovementContext.SetStationaryStrategy();
		this.MovementContext.StateLocksInventory = false;
		this.Transform_0 = newContoller.HandsHierarchy.GetTransform(ECharacterWeaponBones.weapon);
		this.StationaryWeapon.SetPivots(newContoller.HandsHierarchy);
		@class.firearm = (newContoller as Player.FirearmController);
		if (@class.firearm != null)
		{
			@class.firearm.OnShot += this.StationaryWeapon.Shot;
			this.Action_1 = new Action(@class.method_0);
		}
		this.StationaryWeapon.Hide(this.MovementContext.IsAI);
		this.MovementContext.RotationAction = ((this.StationaryWeapon.Animation == StationaryWeapon.EStationaryAnimationType.AGS_17) ? MovementContext.AGSRotationFunction : MovementContext.UtesRotationFunction);
		this.Stage = StationaryStateClass.EStationaryStage.Main;
		this.MovementContext.OnHandsControllerChanged += this.method_3;
		this.MovementContext.HandsChangingEvent += this.method_2;
		this.Action_0 = new Action(@class.method_1);
	}

	// Token: 0x06008C8D RID: 35981 RVA: 0x001D6115 File Offset: 0x001D4315
	public override void OnInteraction()
	{
		if (this.Stage != StationaryStateClass.EStationaryStage.Main)
		{
			return;
		}
		this.Stage = StationaryStateClass.EStationaryStage.Out;
		this.MovementContext.DropStationary(StationaryPacketStruct.EStationaryCommand.Leave);
	}

	// Token: 0x06008C8E RID: 35982 RVA: 0x001D6134 File Offset: 0x001D4334
	public void method_2()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		if (this.Stage != StationaryStateClass.EStationaryStage.Out)
		{
			this.Stage = StationaryStateClass.EStationaryStage.Out;
			this.MovementContext.DropStationary(StationaryPacketStruct.EStationaryCommand.Leave);
		}
	}

	// Token: 0x06008C8F RID: 35983 RVA: 0x004A03EC File Offset: 0x0049E5EC
	public void method_3(Player.AbstractHandsController arg1, Player.AbstractHandsController arg2)
	{
		if (arg2 != null && arg2.Item == this.StationaryWeapon.Item)
		{
			return;
		}
		this.Transform_0 = null;
		Action action_ = this.Action_1;
		if (action_ != null)
		{
			action_();
		}
		this.StationaryWeapon.Show();
		this.MovementContext.OnHandsControllerChanged -= this.method_3;
		this.MovementContext.PlayerAnimatorSetStationary(false);
		this.MovementContext.RotationAction = MovementContext.DefaultRotationFunction;
	}

	// Token: 0x06008C90 RID: 35984 RVA: 0x001D6163 File Offset: 0x001D4363
	public override void DropStationary()
	{
		this.Bool_2 = true;
		if (this.Bool_2 && this.Stage == StationaryStateClass.EStationaryStage.Main)
		{
			this.MovementContext.DropStationary(StationaryPacketStruct.EStationaryCommand.Denied);
		}
	}

	// Token: 0x06008C91 RID: 35985 RVA: 0x004A046C File Offset: 0x0049E66C
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		StationaryStateClass.EStationaryStage stage = this.Stage;
		if (stage != StationaryStateClass.EStationaryStage.Main)
		{
			if (stage == StationaryStateClass.EStationaryStage.Out)
			{
				if (Vector2.Distance(this.Vector2_0, this.MovementContext.Rotation) >= 0.1f)
				{
					this.Float_5 -= Time.deltaTime;
					Vector2 rotation = new Vector2(Mathf.SmoothDampAngle(this.MovementContext.Rotation.x, this.Vector2_0.x, ref this.Vector2_1.x, this.Float_5), Mathf.SmoothDampAngle(this.MovementContext.Rotation.y, this.Vector2_0.y, ref this.Vector2_1.y, this.Float_5));
					this.MovementContext.Rotation = rotation;
				}
				this.MovementContext.UpdateStationaryDeltaAngle();
			}
		}
		else
		{
			base.Rotate(deltaRotation, false);
			this.MovementContext.UpdateStationaryDeltaAngle();
		}
		if (this.StationaryWeapon != null && this.Transform_0 != null)
		{
			this.StationaryWeapon.ManualUpdate(this.Transform_0.position, this.Transform_0.rotation);
		}
	}

	// Token: 0x06008C92 RID: 35986 RVA: 0x004A0594 File Offset: 0x0049E794
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		if (this.Bool_2 && this.Stage == StationaryStateClass.EStationaryStage.Main)
		{
			this.DropStationary();
		}
		Vector3 playerAnimatorDeltaPosition = this.MovementContext.PlayerAnimatorDeltaPosition;
		this.MovementContext.ApplyApproachMotion(playerAnimatorDeltaPosition, deltaTime);
		this.MovementContext.UpdateStationaryDeltaAngle();
	}

	// Token: 0x06008C93 RID: 35987 RVA: 0x004A05DC File Offset: 0x0049E7DC
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		if (toSameState)
		{
			return;
		}
		this.Transform_0 = null;
		this.MovementContext.SetRotationLimit(Player.PlayerMovementConstantsClass.FULL_YAW_RANGE, Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE);
		this.StationaryWeapon.Unlock(string.Empty);
		this.MovementContext.StationaryWeapon = null;
		this.MovementContext.RotationAction = MovementContext.DefaultRotationFunction;
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		Action action_2 = this.Action_1;
		if (action_2 != null)
		{
			action_2();
		}
		this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
	}

	// Token: 0x06008C94 RID: 35988 RVA: 0x001D6189 File Offset: 0x001D4389
	public override void Jump()
	{
	}

	// Token: 0x06008C95 RID: 35989 RVA: 0x001D618B File Offset: 0x001D438B
	public override void EnableBreath(bool enable)
	{
	}

	// Token: 0x06008C96 RID: 35990 RVA: 0x001D618D File Offset: 0x001D438D
	public override void EnableSprint(bool enable, bool isToggle = false)
	{
	}

	// Token: 0x06008C97 RID: 35991 RVA: 0x001D618F File Offset: 0x001D438F
	public override void Prone()
	{
	}

	// Token: 0x06008C98 RID: 35992 RVA: 0x001D6191 File Offset: 0x001D4391
	public override void BlindFire(int b)
	{
	}

	// Token: 0x06008C99 RID: 35993 RVA: 0x001D6193 File Offset: 0x001D4393
	public override void ChangeSpeed(float speedDelta)
	{
	}

	// Token: 0x06008C9A RID: 35994 RVA: 0x001D6195 File Offset: 0x001D4395
	public override void ChangePose(float poseDelta)
	{
	}

	// Token: 0x040073FD RID: 29693
	[NonSerialized]
	public const float Float_1 = 0.5f;

	// Token: 0x040073FE RID: 29694
	[NonSerialized]
	public const float Float_2 = 0.1f;

	// Token: 0x040073FF RID: 29695
	public StationaryStateClass.EStationaryStage Stage;

	// Token: 0x04007400 RID: 29696
	public StationaryWeapon StationaryWeapon;

	// Token: 0x04007401 RID: 29697
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x04007402 RID: 29698
	[NonSerialized]
	public Vector2 Vector2_1;

	// Token: 0x04007403 RID: 29699
	[NonSerialized]
	public float Float_3;

	// Token: 0x04007404 RID: 29700
	[NonSerialized]
	public float Float_4;

	// Token: 0x04007405 RID: 29701
	[NonSerialized]
	public float Float_5;

	// Token: 0x04007406 RID: 29702
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04007407 RID: 29703
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04007408 RID: 29704
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04007409 RID: 29705
	[NonSerialized]
	public Action Action_1;

	// Token: 0x02002A26 RID: 10790
	public enum EStationaryStage
	{
		// Token: 0x0400EFC0 RID: 61376
		In,
		// Token: 0x0400EFC1 RID: 61377
		Main,
		// Token: 0x0400EFC2 RID: 61378
		Out
	}

	// Token: 0x02002A27 RID: 10791
	[CompilerGenerated]
	public class Class1402
	{
		// Token: 0x060128C5 RID: 75973 RVA: 0x00241C33 File Offset: 0x0023FE33
		public void method_0()
		{
			this.firearm.OnShot -= this.StationaryStateClass.StationaryWeapon.Shot;
			this.StationaryStateClass.Action_1 = null;
		}

		// Token: 0x060128C6 RID: 75974 RVA: 0x00241C62 File Offset: 0x0023FE62
		public void method_1()
		{
			this.StationaryStateClass.MovementContext.HandsChangingEvent -= this.StationaryStateClass.method_2;
			this.StationaryStateClass.Action_0 = null;
		}

		// Token: 0x0400EFC3 RID: 61379
		public Player.FirearmController firearm;

		// Token: 0x0400EFC4 RID: 61380
		public StationaryStateClass StationaryStateClass;
	}
}
