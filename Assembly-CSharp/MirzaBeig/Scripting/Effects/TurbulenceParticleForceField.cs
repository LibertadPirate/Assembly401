using System;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C8B RID: 3211
	[AddComponentMenu("Effects/Particle Force Fields/Turbulence Particle Force Field")]
	public class TurbulenceParticleForceField : ParticleForceField
	{
		// Token: 0x06006381 RID: 25473 RVA: 0x001BA4DF File Offset: 0x001B86DF
		public override void Awake()
		{
			base.Awake();
		}

		// Token: 0x06006382 RID: 25474 RVA: 0x0041BFD0 File Offset: 0x0041A1D0
		public override void Start()
		{
			base.Start();
			this.float_5 = UnityEngine.Random.Range(-32f, 32f);
			this.float_6 = UnityEngine.Random.Range(-32f, 32f);
			this.float_7 = UnityEngine.Random.Range(-32f, 32f);
		}

		// Token: 0x06006383 RID: 25475 RVA: 0x001BA4E7 File Offset: 0x001B86E7
		public override void Update()
		{
			this.float_4 = Time.time;
			base.Update();
		}

		// Token: 0x06006384 RID: 25476 RVA: 0x0041C024 File Offset: 0x0041A224
		public override void LateUpdate()
		{
			this.float_8 = this.float_4 * this.scrollSpeed + this.float_5;
			this.float_9 = this.float_4 * this.scrollSpeed + this.float_6;
			this.float_10 = this.float_4 * this.scrollSpeed + this.float_7;
			base.LateUpdate();
		}

		// Token: 0x06006385 RID: 25477 RVA: 0x0041C088 File Offset: 0x0041A288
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
			case TurbulenceParticleForceField.NoiseType.PseudoPerlin:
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
			case TurbulenceParticleForceField.NoiseType.Simplex:
				result.x = Noise2.simplex(num * this.frequency, num2 * this.frequency, num3 * this.frequency);
				result.y = Noise2.simplex(num4 * this.frequency, num5 * this.frequency, num6 * this.frequency);
				result.z = Noise2.simplex(num7 * this.frequency, num8 * this.frequency, num9 * this.frequency);
				return result;
			case TurbulenceParticleForceField.NoiseType.OctavePerlin:
				result.x = Noise2.octavePerlin(num, num2, num3, this.frequency, this.octaves, this.octaveMultiplier, this.octaveScale);
				result.y = Noise2.octavePerlin(num4, num5, num6, this.frequency, this.octaves, this.octaveMultiplier, this.octaveScale);
				result.z = Noise2.octavePerlin(num7, num8, num9, this.frequency, this.octaves, this.octaveMultiplier, this.octaveScale);
				return result;
			case TurbulenceParticleForceField.NoiseType.OctaveSimplex:
				result.x = Noise2.octaveSimplex(num, num2, num3, this.frequency, this.octaves, this.octaveMultiplier, this.octaveScale);
				result.y = Noise2.octaveSimplex(num4, num5, num6, this.frequency, this.octaves, this.octaveMultiplier, this.octaveScale);
				result.z = Noise2.octaveSimplex(num7, num8, num9, this.frequency, this.octaves, this.octaveMultiplier, this.octaveScale);
				return result;
			}
			result.x = Noise2.perlin(num * this.frequency, num2 * this.frequency, num3 * this.frequency);
			result.y = Noise2.perlin(num4 * this.frequency, num5 * this.frequency, num6 * this.frequency);
			result.z = Noise2.perlin(num7 * this.frequency, num8 * this.frequency, num9 * this.frequency);
			return result;
		}

		// Token: 0x06006386 RID: 25478 RVA: 0x001BA4FA File Offset: 0x001B86FA
		public override void OnDrawGizmosSelected()
		{
			if (base.enabled)
			{
				base.OnDrawGizmosSelected();
			}
		}

		// Token: 0x040058B7 RID: 22711
		[Header("ForceField Controls")]
		[Tooltip("Noise texture mutation speed.")]
		public float scrollSpeed = 1f;

		// Token: 0x040058B8 RID: 22712
		[Range(0f, 8f)]
		[Tooltip("Noise texture detail amplifier.")]
		public float frequency = 1f;

		// Token: 0x040058B9 RID: 22713
		public TurbulenceParticleForceField.NoiseType noiseType = TurbulenceParticleForceField.NoiseType.Perlin;

		// Token: 0x040058BA RID: 22714
		[Header("Octave Variant-Only Controls")]
		[Range(1f, 8f)]
		[Tooltip("Overlapping noise iterations. 1 = no additional iterations.")]
		public int octaves = 1;

		// Token: 0x040058BB RID: 22715
		[Range(0f, 4f)]
		[Tooltip("Frequency scale per-octave. Can be used to change the overlap every iteration.")]
		public float octaveMultiplier = 0.5f;

		// Token: 0x040058BC RID: 22716
		[Range(0f, 1f)]
		[Tooltip("Amplitude scale per-octave. Can be used to change the overlap every iteration.")]
		public float octaveScale = 2f;

		// Token: 0x040058BD RID: 22717
		private float float_4;

		// Token: 0x040058BE RID: 22718
		private float float_5;

		// Token: 0x040058BF RID: 22719
		private float float_6;

		// Token: 0x040058C0 RID: 22720
		private float float_7;

		// Token: 0x040058C1 RID: 22721
		private float float_8;

		// Token: 0x040058C2 RID: 22722
		private float float_9;

		// Token: 0x040058C3 RID: 22723
		private float float_10;

		// Token: 0x02002756 RID: 10070
		public enum NoiseType
		{
			// Token: 0x0400E448 RID: 58440
			PseudoPerlin,
			// Token: 0x0400E449 RID: 58441
			Perlin,
			// Token: 0x0400E44A RID: 58442
			Simplex,
			// Token: 0x0400E44B RID: 58443
			OctavePerlin,
			// Token: 0x0400E44C RID: 58444
			OctaveSimplex
		}
	}
}
