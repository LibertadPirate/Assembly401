using System;

// Token: 0x0200188C RID: 6284
public class GClass3080 : GClass3077
{
	// Token: 0x0600C4B3 RID: 50355 RVA: 0x001F9DD6 File Offset: 0x001F7FD6
	public GClass3080(GClass3085 connection, byte reason) : base(connection)
	{
		this.Byte_0 = reason;
	}

	// Token: 0x0600C4B4 RID: 50356 RVA: 0x0054A098 File Offset: 0x00548298
	public override void Enter()
	{
		this.Connection.Logger.LogInfo(string.Format("Enter to the 'Disconnected' state (address: {0}:{1}, reason: {2})", this.Connection.Address, this.Connection.Port, this.Byte_0), Array.Empty<object>());
		this.Connection.ReturnDisconnect(this.Byte_0);
		this.Connection.WriteStatistics();
		this.Connection.Clear();
	}

	// Token: 0x04009B32 RID: 39730
	[NonSerialized]
	public byte Byte_0;
}
