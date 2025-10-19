using System;
using System.Collections.Generic;
using EFT.Network;

// Token: 0x02001885 RID: 6277
public class GClass3065 : GClass3063
{
	// Token: 0x17001F5A RID: 8026
	// (get) Token: 0x0600C489 RID: 50313 RVA: 0x001F9B4E File Offset: 0x001F7D4E
	public static GClass3065 Default
	{
		get
		{
			if (GClass3065.Gclass3065_0 == null)
			{
				GClass3065.Gclass3065_0 = new GClass3065();
			}
			return GClass3065.Gclass3065_0;
		}
	}

	// Token: 0x0600C48A RID: 50314 RVA: 0x001F9B66 File Offset: 0x001F7D66
	public bool Listen(int port)
	{
		this.Int_0 = GClass3091.instance.AddHost(this.Gclass3070_0, port);
		base.Active = true;
		return true;
	}

	// Token: 0x0600C48B RID: 50315 RVA: 0x001F9B87 File Offset: 0x001F7D87
	public void Shutdown()
	{
		GClass3091.instance.RemoveHost(this.Int_0);
	}

	// Token: 0x0600C48C RID: 50316 RVA: 0x00549724 File Offset: 0x00547924
	public override void OnConnect(int connectionIndex)
	{
		string address;
		int port;
		GClass3091.instance.GetConnectionInfo(this.Int_0, connectionIndex, out address, out port);
		GClass3071 gclass = new GClass3071(this.Int_0, connectionIndex, address, port);
		this.Dictionary_0.Add(connectionIndex, gclass);
		base.method_1(gclass);
	}

	// Token: 0x0600C48D RID: 50317 RVA: 0x0054976C File Offset: 0x0054796C
	public override void OnData(int connectionIndex, NetworkChannel channel, byte[] buffer, int bufferCount)
	{
		GClass3071 connection;
		if (!this.Dictionary_0.TryGetValue(connectionIndex, out connection))
		{
			return;
		}
		base.method_2(connection, channel, buffer, bufferCount);
	}

	// Token: 0x0600C48E RID: 50318 RVA: 0x00549798 File Offset: 0x00547998
	public override void OnDisconnect(int connectionIndex)
	{
		GClass3071 connection;
		if (!this.Dictionary_0.TryGetValue(connectionIndex, out connection))
		{
			return;
		}
		base.method_3(connection);
		this.Dictionary_0.Remove(connectionIndex);
	}

	// Token: 0x04009B0F RID: 39695
	[NonSerialized]
	public static GClass3065 Gclass3065_0;

	// Token: 0x04009B10 RID: 39696
	[NonSerialized]
	public Dictionary<int, GClass3071> Dictionary_0 = new Dictionary<int, GClass3071>();
}
