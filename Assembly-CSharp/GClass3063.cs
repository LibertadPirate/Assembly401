using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using EFT.Network;

// Token: 0x02001878 RID: 6264
public abstract class GClass3063
{
	// Token: 0x17001F4E RID: 8014
	// (get) Token: 0x0600C42A RID: 50218 RVA: 0x001F964D File Offset: 0x001F784D
	// (set) Token: 0x0600C42B RID: 50219 RVA: 0x001F9655 File Offset: 0x001F7855
	public bool Active { get; set; }

	// Token: 0x0600C42C RID: 50220 RVA: 0x001F965E File Offset: 0x001F785E
	public void AddMessageListener(short messageType, Action<GStruct416> handler)
	{
		this.Gclass3073_0.Register(messageType, handler);
	}

	// Token: 0x0600C42D RID: 50221 RVA: 0x001F966D File Offset: 0x001F786D
	public void RemoveMessageListener(short messageType, Action<GStruct416> handler)
	{
		this.Gclass3073_0.Unregister(messageType, handler);
	}

	// Token: 0x0600C42E RID: 50222 RVA: 0x001F967C File Offset: 0x001F787C
	public void RemoveMessageListener(short messageType)
	{
		this.Gclass3073_0.Unregister(messageType);
	}

	// Token: 0x0600C42F RID: 50223 RVA: 0x001F968A File Offset: 0x001F788A
	public void RemoveMessageListener()
	{
		this.Gclass3073_0.Unregister();
	}

	// Token: 0x0600C430 RID: 50224 RVA: 0x001F9697 File Offset: 0x001F7897
	public void method_0(GClass3071 connection, NetworkChannel channel, short messageType, byte[] buffer, int bufferCount)
	{
		connection.InvokeMessageListener(channel, messageType, buffer, bufferCount);
		this.Gclass3073_0.Invoke(connection, channel, messageType, buffer, bufferCount);
	}

	// Token: 0x0600C431 RID: 50225 RVA: 0x001F96B7 File Offset: 0x001F78B7
	public void Configure(GClass3070 configuration)
	{
		this.Gclass3070_0 = configuration;
	}

	// Token: 0x0600C432 RID: 50226 RVA: 0x00549228 File Offset: 0x00547428
	public void Update()
	{
		int connectionIndex;
		NetworkChannel channel;
		NetworkSystemMessageType networkSystemMessageType;
		int bufferCount;
		while (GClass3091.instance.Receive(this.Int_0, out connectionIndex, out channel, out networkSystemMessageType, ref this.Byte_0, out bufferCount))
		{
			if (networkSystemMessageType == NetworkSystemMessageType.Connect)
			{
				this.OnConnect(connectionIndex);
			}
			if (networkSystemMessageType == NetworkSystemMessageType.Data)
			{
				this.OnData(connectionIndex, channel, this.Byte_0, bufferCount);
			}
			if (networkSystemMessageType == NetworkSystemMessageType.Disconnect)
			{
				this.OnDisconnect(connectionIndex);
			}
		}
	}

	// Token: 0x0600C433 RID: 50227
	public abstract void OnConnect(int connectionIndex);

	// Token: 0x0600C434 RID: 50228
	public abstract void OnData(int connectionIndex, NetworkChannel channel, byte[] buffer, int bufferCount);

	// Token: 0x0600C435 RID: 50229
	public abstract void OnDisconnect(int connectionIndex);

	// Token: 0x0600C436 RID: 50230 RVA: 0x001F96C0 File Offset: 0x001F78C0
	public void method_1(GClass3071 connection)
	{
		this.method_0(connection, NetworkChannel.Reliable, 1, Array.Empty<byte>(), 0);
	}

	// Token: 0x0600C437 RID: 50231 RVA: 0x00549280 File Offset: 0x00547480
	public void method_2(GClass3071 connection, NetworkChannel channel, byte[] buffer, int bufferCount)
	{
		int num = bufferCount - 2;
		byte[] array;
		using (ArrayPool<byte>.Shared.Rent(num, out array))
		{
			int sourceIndex = 0;
			short messageType = GClass3069.Read<short>(buffer, ref sourceIndex);
			Array.Copy(buffer, sourceIndex, array, 0, num);
			this.method_0(connection, channel, messageType, array, num);
		}
	}

	// Token: 0x0600C438 RID: 50232 RVA: 0x001F96D1 File Offset: 0x001F78D1
	public void method_3(GClass3071 connection)
	{
		this.method_0(connection, NetworkChannel.Reliable, 5, Array.Empty<byte>(), 0);
	}

	// Token: 0x0600C439 RID: 50233 RVA: 0x001F96E2 File Offset: 0x001F78E2
	public GClass3063()
	{
	}

	// Token: 0x04009AD6 RID: 39638
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009AD7 RID: 39639
	[NonSerialized]
	public GClass3070 Gclass3070_0;

	// Token: 0x04009AD8 RID: 39640
	[NonSerialized]
	public GClass3073 Gclass3073_0 = new GClass3073();

	// Token: 0x04009AD9 RID: 39641
	[NonSerialized]
	public byte[] Byte_0 = new byte[65535];

	// Token: 0x04009ADA RID: 39642
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
