using System;
using System.Runtime.CompilerServices;

// Token: 0x02000C9C RID: 3228
public abstract class PacketToEFTReaderAbstractClass
{
	// Token: 0x0600641A RID: 25626 RVA: 0x001BA948 File Offset: 0x001B8B48
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GClass1283 Get(byte[] bytes)
	{
		GClass1283 gclass = PacketToEFTReaderAbstractClass.Gclass1296_0.Get();
		gclass.SetBuffer(bytes);
		return gclass;
	}

	// Token: 0x0600641B RID: 25627 RVA: 0x001BA960 File Offset: 0x001B8B60
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GClass1283 Get(ArraySegment<byte> segment)
	{
		GClass1283 gclass = PacketToEFTReaderAbstractClass.Gclass1296_0.Get();
		gclass.SetBuffer(segment);
		return gclass;
	}

	// Token: 0x0600641C RID: 25628 RVA: 0x001BA973 File Offset: 0x001B8B73
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Return(GClass1283 reader)
	{
		PacketToEFTReaderAbstractClass.Gclass1296_0.Return(reader);
	}

	// Token: 0x04005906 RID: 22790
	[NonSerialized]
	public static GClass1296<GClass1283> Gclass1296_0 = new GClass1296<GClass1283>(new Func<GClass1283>(PacketToEFTReaderAbstractClass.Class903.class903_0.method_0), 1000);

	// Token: 0x0200275D RID: 10077
	[CompilerGenerated]
	[Serializable]
	public class Class903
	{
		// Token: 0x06011C28 RID: 72744 RVA: 0x00238D21 File Offset: 0x00236F21
		public GClass1283 method_0()
		{
			return new GClass1283(new byte[0]);
		}

		// Token: 0x0400E479 RID: 58489
		public static readonly PacketToEFTReaderAbstractClass.Class903 class903_0 = new PacketToEFTReaderAbstractClass.Class903();
	}
}
