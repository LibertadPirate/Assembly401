using System;
using System.Threading;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E17 RID: 3607
public class Class944
{
	// Token: 0x06006FB3 RID: 28595 RVA: 0x0044732C File Offset: 0x0044552C
	public Class941 GetWithData(PacketProperty property, byte[] data, int start, int length)
	{
		int headerSize = Class941.GetHeaderSize(property);
		Class941 packet = this.GetPacket(length + headerSize);
		packet.Property = property;
		Buffer.BlockCopy(data, start, packet.RawData, headerSize, length);
		return packet;
	}

	// Token: 0x06006FB4 RID: 28596 RVA: 0x001C2887 File Offset: 0x001C0A87
	public Class941 GetWithProperty(PacketProperty property, int size)
	{
		Class941 packet = this.GetPacket(size + Class941.GetHeaderSize(property));
		packet.Property = property;
		return packet;
	}

	// Token: 0x06006FB5 RID: 28597 RVA: 0x001C289E File Offset: 0x001C0A9E
	public Class941 GetWithProperty(PacketProperty property)
	{
		Class941 packet = this.GetPacket(Class941.GetHeaderSize(property));
		packet.Property = property;
		return packet;
	}

	// Token: 0x06006FB6 RID: 28598 RVA: 0x00447364 File Offset: 0x00445564
	public Class941 GetPacket(int size)
	{
		if (size > GClass1474.Int_3)
		{
			return new Class941(size);
		}
		object object_ = this.Object_0;
		Class941 class941_;
		lock (object_)
		{
			class941_ = this.Class941_0;
			if (class941_ == null)
			{
				return new Class941(size);
			}
			this.Class941_0 = this.Class941_0.Next;
		}
		Interlocked.Decrement(ref this.Int_0);
		class941_.Size = size;
		if (class941_.RawData.Length < size)
		{
			class941_.RawData = new byte[size];
		}
		return class941_;
	}

	// Token: 0x06006FB7 RID: 28599 RVA: 0x00447400 File Offset: 0x00445600
	public void Recycle(Class941 packet)
	{
		if (packet.RawData.Length <= GClass1474.Int_3 && this.Int_0 < 1000)
		{
			Interlocked.Increment(ref this.Int_0);
			packet.RawData[0] = 0;
			object object_ = this.Object_0;
			lock (object_)
			{
				packet.Next = this.Class941_0;
				this.Class941_0 = packet;
			}
			return;
		}
	}

	// Token: 0x0400618A RID: 24970
	[NonSerialized]
	public Class941 Class941_0;

	// Token: 0x0400618B RID: 24971
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400618C RID: 24972
	[NonSerialized]
	public object Object_0 = new object();
}
