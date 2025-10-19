using System;
using EFT.Network;

// Token: 0x0200187F RID: 6271
public class GClass3064 : GClass3063
{
	// Token: 0x17001F4F RID: 8015
	// (get) Token: 0x0600C457 RID: 50263 RVA: 0x001F98AC File Offset: 0x001F7AAC
	public static GClass3064 Default
	{
		get
		{
			if (GClass3064.Gclass3064_0 == null)
			{
				GClass3064.Gclass3064_0 = new GClass3064();
			}
			return GClass3064.Gclass3064_0;
		}
	}

	// Token: 0x17001F50 RID: 8016
	// (get) Token: 0x0600C458 RID: 50264 RVA: 0x001F98C4 File Offset: 0x001F7AC4
	public GClass3071 Connection
	{
		get
		{
			return this.Gclass3071_0;
		}
	}

	// Token: 0x0600C459 RID: 50265 RVA: 0x00549448 File Offset: 0x00547648
	public void Connect(string address, int port)
	{
		this.Int_0 = GClass3091.instance.AddHost(this.Gclass3070_0, 0);
		int connectionIndex = GClass3091.instance.Connect(this.Int_0, address, port);
		this.Gclass3071_0 = new GClass3071(this.Int_0, connectionIndex, address, port);
		base.Active = true;
	}

	// Token: 0x0600C45A RID: 50266 RVA: 0x001F98CC File Offset: 0x001F7ACC
	public void Shutdown()
	{
		GClass3091.instance.RemoveHost(this.Int_0);
	}

	// Token: 0x0600C45B RID: 50267 RVA: 0x001F98DE File Offset: 0x001F7ADE
	public override void OnConnect(int connectionIndex)
	{
		base.method_1(this.Gclass3071_0);
	}

	// Token: 0x0600C45C RID: 50268 RVA: 0x001F98EC File Offset: 0x001F7AEC
	public override void OnData(int connectionIndex, NetworkChannel channel, byte[] buffer, int bufferCount)
	{
		if (this.Gclass3071_0.ConnectionIndex != connectionIndex)
		{
			return;
		}
		base.method_2(this.Gclass3071_0, channel, buffer, bufferCount);
	}

	// Token: 0x0600C45D RID: 50269 RVA: 0x001F990D File Offset: 0x001F7B0D
	public override void OnDisconnect(int connectionIndex)
	{
		if (this.Gclass3071_0.ConnectionIndex != connectionIndex)
		{
			return;
		}
		base.method_3(this.Gclass3071_0);
		this.Gclass3071_0 = null;
	}

	// Token: 0x04009AE5 RID: 39653
	[NonSerialized]
	public static GClass3064 Gclass3064_0;

	// Token: 0x04009AE6 RID: 39654
	[NonSerialized]
	public GClass3071 Gclass3071_0;
}
