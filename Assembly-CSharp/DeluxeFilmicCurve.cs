using System;
using UnityEngine;

// Token: 0x020006F8 RID: 1784
[Serializable]
public class DeluxeFilmicCurve
{
	// Token: 0x06003AB5 RID: 15029 RVA: 0x00354828 File Offset: 0x00352A28
	public float GetExposure()
	{
		float highlights = this.m_Highlights;
		return (2f + (1f - highlights) * 20f) * Mathf.Exp(-2f);
	}

	// Token: 0x06003AB6 RID: 15030 RVA: 0x0035485C File Offset: 0x00352A5C
	public float ComputeK(float t, float c, float b, float s, float w)
	{
		float num = (1f - t) * (c - b);
		float num2 = (1f - s) * (w - c) + (1f - t) * (c - b);
		return num / num2;
	}

	// Token: 0x06003AB7 RID: 15031 RVA: 0x00354890 File Offset: 0x00352A90
	public float Toe(float x, float t, float c, float b, float s, float w, float k)
	{
		float num = this.m_ToeCoef.x * x;
		float num2 = this.m_ToeCoef.y * x;
		return (num + this.m_ToeCoef.z) / (num2 + this.m_ToeCoef.w);
	}

	// Token: 0x06003AB8 RID: 15032 RVA: 0x003548D4 File Offset: 0x00352AD4
	public float Shoulder(float x, float t, float c, float b, float s, float w, float k)
	{
		float num = this.m_ShoulderCoef.x * x;
		float num2 = this.m_ShoulderCoef.y * x;
		return (num + this.m_ShoulderCoef.z) / (num2 + this.m_ShoulderCoef.w) + k;
	}

	// Token: 0x06003AB9 RID: 15033 RVA: 0x0019E6CF File Offset: 0x0019C8CF
	public float Graph(float x, float t, float c, float b, float s, float w, float k)
	{
		if (x <= this.m_CrossOverPoint)
		{
			return this.Toe(x, t, c, b, s, w, k);
		}
		return this.Shoulder(x, t, c, b, s, w, k);
	}

	// Token: 0x06003ABA RID: 15034 RVA: 0x0019E6FD File Offset: 0x0019C8FD
	public void StoreK()
	{
		this.m_k = this.ComputeK(this.m_ToeStrength, this.m_CrossOverPoint, this.m_BlackPoint, this.m_ShoulderStrength, this.m_WhitePoint);
	}

	// Token: 0x06003ABB RID: 15035 RVA: 0x0035491C File Offset: 0x00352B1C
	public void ComputeShaderCoefficients(float t, float c, float b, float s, float w, float k)
	{
		float x = k * (1f - t);
		float z = k * (1f - t) * -b;
		float y = -t;
		float w2 = c - (1f - t) * b;
		this.m_ToeCoef = new Vector4(x, y, z, w2);
		float x2 = 1f - k;
		float z2 = (1f - k) * -c;
		float w3 = (1f - s) * w - c;
		this.m_ShoulderCoef = new Vector4(x2, s, z2, w3);
	}

	// Token: 0x06003ABC RID: 15036 RVA: 0x0019E729 File Offset: 0x0019C929
	public void UpdateCoefficients()
	{
		this.StoreK();
		this.ComputeShaderCoefficients(this.m_ToeStrength, this.m_CrossOverPoint, this.m_BlackPoint, this.m_ShoulderStrength, this.m_WhitePoint, this.m_k);
	}

	// Token: 0x04002EEA RID: 12010
	[SerializeField]
	public float m_BlackPoint;

	// Token: 0x04002EEB RID: 12011
	[SerializeField]
	public float m_WhitePoint = 1f;

	// Token: 0x04002EEC RID: 12012
	[SerializeField]
	public float m_CrossOverPoint = 0.3f;

	// Token: 0x04002EED RID: 12013
	[SerializeField]
	public float m_ToeStrength = 0.98f;

	// Token: 0x04002EEE RID: 12014
	[SerializeField]
	public float m_ShoulderStrength;

	// Token: 0x04002EEF RID: 12015
	[SerializeField]
	public float m_Highlights = 0.5f;

	// Token: 0x04002EF0 RID: 12016
	public float m_k;

	// Token: 0x04002EF1 RID: 12017
	public Vector4 m_ToeCoef;

	// Token: 0x04002EF2 RID: 12018
	public Vector4 m_ShoulderCoef;
}
