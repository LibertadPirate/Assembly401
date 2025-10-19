using System;

namespace Audio
{
	// Token: 0x02000A3D RID: 2621
	[Flags]
	public enum EAudioLogLevel
	{
		// Token: 0x04004AC7 RID: 19143
		None = 0,
		// Token: 0x04004AC8 RID: 19144
		Error = 1,
		// Token: 0x04004AC9 RID: 19145
		Warn = 2,
		// Token: 0x04004ACA RID: 19146
		Info = 4,
		// Token: 0x04004ACB RID: 19147
		Debug = 8,
		// Token: 0x04004ACC RID: 19148
		Trace = 16,
		// Token: 0x04004ACD RID: 19149
		Minimum = 3,
		// Token: 0x04004ACE RID: 19150
		Normal = 7,
		// Token: 0x04004ACF RID: 19151
		Maximum = 31
	}
}
