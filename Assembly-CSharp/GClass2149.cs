using System;
using EFT;
using UnityEngine;

// Token: 0x020016ED RID: 5869
public abstract class GClass2149 : GClass2146
{
	// Token: 0x0600B917 RID: 47383 RVA: 0x001F1B2E File Offset: 0x001EFD2E
	public GClass2149(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600B918 RID: 47384 RVA: 0x001F1B37 File Offset: 0x001EFD37
	public override void Enter(bool isFromSameState)
	{
		this.Ginterface319_0.PlayerAnimator.SetIsVaulting(true);
		base.Enter(isFromSameState);
		this.method_0();
		this.method_1();
	}

	// Token: 0x0600B919 RID: 47385 RVA: 0x001F1B5D File Offset: 0x001EFD5D
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
	}

	// Token: 0x0600B91A RID: 47386 RVA: 0x0052B244 File Offset: 0x00529444
	public void method_0()
	{
		this.Ginterface319_0.CharacterController.height = 1.6f;
		this.Ginterface319_0.CharacterController.center = new Vector3(this.Ginterface319_0.CharacterController.center.x, MovementContext.CCCenterPoseLevel.y + this.Ginterface319_0.CharacterController.skinWidth, this.Ginterface319_0.CharacterController.center.z);
	}

	// Token: 0x0600B91B RID: 47387 RVA: 0x0052B2C0 File Offset: 0x005294C0
	public void method_1()
	{
		this.Float_2 = this.Ginterface319_0.CharacterController.height;
		this.Vector3_0 = this.Ginterface319_0.CharacterController.center;
		this.Float_3 = this.Ginterface319_0.CharacterController.radius;
	}

	// Token: 0x0600B91C RID: 47388 RVA: 0x0052B310 File Offset: 0x00529510
	public void method_2()
	{
		this.Ginterface319_0.CharacterController.height = this.Float_2;
		this.Ginterface319_0.CharacterController.center = this.Vector3_0;
		this.Ginterface319_0.CharacterController.radius = this.Float_3;
	}

	// Token: 0x0400949E RID: 38046
	[NonSerialized]
	public const float Float_1 = 1.6f;

	// Token: 0x0400949F RID: 38047
	[NonSerialized]
	public float Float_2;

	// Token: 0x040094A0 RID: 38048
	[NonSerialized]
	public float Float_3;

	// Token: 0x040094A1 RID: 38049
	[NonSerialized]
	public Vector3 Vector3_0;
}
