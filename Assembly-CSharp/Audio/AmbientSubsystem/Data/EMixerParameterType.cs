using System;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B6B RID: 2923
	[Serializable]
	public enum EMixerParameterType
	{
		// Token: 0x0400516F RID: 20847
		None,
		// Token: 0x04005170 RID: 20848
		Volume,
		// Token: 0x04005171 RID: 20849
		LowPassFreq,
		// Token: 0x04005172 RID: 20850
		HighPassFreq,
		// Token: 0x04005173 RID: 20851
		ReverbSend,
		// Token: 0x04005174 RID: 20852
		DelaySend
	}
}
