using System;
using UnityEngine;

// Token: 0x020008D3 RID: 2259
public class ParticleSystemAdapter : Emitter
{
	// Token: 0x0600493A RID: 18746 RVA: 0x0039E260 File Offset: 0x0039C460
	public void Awake()
	{
		if (this.ParticleSystemObject == null)
		{
			this.ParticleSystemObject = base.GetComponent<ParticleSystem>();
		}
		this.Lifetime.Init();
		this.Speed.Init();
		this.Size.Init();
		this.method_0();
	}

	// Token: 0x0600493B RID: 18747 RVA: 0x0039E2B0 File Offset: 0x0039C4B0
	public override void Emit(Vector3 pos, Vector3 vel)
	{
		float startLifetime = this.float_0[this.int_1];
		float d = this.float_1[this.int_1];
		float startSize = this.float_2[this.int_1];
		float rotation = this.RotationRandom ? this.float_3[this.int_1] : this.Rotation;
		this.ParticleSystemObject.Emit(new ParticleSystem.EmitParams
		{
			position = pos,
			startLifetime = startLifetime,
			velocity = vel * d,
			randomSeed = this.uint_0[this.int_1],
			startColor = this.Color,
			startSize = startSize,
			rotation = rotation
		}, 1);
		this.int_1++;
		this.int_1 %= ParticleSystemAdapter.int_0;
	}

	// Token: 0x0600493C RID: 18748 RVA: 0x0039E38C File Offset: 0x0039C58C
	public void Emit(Vector3 pos, Vector3 vel, float sizeMult)
	{
		float startLifetime = this.float_0[this.int_1];
		float d = this.float_1[this.int_1];
		float num = this.float_2[this.int_1];
		float rotation = this.RotationRandom ? this.float_3[this.int_1] : this.Rotation;
		num *= sizeMult;
		this.ParticleSystemObject.Emit(new ParticleSystem.EmitParams
		{
			position = pos,
			startLifetime = startLifetime,
			velocity = vel * d,
			randomSeed = this.uint_0[this.int_1],
			startColor = this.Color,
			startSize = num,
			rotation = rotation
		}, 1);
		this.int_1++;
		this.int_1 %= ParticleSystemAdapter.int_0;
	}

	// Token: 0x0600493D RID: 18749 RVA: 0x0039E46C File Offset: 0x0039C66C
	public void method_0()
	{
		this.float_0 = new float[ParticleSystemAdapter.int_0];
		this.float_1 = new float[ParticleSystemAdapter.int_0];
		this.float_2 = new float[ParticleSystemAdapter.int_0];
		this.float_3 = new float[ParticleSystemAdapter.int_0];
		this.uint_0 = new uint[ParticleSystemAdapter.int_0];
		for (int i = 0; i < ParticleSystemAdapter.int_0; i++)
		{
			this.float_0[i] = this.Lifetime.Value;
			this.float_1[i] = this.Speed.Value;
			this.float_2[i] = this.Size.Value;
			this.float_3[i] = GClass2608.FloatRotation();
			this.uint_0[i] = GClass2608.Uint();
		}
	}

	// Token: 0x04003ED7 RID: 16087
	public ParticleSystem ParticleSystemObject;

	// Token: 0x04003ED8 RID: 16088
	public RundomRange Lifetime;

	// Token: 0x04003ED9 RID: 16089
	public RundomRange Speed;

	// Token: 0x04003EDA RID: 16090
	public RundomRange Size;

	// Token: 0x04003EDB RID: 16091
	public bool RotationRandom;

	// Token: 0x04003EDC RID: 16092
	public float Rotation;

	// Token: 0x04003EDD RID: 16093
	public Color32 Color;

	// Token: 0x04003EDE RID: 16094
	private static readonly int int_0 = 10;

	// Token: 0x04003EDF RID: 16095
	private int int_1;

	// Token: 0x04003EE0 RID: 16096
	private float[] float_0 = new float[ParticleSystemAdapter.int_0];

	// Token: 0x04003EE1 RID: 16097
	private float[] float_1 = new float[ParticleSystemAdapter.int_0];

	// Token: 0x04003EE2 RID: 16098
	private float[] float_2 = new float[ParticleSystemAdapter.int_0];

	// Token: 0x04003EE3 RID: 16099
	private float[] float_3 = new float[ParticleSystemAdapter.int_0];

	// Token: 0x04003EE4 RID: 16100
	private uint[] uint_0 = new uint[ParticleSystemAdapter.int_0];
}
