using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02001160 RID: 4448
public abstract class GClass2137 : MovementState
{
	// Token: 0x17001563 RID: 5475
	// (get) Token: 0x06008CA4 RID: 36004 RVA: 0x001D61F6 File Offset: 0x001D43F6
	// (set) Token: 0x06008CA5 RID: 36005 RVA: 0x001D61FE File Offset: 0x001D43FE
	public float Single_0 { get; set; }

	// Token: 0x17001564 RID: 5476
	// (get) Token: 0x06008CA6 RID: 36006 RVA: 0x001D6207 File Offset: 0x001D4407
	// (set) Token: 0x06008CA7 RID: 36007 RVA: 0x001D620F File Offset: 0x001D440F
	public float Single_1 { get; set; }

	// Token: 0x17001565 RID: 5477
	// (get) Token: 0x06008CA8 RID: 36008 RVA: 0x001D6218 File Offset: 0x001D4418
	// (set) Token: 0x06008CA9 RID: 36009 RVA: 0x001D6220 File Offset: 0x001D4420
	public Vector3? Nullable_0 { get; set; }

	// Token: 0x06008CAA RID: 36010 RVA: 0x001D6229 File Offset: 0x001D4429
	public GClass2137(MovementContext movementContext) : base(movementContext)
	{
		this.MovementContext = movementContext;
	}

	// Token: 0x06008CAB RID: 36011
	public abstract void RecalculateCapsuleColliderSize();

	// Token: 0x06008CAC RID: 36012 RVA: 0x004A0804 File Offset: 0x0049EA04
	public override void Enter(bool isFromSameState)
	{
		this.method_0();
		float maxWithoutHandHeight = Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.MaxWithoutHandHeight;
		float maxWithoutHandHeight2 = Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.MaxWithoutHandHeight;
		base.Enter(isFromSameState);
		this.MovementContext.UpdateVaultingSpeedLimit();
		this.Vector3_1 = Vector3.zero;
		this.MovementContext.PlayerAnimator.SetIsVaulting(true);
		this.Single_0 = this.MovementContext.PlayerAnimator.GetVaultingHeight();
		this.Single_1 = this.MovementContext.PlayerAnimator.GetVaultingLength();
		this.method_1();
		this.MovementContext.CharacterController.SetEnableVerticalDepenetration(false);
		this.MovementContext.ObstacleCollisionFacade.Reset();
		if (this.Single_0 >= Mathf.Min(maxWithoutHandHeight2, maxWithoutHandHeight))
		{
			this.MovementContext.SetTilt(0f, false);
		}
	}

	// Token: 0x06008CAD RID: 36013 RVA: 0x001D6239 File Offset: 0x001D4439
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.RotationAction = MovementContext.DefaultRotationFunction;
		this.MovementContext.CharacterController.SetEnableVerticalDepenetration(true);
		this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
	}

	// Token: 0x06008CAE RID: 36014 RVA: 0x004A08EC File Offset: 0x0049EAEC
	public void method_0()
	{
		this.MovementContext.CharacterController.height = 1.6f;
		this.MovementContext.CharacterController.center = new Vector3(this.MovementContext.CharacterController.center.x, MovementContext.CCCenterPoseLevel.y + this.MovementContext.CharacterController.skinWidth, this.MovementContext.CharacterController.center.z);
	}

	// Token: 0x06008CAF RID: 36015 RVA: 0x004A0968 File Offset: 0x0049EB68
	public void method_1()
	{
		this.Float_1 = this.MovementContext.CharacterController.height;
		this.Vector3_0 = this.MovementContext.CharacterController.center;
		this.Float_2 = this.MovementContext.CharacterController.radius;
	}

	// Token: 0x06008CB0 RID: 36016 RVA: 0x004A09B8 File Offset: 0x0049EBB8
	public void method_2()
	{
		this.MovementContext.CharacterController.height = this.Float_1;
		this.MovementContext.CharacterController.center = this.Vector3_0;
		this.MovementContext.CharacterController.radius = this.Float_2;
	}

	// Token: 0x06008CB1 RID: 36017 RVA: 0x004A0A08 File Offset: 0x0049EC08
	public virtual void RotateAction(Player player)
	{
		if (this.Vector3_1 == Vector3.zero)
		{
			this.Vector3_1 = player.HandsRotation.eulerAngles;
		}
		float num = 40f;
		float x;
		if (this.Vector3_1.x < 180f)
		{
			x = Mathf.Min(90f - num, this.Vector3_1.x);
		}
		else
		{
			x = this.Vector3_1.x;
		}
		this.Quaternion_0 = Quaternion.Euler(Vector3.Lerp(this.Vector3_1, new Vector3(x, this.Vector3_1.y, this.Vector3_1.z), this.MovementContext.PlayerAnimator.Animator.GetFloat(PlayerAnimator.MOUSE_LOOK_CURVE)));
		player.HandsController.ControllerGameObject.transform.SetPositionAndRotation(player.PlayerBones.Ribcage.Original.position, this.Quaternion_0);
		player.CameraContainer.transform.rotation = this.Quaternion_0;
	}

	// Token: 0x06008CB2 RID: 36018 RVA: 0x004A0B0C File Offset: 0x0049ED0C
	public override void ApplyMotion(ref Vector3 motion, float deltaTime)
	{
		if (this.MovementContext.IsGrounded)
		{
			motion.y = Mathf.Max(motion.y, 0f);
		}
		this.Nullable_0 = new Vector3?(motion);
		this.MovementContext.CharacterController.Move(motion, deltaTime);
	}

	// Token: 0x06008CB3 RID: 36019 RVA: 0x001D6274 File Offset: 0x001D4474
	public override void Move(Vector2 move)
	{
		this.MovementContext.PlayerAnimatorEnableInert(move.magnitude > 0.1f);
	}

	// Token: 0x0400740A RID: 29706
	[NonSerialized]
	public const float Float_0 = 0.1f;

	// Token: 0x0400740B RID: 29707
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400740C RID: 29708
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400740D RID: 29709
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400740E RID: 29710
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400740F RID: 29711
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x04007410 RID: 29712
	[CompilerGenerated]
	[NonSerialized]
	public Vector3? Nullable_0_1;

	// Token: 0x04007411 RID: 29713
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04007412 RID: 29714
	[NonSerialized]
	public Quaternion Quaternion_0;
}
