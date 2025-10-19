using System;
using ComponentAce.Compression.Libs.zlib;

// Token: 0x02000C0C RID: 3084
public abstract class Class850
{
	// Token: 0x06005F6B RID: 24427 RVA: 0x003FD140 File Offset: 0x003FB340
	public static byte[] EditorCompressWithAlloc(byte[] inputData)
	{
		byte[] array = new byte[inputData.Length * 2];
		int avail_in = inputData.Length;
		ZStream zstream = new ZStream();
		zstream.deflateInit(9);
		zstream.next_in = inputData;
		zstream.next_in_index = 0;
		zstream.avail_in = avail_in;
		zstream.next_out_index = 0;
		zstream.avail_out = array.Length;
		zstream.next_out = array;
		zstream.deflate(4);
		int next_out_index = zstream.next_out_index;
		zstream.deflateReset();
		zstream.free();
		return array.AsSpan(0, next_out_index).ToArray();
	}
}
