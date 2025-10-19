using System;
using UnityEngine;

// Token: 0x020008D9 RID: 2265
public class SimpleSparksTest : MonoBehaviour
{
	// Token: 0x0600495B RID: 18779 RVA: 0x001A8A4A File Offset: 0x001A6C4A
	public void Awake()
	{
	}

	// Token: 0x0600495C RID: 18780 RVA: 0x0039F40C File Offset: 0x0039D60C
	public void Update()
	{
		if (this.Check && !(this.Renderer == null))
		{
			if (this.Once)
			{
				this.Check = false;
			}
			int num = this.Count + UnityEngine.Random.Range(0, this.CountRnd);
			float num2 = this.Drag * this.Drag;
			num2 *= num2;
			num2 *= num2;
			for (int i = 0; i < num; i++)
			{
				this.Renderer.EmitSeg(base.transform.position, (base.transform.forward + UnityEngine.Random.insideUnitSphere * this.Radius) * this.Speed, Time.time, this.Gravity, num2, this.LifeTime, this.Emission, this.Size, this.TurbulenceAmp, this.TurbulenceFreq);
			}
			return;
		}
	}

	// Token: 0x04003F17 RID: 16151
	public SimpleSparksRenderer Renderer;

	// Token: 0x04003F18 RID: 16152
	public float Speed;

	// Token: 0x04003F19 RID: 16153
	public float Gravity;

	// Token: 0x04003F1A RID: 16154
	[Range(0f, 0.9999999f)]
	public float Drag;

	// Token: 0x04003F1B RID: 16155
	public float Radius;

	// Token: 0x04003F1C RID: 16156
	public float LifeTime;

	// Token: 0x04003F1D RID: 16157
	[Range(0f, 255f)]
	public byte Emission;

	// Token: 0x04003F1E RID: 16158
	[Range(0f, 255f)]
	public byte Size;

	// Token: 0x04003F1F RID: 16159
	[Range(0f, 255f)]
	public byte TurbulenceAmp;

	// Token: 0x04003F20 RID: 16160
	[Range(0f, 255f)]
	public byte TurbulenceFreq;

	// Token: 0x04003F21 RID: 16161
	public int Count;

	// Token: 0x04003F22 RID: 16162
	public int CountRnd;

	// Token: 0x04003F23 RID: 16163
	public bool Check;

	// Token: 0x04003F24 RID: 16164
	public bool Once;
}
