using System;
using System.Buffers;
using EFT.Network;

// Token: 0x02001898 RID: 6296
public abstract class GClass3090
{
	// Token: 0x0600C528 RID: 50472 RVA: 0x001FA2B6 File Offset: 0x001F84B6
	public static GClass3089 Create()
	{
		return new GClass3089();
	}

	// Token: 0x0600C529 RID: 50473 RVA: 0x001FA2BD File Offset: 0x001F84BD
	public static GClass3089 Get(NetworkChannel channel, NetworkSystemMessageType type, ArraySegment<byte> buffer)
	{
		return GClass3090.Get(channel, type, buffer.Array, buffer.Offset, buffer.Count);
	}

	// Token: 0x0600C52A RID: 50474 RVA: 0x001FA2DB File Offset: 0x001F84DB
	public static GClass3089 Get(NetworkChannel channel, NetworkSystemMessageType type, byte[] buffer)
	{
		return GClass3090.Get(channel, type, buffer, 0, buffer.Length);
	}

	// Token: 0x0600C52B RID: 50475 RVA: 0x0054BB7C File Offset: 0x00549D7C
	public static GClass3089 Get(NetworkChannel channel, NetworkSystemMessageType type, byte[] buffer, int offset, int count)
	{
		GClass3089 gclass = GClass3090.Gclass1296_0.Get();
		byte[] array = GClass3090.ArrayPool_0.Rent(count);
		Array.Copy(buffer, offset, array, 0, count);
		gclass.Channel = channel;
		gclass.Type = type;
		gclass.Buffer = new ArraySegment<byte>(array, 0, count);
		return gclass;
	}

	// Token: 0x0600C52C RID: 50476 RVA: 0x001FA2E9 File Offset: 0x001F84E9
	public static void Return(GClass3089 messageSegment)
	{
		GClass3090.ArrayPool_0.Return(messageSegment.Buffer.Array, false);
		GClass3090.Gclass1296_0.Return(messageSegment);
	}

	// Token: 0x04009B6D RID: 39789
	[NonSerialized]
	public static GClass1296<GClass3089> Gclass1296_0 = new GClass1296<GClass3089>(new Func<GClass3089>(GClass3090.Create), 1024);

	// Token: 0x04009B6E RID: 39790
	[NonSerialized]
	public static ArrayPool<byte> ArrayPool_0 = ArrayPool<byte>.Shared;
}
