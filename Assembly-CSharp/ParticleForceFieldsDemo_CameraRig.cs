using System;
using UnityEngine;

// Token: 0x020006D6 RID: 1750
public class ParticleForceFieldsDemo_CameraRig : MonoBehaviour
{
	// Token: 0x06003A0A RID: 14858 RVA: 0x0019DDB2 File Offset: 0x0019BFB2
	public void Start()
	{
		this.vector3_1 = this.pivot.localEulerAngles;
		this.vector3_0 = this.vector3_1;
	}

	// Token: 0x06003A0B RID: 14859 RVA: 0x0035272C File Offset: 0x0035092C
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

	// Token: 0x04002E65 RID: 11877
	public Transform pivot;

	// Token: 0x04002E66 RID: 11878
	private Vector3 vector3_0;

	// Token: 0x04002E67 RID: 11879
	[Range(0f, 90f)]
	public float rotationLimit = 90f;

	// Token: 0x04002E68 RID: 11880
	public float rotationSpeed = 2f;

	// Token: 0x04002E69 RID: 11881
	public float rotationLerpSpeed = 4f;

	// Token: 0x04002E6A RID: 11882
	private Vector3 vector3_1;
}
