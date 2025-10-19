using System;
using Audio.BackendSettings;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AE8 RID: 2792
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/OcclusionSettings/AudioOcclusionSettings", fileName = "AudioOcclusionSettings")]
	public class AudioOcclusionSettings : ScriptableObject
	{
		// Token: 0x06005955 RID: 22869 RVA: 0x003EC6D0 File Offset: 0x003EA8D0
		public void Apply(LocationOcclusionBackendSettings backendSettings)
		{
			this.commonSettings.Apply(backendSettings.commonSettings);
			this.propagationSettings.Apply(backendSettings.propagationSettings);
			this.reflectionSettings.Apply(backendSettings.reflectionSettings);
			this.diffractionSettings.Apply(backendSettings.diffractionSettings);
			this.transmissionSettings.Apply(backendSettings.transmissionSettings);
		}

		// Token: 0x04004EF5 RID: 20213
		[Tooltip("Settings for all system components")]
		public CommonOcclusionSettings commonSettings = new CommonOcclusionSettings();

		// Token: 0x04004EF6 RID: 20214
		[Tooltip("Settings for propagation-based occlusion calculation")]
		public PropagationSettings propagationSettings = new PropagationSettings();

		// Token: 0x04004EF7 RID: 20215
		[Tooltip("Settings for reflection-based occlusion sampling")]
		public ReflectionSettings reflectionSettings = new ReflectionSettings();

		// Token: 0x04004EF8 RID: 20216
		[Tooltip("Settings for diffraction-based occlusion sampling")]
		public DiffractionSettings diffractionSettings = new DiffractionSettings();

		// Token: 0x04004EF9 RID: 20217
		[Tooltip("Settings for transmission-based occlusion sampling")]
		public TransmissionSettings transmissionSettings = new TransmissionSettings();
	}
}
