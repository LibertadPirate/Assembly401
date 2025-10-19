using System;

// Token: 0x0200064E RID: 1614
[Flags]
public enum EMemberCategory
{
	// Token: 0x04002B06 RID: 11014
	Default = 0,
	// Token: 0x04002B07 RID: 11015
	Developer = 1,
	// Token: 0x04002B08 RID: 11016
	UniqueId = 2,
	// Token: 0x04002B09 RID: 11017
	Trader = 4,
	// Token: 0x04002B0A RID: 11018
	Group = 8,
	// Token: 0x04002B0B RID: 11019
	System = 16,
	// Token: 0x04002B0C RID: 11020
	ChatModerator = 32,
	// Token: 0x04002B0D RID: 11021
	ChatModeratorWithPermanentBan = 64,
	// Token: 0x04002B0E RID: 11022
	UnitTest = 128,
	// Token: 0x04002B0F RID: 11023
	Sherpa = 256,
	// Token: 0x04002B10 RID: 11024
	Emissary = 512,
	// Token: 0x04002B11 RID: 11025
	Unheard = 1024
}
