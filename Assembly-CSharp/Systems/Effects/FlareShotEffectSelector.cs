using System;
using EFT.Airdrop;
using EFT.PrefabSettings;
using UnityEngine;

namespace Systems.Effects
{
	// Token: 0x02000998 RID: 2456
	public class FlareShotEffectSelector : MonoBehaviour
	{
		// Token: 0x06005083 RID: 20611 RVA: 0x003C8EF8 File Offset: 0x003C70F8
		public virtual void SetFlareEffect(FlareColorType flareColorType, float lifetime)
		{
			this._flareParticleSystem.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
			this._smokeParticleSystem.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
			this._flarePatronSound.Init(lifetime);
			FlareShotEffectSelector.FlareParameters flareParameters;
			switch (flareColorType)
			{
			case FlareColorType.LightFlare:
				flareParameters = this._lightFlareParameters;
				break;
			case FlareColorType.RedFlare:
				flareParameters = this._redAirdropFlareParameters;
				break;
			case FlareColorType.GreenFlare:
				flareParameters = this._greenExitActivateFlareParameters;
				break;
			case FlareColorType.YellowFlare:
				flareParameters = this._yellowQuestFlareParameters;
				break;
			case FlareColorType.BlueFlare:
				flareParameters = this._blueFlareParameters;
				break;
			case FlareColorType.AcidGreen:
				flareParameters = this._acidGreenFlareParameters;
				break;
			default:
				flareParameters = this._lightFlareParameters;
				break;
			}
			if (this._flareLight != null && this._flareAnimator != null)
			{
				this._flareLight.intensity = flareParameters.LightIntensity;
				this._flareAnimator.LightIntensity = flareParameters.LightIntensity;
				this._flareLight.range = flareParameters.LightRange;
				this._flareLight.shadows = (flareParameters.CastShadows ? LightShadows.Soft : LightShadows.None);
				this._flareLight.color = flareParameters.Color;
			}
			ParticleSystem.MainModule main = this._smokeParticleSystem.main;
			main.duration = lifetime;
			main.duration -= main.startLifetime.constantMax;
			main = this._flareParticleSystem.main;
			main.duration = lifetime;
			main.startColor = Color.Lerp(flareParameters.Color, Color.white, 0.25f);
			ParticleSystem.MinMaxCurve startLifetime = main.startLifetime;
			startLifetime.mode = ParticleSystemCurveMode.Constant;
			startLifetime.constant = lifetime;
			if (Mathf.Abs(lifetime) > Mathf.Epsilon && this._flareAnimator != null)
			{
				this._flareAnimator.Frequency = 1f / lifetime;
			}
		}

		// Token: 0x04004718 RID: 18200
		[SerializeField]
		private FlareShotEffectSelector.FlareParameters _lightFlareParameters;

		// Token: 0x04004719 RID: 18201
		[SerializeField]
		private FlareShotEffectSelector.FlareParameters _redAirdropFlareParameters;

		// Token: 0x0400471A RID: 18202
		[SerializeField]
		private FlareShotEffectSelector.FlareParameters _greenExitActivateFlareParameters;

		// Token: 0x0400471B RID: 18203
		[SerializeField]
		private FlareShotEffectSelector.FlareParameters _yellowQuestFlareParameters;

		// Token: 0x0400471C RID: 18204
		[SerializeField]
		private FlareShotEffectSelector.FlareParameters _acidGreenFlareParameters;

		// Token: 0x0400471D RID: 18205
		[SerializeField]
		private FlareShotEffectSelector.FlareParameters _blueFlareParameters;

		// Token: 0x0400471E RID: 18206
		[Space(10f)]
		[SerializeField]
		private ParticleSystem _flareParticleSystem;

		// Token: 0x0400471F RID: 18207
		[SerializeField]
		private ParticleSystem _smokeParticleSystem;

		// Token: 0x04004720 RID: 18208
		[SerializeField]
		private Light _flareLight;

		// Token: 0x04004721 RID: 18209
		[SerializeField]
		private FlareShotEffectAnimator _flareAnimator;

		// Token: 0x04004722 RID: 18210
		[Space(10f)]
		[SerializeField]
		protected FlarePatronSound _flarePatronSound;

		// Token: 0x02002605 RID: 9733
		[Serializable]
		public struct FlareParameters
		{
			// Token: 0x0400DF09 RID: 57097
			public Color32 Color;

			// Token: 0x0400DF0A RID: 57098
			public float LightIntensity;

			// Token: 0x0400DF0B RID: 57099
			public float LightRange;

			// Token: 0x0400DF0C RID: 57100
			public bool CastShadows;
		}
	}
}
