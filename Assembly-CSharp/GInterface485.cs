using System;

// Token: 0x02001E98 RID: 7832
public interface GInterface485
{
	// Token: 0x140003EC RID: 1004
	// (add) Token: 0x0600F18E RID: 61838
	// (remove) Token: 0x0600F18F RID: 61839
	event Action backwardButtonPressed;

	// Token: 0x140003ED RID: 1005
	// (add) Token: 0x0600F190 RID: 61840
	// (remove) Token: 0x0600F191 RID: 61841
	event Action forwardButtonPressed;

	// Token: 0x0600F192 RID: 61842
	void Close();
}
