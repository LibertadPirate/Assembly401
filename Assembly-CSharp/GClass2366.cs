using System;
using System.Collections.Generic;
using EFT;
using Newtonsoft.Json;

// Token: 0x020012E5 RID: 4837
public class GClass2366
{
	// Token: 0x04007EA5 RID: 32421
	[JsonProperty("id")]
	public int id;

	// Token: 0x04007EA6 RID: 32422
	[JsonProperty("isNew")]
	public bool isNew;

	// Token: 0x04007EA7 RID: 32423
	[JsonProperty("welcomePageData")]
	public WelcomePageData welcomePageData;

	// Token: 0x04007EA8 RID: 32424
	[JsonProperty("farewellPageData")]
	public FarewellPageData farewellPageData;

	// Token: 0x04007EA9 RID: 32425
	[JsonProperty("pages")]
	public List<int[]> pageQuestionsPresenceData;

	// Token: 0x04007EAA RID: 32426
	[JsonProperty("questions")]
	public GClass2367[] questions;
}
