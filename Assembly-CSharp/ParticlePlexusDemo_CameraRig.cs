using System;
using UnityEngine;

// Token: 0x020006D7 RID: 1751
public class ParticlePlexusDemo_CameraRig : MonoBehaviour
{
	// Token: 0x06003A0D RID: 14861 RVA: 0x0019DDFA File Offset: 0x0019BFFA
	public void Start()
	{
		this.vector3_1 = this.pivot.localEulerAngles;
		this.vector3_0 = this.vector3_1;
	}

	// Token: 0x06003A0E RID: 14862 RVA: 0x00352850 File Offset: 0x00350A50
	public void Update()
	{
		float num = Input.GetAxis("Horizontal");
		float num2 = Input.GetAxis("Vertical");
		if (Input.GetKeyDown(KeyCode.R))
		{
			this.vector3_0 = this.vector3_1;
		}
		num *= this.rotationSpeed;
		num2 *= this.rotationSpeed;
		this.vector3_0.y = this.vector3_0.y + num;
		this.vector3_0.x = this.vector3_0.x + num2;
		this.vector3_0.x = Mathf.Clamp(this.vector3_0.x, -this.rotationLimit, this.rotationLimit);
		this.vector3_0.y = Mathf.Clamp(this.vector3_0.y, -this.rotationLimit, this.rotationLimit);
		Vector3 localEulerAngles = this.pivot.localEulerAngles;
		localEulerAngles.x = Mathf.LerpAngle(localEulerAngles.x, this.vector3_0.x, Time.deltaTime * this.rotationLerpSpeed);
		localEulerAngles.y = Mathf.LerpAngle(localEulerAngles.y, this.vector3_0.y, Time.deltaTime * this.rotationLerpSpeed);
		this.pivot.localEulerAngles = localEulerAngles;
	}

	// Token: 0x04002E6B RID: 11883
	public Transform pivot;

	// Token: 0x04002E6C RID: 11884
	private Vector3 vector3_0;

	// Token: 0x04002E6D RID: 11885
	[Range(0f, 90f)]
	public float rotationLimit = 90f;

	// Token: 0x04002E6E RID: 11886
	public float rotationSpeed = 2f;

	// Token: 0x04002E6F RID: 11887
	public float rotationLerpSpeed = 4f;

	// Token: 0x04002E70 RID: 11888
	private Vector3 vector3_1;
}
