using System;

// Token: 0x020018A1 RID: 6305
public class GClass3097
{
	// Token: 0x0600C576 RID: 50550 RVA: 0x0054C778 File Offset: 0x0054A978
	public void Commit()
	{
		this.lose.Commit();
		this.received.Commit();
		this.sent.Commit();
		this.reliableReceived.Commit();
		this.reliableSent.Commit();
		this.unreliableReceived.Commit();
		this.unreliableSent.Commit();
	}

	// Token: 0x04009B85 RID: 39813
	public readonly GClass3100 lose = new GClass3100();

	// Token: 0x04009B86 RID: 39814
	public readonly GClass3101 rtt = new GClass3101();

	// Token: 0x04009B87 RID: 39815
	public readonly GClass3099 disordered = new GClass3099();

	// Token: 0x04009B88 RID: 39816
	public readonly GClass3099 duplicated = new GClass3099();

	// Token: 0x04009B89 RID: 39817
	public readonly GClass3098 received = new GClass3098();

	// Token: 0x04009B8A RID: 39818
	public readonly GClass3098 sent = new GClass3098();

	// Token: 0x04009B8B RID: 39819
	public readonly GClass3098 reliableReceived = new GClass3098();

	// Token: 0x04009B8C RID: 39820
	public readonly GClass3098 reliableSent = new GClass3098();

	// Token: 0x04009B8D RID: 39821
	public readonly GClass3098 reliableSegmentalReceived = new GClass3098();

	// Token: 0x04009B8E RID: 39822
	public readonly GClass3098 reliableSegmentalSent = new GClass3098();

	// Token: 0x04009B8F RID: 39823
	public readonly GClass3098 unreliableReceived = new GClass3098();

	// Token: 0x04009B90 RID: 39824
	public readonly GClass3098 unreliableSent = new GClass3098();

	// Token: 0x04009B91 RID: 39825
	public readonly GClass3101 receivedQueue = new GClass3101();

	// Token: 0x04009B92 RID: 39826
	public readonly GClass3101 sentQueue = new GClass3101();
}
