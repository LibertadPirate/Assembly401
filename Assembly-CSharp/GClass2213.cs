using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x0200119C RID: 4508
public class GClass2213
{
	// Token: 0x06008E1B RID: 36379 RVA: 0x004A3D44 File Offset: 0x004A1F44
	[OnDeserialized]
	public void method_0(StreamingContext context)
	{
		if (this.Hideout == null)
		{
			return;
		}
		Dictionary<EAreaType, CompoundItem> dictionary = new Dictionary<EAreaType, CompoundItem>();
		CompoundItem customizationStash = null;
		Dictionary<string, Item> items = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(this.Gclass1390_0, false, null).Items;
		foreach (KeyValuePair<EAreaType, MongoID> keyValuePair in this.Dictionary_0)
		{
			EAreaType eareaType;
			MongoID mongoID;
			keyValuePair.Deconstruct(out eareaType, out mongoID);
			EAreaType key = eareaType;
			MongoID mongoId = mongoID;
			Item item;
			if (items.TryGetValue(mongoId, out item))
			{
				dictionary[key] = (CompoundItem)item;
			}
		}
		Dictionary<string, Item> dictionary2 = items;
		MongoID? nullable_ = this.Nullable_0;
		Item item2;
		if (dictionary2.TryGetValue((nullable_ != null) ? nullable_.GetValueOrDefault() : null, out item2))
		{
			customizationStash = (CompoundItem)item2;
		}
		this.HideoutData = new GClass2212(this.Hideout, dictionary, customizationStash, true, this.AccountId, this.Info.Nickname);
	}

	// Token: 0x040075C2 RID: 30146
	[JsonProperty("favoriteItems")]
	public FlatItemsDataClass[] FavoriteItems;

	// Token: 0x040075C3 RID: 30147
	[JsonProperty("aid")]
	public string AccountId = string.Empty;

	// Token: 0x040075C4 RID: 30148
	[JsonProperty("info")]
	public GClass1416.GClass1417 Info;

	// Token: 0x040075C5 RID: 30149
	[JsonProperty("achievements")]
	public Dictionary<MongoID, int> AchievementsData;

	// Token: 0x040075C6 RID: 30150
	[JsonProperty("customization")]
	public Dictionary<EBodyModelPart, MongoID> Customization;

	// Token: 0x040075C7 RID: 30151
	[JsonProperty("equipment")]
	public GClass2211 Equipment;

	// Token: 0x040075C8 RID: 30152
	[JsonProperty("pmcStats")]
	public ProfileStatsClass PmcStats;

	// Token: 0x040075C9 RID: 30153
	[JsonProperty("scavStats")]
	public ProfileStatsClass ScavStats;

	// Token: 0x040075CA RID: 30154
	[JsonProperty("skills")]
	public SkillsDescriptorClass Skills;

	// Token: 0x040075CB RID: 30155
	[JsonProperty("hideout")]
	public readonly HideoutProfileDescriptorClass Hideout;

	// Token: 0x040075CC RID: 30156
	[JsonProperty("hideoutAreaStashes", NullValueHandling = NullValueHandling.Ignore)]
	public Dictionary<EAreaType, MongoID> Dictionary_0;

	// Token: 0x040075CD RID: 30157
	[JsonProperty("customizationStash")]
	public MongoID? Nullable_0;

	// Token: 0x040075CE RID: 30158
	[JsonProperty("items")]
	public FlatItemsDataClass[] Gclass1390_0;

	// Token: 0x040075CF RID: 30159
	public GClass2212 HideoutData;
}
