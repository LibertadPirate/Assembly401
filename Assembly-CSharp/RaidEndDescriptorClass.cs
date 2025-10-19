using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001188 RID: 4488
public class RaidEndDescriptorClass
{
	// Token: 0x04007540 RID: 30016
	[JsonProperty("profile")]
	public GClass846 profile;

	// Token: 0x04007541 RID: 30017
	[JsonProperty("result")]
	public ExitStatus result;

	// Token: 0x04007542 RID: 30018
	[JsonProperty("killerId")]
	public string killerId;

	// Token: 0x04007543 RID: 30019
	[JsonProperty("killerAid")]
	public string killerAid;

	// Token: 0x04007544 RID: 30020
	[JsonProperty("exitName")]
	public string exitName;

	// Token: 0x04007545 RID: 30021
	[JsonProperty("inSession")]
	public bool inSession;

	// Token: 0x04007546 RID: 30022
	[JsonProperty("favorite")]
	public bool favorite;

	// Token: 0x04007547 RID: 30023
	[JsonProperty("playTime")]
	public int playTime;

	// Token: 0x04007548 RID: 30024
	[JsonIgnore]
	public InsuredItemClass[] InsuredItems;

	// Token: 0x04007549 RID: 30025
	[JsonIgnore]
	public string ProfileId;
}
