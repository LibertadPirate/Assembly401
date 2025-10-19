using System;
using Newtonsoft.Json;

// Token: 0x020012E9 RID: 4841
public class GClass2367
{
	// Token: 0x04007EB2 RID: 32434
	[JsonProperty("id")]
	public int id;

	// Token: 0x04007EB3 RID: 32435
	[JsonProperty("sort")]
	public int sortIndex;

	// Token: 0x04007EB4 RID: 32436
	[JsonProperty("titleLocaleKey")]
	public string titleLocaleKey;

	// Token: 0x04007EB5 RID: 32437
	[JsonProperty("hintLocaleKey")]
	public string hintLocaleKey;

	// Token: 0x04007EB6 RID: 32438
	[JsonProperty("answerLimit")]
	public int answersLimit;

	// Token: 0x04007EB7 RID: 32439
	[JsonProperty("answerType")]
	public GClass2367.EAnswerType answerType;

	// Token: 0x04007EB8 RID: 32440
	[JsonProperty("answers")]
	public GClass2368[] answers;

	// Token: 0x02002CAC RID: 11436
	public enum EAnswerType
	{
		// Token: 0x0400FB33 RID: 64307
		SingleOption,
		// Token: 0x0400FB34 RID: 64308
		MultiOption,
		// Token: 0x0400FB35 RID: 64309
		Text
	}
}
