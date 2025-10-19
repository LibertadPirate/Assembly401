using System;
using UnityEngine;

// Token: 0x0200009F RID: 159
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera Main Script")]
public class TOD_Camera : MonoBehaviour
{
	// Token: 0x17000131 RID: 305
	// (get) Token: 0x060003C8 RID: 968 RVA: 0x00178042 File Offset: 0x00176242
	public bool HDR
	{
		get
		{
			return this.camera_0 && this.camera_0.allowHDR;
		}
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x0017805E File Offset: 0x0017625E
	public void OnValidate()
	{
		this.DomeScaleFactor = Mathf.Clamp(this.DomeScaleFactor, 0.01f, 1f);
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00276CF0 File Offset: 0x00274EF0
	public void OnEnable()
	{
		this.camera_0 = base.GetComponent<Camera>();
		this.transform_0 = base.GetComponent<Transform>();
		if (!this.sky)
		{
			this.sky = (GClass870.FindUnityObjectOfType(typeof(TOD_Sky)) as TOD_Sky);
		}
	}

	// Token: 0x060003CB RID: 971 RVA: 0x00276D3C File Offset: 0x00274F3C
	public void Update()
	{
		if (this.sky && this.sky.Initialized)
		{
			this.sky.Components.Camera = this;
			if (this.camera_0.clearFlags == CameraClearFlags.Skybox)
			{
				Debug.LogWarning("Skybox camera clear flags are redundant with a sky dome. Changing camera to solid color clear flags.", this.camera_0);
				this.camera_0.clearFlags = CameraClearFlags.Color;
			}
			return;
		}
	}

	// Token: 0x060003CC RID: 972 RVA: 0x0017807B File Offset: 0x0017627B
	public void OnPreCull()
	{
		if (this.sky && this.sky.Initialized)
		{
			if (this.DomeScaleToFarClip)
			{
				this.DoDomeScaleToFarClip();
			}
			if (this.DomePosToCamera)
			{
				this.DoDomePosToCamera();
			}
			return;
		}
	}

	// Token: 0x060003CD RID: 973 RVA: 0x00276DA0 File Offset: 0x00274FA0
	public void DoDomeScaleToFarClip()
	{
		float num = this.DomeScaleFactor * this.camera_0.farClipPlane;
		Vector3 localScale = new Vector3(num, num, num);
		this.sky.Components.DomeTransform.localScale = localScale;
	}

	// Token: 0x060003CE RID: 974 RVA: 0x00276DE0 File Offset: 0x00274FE0
	public void DoDomePosToCamera()
	{
		Vector3 position = this.transform_0.position + this.transform_0.rotation * this.DomePosOffset;
		this.sky.Components.DomeTransform.position = position;
	}

	// Token: 0x04000324 RID: 804
	public TOD_Sky sky;

	// Token: 0x04000325 RID: 805
	public bool DomePosToCamera = true;

	// Token: 0x04000326 RID: 806
	public Vector3 DomePosOffset = Vector3.zero;

	// Token: 0x04000327 RID: 807
	public bool DomeScaleToFarClip = true;

	// Token: 0x04000328 RID: 808
	public float DomeScaleFactor = 0.95f;

	// Token: 0x04000329 RID: 809
	private Camera camera_0;

	// Token: 0x0400032A RID: 810
	private Transform transform_0;
}
