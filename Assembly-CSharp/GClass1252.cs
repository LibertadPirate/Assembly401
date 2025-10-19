using System;

// Token: 0x02000C1E RID: 3102
public class GClass1252
{
	// Token: 0x17000DD3 RID: 3539
	// (get) Token: 0x06005FB5 RID: 24501 RVA: 0x001B7F0B File Offset: 0x001B610B
	public long Size
	{
		get
		{
			return (long)(2 + ((this.numIndices > 0) ? this.compressedIndexArray.Length : 0));
		}
	}

	// Token: 0x04005454 RID: 21588
	public ushort numIndices;

	// Token: 0x04005455 RID: 21589
	public byte[] compressedIndexArray;
}
