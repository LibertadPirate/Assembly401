using System;
using Newtonsoft.Json;

namespace EFT.Vehicle
{
	// Token: 0x02001B5E RID: 7006
	[Serializable]
	public struct BTRMapPath
	{
		// Token: 0x0400A450 RID: 42064
		public string mapID;

		// Token: 0x0400A451 RID: 42065
		[JsonProperty("pathsConfigurations")]
		public PathConfig[] pathsConfigurations;

		// Token: 0x0400A452 RID: 42066
		public float DiameterWheel;

		// Token: 0x0400A453 RID: 42067
		public float HeightWheel;

		// Token: 0x0400A454 RID: 42068
		public float HeightWheelMaxPosLimit;

		// Token: 0x0400A455 RID: 42069
		public float HeightWheelMinPosLimit;

		// Token: 0x0400A456 RID: 42070
		public float SnapToSurfaceWheelsSpeed;

		// Token: 0x0400A457 RID: 42071
		public float CheckSurfaceForWheelsTimer;

		// Token: 0x0400A458 RID: 42072
		public float HeightWheelOffset;

		// Token: 0x0400A459 RID: 42073
		public string BtrSkin;

		// Token: 0x0400A45A RID: 42074
		public float SuspensionRestLength;

		// Token: 0x0400A45B RID: 42075
		public float SuspensionTravel;

		// Token: 0x0400A45C RID: 42076
		public float SuspensionSpringStiffness;

		// Token: 0x0400A45D RID: 42077
		public float SuspensionDamperStiffness;

		// Token: 0x0400A45E RID: 42078
		public float SuspensionWheelRadius;
	}
}
