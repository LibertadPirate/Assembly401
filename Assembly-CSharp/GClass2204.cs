using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001195 RID: 4501
public class GClass2204
{
	// Token: 0x1700158B RID: 5515
	// (get) Token: 0x06008DCC RID: 36300 RVA: 0x001D71EF File Offset: 0x001D53EF
	[JsonIgnore]
	public EAreaType AreaType
	{
		get
		{
			return (EAreaType)this.Type;
		}
	}

	// Token: 0x04007583 RID: 30083
	[JsonProperty("active")]
	public bool Active;

	// Token: 0x04007584 RID: 30084
	[JsonProperty("type")]
	public int Type;

	// Token: 0x04007585 RID: 30085
	[JsonProperty("level")]
	public int Level;

	// Token: 0x04007586 RID: 30086
	[JsonProperty("completeTime")]
	public int? CompleteTime;

	// Token: 0x04007587 RID: 30087
	[JsonProperty("constructing")]
	public bool Constructing;

	// Token: 0x04007588 RID: 30088
	[JsonProperty("passiveBonusesEnabled")]
	public bool PassiveBonusesEnabled;

	// Token: 0x04007589 RID: 30089
	[JsonProperty("lastRecipe")]
	public string LastRecipe;

	// Token: 0x0400758A RID: 30090
	[JsonProperty("slots")]
	public GClass2426[] Slots;
}
