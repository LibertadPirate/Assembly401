using System;
using EFT;
using EFT.CameraControl;
using UnityEngine;

// Token: 0x02001C8A RID: 7306
public class FirstPersonCameraOperationClass : GClass3688
{
	// Token: 0x0600DD45 RID: 56645 RVA: 0x0020A620 File Offset: 0x00208820
	public FirstPersonCameraOperationClass(PlayerCameraController playerCameraController) : base(playerCameraController)
	{
		this.Transform_1 = this.Camera_0.transform;
		this.Transform_0 = this.Player_0.CameraPosition;
		this.ColliderExtrusion_0 = this.Transform_0.GetComponent<ColliderExtrusion>();
	}

	// Token: 0x0600DD46 RID: 56646 RVA: 0x0020A65C File Offset: 0x0020885C
	public override void ManualFixedUpdate(float deltaTime)
	{
	}

	// Token: 0x0600DD47 RID: 56647 RVA: 0x005871DC File Offset: 0x005853DC
	public override void ManualLateUpdate(float deltaTime)
	{
		if (this.Transform_1 == null)
		{
			return;
		}
		this.Transform_1.rotation = this.Transform_0.rotation;
		this.Transform_1.position = this.method_1(this.Transform_1.position, this.Transform_1.rotation, this.Transform_0.position);
	}

	// Token: 0x0600DD48 RID: 56648 RVA: 0x00587240 File Offset: 0x00585440
	public Vector3 method_1(Vector3 startPosition, Quaternion startRotation, Vector3 targetPosition)
	{
		if (this.ColliderExtrusion_0 == null || this.Player_0.IgnoreCameraCollider)
		{
			return targetPosition;
		}
		Vector3 motion = targetPosition - startPosition;
		float magnitude = motion.magnitude;
		Vector3 normalized = motion.normalized;
		if (magnitude <= Mathf.Epsilon)
		{
			return targetPosition;
		}
		if (magnitude > 1f)
		{
			return targetPosition;
		}
		this.ColliderExtrusion_0.RefreshNeighbours(startPosition, motion);
		int num = Mathf.CeilToInt(magnitude / 0.01f);
		float num2 = 0f;
		Vector3 vector = startPosition;
		int num3 = 0;
		while (num3 <= num && num2 < magnitude)
		{
			num2 += 0.01f;
			if (num2 >= magnitude)
			{
				num2 = magnitude;
				num3 = num + 1;
			}
			vector = startPosition + normalized * num2;
			Vector3 vector2 = this.ColliderExtrusion_0.CalculateDepenetration(vector, startRotation, 0f);
			if (vector2 != Vector3.zero)
			{
				vector += vector2;
				break;
			}
			num3++;
		}
		return vector;
	}

	// Token: 0x0600DD49 RID: 56649 RVA: 0x0020A65E File Offset: 0x0020885E
	public override void SetPointOfView(EPointOfView pointOfView)
	{
		if (pointOfView == EPointOfView.FreeCamera)
		{
			this.PlayerCameraController_0.InitiateOperation<GClass3690>();
		}
	}

	// Token: 0x0400A897 RID: 43159
	[NonSerialized]
	public const float Float_0 = 0.01f;

	// Token: 0x0400A898 RID: 43160
	[NonSerialized]
	public const float Float_1 = 1f;

	// Token: 0x0400A899 RID: 43161
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400A89A RID: 43162
	[NonSerialized]
	public ColliderExtrusion ColliderExtrusion_0;

	// Token: 0x0400A89B RID: 43163
	[NonSerialized]
	public Transform Transform_1;
}
