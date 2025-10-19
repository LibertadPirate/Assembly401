using System;

// Token: 0x0200066A RID: 1642
[Serializable]
public class Chain
{
	// Token: 0x04002BA4 RID: 11172
	public EPhraseTrigger Event = EPhraseTrigger.PhraseNone;

	// Token: 0x04002BA5 RID: 11173
	public int Probability;

	// Token: 0x04002BA6 RID: 11174
	public Chain.ESpeaker Who;

	// Token: 0x02002405 RID: 9221
	public enum ESpeaker
	{
		// Token: 0x0400D637 RID: 54839
		Self,
		// Token: 0x0400D638 RID: 54840
		Group,
		// Token: 0x0400D639 RID: 54841
		Other
	}
}
