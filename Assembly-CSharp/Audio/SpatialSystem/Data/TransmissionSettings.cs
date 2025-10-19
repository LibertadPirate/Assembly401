using System;
using System.Collections.Generic;
using Audio.Data;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AEE RID: 2798
	[Serializable]
	public class TransmissionSettings
	{
		// Token: 0x06005962 RID: 22882 RVA: 0x003ECADC File Offset: 0x003EACDC
		public int GetRaysCountByQuality()
		{
			if (this.InitialRaysCountMap.Count == 0 || this.InitialRaysCountMap.Count != this.initialRaysCount.Length)
			{
				this.InitialRaysCountMap.Clear();
				foreach (QualityIntValue qualityIntValue in this.initialRaysCount)
				{
					this.InitialRaysCountMap[qualityIntValue.audioQuality] = qualityIntValue.value;
				}
			}
			return this.InitialRaysCountMap.GetValueOrDefault(GClass2313.GetQualityByLogicCores(), 8);
		}

		// Token: 0x06005963 RID: 22883 RVA: 0x003ECB5C File Offset: 0x003EAD5C
		public void Apply(TransmissionSettings newSettings)
		{
			this.absorptionPerUnit = newSettings.absorptionPerUnit;
			this.initialRaysCount = newSettings.initialRaysCount;
			this.raysWideningRadius = newSettings.raysWideningRadius;
			this.listenerHeightSamplingOffset = newSettings.listenerHeightSamplingOffset;
			this.sourceHeightSamplingOffset = newSettings.sourceHeightSamplingOffset;
			this.obstacleMinThickness = newSettings.obstacleMinThickness;
			this.obstacleMaxThickness = newSettings.obstacleMaxThickness;
			this.minEnergyThreshold = newSettings.minEnergyThreshold;
			this.useRaycast = newSettings.useRaycast;
			this.minClearPathScore = newSettings.minClearPathScore;
		}

		// Token: 0x04004F13 RID: 20243
		[Tooltip("Number of additional rays used to check transmission around the center ray")]
		public QualityIntValue[] initialRaysCount = new QualityIntValue[]
		{
			new QualityIntValue(EAudioQuality.High, 12),
			new QualityIntValue(EAudioQuality.Medium, 10),
			new QualityIntValue(EAudioQuality.Low, 8)
		};

		// Token: 0x04004F14 RID: 20244
		[Tooltip("Energy loss factor per unit of thickness for transmission")]
		public float absorptionPerUnit = 1.5f;

		// Token: 0x04004F15 RID: 20245
		[Tooltip("Radius of the circle on which widening transmission rays are cast")]
		public float raysWideningRadius = 0.15f;

		// Token: 0x04004F16 RID: 20246
		[Tooltip("Vertical offset for second sampling level above listener and source")]
		public float listenerHeightSamplingOffset = 0.2f;

		// Token: 0x04004F17 RID: 20247
		[Tooltip("Vertical offset for second sampling level above listener and source")]
		public float sourceHeightSamplingOffset = 0.4f;

		// Token: 0x04004F18 RID: 20248
		[Tooltip("Minimum thickness of an obstacle to start absorbing transmitted sound energy")]
		public float obstacleMinThickness = 0.02f;

		// Token: 0x04004F19 RID: 20249
		[Tooltip("Maximum thickness of an obstacle before it's considered fully blocking transmission")]
		public float obstacleMaxThickness = 5f;

		// Token: 0x04004F1A RID: 20250
		[Tooltip("Minimum energy threshold for transmitted sound")]
		public float minEnergyThreshold = 0.1f;

		// Token: 0x04004F1B RID: 20251
		[Tooltip("Use Raycast instead of Spherecast for transmission")]
		public bool useRaycast;

		// Token: 0x04004F1C RID: 20252
		public float minClearPathScore = 0.5f;

		// Token: 0x04004F1D RID: 20253
		[NonSerialized]
		public Dictionary<EAudioQuality, int> InitialRaysCountMap = new Dictionary<EAudioQuality, int>();
	}
}
