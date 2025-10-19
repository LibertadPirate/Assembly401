using System;
using System.Collections.Generic;
using Audio.Data;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AED RID: 2797
	[Serializable]
	public class DiffractionSettings
	{
		// Token: 0x0600595F RID: 22879 RVA: 0x003EC9D8 File Offset: 0x003EABD8
		public int GetRaysCountByQuality()
		{
			if (this.EdgeSearchRayCount.Count == 0 || this.EdgeSearchRayCount.Count != this.edgeSearchRayCount.Length)
			{
				this.EdgeSearchRayCount.Clear();
				foreach (QualityIntValue qualityIntValue in this.edgeSearchRayCount)
				{
					this.EdgeSearchRayCount[qualityIntValue.audioQuality] = qualityIntValue.value;
				}
			}
			return this.EdgeSearchRayCount.GetValueOrDefault(GClass2313.GetQualityByLogicCores(), 8);
		}

		// Token: 0x06005960 RID: 22880 RVA: 0x001B3AA5 File Offset: 0x001B1CA5
		public void Apply(DiffractionSettings newSettings)
		{
			this.maxEdgeDist = newSettings.maxEdgeDist;
			this.maxPathFactor = newSettings.maxPathFactor;
			this.edgeSearchRayCount = newSettings.edgeSearchRayCount;
			this.edgeSearchRayLength = newSettings.edgeSearchRayLength;
			this.edgeValidationRayOffset = newSettings.edgeValidationRayOffset;
		}

		// Token: 0x04004F0D RID: 20237
		[Tooltip("Number of rays used to search for an edge candidate from each side (source/listener hit point)")]
		public QualityIntValue[] edgeSearchRayCount = new QualityIntValue[]
		{
			new QualityIntValue(EAudioQuality.High, 16),
			new QualityIntValue(EAudioQuality.Medium, 12),
			new QualityIntValue(EAudioQuality.Low, 8)
		};

		// Token: 0x04004F0E RID: 20238
		[Tooltip("Maximum distance from edge to consider for diffraction")]
		public float maxEdgeDist = 0.15f;

		// Token: 0x04004F0F RID: 20239
		[Tooltip("Maximum allowed path length multiplier for diffracted rays")]
		public float maxPathFactor = 3f;

		// Token: 0x04004F10 RID: 20240
		[Tooltip("Length of the rays used to search for edge candidates")]
		public float edgeSearchRayLength = 0.5f;

		// Token: 0x04004F11 RID: 20241
		[Tooltip("Offset from the candidate edge point when checking visibility from source/listener")]
		public float edgeValidationRayOffset = 0.01f;

		// Token: 0x04004F12 RID: 20242
		[NonSerialized]
		public Dictionary<EAudioQuality, int> EdgeSearchRayCount = new Dictionary<EAudioQuality, int>();
	}
}
