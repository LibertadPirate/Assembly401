using System;
using UnityEngine;

// Token: 0x02000757 RID: 1879
public class MouseLook : MonoBehaviour
{
	// Token: 0x170009CB RID: 2507
	// (get) Token: 0x06003E63 RID: 15971 RVA: 0x001A1194 File Offset: 0x0019F394
	public float RotationY
	{
		get
		{
			return this.float_0;
		}
	}

	// Token: 0x06003E64 RID: 15972 RVA: 0x001A119C File Offset: 0x0019F39C
	public void Start()
	{
		this.quaternion_0 = this.Root.transform.localRotation;
		this.float_0 = this.quaternion_0.eulerAngles.y;
	}

	// Token: 0x06003E65 RID: 15973 RVA: 0x001A11CA File Offset: 0x0019F3CA
	public void Update()
	{
		if (this.UseLocalUpdate)
		{
			this.OnUpdate();
		}
	}

	// Token: 0x06003E66 RID: 15974 RVA: 0x00366580 File Offset: 0x00364780
	public void OnUpdate()
	{
		this.float_0 += Input.GetAxis("Mouse " + this.InputAxis.ToString()) * this.SensitivityY;
		this.float_0 = MouseLook.ClampAngle(this.float_0, this.MinimumY, this.MaximumY);
		Quaternion rhs = Quaternion.AngleAxis(-this.float_0, this.Axis);
		this.Root.localRotation = this.quaternion_0 * rhs;
	}

	// Token: 0x06003E67 RID: 15975 RVA: 0x001A11DA File Offset: 0x0019F3DA
	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	// Token: 0x040032B9 RID: 12985
	public float MaximumY = 90f;

	// Token: 0x040032BA RID: 12986
	public float MinimumY = -90f;

	// Token: 0x040032BB RID: 12987
	public Vector3 Axis = Vector3.right;

	// Token: 0x040032BC RID: 12988
	public Transform Root;

	// Token: 0x040032BD RID: 12989
	public float SensitivityY = 5f;

	// Token: 0x040032BE RID: 12990
	public MouseLook.InputAxisEnum InputAxis = MouseLook.InputAxisEnum.Y;

	// Token: 0x040032BF RID: 12991
	private Quaternion quaternion_0;

	// Token: 0x040032C0 RID: 12992
	public bool UseLocalUpdate;

	// Token: 0x040032C1 RID: 12993
	private float float_0;

	// Token: 0x0200249D RID: 9373
	public enum InputAxisEnum
	{
		// Token: 0x0400D8AC RID: 55468
		X,
		// Token: 0x0400D8AD RID: 55469
		Y
	}
}
