using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001938 RID: 6456
public abstract class GClass3130
{
	// Token: 0x1700208C RID: 8332
	// (get) Token: 0x0600C862 RID: 51298 RVA: 0x001FC2D5 File Offset: 0x001FA4D5
	public static IEnumerable<string> CurrencyNames
	{
		get
		{
			return GClass3130.List_0;
		}
	}

	// Token: 0x0600C863 RID: 51299 RVA: 0x0055348C File Offset: 0x0055168C
	static GClass3130()
	{
		GClass3130.Init();
	}

	// Token: 0x0600C864 RID: 51300 RVA: 0x00553628 File Offset: 0x00551828
	public static void Init()
	{
		if (GClass3130.Bool_0)
		{
			return;
		}
		foreach (KeyValuePair<ECurrencyType, GClass3130.GClass3131> keyValuePair in GClass3130.CurrencyIndex)
		{
			ECurrencyType ecurrencyType;
			GClass3130.GClass3131 gclass;
			keyValuePair.Deconstruct(out ecurrencyType, out gclass);
			ECurrencyType value = ecurrencyType;
			GClass3130.GClass3131 gclass2 = gclass;
			MongoID id = gclass2.Id;
			string @char = gclass2.Char;
			GClass3130.Dictionary_0.Add(id, value);
			GClass3130.Dictionary_2.Add(id, @char);
			if (gclass2.FallbackIds != null)
			{
				foreach (MongoID key in gclass2.FallbackIds)
				{
					GClass3130.Dictionary_0.Add(key, value);
					GClass3130.Dictionary_2.Add(key, @char);
				}
			}
			GClass3130.Dictionary_1.Add(gclass2.Name, value);
			GClass3130.List_0.Add(gclass2.Name);
		}
		GClass3130.Bool_0 = true;
	}

	// Token: 0x0600C865 RID: 51301 RVA: 0x001FC2DC File Offset: 0x001FA4DC
	public static bool IsCurrencyId(MongoID id)
	{
		return GClass3130.Dictionary_0.ContainsKey(id);
	}

	// Token: 0x0600C866 RID: 51302 RVA: 0x001FC2E9 File Offset: 0x001FA4E9
	public static bool TryGetCurrencyType(MongoID? id, out ECurrencyType type)
	{
		if (id != null)
		{
			return GClass3130.Dictionary_0.TryGetValue(id.Value, out type);
		}
		type = ECurrencyType.RUB;
		return false;
	}

	// Token: 0x0600C867 RID: 51303 RVA: 0x001FC30B File Offset: 0x001FA50B
	public static ECurrencyType GetCurrencyTypeByName(string name)
	{
		return GClass3130.Dictionary_1[name];
	}

	// Token: 0x0600C868 RID: 51304 RVA: 0x001FC318 File Offset: 0x001FA518
	public static ECurrencyType GetCurrencyTypeById(MongoID id)
	{
		return GClass3130.Dictionary_0[id];
	}

	// Token: 0x0600C869 RID: 51305 RVA: 0x001FC325 File Offset: 0x001FA525
	public static MongoID GetCurrencyId(ECurrencyType currencyType)
	{
		return GClass3130.CurrencyIndex[currencyType].Id;
	}

	// Token: 0x0600C86A RID: 51306 RVA: 0x001FC337 File Offset: 0x001FA537
	[CanBeNull]
	public static string GetCurrencyCharById(MongoID templateId)
	{
		return GClass3130.Dictionary_2[templateId];
	}

	// Token: 0x0600C86B RID: 51307 RVA: 0x001FC344 File Offset: 0x001FA544
	[CanBeNull]
	public static string GetCurrencyChar(ECurrencyType currencyType)
	{
		return GClass3130.CurrencyIndex[currencyType].Char;
	}

	// Token: 0x0600C86C RID: 51308 RVA: 0x001FC356 File Offset: 0x001FA556
	public static string GetCurrencyString(ECurrencyType currencyType)
	{
		return GClass3130.CurrencyIndex[currencyType].Name;
	}

	// Token: 0x0600C86D RID: 51309 RVA: 0x00553748 File Offset: 0x00551948
	public static bool IsValidRagfairCurrency(ECurrencyType currencyType)
	{
		GClass3130.GClass3131 gclass;
		if (!GClass3130.CurrencyIndex.TryGetValue(currencyType, out gclass))
		{
			return false;
		}
		MoneyTemplateClass moneyTemplateClass = Singleton<ItemFactoryClass>.Instance.ItemTemplates[gclass.Id] as MoneyTemplateClass;
		return moneyTemplateClass != null && moneyTemplateClass.IsRagfairCurrency;
	}

	// Token: 0x04009CF2 RID: 40178
	public static readonly MongoID ROUBLE_ID = new MongoID("5449016a4bdc2d6f028b456f");

