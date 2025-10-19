using System;
using UnityEngine;

namespace EFT.Character.Data
{
	// Token: 0x0200152A RID: 5418
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/FirstPersonPlayerHearingSettings", fileName = "FirstPersonPlayerHearingSettings")]
	[Serializable]
	public class FirstPersonPlayerHearingSettings : ScriptableObject
	{
		// Token: 0x0600AC6B RID: 44139 RVA: 0x001EA8A5 File Offset: 0x001E8AA5
		public float GetVolumeDB(float value)
		{
			return this.method_0(this._volumeCurve, value);
		}

		// Token: 0x0600AC6C RID: 44140 RVA: 0x001EA8B4 File Offset: 0x001E8AB4
		public float GetLowpassFreq(float value)
		{
			return this.method_0(this._lowpassFilterCurve, value);
		}

		// Token: 0x0600AC6D RID: 44141 RVA: 0x001EA8C3 File Offset: 0x001E8AC3
		public float GetReverbLevel(float value)
		{
			return this.method_0(this._reverbCurve, value);
		}

		// Token: 0x0600AC6E RID: 44142 RVA: 0x001EA8D2 File Offset: 0x001E8AD2
		public float method_0(AnimationCurve curve, float value)
		{
			return curve.Evaluate(Mathf.Clamp01(value));
		}

		// Token: 0x04008A8A RID: 35466
		[SerializeField]
		private AnimationCurve _volumeCurve;

		// Token: 0x04008A8B RID: 35467
		[SerializeField]
		private AnimationCurve _lowpassFilterCurve;

		// Token: 0x04008A8C RID: 35468
		[SerializeField]
		private AnimationCurve _reverbCurve;
	}
}
