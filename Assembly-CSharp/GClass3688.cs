using System;
using EFT;
using EFT.CameraControl;
using UnityEngine;

// Token: 0x02001C87 RID: 7303
public abstract class GClass3688
{
	// Token: 0x0600DD38 RID: 56632 RVA: 0x0020A5C1 File Offset: 0x002087C1
	public GClass3688(PlayerCameraController playerCameraController)
	{
		this.PlayerCameraController_0 = playerCameraController;
		this.Player_0 = this.PlayerCameraController_0.Player;
		this.Camera_0 = playerCameraController.Camera;
	}

	// Token: 0x0600DD39 RID: 56633
	public abstract void ManualFixedUpdate(float deltaTime);

	// Token: 0x0600DD3A RID: 56634
	public abstract void ManualLateUpdate(float deltaTime);

	// Token: 0x0600DD3B RID: 56635
	public abstract void SetPointOfView(EPointOfView pointOfView);

	// Token: 0x0600DD3C RID: 56636 RVA: 0x0020A5ED File Offset: 0x002087ED
	public void method_0()
	{
	}

	// Token: 0x0600DD3D RID: 56637 RVA: 0x0020A5EF File Offset: 0x002087EF
	public virtual void OnEnter()
	{
	}

	// Token: 0x0600DD3E RID: 56638 RVA: 0x0020A5F1 File Offset: 0x002087F1
	public virtual void OnExit()
	{
	}

	// Token: 0x0400A88F RID: 43151
	[NonSerialized]
	public PlayerCameraController PlayerCameraController_0;

	// Token: 0x0400A890 RID: 43152
	[NonSerialized]
	public Player Player_0;

	// Token: 0x0400A891 RID: 43153
	[NonSerialized]
	public Camera Camera_0;
}
