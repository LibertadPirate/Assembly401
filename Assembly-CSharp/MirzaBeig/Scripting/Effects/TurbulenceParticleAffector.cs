using System;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C85 RID: 3205
	public class TurbulenceParticleAffector : ParticleAffector
	{
		// Token: 0x0600634B RID: 25419 RVA: 0x001BA2D8 File Offset: 0x001B84D8
		public override void Awake()
		{
			base.Awake();
		}

		// Token: 0x0600634C RID: 25420 RVA: 0x00418FA0 File Offset: 0x004171A0
		public override void Start()
		{
			base.Start();
			this.float_5 = UnityEngine.Random.Range(-32f, 32f);
			this.float_6 = UnityEngine.Random.Range(-32f, 32f);
			this.float_7 = UnityEngine.Random.Range(-32f, 32f);
		}

		// Token: 0x0600634D RID: 25421 RVA: 0x001BA2E0 File Offset: 0x001B84E0
		public override void Update()
		{
			this.float_4 = Time.time;
			base.Update();
		}

		// Token: 0x0600634E RID: 25422 RVA: 0x00418FF4 File Offset: 0x004171F4
		public override void LateUpdate()
		{
			this.float_8 = this.float_4 * this.speed + this.float_5;
			this.float_9 = this.float_4 * this.speed + this.float_6;
			this.float_10 = this.float_4 * this.speed + this.float_7;
			base.LateUpdate();
		}

		// Token: 0x0600634F RID: 25423 RVA: 0x00419058 File Offset: 0x00417258
		public override Vector3 GetForce()
		{
			float num = this.parameters.particlePosition.x + this.float_8;
			float num2 = this.parameters.particlePosition.y + this.float_8;
			float num3 = this.parameters.particlePosition.z + this.float_8;
			float num4 = this.parameters.particlePosition.x + this.float_9;
			float num5 = this.parameters.particlePosition.y + this.float_9;
			float num6 = this.parameters.particlePosition.z + this.float_9;
			float num7 = this.parameters.particlePosition.x + this.float_10;
			float num8 = this.parameters.particlePosition.y + this.float_10;
			float num9 = this.parameters.particlePosition.z + this.float_10;
			Vector3 result;
			switch (this.noiseType)
			{
			case TurbulenceParticleAffector.NoiseType.PseudoPerlin:
			{
				float num10 = Mathf.PerlinNoise(num * this.frequency, num5 * this.frequency);
				float num11 = Mathf.PerlinNoise(num * this.frequency, num6 * this.frequency);
				float num12 = Mathf.PerlinNoise(num * this.frequency, num4 * this.frequency);
				num10 = Mathf.Lerp(-1f, 1f, num10);
				num11 = Mathf.Lerp(-1f, 1f, num11);
				num12 = Mathf.Lerp(-1f, 1f, num12);
				Vector3 a = Vector3.right * num10;
				Vector3 b = Vector3.up * num11;
				Vector3 b2 = Vector3.forward * num12;
				return a + b + b2;
			}
			case TurbulenceParticleAffector.NoiseType.Simplex:
				result.x = Noise.simplex(num * this.frequency, num2 * this.frequency, num3 * this.frequency);
				result.y = Noise.simplex(num4 * this.frequency, num5 * this.frequency, num6 * this.frequency);
				result.z = Noise.simplex(num7 * this.frequency, num8 * this.frequency, num9 * this.frequency);
				return result;
			case TurbulenceParticleAffector.NoiseType.OctavePerlin:
				result.x = Noise.octavePerlin(num, num2, num3, this.frequency, this.octaves, this.lacunarity, this.persistence);
				result.y = Noise.octavePerlin(num4, num5, num6, this.frequency, this.octaves, this.lacunarity, this.persistence);
				result.z = Noise.octavePerlin(num7, num8, num9, this.frequency, this.octaves, this.lacunarity, this.persistence);
				return result;
			case TurbulenceParticleAffector.NoiseType.OctaveSimplex:
				result.x = Noise.octaveSimplex(num, num2, num3, this.frequency, this.octaves, this.lacunarity, this.persistence);
				result.y = Noise.octaveSimplex(num4, num5, num6, this.frequency, this.octaves, this.lacunarity, this.persistence);
				result.z = Noise.octaveSimplex(num7, num8, num9, this.frequency, this.octaves, this.lacunarity, this.persistence);
				return result;
			}
			result.x = Noise.perlin(num * this.frequency, num2 * this.frequency, num3 * this.frequency);
			result.y = Noise.perlin(num4 * this.frequency, num5 * this.frequency, num6 * this.frequency);
			result.z = Noise.perlin(num7 * this.frequency, num8 * this.frequency, num9 * this.frequency);
			return result;
		}

		// Token: 0x06006350 RID: 25424 RVA: 0x001BA2F3 File Offset: 0x001B84F3
		public override void OnDrawGizmosSelected()
		{
			if (base.enabled)
			{
				base.OnDrawGizmosSelected();
			}
		}

		// Token: 0x0400587D RID: 22653
		[Header("Affector Controls")]
		public float speed = 1f;

		// Token: 0x0400587E RID: 22654
		[Range(0f, 8f)]
		public float frequency = 1f;

		// Token: 0x0400587F RID: 22655
		public TurbulenceParticleAffector.NoiseType noiseType = TurbulenceParticleAffector.NoiseType.Perlin;

		// Token: 0x04005880 RID: 22656
		[Header("Octave Variant-Only Controls")]
		[Range(1f, 8f)]
		public int octaves = 1;

		// Token: 0x04005881 RID: 22657
		[Range(0f, 4f)]
		public float lacunarity = 2f;

		// Token: 0x04005882 RID: 22658
		[Range(0f, 1f)]
		public float persistence = 0.5f;

		// Token: 0x04005883 RID: 22659
		private float float_4;

		// Token: 0x04005884 RID: 22660
		private float float_5;

		// Token: 0x04005885 RID: 22661
		private float float_6;

		// Token: 0x04005886 RID: 22662
		private float float_7;

		// Token: 0x04005887 RID: 22663
		private float float_8;

		// Token: 0x04005888 RID: 22664
		private float float_9;

		// Token: 0x04005889 RID: 22665
		private float float_10;

		// Token: 0x02002753 RID: 10067
		public enum NoiseType
		{
			// Token: 0x0400E43C RID: 58428
			PseudoPerlin,
			// Token: 0x0400E43D RID: 58429
			Perlin,
			// Token: 0x0400E43E RID: 58430
			Simplex,
			// Token: 0x0400E43F RID: 58431
			OctavePerlin,
			// Token: 0x0400E440 RID: 58432
			OctaveSimplex
		}
	}
}
