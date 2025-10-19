using System;
using System.ComponentModel;
using Newtonsoft.Json;

// Token: 0x02000D36 RID: 3382
public class QuestItemClass
{
	// Token: 0x04005BEA RID: 23530
	public string _id;

	// Token: 0x04005BEB RID: 23531
	public string _tpl;

	// Token: 0x04005BEC RID: 23532
	[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
	[DefaultValue(null)]
	public string parentId;
}
