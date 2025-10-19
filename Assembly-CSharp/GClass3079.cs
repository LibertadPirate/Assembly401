using System;
using EFT.Network;

// Token: 0x0200188B RID: 6283
public class GClass3079 : GClass3077
{
	// Token: 0x0600C4AA RID: 50346 RVA: 0x001F9D2F File Offset: 0x001F7F2F
	public GClass3079(GClass3085 connection, bool syn, bool asc) : base(connection)
	{
		this.Bool_0 = syn;
		this.Bool_1 = asc;
	}

	// Token: 0x0600C4AB RID: 50347 RVA: 0x00549F24 File Offset: 0x00548124
	public override void Enter()
	{
		this.Connection.Logger.LogInfo(string.Format("Enter to the 'Connecting' state (address: {0}:{1}, syn: {2}, asc: {3})", new object[]
		{
			this.Connection.Address,
			this.Connection.Port,
			this.Bool_0,
			this.Bool_1
		}), Array.Empty<object>());
		this.Float_0 = this.Connection.CurrentTime;
		this.method_0();
	}

	// Token: 0x0600C4AC RID: 50348 RVA: 0x00549FAC File Offset: 0x005481AC
	public override void HandelReceive(GClass3089 message)
	{
		NetworkSystemMessageType type = message.Type;
		if (type == NetworkSystemMessageType.Connect)
		{
			GClass3078 state = new GClass3078(this.Connection, this.Bool_0, this.Bool_1);
			this.Connection.ChangeState(state);
			this.Connection.ReturnConnect();
			message.Dispose();
			return;
		}
		if (type != NetworkSystemMessageType.Data)
		{
			message.Dispose();
			return;
		}
		this.Connection.ReceiveQueue.Enqueue(message);
	}

	// Token: 0x0600C4AD RID: 50349 RVA: 0x001F9D46 File Offset: 0x001F7F46
	public override void Update()
	{
		this.HandelResendConnect();
		this.method_1();
	}

	// Token: 0x0600C4AE RID: 50350 RVA: 0x001F9D54 File Offset: 0x001F7F54
	public override void Send(GClass3089 message)
	{
		this.Connection.SendQueue.Enqueue(message);
	}

	// Token: 0x0600C4AF RID: 50351 RVA: 0x001F9D67 File Offset: 0x001F7F67
	public void method_0()
	{
		this.Connection.SendConnect(this.Bool_0, this.Bool_1);
		this.Uint_0 = this.Connection.CurrentTime;
	}

	// Token: 0x0600C4B0 RID: 50352 RVA: 0x001F9D91 File Offset: 0x001F7F91
	public void HandelResendConnect()
	{
		if (this.Connection.CurrentTime - this.Uint_0 > this.Connection.Configuration.ResendConnectInterval)
		{
			this.method_0();
		}
	}

	// Token: 0x0600C4B1 RID: 50353 RVA: 0x0054A018 File Offset: 0x00548218
	public void method_1()
	{
		float num = this.Connection.CurrentTime - this.Float_0;
		if (num > this.Connection.Configuration.ConnectingTimeout)
		{
			this.Connection.Logger.LogError(string.Format("Timeout: Connection timed out after not receiving any message for {0}ms (address: {1}:{2})", num, this.Connection.Address, this.Connection.Port), Array.Empty<object>());
			this.Disconnect(2);
		}
	}

	// Token: 0x0600C4B2 RID: 50354 RVA: 0x001F9DBD File Offset: 0x001F7FBD
	public override void Disconnect(byte reason)
	{
		this.Connection.ChangeState(new GClass3080(this.Connection, reason));
	}

	// Token: 0x04009B2E RID: 39726
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009B2F RID: 39727
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009B30 RID: 39728
	[NonSerialized]
	public float Float_0;

	// Token: 0x04009B31 RID: 39729
	[NonSerialized]
	public uint Uint_0;
}
