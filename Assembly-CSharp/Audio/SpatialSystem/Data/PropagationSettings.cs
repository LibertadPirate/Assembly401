using System;
using System.Collections.Generic;
using Audio.Data;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AEF RID: 2799
	[Serializable]
	public class PropagationSettings
	{
		// Token: 0x06005965 RID: 22885 RVA: 0x003ECC94 File Offset: 0x003EAE94
		public float GetCompressionFactorByQuality()
		{
			if (this.RoutesCompressionFactorByQualityMap.Count == 0 || this.RoutesCompressionFactorByQualityMap.Count != this.routesCompressionFactorByQuality.Length)
			{
				this.RoutesCompressionFactorByQualityMap.Clear();
				foreach (QualityFloatValue qualityFloatValue in this.routesCompressionFactorByQuality)
				{
					this.RoutesCompressionFactorByQualityMap[qualityFloatValue.audioQuality] = qualityFloatValue.value;
				}
			}
			return this.RoutesCompressionFactorByQualityMap.GetValueOrDefault(GClass2313.GetQualityByLogicCores(), 0.65f);
		}

		// Token: 0x06005966 RID: 22886 RVA: 0x003ECD18 File Offset: 0x003EAF18
		public void Apply(PropagationSettings newSettings)
		{
			this.routesCompressionFactorByQuality = newSettings.routesCompressionFactorByQuality;
			this.distanceWeight = newSettings.distanceWeight;
			this.diffractionExponent = newSettings.diffractionExponent;
			this.heightExponent = newSettings.heightExponent;
			this.segmentHeightWeightUp = newSettings.segmentHeightWeightUp;
			this.segmentHeightWeightDown = newSettings.segmentHeightWeightDown;
			this.minPortalCostPercent = newSettings.minPortalCostPercent;
			this.relaxationIterations = newSettings.relaxationIterations;
			this.absoluteHeightWeight = newSettings.absoluteHeightWeight;
			this.typicalRoomHeight = newSettings.typicalRoomHeight;
			this.maxSegmentLength = newSettings.maxSegmentLength;
		}

		// Token: 0x04004F1E RID: 20254
		[Tooltip("percentage total routes count by quality")]
		public QualityFloatValue[] routesCompressionFactorByQuality = new QualityFloatValue[]
		{
			new QualityFloatValue(EAudioQuality.High, 1f),
			new QualityFloatValue(EAudioQuality.Medium, 0.75f),
			new QualityFloatValue(EAudioQuality.Low, 0.65f)
		};

		// Token: 0x04004F1F RID: 20255
		[Tooltip("Weight of distance factor in propagation-based occlusion calculation")]
		public float distanceWeight = 0.7f;

		// Token: 0x04004F20 RID: 20256
		[Tooltip("Exponent applied to diffraction factor in propagation calculation")]
		public float diffractionExponent = 0.5f;

		// Token: 0x04004F21 RID: 20257
		[Tooltip("Exponent applied to height influence (normalized)")]
		public float heightExponent = 1f;

		// Token: 0x04004F22 RID: 20258
		[Tooltip("Weight of ascending segment height cost")]
		public float segmentHeightWeightUp;

		// Token: 0x04004F23 RID: 20259
		[Tooltip("Weight of descending segment height cost")]
		public float segmentHeightWeightDown;

		// Token: 0x04004F24 RID: 20260
		[Tooltip("Min cost percentage when source or listener close to portal")]
		public float minPortalCostPercent = 0.1f;

		// Token: 0x04004F25 RID: 20261
		[Tooltip("Number of portal-to-portal relaxation iterations")]
		[Obsolete]
		public int relaxationIterations = 3;

		// Token: 0x04004F26 RID: 20262
		[Tooltip("Weight of absolute vertical displacement in propagation calculation")]
		public float absoluteHeightWeight;

		// Token: 0x04004F27 RID: 20263
		[Tooltip("Typical room height (in meters) for normalization of vertical displacement")]
		public float typicalRoomHeight = 2.7f;

		// Token: 0x04004F28 RID: 20264
		[Tooltip("Max path segment length (in meters) for normalization of magnitude scaling")]
		public float maxSegmentLength = 10f;

		// Token: 0x04004F29 RID: 20265
		[NonSerialized]
		public Dictionary<EAudioQuality, float> RoutesCompressionFactorByQualityMap = new Dictionary<EAudioQuality, float>();
	}
}
