using System;
using UnityEngine;

// Token: 0x02000915 RID: 2325
public class MultiplicitySetter : MonoBehaviour
{
	// Token: 0x06004B77 RID: 19319 RVA: 0x003ADDE0 File Offset: 0x003ABFE0
	public void Start()
	{
		this.float_0 = Mathf.Tan(this.BaseFov * 0.017453292f);
		if (this.Camera == null)
		{
			this.Camera = base.GetComponent<Camera>();
		}
		if (this.Camera == null)
		{
			return;
		}
		this.SetMultiplicity(this.Multiplicity);
	}

	// Token: 0x06004B78 RID: 19320 RVA: 0x001A9EED File Offset: 0x001A80ED
	public void OnValidate()
	{
		this.Start();
	}

	// Token: 0x06004B79 RID: 19321 RVA: 0x001A9EF5 File Offset: 0x001A80F5
	public void SetMultiplicity(float multiplicity)
	{
		this.Camera.fieldOfView = this.method_0(multiplicity);
	}

	// Token: 0x06004B7A RID: 19322 RVA: 0x001A9F09 File Offset: 0x001A8109
	public float method_0(float multiplicity)
	{
		return 57.29578f * Mathf.Atan(this.float_0 / multiplicity);
	}

	// Token: 0x06004B7B RID: 19323 RVA: 0x001A9F1E File Offset: 0x001A811E
	public float method_1(float fov)
	{
		return this.float_0 / Mathf.Tan(fov * 0.017453292f);
	}

	// Token: 0x0400423C RID: 16956
	public Camera Camera;

	// Token: 0x0400423D RID: 16957
	public float BaseFov;

	// Token: 0x0400423E RID: 16958
	public float Multiplicity;

	// Token: 0x0400423F RID: 16959
	private float float_0;
}
