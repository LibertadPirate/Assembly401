using System;

namespace RootMotion
{
	// Token: 0x02000D9D RID: 3485
	[Serializable]
	public enum InterpolationMode
	{
		// Token: 0x04005DEF RID: 24047
		None,
		// Token: 0x04005DF0 RID: 24048
		InOutCubic,
		// Token: 0x04005DF1 RID: 24049
		InOutQuintic,
		// Token: 0x04005DF2 RID: 24050
		InOutSine,
		// Token: 0x04005DF3 RID: 24051
		InQuintic,
		// Token: 0x04005DF4 RID: 24052
		InQuartic,
		// Token: 0x04005DF5 RID: 24053
		InCubic,
		// Token: 0x04005DF6 RID: 24054
		InQuadratic,
		// Token: 0x04005DF7 RID: 24055
		InElastic,
		// Token: 0x04005DF8 RID: 24056
		InElasticSmall,
		// Token: 0x04005DF9 RID: 24057
		InElasticBig,
		// Token: 0x04005DFA RID: 24058
		InSine,
		// Token: 0x04005DFB RID: 24059
		InBack,
		// Token: 0x04005DFC RID: 24060
		OutQuintic,
		// Token: 0x04005DFD RID: 24061
		OutQuartic,
		// Token: 0x04005DFE RID: 24062
		OutCubic,
		// Token: 0x04005DFF RID: 24063
		OutInCubic,
		// Token: 0x04005E00 RID: 24064
		OutInQuartic,
		// Token: 0x04005E01 RID: 24065
		OutElastic,
		// Token: 0x04005E02 RID: 24066
		OutElasticSmall,
		// Token: 0x04005E03 RID: 24067
		OutElasticBig,
		// Token: 0x04005E04 RID: 24068
		OutSine,
		// Token: 0x04005E05 RID: 24069
		OutBack,
		// Token: 0x04005E06 RID: 24070
		OutBackCubic,
		// Token: 0x04005E07 RID: 24071
		OutBackQuartic,
		// Token: 0x04005E08 RID: 24072
		BackInCubic,
		// Token: 0x04005E09 RID: 24073
		BackInQuartic
	}
}
