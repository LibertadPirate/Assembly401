using System;

// Token: 0x020018AA RID: 6314
public class GClass3105
{
	// Token: 0x0600C58A RID: 50570 RVA: 0x001FA77B File Offset: 0x001F897B
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}", new object[]
		{
			"Ping",
			this.Ping,
			"Loss",
			this.Loss
		});
	}

	// Token: 0x04009BBD RID: 39869
	public GClass3104 Ping;

	// Token: 0x04009BBE RID: 39870
	public GClass3104 Loss;
}
