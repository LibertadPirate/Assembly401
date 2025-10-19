using System;
using CustomPlayerLoopSystem;
using EFT;

// Token: 0x02001C6C RID: 7276
public class GClass3671
{
	// Token: 0x0600DC6F RID: 56431 RVA: 0x00209CC2 File Offset: 0x00207EC2
	public GClass3671(ClientPlayer clientPlayer)
	{
		this.ClientPlayer_0 = clientPlayer;
		DataProviderSyncUpdate.OnUpdate += this.method_0;
	}

	// Token: 0x0600DC70 RID: 56432 RVA: 0x00209CF7 File Offset: 0x00207EF7
	public static void Initialize(ClientPlayer clientPlayer)
	{
		if (GClass3671.Gclass3671_0 != null)
		{
			GClass3671.Gclass3671_0.method_2();
			GClass3671.Gclass3671_0 = null;
		}
		GClass3671.Gclass3671_0 = new GClass3671(clientPlayer);
	}

	// Token: 0x0600DC71 RID: 56433 RVA: 0x00209D1B File Offset: 0x00207F1B
	public void method_0()
	{
		if (!GClass3670.Instance.HasDataToTransfer)
		{
			return;
		}
		this.ArraySegment_0 = this.method_1(false);
		this.ClientPlayer_0.SendCommonEventData(this.ArraySegment_0);
	}

	// Token: 0x0600DC72 RID: 56434 RVA: 0x005846DC File Offset: 0x005828DC
	public ArraySegment<byte> method_1(bool fullData)
	{
		this.Ginterface131_0.Reset();
		GClass3670.Instance.Serialize(ref this.Ginterface131_0, fullData);
		this.Ginterface131_0.Flush();
		byte[] buffer = this.Ginterface131_0.Buffer;
		int bytesWritten = this.Ginterface131_0.BytesWritten;
		return new ArraySegment<byte>(buffer, 0, bytesWritten);
	}

	// Token: 0x0600DC73 RID: 56435 RVA: 0x00209D48 File Offset: 0x00207F48
	public void method_2()
	{
		DataProviderSyncUpdate.OnUpdate -= this.method_0;
	}

	// Token: 0x0400A7E8 RID: 42984
	[NonSerialized]
	public GInterface131 Ginterface131_0 = new GClass1368(new byte[5000]);

	// Token: 0x0400A7E9 RID: 42985
	[NonSerialized]
	public ArraySegment<byte> ArraySegment_0;

	// Token: 0x0400A7EA RID: 42986
	[NonSerialized]
	public ClientPlayer ClientPlayer_0;

	// Token: 0x0400A7EB RID: 42987
	[NonSerialized]
	public static GClass3671 Gclass3671_0;
}
