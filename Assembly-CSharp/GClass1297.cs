using System;
using System.Runtime.CompilerServices;

// Token: 0x02000CAE RID: 3246
public abstract class GClass1297
{
	// Token: 0x060064C0 RID: 25792 RVA: 0x001BB2FF File Offset: 0x001B94FF
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Compress(EFTWriterClass writer, long last, long current)
	{
		GClass1295.CompressVarInt(writer, current - last);
	}

	// Token: 0x060064C1 RID: 25793 RVA: 0x001BB30A File Offset: 0x001B950A
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static long Decompress(EFTReaderClass reader, long last)
	{
		return last + GClass1295.DecompressVarInt(reader);
	}

	// Token: 0x060064C2 RID: 25794 RVA: 0x001BB314 File Offset: 0x001B9514
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Compress(EFTWriterClass writer, GStruct126 last, GStruct126 current)
	{
		GClass1297.Compress(writer, last.x, current.x);
		GClass1297.Compress(writer, last.y, current.y);
		GClass1297.Compress(writer, last.z, current.z);
	}

	// Token: 0x060064C3 RID: 25795 RVA: 0x0041FCF4 File Offset: 0x0041DEF4
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GStruct126 Decompress(EFTReaderClass reader, GStruct126 last)
	{
		long x = GClass1297.Decompress(reader, last.x);
		long y = GClass1297.Decompress(reader, last.y);
		long z = GClass1297.Decompress(reader, last.z);
		return new GStruct126(x, y, z);
	}
}
