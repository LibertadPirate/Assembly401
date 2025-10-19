using System;
using System.Net;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E15 RID: 3605
public class Class942
{
	// Token: 0x06006FAC RID: 28588 RVA: 0x001C2806 File Offset: 0x001C0A06
	public Class942(long connectionTime, byte connectionNumber, byte[] targetAddress, GClass1482 data)
	{
		this.ConnectionTime = connectionTime;
		this.ConnectionNumber = connectionNumber;
		this.TargetAddress = targetAddress;
		this.Data = data;
	}

	// Token: 0x06006FAD RID: 28589 RVA: 0x001C282B File Offset: 0x001C0A2B
	public static int GetProtocolId(Class941 packet)
	{
		return BitConverter.ToInt32(packet.RawData, 1);
	}

	// Token: 0x06006FAE RID: 28590 RVA: 0x004471B8 File Offset: 0x004453B8
	public static Class942 FromData(Class941 packet)
	{
		if (packet.ConnectionNumber >= 4)
		{
			return null;
		}
		long connectionTime = BitConverter.ToInt64(packet.RawData, 5);
		int num = (int)packet.RawData[13];
		if (num != 16 && num != 28)
		{
			return null;
		}
		byte[] array = new byte[num];
		Buffer.BlockCopy(packet.RawData, 14, array, 0, num);
		GClass1482 gclass = new GClass1482(null, 0, 0);
		if (packet.Size > 14 + num)
		{
			gclass.SetSource(packet.RawData, 14 + num, packet.Size);
		}
		return new Class942(connectionTime, packet.ConnectionNumber, array, gclass);
	}

	// Token: 0x06006FAF RID: 28591 RVA: 0x00447244 File Offset: 0x00445444
	public static Class941 Make(GClass1484 connectData, SocketAddress addressBytes, long connectId)
	{
		Class941 @class = new Class941(PacketProperty.ConnectRequest, connectData.Length + addressBytes.Size);
		GClass1481.GetBytes(@class.RawData, 1, 11);
		GClass1481.GetBytes(@class.RawData, 5, connectId);
		@class.RawData[13] = (byte)addressBytes.Size;
		for (int i = 0; i < addressBytes.Size; i++)
		{
			@class.RawData[14 + i] = addressBytes[i];
		}
		Buffer.BlockCopy(connectData.Data, 0, @class.RawData, 14 + addressBytes.Size, connectData.Length);
		return @class;
	}

	// Token: 0x04006181 RID: 24961
	public const int HeaderSize = 14;

	// Token: 0x04006182 RID: 24962
	public readonly long ConnectionTime;

	// Token: 0x04006183 RID: 24963
	public readonly byte ConnectionNumber;

	// Token: 0x04006184 RID: 24964
	public readonly byte[] TargetAddress;

	// Token: 0x04006185 RID: 24965
	public readonly GClass1482 Data;
}
