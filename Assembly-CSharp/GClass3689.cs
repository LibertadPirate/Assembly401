using System;
using EFT;
using EFT.Animations;
using EFT.CameraControl;
using UnityEngine;

// Token: 0x02001C88 RID: 7304
public abstract class GClass3689 : GClass3688
{
	// Token: 0x0600DD3F RID: 56639 RVA: 0x0058718C File Offset: 0x0058538C
	public GClass3689(PlayerCameraController playerCameraController) : base(playerCameraController)
	{
		this.PlayerSpring_0 = this.Player_0.ProceduralWeaponAnimation.HandsContainer;
	}

	// Token: 0x0600DD40 RID: 56640 RVA: 0x0020A5F3 File Offset: 0x002087F3
	public override void SetPointOfView(EPointOfView pointOfView)
	{
		if (pointOfView == EPointOfView.FirstPerson)
		{
			this.PlayerCameraController_0.InitiateOperation<FirstPersonCameraOperationClass>();
		}
	}

	// Token: 0x0400A892 RID: 43154
	[NonSerialized]
	public PlayerSpring PlayerSpring_0;

	// Token: 0x0400A893 RID: 43155
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400A894 RID: 43156
	[NonSerialized]
	public Vector3 Vector3_1 = new Vector3(0f, 1.1f, 0f);

	// Token: 0x0400A895 RID: 43157
	[NonSerialized]
	public float Float_0 = 0.3f;

	// Token: 0x0400A896 RID: 43158
	[NonSerialized]
	public float Float_1;
}
