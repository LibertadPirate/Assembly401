using System;
using UnityEngine;

// Token: 0x020008BC RID: 2236
public class MuzzleFume : MuzzleEffect
{
	// Token: 0x060048A6 RID: 18598 RVA: 0x001A82F5 File Offset: 0x001A64F5
	public void Awake()
	{
		this.transform_0 = base.transform;
		this.vector3_0 = this.transform_0.position - this.transform_0.up * this.StartPos;
	}

	// Token: 0x060048A7 RID: 18599 RVA: 0x001A832F File Offset: 0x001A652F
	public void UpdateValues()
	{
		if (this.transform_0 == null)
		{
			return;
		}
		this.vector3_0 = this.transform_0.position;
	}

	// Token: 0x060048A8 RID: 18600 RVA: 0x0039ABAC File Offset: 0x00398DAC
	public void Emit(GInterface52 emitter)
	{
		Vector3 position = this.transform_0.position;
		Vector3 a = -this.transform_0.up;
		Vector3 vector = position + a * this.StartPos;
		Vector3 a2 = position - this.vector3_0;
		int num = (this.CountRange < 1) ? this.CountMin : GClass2608.Int(this.CountMin, this.CountRange);
		for (int i = 0; i < num; i++)
		{
			Vector3 vector2 = vector;
			if (this.EmitterRadius >= 1E-45f)
			{
				vector2 += GClass2608.VectorNormalized() * this.EmitterRadius;
			}
			float time = GClass2608.Float();
			Vector3 velocity = a2 / 2f + (a + GClass2608.VectorNormalized() * this.ConusSize).normalized * this.Speeds.Evaluate(time) * this.Speed;
			float size = (this.Sizes.Evaluate(time) + UnityEngine.Random.Range(-this.SizesRnd, this.SizesRnd)) * this.Size;
			float lifetime = this.LifeTimes.Evaluate(time) * this.LifeTime;
			emitter.Emit(vector2, velocity, size, lifetime, this.Color.Evaluate(time));
		}
	}

	// Token: 0x04003E20 RID: 15904
	public float StartPos;

	// Token: 0x04003E21 RID: 15905
	public float EmitterRadius;

	// Token: 0x04003E22 RID: 15906
	public float ConusSize = 1f;

	// Token: 0x04003E23 RID: 15907
	public AnimationCurve Sizes = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	// Token: 0x04003E24 RID: 15908
	public AnimationCurve Speeds = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	// Token: 0x04003E25 RID: 15909
	public AnimationCurve LifeTimes = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	// Token: 0x04003E26 RID: 15910
	public float SizesRnd = 0.5f;

	// Token: 0x04003E27 RID: 15911
	public float Size = 1f;

	// Token: 0x04003E28 RID: 15912
	public float Speed = 1f;

	// Token: 0x04003E29 RID: 15913
	public float LifeTime = 1f;

	// Token: 0x04003E2A RID: 15914
	public Gradient Color;

	// Token: 0x04003E2B RID: 15915
	public int CountMin = 1;

	// Token: 0x04003E2C RID: 15916
	public int CountRange = 3;

	// Token: 0x04003E2D RID: 15917
	private Vector3 vector3_0;

	// Token: 0x04003E2E RID: 15918
	private Transform transform_0;
}
