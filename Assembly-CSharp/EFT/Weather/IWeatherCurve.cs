using System;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x02001559 RID: 5465
	public interface IWeatherCurve
	{
		// Token: 0x17001A61 RID: 6753
		// (get) Token: 0x0600AD6E RID: 44398
		Vector2 Wind { get; }

		// Token: 0x17001A62 RID: 6754
		// (get) Token: 0x0600AD6F RID: 44399
		Vector2 TopWind { get; }

		// Token: 0x17001A63 RID: 6755
		// (get) Token: 0x0600AD70 RID: 44400
		float Rain { get; }

		// Token: 0x17001A64 RID: 6756
		// (get) Token: 0x0600AD71 RID: 44401
		float Cloudiness { get; }

		// Token: 0x17001A65 RID: 6757
		// (get) Token: 0x0600AD72 RID: 44402
		float Fog { get; }

		// Token: 0x17001A66 RID: 6758
		// (get) Token: 0x0600AD73 RID: 44403
		float Temperature { get; }

		// Token: 0x17001A67 RID: 6759
		// (get) Token: 0x0600AD74 RID: 44404
		float LightningThunderProbability { get; }

		// Token: 0x17001A68 RID: 6760
		// (get) Token: 0x0600AD75 RID: 44405
		float CurrentNormalizedTimeValue { get; }
	}
}
