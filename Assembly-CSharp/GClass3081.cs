using System;
using EFT.Network;

// Token: 0x0200188D RID: 6285
public class GClass3081 : GClass3077
{
	// Token: 0x0600C4B5 RID: 50357 RVA: 0x001F9DE6 File Offset: 0x001F7FE6
	public GClass3081(GClass3085 connection) : base(connection)
	{
	}

	// Token: 0x0600C4B6 RID: 50358 RVA: 0x001F9DEF File Offset: 0x001F7FEF
	public override void Exit()
	{
		this.Connection.Logger.LogInfo(string.Format("Exit to the 'Initial' state (address: {0}:{1})", this.Connection.Address, this.Connection.Port), Array.Empty<object>());
	}

	// Token: 0x0600C4B7 RID: 50359 RVA: 0x001F9E2B File Offset: 0x001F802B
	public override void Connect()
	{
		this.Connection.ChangeState(new GClass3079(this.Connection, true, false));
	}

	// Token: 0x0600C4B8 RID: 50360 RVA: 0x001F9E45 File Offset: 0x001F8045
	public override void HandelReceive(GClass3089 message)
	{
		if (message.Type == NetworkSystemMessageType.Connect)
		{
			this.Connection.ChangeState(new GClass3079(this.Connection, true, true));
			message.Dispose();
			return;
		}
		message.Dispose();
	}
}