	// Token: 0x04009CF3 RID: 40179
	public static readonly MongoID DOLLAR_ID = new MongoID("5696686a4bdc2da3298b456a");

	// Token: 0x04009CF4 RID: 40180
	public static readonly MongoID EURO_ID = new MongoID("569668774bdc2da2298b4568");

	// Token: 0x04009CF5 RID: 40181
	public static readonly MongoID GP_ID = new MongoID("5d235b4d86f7742e017bc88a");

	// Token: 0x04009CF6 RID: 40182
	public static readonly MongoID ROUBLE_STACK_ID = new MongoID("544901bf4bdc2ddf018b456d");

	// Token: 0x04009CF7 RID: 40183
	public static readonly Dictionary<ECurrencyType, Color> CurrencyColors = new Dictionary<ECurrencyType, Color>(GClass866<ECurrencyType>.Count, GClass866<ECurrencyType>.EqualityComparer)
	{
		{
			ECurrencyType.RUB,
			Color.white
		},
		{
			ECurrencyType.USD,
			new Color(0.6f, 1f, 0.6f, 1f)
		},
		{
			ECurrencyType.EUR,
			new Color(0.6f, 0.6f, 1f, 1f)
		},
		{
			ECurrencyType.GP,
			Color.white
		}
	};

	// Token: 0x04009CF8 RID: 40184
	public static readonly Dictionary<ECurrencyType, GClass3130.GClass3131> CurrencyIndex = new Dictionary<ECurrencyType, GClass3130.GClass3131>(GClass866<ECurrencyType>.Count, GClass866<ECurrencyType>.EqualityComparer)
	{
		{
			ECurrencyType.RUB,
			new GClass3130.GClass3131(ECurrencyType.RUB, "₽", "RUB", GClass3130.ROUBLE_ID, new List<MongoID>
			{
				GClass3130.ROUBLE_STACK_ID
			})
		},
		{
			ECurrencyType.USD,
			new GClass3130.GClass3131(ECurrencyType.USD, "$", "USD", GClass3130.DOLLAR_ID, null)
		},
		{
			ECurrencyType.EUR,
			new GClass3130.GClass3131(ECurrencyType.EUR, "€", "EUR", GClass3130.EURO_ID, null)
		},
		{
			ECurrencyType.GP,
			new GClass3130.GClass3131(ECurrencyType.GP, "<sprite=0>", "GP", GClass3130.GP_ID, null)
		}
	};

	// Token: 0x04009CF9 RID: 40185
	[NonSerialized]
	public static Dictionary<MongoID, ECurrencyType> Dictionary_0 = new Dictionary<MongoID, ECurrencyType>();

	// Token: 0x04009CFA RID: 40186
	[NonSerialized]
	public static Dictionary<string, ECurrencyType> Dictionary_1 = new Dictionary<string, ECurrencyType>();

	// Token: 0x04009CFB RID: 40187
	[NonSerialized]
	public static Dictionary<MongoID, string> Dictionary_2 = new Dictionary<MongoID, string>();

	// Token: 0x04009CFC RID: 40188
	[NonSerialized]
	public static List<string> List_0 = new List<string>();

	// Token: 0x04009CFD RID: 40189
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x02003122 RID: 12578
	public class GClass3131
	{
		// Token: 0x06013ED2 RID: 81618 RVA: 0x006DECD0 File Offset: 0x006DCED0
		public GClass3131(ECurrencyType type, string character, string name, string id, List<MongoID> fallbackIds = null)
		{
			this.Type = type;
			this.Char = character;
			this.Name = name;
			this.Id = id;
			this.FallbackIds = fallbackIds;
			this.HashSet_0.Add(this.Id);
			if (fallbackIds == null)
			{
				return;
			}
			foreach (MongoID item in fallbackIds)
			{
				this.HashSet_0.Add(item);
			}
		}

		// Token: 0x06013ED3 RID: 81619 RVA: 0x00250877 File Offset: 0x0024EA77
		public bool HasId(MongoID id)
		{
			return this.HashSet_0.Contains(id);
		}

		// Token: 0x040109FE RID: 68094
		public readonly ECurrencyType Type;

		// Token: 0x040109FF RID: 68095
		public readonly string Char;

		// Token: 0x04010A00 RID: 68096
		public readonly string Name;

		// Token: 0x04010A01 RID: 68097
		public readonly MongoID Id;

		// Token: 0x04010A02 RID: 68098
		[CanBeNull]
		public readonly List<MongoID> FallbackIds;

		// Token: 0x04010A03 RID: 68099
		[NonSerialized]
		public HashSet<MongoID> HashSet_0 = new HashSet<MongoID>();
	}
}
