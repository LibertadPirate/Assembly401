using System;

// Token: 0x02000D1E RID: 3358
public interface IMeasureStatistics
{
	// Token: 0x17000EBB RID: 3771
	// (get) Token: 0x06006881 RID: 26753
	byte[] Buffer { get; }

	// Token: 0x17000EBC RID: 3772
	// (get) Token: 0x06006882 RID: 26754
	bool IsOverflow { get; }

	// Token: 0x17000EBD RID: 3773
	// (get) Token: 0x06006883 RID: 26755
	int BitsWritten { get; }

	// Token: 0x17000EBE RID: 3774
	// (get) Token: 0x06006884 RID: 26756
	int BitsCount { get; }

	// Token: 0x17000EBF RID: 3775
	// (get) Token: 0x06006885 RID: 26757
	int BytesWritten { get; }

	// Token: 0x17000EC0 RID: 3776
	// (get) Token: 0x06006886 RID: 26758
	int TotalBytes { get; }

	// Token: 0x06006887 RID: 26759
	void WriteBits(uint value, int bits);

	// Token: 0x06006888 RID: 26760
	void WriteBytes(byte[] bytes, int startIndex, int length);

	// Token: 0x06006889 RID: 26761
	void WriteBytes(byte[] bytes);

	// Token: 0x0600688A RID: 26762
	void FlushBits();

	// Token: 0x0600688B RID: 26763
	void WriteByteAlign();

	// Token: 0x0600688C RID: 26764
	void Reset();
}
