using System;

// Token: 0x0200188F RID: 6287
public class GClass3082 : GClass3077
{
	// Token: 0x0600C4C2 RID: 50370 RVA: 0x001F9E94 File Offset: 0x001F8094
	public GClass3082(GClass3085 connection) : base(connection)
	{
	}

	// Token: 0x0600C4C3 RID: 50371 RVA: 0x001F9E9D File Offset: 0x001F809D
	public override void Enter()
	{
		this.Connection.Logger.LogInfo(string.Format("Enter to the 'Waiting' state (address: {0}:{1})", this.Connection.Address, this.Connection.Port), Array.Empty<object>());
	}

	// Token: 0x0600C4C4 RID: 50372 RVA: 0x0054A114 File Offset: 0x00548314
	public override void HandelReceive(GClass3089 message)
	{
		GClass3078 gclass = new GClass3078(this.Connection);
		this.Connection.ChangeState(gclass);
		gclass.HandelReceive(message);
	}

	// Token: 0x0600C4C5 RID: 50373 RVA: 0x001F9ED9 File Offset: 0x001F80D9
	public override void Update()
	{
		this.HandelTimeout();
		this.Connection.HandlePing();
	}

	// Token: 0x0600C4C6 RID: 50374 RVA: 0x001F9EEC File Offset: 0x001F80EC
	public override void Disconnect(byte reason)
	{
		this.Connection.SendDisconnect(reason);
		this.Connection.ChangeState(new GClass3080(this.Connection, reason));
	}

	// Token: 0x0600C4C7 RID: 50375 RVA: 0x001F9F11 File Offset: 0x001F8111
	public override void Send(GClass3089 message)
	{
		this.Connection.SendQueue.Enqueue(message);
	}

	// Token: 0x0600C4C8 RID: 50376 RVA: 0x001F9F24 File Offset: 0x001F8124
	public void HandelTimeout()
	{
		this.method_0();
	}

	// Token: 0x0600C4C9 RID: 50377 RVA: 0x0054A140 File Offset: 0x00548340
	public void method_0()
	{
		uint num = this.Connection.CurrentTime - this.Connection.LastReceiveTime;
		if (num > this.Connection.Configuration.DisconnectTimeout)
		{
			this.Connection.Logger.LogError(string.Format("Timeout: Messages timed out after not receiving any message for {0}ms (address: {1}:{2})", num, this.Connection.Address, this.Connection.Port), Array.Empty<object>());
			this.Disconnect(2);
		}
	}
}
