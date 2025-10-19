using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020015D2 RID: 5586
public class GClass2661
{
	// Token: 0x17001B12 RID: 6930
	// (get) Token: 0x0600B0B1 RID: 45233 RVA: 0x001ED93D File Offset: 0x001EBB3D
	public string Title
	{
		get
		{
			return string.Format("{0} name", this.Id).Localized(null);
		}
	}

	// Token: 0x17001B13 RID: 6931
	// (get) Token: 0x0600B0B2 RID: 45234 RVA: 0x001ED95A File Offset: 0x001EBB5A
	public string Description
	{
		get
		{
			return string.Format("{0} description", this.Id).Localized(null);
		}
	}

	// Token: 0x0600B0B3 RID: 45235 RVA: 0x0051557C File Offset: 0x0051377C
	[JsonConstructor]
	public GClass2661([JsonProperty("id")] MongoID id, [JsonProperty("image")] string iconUrl, [JsonProperty("bigImage")] string imageUrl, [JsonProperty("conditions")] List<Condition> conditions, [JsonProperty("rewards")] List<GClass4050> rewards, [JsonProperty("transferConfigs")] GClass2661.GClass2662 transferConfig)
	{
		this.Id = id;
		this.Conditions = conditions;
		this.Rewards = rewards;
		this.TransferConfig = transferConfig;
		this.String_0 = iconUrl;
		this.String_1 = imageUrl;
		Dictionary<Type, List<Condition>> dictionary = new Dictionary<Type, List<Condition>>();
		foreach (Condition condition in conditions)
		{
			Type type = condition.GetType();
			List<Condition> list;
			if (!dictionary.TryGetValue(type, out list))
			{
				list = new List<Condition>();
				dictionary.Add(type, list);
			}
			list.Add(condition);
		}
		this.SortedConditions = dictionary.ToDictionary(new Func<KeyValuePair<Type, List<Condition>>, Type>(GClass2661.Class2140.class2140_0.method_0), new Func<KeyValuePair<Type, List<Condition>>, IEnumerable<Condition>>(GClass2661.Class2140.class2140_0.method_1));
	}

	// Token: 0x0600B0B4 RID: 45236 RVA: 0x001ED977 File Offset: 0x001EBB77
	public Task GetAndAssignIcon(GInterface221 session, Image image, bool resetImage, CancellationToken cancellationToken)
	{
		return session.LoadAndAssignSprite(this.String_0, image, resetImage, cancellationToken);
	}

	// Token: 0x0600B0B5 RID: 45237 RVA: 0x001ED989 File Offset: 0x001EBB89
	public Task GetAndAssignImage(GInterface221 session, Image image, bool resetImage, CancellationToken cancellationToken)
	{
		return session.LoadAndAssignSprite(this.String_1, image, resetImage, cancellationToken);
	}

	// Token: 0x04008F1C RID: 36636
	public readonly MongoID Id;

	// Token: 0x04008F1D RID: 36637
	[NonSerialized]
	public string String_0;

	// Token: 0x04008F1E RID: 36638
	[NonSerialized]
	public string String_1;

	// Token: 0x04008F1F RID: 36639
	public readonly IReadOnlyList<Condition> Conditions;

	// Token: 0x04008F20 RID: 36640
	public readonly IReadOnlyList<GClass4050> Rewards;

	// Token: 0x04008F21 RID: 36641
	public readonly GClass2661.GClass2662 TransferConfig;

	// Token: 0x04008F22 RID: 36642
	public readonly IReadOnlyDictionary<Type, IEnumerable<Condition>> SortedConditions;

	// Token: 0x02002F2A RID: 12074
	public class GClass2662
	{
		// Token: 0x06013840 RID: 79936 RVA: 0x0024BE45 File Offset: 0x0024A045
		[JsonConstructor]
		public GClass2662([JsonProperty("stashConfig")] GClass2661.GClass2662.GClass2663 stashConfig, [JsonProperty("skillConfig")] GClass2661.GClass2662.GClass2665 skills, [JsonProperty("masteringConfig")] GClass2661.GClass2662.GClass2665 mastering)
		{
			this.StashConfig = stashConfig;
			this.Skills = skills;
			this.Mastering = mastering;
		}

		// Token: 0x04010482 RID: 66690
		public readonly GClass2661.GClass2662.GClass2663 StashConfig;

		// Token: 0x04010483 RID: 66691
		public readonly GClass2661.GClass2662.GClass2665 Skills;

		// Token: 0x04010484 RID: 66692
		public readonly GClass2661.GClass2662.GClass2665 Mastering;

