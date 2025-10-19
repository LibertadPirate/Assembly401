using System;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E16 RID: 3606
public class Class943
{
	// Token: 0x06006FB0 RID: 28592 RVA: 0x001C2839 File Offset: 0x001C0A39
	public Class943(long connectionId, byte connectionNumber, bool isReusedPeer)
	{
		this.ConnectionId = connectionId;
		this.ConnectionNumber = connectionNumber;
		this.IsReusedPeer = isReusedPeer;
	}

	// Token: 0x06006FB1 RID: 28593 RVA: 0x004472D8 File Offset: 0x004454D8
	public static Class943 FromData(Class941 packet)
	{
		if (packet.Size > 11)
		{
			return null;
		}
		long connectionId = BitConverter.ToInt64(packet.RawData, 1);
		byte b = packet.RawData[9];
		if (b >= 4)
		{
			return null;
		}
		byte b2 = packet.RawData[10];
		if (b2 > 1)
		{
			return null;
		}
		return new Class943(connectionId, b, b2 == 1);
	}

	// Token: 0x06006FB2 RID: 28594 RVA: 0x001C2856 File Offset: 0x001C0A56
	public static Class941 Make(long connectId, byte connectNum, bool reusedPeer)
	{
		Class941 @class = new Class941(PacketProperty.ConnectAccept, 0);
		GClass1481.GetBytes(@class.RawData, 1, connectId);
		@class.RawData[9] = connectNum;
		@class.RawData[10] = (reusedPeer ? 1 : 0);
		return @class;
	}

	// Token: 0x04006186 RID: 24966
	public const int Size = 11;

	// Token: 0x04006187 RID: 24967
	public readonly long ConnectionId;

	// Token: 0x04006188 RID: 24968
	public readonly byte ConnectionNumber;

	// Token: 0x04006189 RID: 24969
	public readonly bool IsReusedPeer;
}
