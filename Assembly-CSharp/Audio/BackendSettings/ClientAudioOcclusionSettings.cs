using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Audio.BackendSettings
{
	// Token: 0x02000B0B RID: 2827
	[Serializable]
	public class ClientAudioOcclusionSettings
	{
		// Token: 0x060059E2 RID: 23010 RVA: 0x003EDD84 File Offset: 0x003EBF84
		public bool TryGetSettingsForGroup(BetterAudio.AudioSourceGroupType groupType, out string jsonSettings)
		{
			jsonSettings = string.Empty;
			if (this.AudioGroupOcclusionSettingsMap.Count == 0 || this.AudioGroupOcclusionSettingsMap.Count != this.audioGroupOcclusionSettings.Length)
			{
				this.AudioGroupOcclusionSettingsMap.Clear();
				foreach (AudioGroupOcclusionBackendSettings audioGroupOcclusionBackendSettings in this.audioGroupOcclusionSettings)
				{
					this.AudioGroupOcclusionSettingsMap[audioGroupOcclusionBackendSettings.groupType] = audioGroupOcclusionBackendSettings;
				}
			}
			AudioGroupOcclusionBackendSettings audioGroupOcclusionBackendSettings2;
			if (!this.AudioGroupOcclusionSettingsMap.TryGetValue(groupType, out audioGroupOcclusionBackendSettings2))
			{
				return false;
			}
			JToken occlusionSettings = audioGroupOcclusionBackendSettings2.occlusionSettings;
			jsonSettings = ((occlusionSettings != null) ? occlusionSettings.ToString(Formatting.None, Array.Empty<JsonConverter>()) : null);
			return !string.IsNullOrEmpty(jsonSettings);
		}

		// Token: 0x04004FBA RID: 20410
		public LocationOcclusionBackendSettings locationOcclusionSettings = new LocationOcclusionBackendSettings();

		// Token: 0x04004FBB RID: 20411
		public AudioGroupOcclusionBackendSettings[] audioGroupOcclusionSettings = Array.Empty<AudioGroupOcclusionBackendSettings>();

		// Token: 0x04004FBC RID: 20412
		[NonSerialized]
		public Dictionary<BetterAudio.AudioSourceGroupType, AudioGroupOcclusionBackendSettings> AudioGroupOcclusionSettingsMap = new Dictionary<BetterAudio.AudioSourceGroupType, AudioGroupOcclusionBackendSettings>();
	}
}
