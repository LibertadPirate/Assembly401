using System;
using EFT;
using EFT.CameraControl;

// Token: 0x02001C89 RID: 7305
public class GClass3690 : GClass3689
{
	// Token: 0x0600DD41 RID: 56641 RVA: 0x0020A603 File Offset: 0x00208803
	public GClass3690(PlayerCameraController playerCameraController) : base(playerCameraController)
	{
	}

	// Token: 0x0600DD42 RID: 56642 RVA: 0x0020A60C File Offset: 0x0020880C
	public override void ManualFixedUpdate(float deltaTime)
	{
	}

	// Token: 0x0600DD43 RID: 56643 RVA: 0x0020A60E File Offset: 0x0020880E
	public override void ManualLateUpdate(float deltaTime)
	{
	}

	// Token: 0x0600DD44 RID: 56644 RVA: 0x0020A610 File Offset: 0x00208810
	public override void SetPointOfView(EPointOfView pointOfView)
	{
		if (pointOfView == EPointOfView.FirstPerson)
		{
			this.PlayerCameraController_0.InitiateOperation<FirstPersonCameraOperationClass>();
		}
	}
}
