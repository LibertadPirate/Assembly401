using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Systems.Effects
{
	// Token: 0x02000997 RID: 2455
	public class FlareShotEffectAnimator : MonoBehaviour
	{
		// Token: 0x17000B9E RID: 2974
		// (set) Token: 0x0600507A RID: 20602 RVA: 0x001AD8AC File Offset: 0x001ABAAC
		public float LightIntensity
		{
			set
			{
				this._lightIntensity = value;
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x0600507B RID: 20603 RVA: 0x001AD8B5 File Offset: 0x001ABAB5
		// (set) Token: 0x0600507C RID: 20604 RVA: 0x001AD8BD File Offset: 0x001ABABD
		public float Frequency { get; set; }

		// Token: 0x0600507D RID: 20605 RVA: 0x003C8E28 File Offset: 0x003C7028
		public void OnEnable()
		{
			this.float_0 = 0f;
			if (this._cullingLightObject == null)
			{
				return;
			}
			float num = this._fadeCurve.Evaluate(this.float_0);
			this._cullingLightObject.IntensityMultiplier = num * this._lightIntensity;
			this._flareParticleSystem.Play(false);
			this._smokeParticleSystem.Play(false);
		}

		// Token: 0x0600507E RID: 20606 RVA: 0x001AD8C6 File Offset: 0x001ABAC6
		public void OnDisable()
		{
			this._flareParticleSystem.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
			this._smokeParticleSystem.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
		}

		// Token: 0x0600507F RID: 20607 RVA: 0x001AD8E2 File Offset: 0x001ABAE2
		public void OnDestroy()
		{
			this.OnDisable();
		}

		// Token: 0x06005080 RID: 20608 RVA: 0x003C8E8C File Offset: 0x003C708C
		public void Update()
		{
			if (this._cullingLightObject == null)
			{
				return;
			}
			base.transform.rotation = Quaternion.identity;
			float num = this._fadeCurve.Evaluate(this.float_0);
			this._cullingLightObject.IntensityMultiplier = num * this._lightIntensity;
			this.float_0 += Time.deltaTime * this.Frequency;
		}

		// Token: 0x0400470F RID: 18191
		private static readonly int int_0 = Shader.PropertyToID("_Intensity");

		// Token: 0x04004710 RID: 18192
		[SerializeField]
		private AnimationCurve _fadeCurve;

		// Token: 0x04004711 RID: 18193
		[SerializeField]
		private ParticleSystem _flareParticleSystem;

		// Token: 0x04004712 RID: 18194
		[SerializeField]
		private ParticleSystem _smokeParticleSystem;

		// Token: 0x04004713 RID: 18195
		[SerializeField]
		private CullingLightObject _cullingLightObject;

		// Token: 0x04004714 RID: 18196
		[SerializeField]
		private float _lightIntensity = 1f;

		// Token: 0x04004715 RID: 18197
		private float float_0;

		// Token: 0x04004716 RID: 18198
		private Material material_0;

		// Token: 0x04004717 RID: 18199
		[CompilerGenerated]
		private float float_1;
	}
}