		// Token: 0x02003A8C RID: 14988
		public class GClass2663
		{
			// Token: 0x17003573 RID: 13683
			// (get) Token: 0x060160FA RID: 90362 RVA: 0x002692FC File Offset: 0x002674FC
			public Vector2Int Size { get; }

			// Token: 0x060160FB RID: 90363 RVA: 0x00269304 File Offset: 0x00267504
			[JsonConstructor]
			public GClass2663([JsonProperty("xCellCount")] int width, [JsonProperty("yCellCount")] int height, [JsonProperty("filters")] GClass2661.GClass2662.GClass2663.GClass2664 filters)
			{
				this.Size = new Vector2Int(width, height);
				this.Filters = filters;
			}

			// Token: 0x04012B72 RID: 76658
			[CompilerGenerated]
			[NonSerialized]
			public Vector2Int Vector2Int_0;

			// Token: 0x04012B73 RID: 76659
			public readonly GClass2661.GClass2662.GClass2663.GClass2664 Filters;

			// Token: 0x02003B1E RID: 15134
			public class GClass2664
			{
				// Token: 0x06016282 RID: 90754 RVA: 0x0026A3AC File Offset: 0x002685AC
				[JsonConstructor]
				public GClass2664([JsonProperty("includedItems")] GClass2661.GClass2662.GClass2663.GClass2664.GClass1716 includedItems, [JsonProperty("excludedItems")] GClass2661.GClass2662.GClass2663.GClass2664.GClass1716 excludedItems)
				{
					this.Gclass1716_0 = includedItems;
					this.Gclass1716_1 = excludedItems;
				}

				// Token: 0x06016283 RID: 90755 RVA: 0x0026A3C2 File Offset: 0x002685C2
				public bool Contains(ItemTemplate item)
				{
					return this.Gclass1716_0.Contains(item) && !this.Gclass1716_1.Contains(item);
				}

				// Token: 0x04012DDE RID: 77278
				[NonSerialized]
				public GClass2661.GClass2662.GClass2663.GClass2664.GClass1716 Gclass1716_0;

				// Token: 0x04012DDF RID: 77279
				[NonSerialized]
				public GClass2661.GClass2662.GClass2663.GClass2664.GClass1716 Gclass1716_1;

				// Token: 0x02003B21 RID: 15137
				[JsonArray]
				public class GClass1716 : BackendConfigSettingsClass.TraderSettings.HandbookEntities
				{
					// Token: 0x0601628E RID: 90766 RVA: 0x0026A42C File Offset: 0x0026862C
					[JsonConstructor]
					public GClass1716([JsonProperty("$value")] IEnumerable<object> entities) : base(GClass2661.GClass2662.GClass2663.GClass2664.GClass1716.smethod_0(entities))
					{
					}

					// Token: 0x0601628F RID: 90767 RVA: 0x0073F460 File Offset: 0x0073D660
					public static IReadOnlyCollection<MongoID> smethod_0(IEnumerable<object> entities)
					{
						List<MongoID> list = new List<MongoID>();
						foreach (object obj in entities)
						{
							list.Add((string)obj);
						}
						return list;
					}
				}
			}
		}

		// Token: 0x02003A8D RID: 14989
		public class GClass2665
		{
			// Token: 0x060160FC RID: 90364 RVA: 0x00269320 File Offset: 0x00267520
			[JsonConstructor]
			public GClass2665([JsonProperty("transferMultiplier")] float multiplier)
			{
				this.Multiplier = multiplier;
			}

			// Token: 0x04012B74 RID: 76660
			public readonly float Multiplier;
		}
	}

	// Token: 0x02002F2B RID: 12075
	[CompilerGenerated]
	[Serializable]
	public class Class2140
	{
		// Token: 0x06013843 RID: 79939 RVA: 0x0024BE76 File Offset: 0x0024A076
		public Type method_0(KeyValuePair<Type, List<Condition>> kvp)
		{
			return kvp.Key;
		}

		// Token: 0x06013844 RID: 79940 RVA: 0x0024BE7F File Offset: 0x0024A07F
		public IEnumerable<Condition> method_1(KeyValuePair<Type, List<Condition>> kvp)
		{
			return kvp.Value;
		}

		// Token: 0x04010485 RID: 66693
		public static readonly GClass2661.Class2140 class2140_0 = new GClass2661.Class2140();

		// Token: 0x04010486 RID: 66694
		public static Func<KeyValuePair<Type, List<Condition>>, Type> func_0;

		// Token: 0x04010487 RID: 66695
		public static Func<KeyValuePair<Type, List<Condition>>, IEnumerable<Condition>> func_1;
	}
}
