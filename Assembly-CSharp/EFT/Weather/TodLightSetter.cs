using System;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x02001571 RID: 5489
	[ExecuteAlways]
	public class TodLightSetter : MonoBehaviour
	{
		// Token: 0x0600ADE7 RID: 44519 RVA: 0x0050B4CC File Offset: 0x005096CC
		public void LateUpdate()
		{
			if (!GClass4.IsAvailable)
			{
				return;
			}
			float clearSky = GClass4.Instance.ClearSky;
			float sunVisibility = GClass4.Instance.SunVisibility;
			float value = this._sunVisibilityCurve.Evaluate(sunVisibility);
			Shader.SetGlobalFloat(TodLightSetter.int_2, value);
			Shader.SetGlobalFloat(TodLightSetter.int_3, clearSky);
			Shader.SetGlobalFloat(TodLightSetter.int_1, this._forceIndoorIntensity);
			Shader.SetGlobalFloat(TodLightSetter.int_0, GClass4.Instance.ForceIndoor);
		}

		// Token: 0x04008CAD RID: 36013
		private static readonly int int_0 = Shader.PropertyToID("_ForceIndoor");

		// Token: 0x04008CAE RID: 36014
		private static readonly int int_1 = Shader.PropertyToID("_ForceIndoorIntensity");

		// Token: 0x04008CAF RID: 36015
		private static readonly int int_2 = Shader.PropertyToID("_SunVisibility");

		// Token: 0x04008CB0 RID: 36016
		private static readonly int int_3 = Shader.PropertyToID("_ClearSky");

		// Token: 0x04008CB1 RID: 36017
		[SerializeField]
		private float _forceIndoorIntensity = 1f;

		// Token: 0x04008CB2 RID: 36018
		[SerializeField]
		private AnimationCurve _sunVisibilityCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
	}
}
