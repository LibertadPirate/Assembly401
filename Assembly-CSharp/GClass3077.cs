using System;

// Token: 0x0200188E RID: 6286
public abstract class GClass3077
{
	// Token: 0x0600C4B9 RID: 50361 RVA: 0x001F9E75 File Offset: 0x001F8075
	public GClass3077(GClass3085 connection)
	{
		this.Connection = connection;
	}

	// Token: 0x0600C4BA RID: 50362 RVA: 0x001F9E84 File Offset: 0x001F8084
	public virtual void Enter()
	{
	}

	// Token: 0x0600C4BB RID: 50363 RVA: 0x001F9E86 File Offset: 0x001F8086
	public virtual void Exit()
	{
	}

	// Token: 0x0600C4BC RID: 50364 RVA: 0x001F9E88 File Offset: 0x001F8088
	public virtual void HandelReceive(GClass3089 message)
	{
	}

	// Token: 0x0600C4BD RID: 50365 RVA: 0x001F9E8A File Offset: 0x001F808A
	public virtual void Update()
	{
	}

	// Token: 0x0600C4BE RID: 50366 RVA: 0x001F9E8C File Offset: 0x001F808C
	public virtual void LateUpdate()
	{
	}

	// Token: 0x0600C4BF RID: 50367 RVA: 0x001F9E8E File Offset: 0x001F808E
	public virtual void Connect()
	{
	}

	// Token: 0x0600C4C0 RID: 50368 RVA: 0x001F9E90 File Offset: 0x001F8090
	public virtual void Disconnect(byte reason)
	{
	}

	// Token: 0x0600C4C1 RID: 50369 RVA: 0x001F9E92 File Offset: 0x001F8092
	public virtual void Send(GClass3089 message)
	{
	}

	// Token: 0x04009B33 RID: 39731
	public GClass3085 Connection;
}
