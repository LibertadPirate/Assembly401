using System;
using EFT.Network;

// Token: 0x0200188A RID: 6282
public class GClass3078 : GClass3077
{
	// Token: 0x0600C49F RID: 50335 RVA: 0x001F9C92 File Offset: 0x001F7E92
	public GClass3078(GClass3085 connection) : base(connection)
	{
	}

	// Token: 0x0600C4A0 RID: 50336 RVA: 0x001F9C9B File Offset: 0x001F7E9B
	public GClass3078(GClass3085 connection, bool syn, bool asc) : base(connection)
	{
		this.Bool_0 = !syn;
		this.Bool_1 = !asc;
	}

	// Token: 0x0600C4A1 RID: 50337 RVA: 0x00549CC0 File Offset: 0x00547EC0
	public override void Enter()
	{
		this.Connection.Logger.LogInfo(string.Format("Enter to the 'Connected' state (address: {0}:{1}, syn: {2}, asc: {3})", new object[]
		{
			this.Connection.Address,
			this.Connection.Port,
			this.Bool_0,
			this.Bool_1
		}), Array.Empty<object>());
		this.Connection.LastReceiveTime = this.Connection.CurrentTime;
		if (this.Bool_1)
		{
			this.Connection.SendConnect(this.Bool_0, this.Bool_1);
		}
		this.method_2();
	}

	// Token: 0x0600C4A2 RID: 50338 RVA: 0x00549D6C File Offset: 0x00547F6C
	public override void HandelReceive(GClass3089 message)
	{
		switch (message.Type)
		{
		case NetworkSystemMessageType.Connect:
			if (this.Bool_1)
			{
				this.Connection.SendConnect(this.Bool_0, this.Bool_1);
			}
			message.Dispose();
			return;
		case NetworkSystemMessageType.Ping:
			this.Connection.HandlePingReceiving(message.Buffer.Array, message.Buffer.Count);
			message.Dispose();
			return;
		case NetworkSystemMessageType.Pong:
			this.Connection.HandlePongReceiving(message.Buffer.Array, message.Buffer.Count);
			message.Dispose();
			return;
		case NetworkSystemMessageType.Data:
			this.Connection.ReceiveQueue.Enqueue(message);
			return;
		case NetworkSystemMessageType.Disconnect:
			this.Connection.HandleDisconnectReceiving(message.Buffer.Array, message.Buffer.Count);
			message.Dispose();
			return;
		default:
			message.Dispose();
			return;
		}
	}

	// Token: 0x0600C4A3 RID: 50339 RVA: 0x001F9CB8 File Offset: 0x001F7EB8
	public override void Update()
	{
		this.method_0();
		this.Connection.HandlePing();
		this.Connection.HandleDeadLink();
		this.Connection.HandleOverflow();
		this.method_2();
	}

	// Token: 0x0600C4A4 RID: 50340 RVA: 0x001F9CE7 File Offset: 0x001F7EE7
	public override void LateUpdate()
	{
		this.Connection.KcpUpdate();
	}

	// Token: 0x0600C4A5 RID: 50341 RVA: 0x001F9CF4 File Offset: 0x001F7EF4
	public override void Disconnect(byte reason)
	{
		this.Connection.SendDisconnect(reason);
		this.Connection.ChangeState(new GClass3080(this.Connection, reason));
	}

	// Token: 0x0600C4A6 RID: 50342 RVA: 0x001F9D19 File Offset: 0x001F7F19
	public override void Send(GClass3089 message)
	{
		this.Connection.SendFinite(message);
	}

	// Token: 0x0600C4A7 RID: 50343 RVA: 0x001F9D27 File Offset: 0x001F7F27
	public void method_0()
	{
		this.method_1();
	}

	// Token: 0x0600C4A8 RID: 50344 RVA: 0x00549E54 File Offset: 0x00548054
	public void method_1()
	{
		uint num = this.Connection.CurrentTime - this.Connection.LastReceiveTime;
		if (num >= this.Connection.Configuration.WaitTimeout)
		{
			this.Connection.Logger.LogError(string.Format("Timeout: Messages timed out after not receiving any message for {0}ms (address: {1}:{2})", num, this.Connection.Address, this.Connection.Port), Array.Empty<object>());
			this.Connection.ChangeState(new GClass3082(this.Connection));
		}
	}

	// Token: 0x0600C4A9 RID: 50345 RVA: 0x00549EE4 File Offset: 0x005480E4
	public void method_2()
	{
		while (this.Connection.SendQueue.Count > 0)
		{
			GClass3089 message = this.Connection.SendQueue.Dequeue();
			this.Connection.SendFinite(message);
		}
	}

	// Token: 0x04009B2C RID: 39724
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009B2D RID: 39725
	[NonSerialized]
	public bool Bool_1;
}
