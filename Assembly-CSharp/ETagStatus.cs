using System;

// Token: 0x02000644 RID: 1604
[Flags]
public enum ETagStatus
{
	// Token: 0x04002ABF RID: 10943
	Unaware = 1,
	// Token: 0x04002AC0 RID: 10944
	Aware = 2,
	// Token: 0x04002AC1 RID: 10945
	Combat = 4,
	// Token: 0x04002AC2 RID: 10946
	Solo = 8,
	// Token: 0x04002AC3 RID: 10947
	Coop = 16,
	// Token: 0x04002AC4 RID: 10948
	Bear = 32,
	// Token: 0x04002AC5 RID: 10949
	Usec = 64,
	// Token: 0x04002AC6 RID: 10950
	Scav = 128,
	// Token: 0x04002AC7 RID: 10951
	TargetSolo = 256,
	// Token: 0x04002AC8 RID: 10952
	TargetMultiple = 512,
	// Token: 0x04002AC9 RID: 10953
	Healthy = 1024,
	// Token: 0x04002ACA RID: 10954
	Injured = 2048,
	// Token: 0x04002ACB RID: 10955
	BadlyInjured = 4096,
	// Token: 0x04002ACC RID: 10956
	Dying = 8192,
	// Token: 0x04002ACD RID: 10957
	Birdeye = 16384,
	// Token: 0x04002ACE RID: 10958
	Knight = 32768,
	// Token: 0x04002ACF RID: 10959
	BigPipe = 65536
}
