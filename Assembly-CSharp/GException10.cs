using System;
using System.Runtime.CompilerServices;

// Token: 0x02000D14 RID: 3348
public class GException10 : Exception
{
	// Token: 0x17000EAA RID: 3754
	// (get) Token: 0x06006827 RID: 26663 RVA: 0x001BD9A3 File Offset: 0x001BBBA3
	// (set) Token: 0x06006828 RID: 26664 RVA: 0x001BD9AB File Offset: 0x001BBBAB
	public int Size { get; set; }

	// Token: 0x17000EAB RID: 3755
	// (get) Token: 0x06006829 RID: 26665 RVA: 0x001BD9B4 File Offset: 0x001BBBB4
	// (set) Token: 0x0600682A RID: 26666 RVA: 0x001BD9BC File Offset: 0x001BBBBC
	public uint MaxSize { get; set; }

	// Token: 0x17000EAC RID: 3756
	// (get) Token: 0x0600682B RID: 26667 RVA: 0x001BD9C5 File Offset: 0x001BBBC5
	// (set) Token: 0x0600682C RID: 26668 RVA: 0x001BD9CD File Offset: 0x001BBBCD
	public byte[] Bytes { get; set; }

	// Token: 0x17000EAD RID: 3757
	// (get) Token: 0x0600682D RID: 26669 RVA: 0x001BD9D6 File Offset: 0x001BBBD6
	// (set) Token: 0x0600682E RID: 26670 RVA: 0x001BD9DE File Offset: 0x001BBBDE
	public int BitsRead { get; set; }

	// Token: 0x17000EAE RID: 3758
	// (get) Token: 0x0600682F RID: 26671 RVA: 0x001BD9E7 File Offset: 0x001BBBE7
	// (set) Token: 0x06006830 RID: 26672 RVA: 0x001BD9EF File Offset: 0x001BBBEF
	public int BytesRead { get; set; }

	// Token: 0x06006831 RID: 26673 RVA: 0x001BD9F8 File Offset: 0x001BBBF8
	public GException10(int size, uint maxSize)
	{
		this.Size = size;
		this.MaxSize = maxSize;
	}

	// Token: 0x06006832 RID: 26674 RVA: 0x001BDA0E File Offset: 0x001BBC0E
	public GException10(int size, uint maxSize, GInterface127 bitReader)
	{
		this.Size = size;
		this.MaxSize = maxSize;
		this.Bytes = bitReader.Buffer;
		this.BitsRead = bitReader.BitsRead;
		this.BytesRead = bitReader.BytesRead;
	}

	// Token: 0x04005B93 RID: 23443
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005B94 RID: 23444
	[CompilerGenerated]
	[NonSerialized]
	public uint Uint_0;

	// Token: 0x04005B95 RID: 23445
	[CompilerGenerated]
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x04005B96 RID: 23446
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04005B97 RID: 23447
	[CompilerGenerated]
	[NonSerialized]
	public int Int_2;
}
