using System;
using Newtonsoft.Json.Linq;

namespace Audio.BackendSettings
{
	// Token: 0x02000B0D RID: 2829
	[Serializable]
	public class AudioGroupOcclusionBackendSettings
	{
		// Token: 0x04004FC2 RID: 20418
		public BetterAudio.AudioSourceGroupType groupType = BetterAudio.AudioSourceGroupType.Environment;

		// Token: 0x04004FC3 RID: 20419
		public JToken occlusionSettings;
	}
}
