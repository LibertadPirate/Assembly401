using System;

// Token: 0x020018A3 RID: 6307
public class GClass3098
{
	// Token: 0x0600C578 RID: 50552 RVA: 0x001FA603 File Offset: 0x001F8803
	public void Increment(int value)
	{
		this.messages.Increment();
		this.bytes.Increment(value);
	}

	// Token: 0x0600C579 RID: 50553 RVA: 0x001FA61C File Offset: 0x001F881C
	public void Commit()
	{
		this.messages.Commit();
		this.bytes.Commit();
	}

	// Token: 0x04009B9F RID: 39839
	public GClass3099 messages = new GClass3099();

	// Token: 0x04009BA0 RID: 39840
	public GClass3099 bytes = new GClass3099();
}
