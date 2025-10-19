using System;
using System.Collections.Generic;
using Audio.Data;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AEB RID: 2795
	[Serializable]
	public class ReflectionSettings
	{
		// Token: 0x06005959 RID: 22873 RVA: 0x003EC734 File Offset: 0x003EA934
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
			return this.InitialRaysCountMap.GetValueOrDefault(GClass2313.GetQualityByLogicCores(), 16);
		}

		// Token: 0x0600595A RID: 22874 RVA: 0x001B3A73 File Offset: 0x001B1C73
		public void Apply(ReflectionSettings newSettings)
		{
			this.initialRaysCount = newSettings.initialRaysCount;
			this.maxReflections = newSettings.maxReflections;
			this.energyLossFactorPerReflection = newSettings.energyLossFactorPerReflection;
			this.minEnergyAtMaxDistance = newSettings.minEnergyAtMaxDistance;
		}

		// Token: 0x04004EFE RID: 20222
		[Tooltip("Number of initial rays cast for reflection sampling")]
		public QualityIntValue[] initialRaysCount = new QualityIntValue[]
		{
			new QualityIntValue(EAudioQuality.High, 24),
			new QualityIntValue(EAudioQuality.Medium, 20),
			new QualityIntValue(EAudioQuality.Low, 16)
		};

		// Token: 0x04004EFF RID: 20223
		[Tooltip("Maximum number of reflections per ray")]
		public int maxReflections = 3;

		// Token: 0x04004F00 RID: 20224
		[Tooltip("Energy loss factor applied per reflection")]
		public float energyLossFactorPerReflection = 0.7f;

		// Token: 0x04004F01 RID: 20225
		[Tooltip("Minimum energy at maximum distance for reflections")]
		public float minEnergyAtMaxDistance = 0.1f;

		// Token: 0x04004F02 RID: 20226
		[NonSerialized]
		public Dictionary<EAudioQuality, int> InitialRaysCountMap = new Dictionary<EAudioQuality, int>();
	}
}
