using System;
using EFT.Weather;
using UnityEngine;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001318 RID: 4888
	[ExecuteAlways]
	[RequireComponent(typeof(WeatherController))]
	public class WeatherDebugAnimationBridge : AnimationBridge<WeatherDebugProxy, WeatherDebug>
	{
		// Token: 0x06009CE1 RID: 40161 RVA: 0x001E011E File Offset: 0x001DE31E
		public void Awake()
		{
			this.weatherController_0 = base.gameObject.GetComponent<WeatherController>();
			this.gparam_0 = this.weatherController_0.WeatherDebug;
		}

		// Token: 0x06009CE2 RID: 40162 RVA: 0x001E0142 File Offset: 0x001DE342
		public override void LateUpdate()
		{
			base.LateUpdate();
		}

		// Token: 0x04007F65 RID: 32613
		private WeatherController weatherController_0;
	}
}
