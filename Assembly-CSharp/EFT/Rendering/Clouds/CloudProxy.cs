using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001315 RID: 4885
	[Serializable]
	public struct CloudProxy : IRelay<CloudLayer>
	{
		// Token: 0x06009CD9 RID: 40153 RVA: 0x004D7D0C File Offset: 0x004D5F0C
		public void Init(CloudLayer original)
		{
			this.Opacity = original.Opacity;
			this.ShadowMultiplier = original.ShadowMultiplier;
			this.ShadowTint = original.ShadowTint;
			this.ShadowSize = original.ShadowSize;
			this.PlanetCenterRadius = original.PlanetCenterRadius;
			CloudProxy.smethod_0(ref this.LayerA, original.LayerA);
		}

		// Token: 0x06009CDA RID: 40154 RVA: 0x004D7D68 File Offset: 0x004D5F68
		public void Relay(CloudLayer original)
		{
			original.Opacity = this.Opacity;
			original.ShadowMultiplier = this.ShadowMultiplier;
			original.ShadowTint = this.ShadowTint;
			original.ShadowSize = this.ShadowSize;
			original.PlanetCenterRadius = this.PlanetCenterRadius;
			CloudProxy.smethod_1(ref original.LayerA, this.LayerA);
		}

		// Token: 0x06009CDB RID: 40155 RVA: 0x004D7DC4 File Offset: 0x004D5FC4
		[CompilerGenerated]
		public static void smethod_0(ref CloudProxy.CloudMapProxy destination, CloudLayer.CloudMap source)
		{
			destination.OpacityR = source.OpacityR;
			destination.OpacityG = source.OpacityG;
			destination.OpacityB = source.OpacityB;
			destination.OpacityA = source.OpacityA;
			destination.Altitude = source.Altitude;
			destination.Rotation = source.Rotation;
			destination.Tint = source.Tint;
			destination.Exposure = source.Exposure;
			destination.ScrollOrientation = source.ScrollOrientation;
			destination.ScrollSpeed = source.ScrollSpeed;
			destination.Lighting = source.Lighting;
			destination.Steps = source.Steps;
			destination.Thickness = source.Thickness;
			destination.AmbientProbeDimmer = source.AmbientProbeDimmer;
			destination.CastShadows = source.CastShadows;
			destination.ScrollFactor = source.ScrollFactor;
		}

		// Token: 0x06009CDC RID: 40156 RVA: 0x004D7E94 File Offset: 0x004D6094
		[CompilerGenerated]
		public static void smethod_1(ref CloudLayer.CloudMap destination, CloudProxy.CloudMapProxy source)
		{
			destination.OpacityR = source.OpacityR;
			destination.OpacityG = source.OpacityG;
			destination.OpacityB = source.OpacityB;
			destination.OpacityA = source.OpacityA;
			destination.Altitude = source.Altitude;
			destination.Rotation = source.Rotation;
			destination.Tint = source.Tint;
			destination.Exposure = source.Exposure;
			destination.ScrollOrientation = source.ScrollOrientation;
			destination.ScrollSpeed = source.ScrollSpeed;
			destination.Lighting = source.Lighting;
			destination.Steps = source.Steps;
			destination.Thickness = source.Thickness;
			destination.AmbientProbeDimmer = source.AmbientProbeDimmer;
			destination.CastShadows = source.CastShadows;
			destination.ScrollFactor = source.ScrollFactor;
		}

		// Token: 0x04007F5B RID: 32603
		public float Opacity;

		// Token: 0x04007F5C RID: 32604
		public float ShadowMultiplier;

		// Token: 0x04007F5D RID: 32605
		public Color ShadowTint;

		// Token: 0x04007F5E RID: 32606
		public float ShadowSize;

		// Token: 0x04007F5F RID: 32607
		public Vector4 PlanetCenterRadius;

		// Token: 0x04007F60 RID: 32608
		public CloudProxy.CloudMapProxy LayerA;

		// Token: 0x04007F61 RID: 32609
		public CloudProxy.CloudMapProxy LayerB;

		// Token: 0x02002CBE RID: 11454
		[Serializable]
		public struct CloudMapProxy
		{
			// Token: 0x0400FB7B RID: 64379
			public float OpacityR;

			// Token: 0x0400FB7C RID: 64380
			public float OpacityG;

			// Token: 0x0400FB7D RID: 64381
			public float OpacityB;

			// Token: 0x0400FB7E RID: 64382
			public float OpacityA;

			// Token: 0x0400FB7F RID: 64383
			public float Altitude;

			// Token: 0x0400FB80 RID: 64384
			public float Rotation;

			// Token: 0x0400FB81 RID: 64385
			public Color Tint;

			// Token: 0x0400FB82 RID: 64386
			public float Exposure;

			// Token: 0x0400FB83 RID: 64387
			public float ScrollOrientation;

			// Token: 0x0400FB84 RID: 64388
			public float ScrollSpeed;

			// Token: 0x0400FB85 RID: 64389
			public bool Lighting;

			// Token: 0x0400FB86 RID: 64390
			public int Steps;

			// Token: 0x0400FB87 RID: 64391
			public float Thickness;

			// Token: 0x0400FB88 RID: 64392
			public float AmbientProbeDimmer;

			// Token: 0x0400FB89 RID: 64393
			public bool CastShadows;

			// Token: 0x0400FB8A RID: 64394
			public float ScrollFactor;
		}
	}
}
