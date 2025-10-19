using System;
using UnityEngine;

// Token: 0x02000896 RID: 2198
[Serializable]
public class GrassValues
{
	// Token: 0x060047A7 RID: 18343 RVA: 0x001A7756 File Offset: 0x001A5956
	public GrassValues()
	{
	}

	// Token: 0x060047A8 RID: 18344 RVA: 0x001A775E File Offset: 0x001A595E
	public GrassValues(float angleInRads, float tailLength, float radius, float pressedRadius, float returnTime)
	{
		this.AngleInRads = angleInRads;
		this.TailLength = tailLength;
		this.Radius = radius;
		this.PressedRadius = pressedRadius;
		this.ReturnTime = returnTime;
	}

	// Token: 0x060047A9 RID: 18345 RVA: 0x001A778B File Offset: 0x001A598B
	public Vector4 ToVector4ExceptReturnTime()
	{
		return new Vector4(this.AngleInRads, this.TailLength, this.Radius, this.PressedRadius);
	}

	// Token: 0x060047AA RID: 18346 RVA: 0x00392E50 File Offset: 0x00391050
	public void Lerp(GrassValues from, GrassValues to, float t)
	{
		this.Radius = Mathf.Lerp(from.Radius, to.Radius, t);
		this.TailLength = Mathf.Lerp(from.TailLength, to.TailLength, t);
		this.ReturnTime = Mathf.Lerp(from.ReturnTime, to.ReturnTime, t);
		this.AngleInRads = Mathf.Lerp(from.AngleInRads, to.AngleInRads, t);
		this.PressedRadius = Mathf.Lerp(from.PressedRadius, to.PressedRadius, t);
	}

	// Token: 0x04003CDE RID: 15582
	public float AngleInRads;

	// Token: 0x04003CDF RID: 15583
	public float TailLength;

	// Token: 0x04003CE0 RID: 15584
	[Range(0.01f, 16f)]
	public float Radius;

	// Token: 0x04003CE1 RID: 15585
	[Range(0.01f, 16f)]
	public float PressedRadius;

	// Token: 0x04003CE2 RID: 15586
	public float ReturnTime;
}
