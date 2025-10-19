using System;
using EFT.Weather;
using UnityEngine;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001316 RID: 4886
	[Serializable]
	public struct WeatherDebugProxy : IRelay<WeatherDebug>
	{
		// Token: 0x06009CDD RID: 40157 RVA: 0x001E00A8 File Offset: 0x001DE2A8
		public void Init(WeatherDebug original)
		{
			this.Hour = 12f;
			original.SetHour(12f);
			this.Fog = original.Fog;
			this.Rain = original.Rain;
		}

		// Token: 0x06009CDE RID: 40158 RVA: 0x001E00D8 File Offset: 0x001DE2D8
		public void Relay(WeatherDebug original)
		{
			original.SetHour(this.Hour);
			original.Fog = this.Fog;
			original.Rain = this.Rain;
		}

		// Token: 0x04007F62 RID: 32610
		[Range(0f, 24f)]
		public float Hour;

		// Token: 0x04007F63 RID: 32611
		[Range(0f, 0.255f)]
		public float Fog;

		// Token: 0x04007F64 RID: 32612
		[Range(0f, 1f)]
		public float Rain;
	}
}
