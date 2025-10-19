using System;

// Token: 0x02000E09 RID: 3593
public abstract class GClass1474
{
	// Token: 0x04006110 RID: 24848
	public const int DefaultWindowSize = 64;

	// Token: 0x04006111 RID: 24849
	public const int SocketBufferSize = 1048576;

	// Token: 0x04006112 RID: 24850
	public const int SocketTTL = 255;

	// Token: 0x04006113 RID: 24851
	public const int HeaderSize = 1;

	// Token: 0x04006114 RID: 24852
	public const int ChanneledHeaderSize = 4;

	// Token: 0x04006115 RID: 24853
	public const int FragmentHeaderSize = 6;

	// Token: 0x04006116 RID: 24854
	public const int FragmentedHeaderTotalSize = 10;

	// Token: 0x04006117 RID: 24855
	public const ushort MaxSequence = 32768;

	// Token: 0x04006118 RID: 24856
	public const ushort HalfMaxSequence = 16384;

	// Token: 0x04006119 RID: 24857
	[NonSerialized]
	public const int Int_0 = 11;

	// Token: 0x0400611A RID: 24858
	[NonSerialized]
	public const int Int_1 = 68;

	// Token: 0x0400611B RID: 24859
	[NonSerialized]
	public static int[] Int_2 = new int[]
	{
		508,
		1024,
		1164,
		1392,
		1404,
		1424,
		1432
	};

	// Token: 0x0400611C RID: 24860
	[NonSerialized]
	public static int Int_3 = GClass1474.Int_2[GClass1474.Int_2.Length - 1];

	// Token: 0x0400611D RID: 24861
	public const byte MaxConnectionNumber = 4;

	// Token: 0x0400611E RID: 24862
	public const int PacketPoolSize = 1000;
}
