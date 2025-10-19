using System;
using System.Collections.Generic;
using Audio.Data;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AEC RID: 2796
	[Serializable]
	public class CommonOcclusionSettings
	{
		// Token: 0x0600595C RID: 22876 RVA: 0x003EC828 File Offset: 0x003EAA28
		public float GetPositionThresholdByQuality()
		{
			if (this.PositionChangeThresholdMap.Count == 0 || this.PositionChangeThresholdMap.Count != this.positionChangeThreshold.Length)
			{
				this.PositionChangeThresholdMap.Clear();
				foreach (QualityFloatValue qualityFloatValue in this.positionChangeThreshold)
				{
					this.PositionChangeThresholdMap[qualityFloatValue.audioQuality] = qualityFloatValue.value;
				}
			}
			return this.PositionChangeThresholdMap.GetValueOrDefault(GClass2313.GetQualityByLogicCores(), 0.4f);
		}

		// Token: 0x0600595D RID: 22877 RVA: 0x003EC8AC File Offset: 0x003EAAAC
		public void Apply(CommonOcclusionSettings newSettings)
		{
			this.positionChangeThreshold = newSettings.positionChangeThreshold;
			this.smoothingFactor = newSettings.smoothingFactor;
			this.effectChangeThreshold = newSettings.effectChangeThreshold;
			this.maxDistance = newSettings.maxDistance;
			this.floorHeight = newSettings.floorHeight;
			this.playerObstructionYOffset = newSettings.playerObstructionYOffset;
			this.transmissionThreshold = newSettings.transmissionThreshold;
			this.diffractionThreshold = newSettings.diffractionThreshold;
		}

		// Token: 0x04004F03 RID: 20227
		[Tooltip("Layer mask used for occlusion raycasts")]
		public LayerMask occlusionLayerMask = 1;

		// Token: 0x04004F04 RID: 20228
		[Tooltip("How much position change triggers a recalculation start")]
		public QualityFloatValue[] positionChangeThreshold = new QualityFloatValue[]
		{
			new QualityFloatValue(EAudioQuality.High, 0.25f),
			new QualityFloatValue(EAudioQuality.Medium, 0.35f),
			new QualityFloatValue(EAudioQuality.Low, 0.4f)
		};

		// Token: 0x04004F05 RID: 20229
		[Tooltip("How fast the effect value adapts to changes. Higher value = faster.")]
		public float smoothingFactor = 20f;

		// Token: 0x04004F06 RID: 20230
		[Tooltip("Minimum change in occlusion effect to trigger per-source recalculation")]
		public float effectChangeThreshold = 0.05f;

		// Token: 0x04004F07 RID: 20231
		[Tooltip("Maximum distance at which occlusion is calculated")]
		public float maxDistance = 250f;

		// Token: 0x04004F08 RID: 20232
		public float floorHeight = 2.7f;

		// Token: 0x04004F09 RID: 20233
		public float playerObstructionYOffset = 0.5f;

		// Token: 0x04004F0A RID: 20234
		[Tooltip("Threshold above which transmission score triggers reflection stage (0 to 1)")]
		[Range(0f, 1f)]
		public float transmissionThreshold = 0.55f;

		// Token: 0x04004F0B RID: 20235
		[Tooltip("Threshold above which diffraction score triggers reflection stage (0 to 1)")]
		[Range(0f, 1f)]
		public float diffractionThreshold = 0.5f;

		// Token: 0x04004F0C RID: 20236
		[NonSerialized]
		public Dictionary<EAudioQuality, float> PositionChangeThresholdMap = new Dictionary<EAudioQuality, float>();
	}
}
