using System;
using System.Buffers;

// Token: 0x0200187B RID: 6267
public abstract class GClass3068
{
	// Token: 0x0600C44A RID: 50250 RVA: 0x001F9826 File Offset: 0x001F7A26
	public static ArraySegment<byte> Get(int bufferCount)
	{
		return new ArraySegment<byte>(ArrayPool<byte>.Shared.Rent(bufferCount), 0, 0);
	}

	// Token: 0x0600C44B RID: 50251 RVA: 0x001F983A File Offset: 0x001F7A3A
	public static ArraySegment<byte> Get(byte[] buffer)
	{
		return GClass3068.Get(buffer, 0, buffer.Length);
	}

	// Token: 0x0600C44C RID: 50252 RVA: 0x001F9846 File Offset: 0x001F7A46
	public static ArraySegment<byte> Get(ArraySegment<byte> buffer)
	{
		return GClass3068.Get(buffer.Array, buffer.Offset, buffer.Count);
	}

	// Token: 0x0600C44D RID: 50253 RVA: 0x005493BC File Offset: 0x005475BC
	public static ArraySegment<byte> Get(byte[] buffer, int bufferOffset, int bufferCount)
	{
		byte[] array = ArrayPool<byte>.Shared.Rent(bufferCount);
		Array.Copy(buffer, bufferOffset, array, 0, bufferCount);
		return new ArraySegment<byte>(array, 0, bufferCount);
	}

	// Token: 0x0600C44E RID: 50254 RVA: 0x001F9862 File Offset: 0x001F7A62
	public static void Return(ArraySegment<byte> buffer)
	{
		ArrayPool<byte>.Shared.Return(buffer.Array, false);
	}
}
