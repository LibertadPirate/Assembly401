using System;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x0200135C RID: 4956
	public class LightFlicker : Flicker
	{
		// Token: 0x06009EAA RID: 40618 RVA: 0x001E16FF File Offset: 0x001DF8FF
		public override void Awake()
		{
			if (this._light == null)
			{
				this._light = base.GetComponent<Light>();
			}
			base.Awake();
		}

		// Token: 0x06009EAB RID: 40619 RVA: 0x004DDAB8 File Offset: 0x004DBCB8
		public override void ManualUpdate()
		{
			float num = this.TimeShift + Time.time * this.Frequency;
			this._light.intensity = (this.FullRandomCurve ? ((this.IntensityShift + Mathf.PerlinNoise(num, this.RandomSeed) * this.Intensity) * this.CullingCoef) : ((this.IntensityShift + this.Curve.Evaluate(num) * this.Intensity) * this.CullingCoef));
		}

		// Token: 0x040080DE RID: 32990
		[SerializeField]
		private Light _light;
	}
}
