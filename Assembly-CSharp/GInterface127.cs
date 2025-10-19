using System;

// Token: 0x02000D19 RID: 3353
public interface GInterface127
{
	// Token: 0x17000EAF RID: 3759
	// (get) Token: 0x0600683C RID: 26684
	byte[] Buffer { get; }

	// Token: 0x17000EB0 RID: 3760
	// (get) Token: 0x0600683D RID: 26685
	bool IsOverflow { get; }

	// Token: 0x17000EB1 RID: 3761
	// (get) Token: 0x0600683E RID: 26686
	int BitsRead { get; }

	// Token: 0x17000EB2 RID: 3762
	// (get) Token: 0x0600683F RID: 26687
	int BitsCount { get; }

	// Token: 0x17000EB3 RID: 3763
	// (get) Token: 0x06006840 RID: 26688
	int BytesRead { get; }

	// Token: 0x06006841 RID: 26689
	uint ReadBits(int bits);

	// Token: 0x06006842 RID: 26690
	void ReadBytes(byte[] destination, int destinationStartIndex, int bytesCount);

	// Token: 0x06006843 RID: 26691
	int GetAlignBits();

	// Token: 0x06006844 RID: 26692
	void ReadAlign();

	// Token: 0x06006845 RID: 26693
	void Reset();
}
