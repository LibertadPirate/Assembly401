using System;
using Audio.SpatialSystem.Data;

namespace Audio.BackendSettings
{
	// Token: 0x02000B0C RID: 2828
	[Serializable]
	public class LocationOcclusionBackendSettings
	{
		// Token: 0x04004FBD RID: 20413
		public CommonOcclusionSettings commonSettings = new CommonOcclusionSettings();

		// Token: 0x04004FBE RID: 20414
		public PropagationSettings propagationSettings = new PropagationSettings();

		// Token: 0x04004FBF RID: 20415
		public ReflectionSettings reflectionSettings = new ReflectionSettings();

		// Token: 0x04004FC0 RID: 20416
		public DiffractionSettings diffractionSettings = new DiffractionSettings();

		// Token: 0x04004FC1 RID: 20417
		public TransmissionSettings transmissionSettings = new TransmissionSettings();
	}
}
