using System;

namespace EFT.UI
{
	// Token: 0x02001F5B RID: 8027
	[Flags]
	public enum EValidationType
	{
		// Token: 0x0400BD83 RID: 48515
		Numbers = 1,
		// Token: 0x0400BD84 RID: 48516
		Latin = 2,
		// Token: 0x0400BD85 RID: 48517
		AnyWordChars = 4,
		// Token: 0x0400BD86 RID: 48518
		Space = 8,
		// Token: 0x0400BD87 RID: 48519
		Hyphen = 16,
		// Token: 0x0400BD88 RID: 48520
		Underscore = 32,
		// Token: 0x0400BD89 RID: 48521
		Period = 64,
		// Token: 0x0400BD8A RID: 48522
		Comma = 128,
		// Token: 0x0400BD8B RID: 48523
		Slash = 256,
		// Token: 0x0400BD8C RID: 48524
		Brackets = 512,
		// Token: 0x0400BD8D RID: 48525
		Exclamation = 1024,
		// Token: 0x0400BD8E RID: 48526
		Question = 2048,
		// Token: 0x0400BD8F RID: 48527
		Quotes = 4096,
		// Token: 0x0400BD90 RID: 48528
		At = 8192,
		// Token: 0x0400BD91 RID: 48529
		Colons = 16384,
		// Token: 0x0400BD92 RID: 48530
		Math = 33552,
		// Token: 0x0400BD93 RID: 48531
		Separator = 65536,
		// Token: 0x0400BD94 RID: 48532
		And = 131072,
		// Token: 0x0400BD95 RID: 48533
		Dollar = 262144,
		// Token: 0x0400BD96 RID: 48534
		NumSign = 524288,
		// Token: 0x0400BD97 RID: 48535
		NewLine = 1048576,
		// Token: 0x0400BD98 RID: 48536
		NotStartWithSpace = 2097152,
		// Token: 0x0400BD99 RID: 48537
		NotEndWithSpace = 4194304,
		// Token: 0x0400BD9A RID: 48538
		Everything = -1,
		// Token: 0x0400BD9B RID: 48539
		NickName = 51,
		// Token: 0x0400BD9C RID: 48540
		BuildName = 6291515,
		// Token: 0x0400BD9D RID: 48541
		Punctuation = 23744,
		// Token: 0x0400BD9E RID: 48542
		AllSymbols = 1048568,
		// Token: 0x0400BD9F RID: 48543
		Notes = 2097151,
		// Token: 0x0400BDA0 RID: 48544
		SearchField = 1048573
	}
}
