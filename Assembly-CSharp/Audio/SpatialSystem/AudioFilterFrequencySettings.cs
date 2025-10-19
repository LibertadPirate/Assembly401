using System;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A7A RID: 2682
	[Serializable]
	public class AudioFilterFrequencySettings
	{
		// Token: 0x0600562E RID: 22062 RVA: 0x003DE24C File Offset: 0x003DC44C
		public float GetLowerFrequency(ISpatialAudioRoom sourceRoom, Vector3 soundPosition, Vector3 listenerPosition, float obstruction, float propagation, bool isolated = false)
		{
			SpatialAudioSystem instance = MonoBehaviourSingleton<SpatialAudioSystem>.Instance;
			float t = (propagation > 0f) ? propagation : obstruction;
			bool flag = instance.IsSourceAndListenerOutdoor(sourceRoom);
			bool flag2 = instance.IsSourceAndListenerInDiffEnvironment(sourceRoom);
			if (isolated)
			{
				return Mathf.Lerp((propagation > 0f) ? this._wallOcclusionFrequency : this._defaultOutdoorOcclusionFrequency, this._fullOcclusionFrequency, t);
			}
			if (flag)
			{
				return this._defaultOutdoorOcclusionFrequency;
			}
			if (flag2)
			{
				return this._differentEnvironmentsFrequency;
			}
			float result = this._defaultIndoorOcclusionFrequency;
			if (propagation > 0f)
			{
				result = this._wallOcclusionFrequency;
			}
			float num;
			if (propagation <= 0f || !GClass1162.IsNeedVerticalOcclusion(soundPosition, listenerPosition, out num))
			{
				return result;
			}
			if (num <= 0f)
			{
				return this._lowerOcclusionFrequency;
			}
			return this._upperOcclusionFrequency;
		}

		// Token: 0x04004BC3 RID: 19395
		[SerializeField]
		[Range(100f, 22000f)]
		public float _defaultIndoorOcclusionFrequency = 8000f;

		// Token: 0x04004BC4 RID: 19396
		[SerializeField]
		[Range(100f, 22000f)]
		public float _defaultOutdoorOcclusionFrequency = 5000f;

		// Token: 0x04004BC5 RID: 19397
		[SerializeField]
		[Range(100f, 22000f)]
		public float _lowerOcclusionFrequency = 450f;

		// Token: 0x04004BC6 RID: 19398
		[SerializeField]
		[Range(100f, 22000f)]
		public float _upperOcclusionFrequency = 700f;

		// Token: 0x04004BC7 RID: 19399
		[SerializeField]
		[Range(100f, 22000f)]
		public float _wallOcclusionFrequency = 1600f;

		// Token: 0x04004BC8 RID: 19400
		[SerializeField]
		[Range(100f, 22000f)]
		public float _fullOcclusionFrequency = 100f;

		// Token: 0x04004BC9 RID: 19401
		[SerializeField]
		[Range(100f, 22000f)]
		public float _differentEnvironmentsFrequency = 950f;
	}
}
