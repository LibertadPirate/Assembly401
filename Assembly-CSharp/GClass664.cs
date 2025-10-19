using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001D07 RID: 7431
public class GClass664 : GClass662<GClass664>
{
	// Token: 0x17002751 RID: 10065
	// (get) Token: 0x0600E3B2 RID: 58290 RVA: 0x0020F6A6 File Offset: 0x0020D8A6
	// (set) Token: 0x0600E3B3 RID: 58291 RVA: 0x0020F6AE File Offset: 0x0020D8AE
	public List<LootPointTemplate> LootSets { get; set; }

	// Token: 0x17002752 RID: 10066
	// (get) Token: 0x0600E3B4 RID: 58292 RVA: 0x0020F6B7 File Offset: 0x0020D8B7
	public Dictionary<string, LootPointTemplate> LootSetsPerId { get; } = new Dictionary<string, LootPointTemplate>();

	// Token: 0x17002753 RID: 10067
	// (get) Token: 0x0600E3B5 RID: 58293 RVA: 0x0020F6BF File Offset: 0x0020D8BF
	// (set) Token: 0x0600E3B6 RID: 58294 RVA: 0x0020F6C7 File Offset: 0x0020D8C7
	public Texture LootPointTexture { get; set; }

	// Token: 0x17002754 RID: 10068
	// (get) Token: 0x0600E3B7 RID: 58295 RVA: 0x0020F6D0 File Offset: 0x0020D8D0
	// (set) Token: 0x0600E3B8 RID: 58296 RVA: 0x0020F6D8 File Offset: 0x0020D8D8
	public bool Initialized { get; set; }

	// Token: 0x17002755 RID: 10069
	// (get) Token: 0x0600E3B9 RID: 58297 RVA: 0x0020F6E1 File Offset: 0x0020D8E1
	// (set) Token: 0x0600E3BA RID: 58298 RVA: 0x0020F6E9 File Offset: 0x0020D8E9
	public List<GClass3714> ItemTemplatesTree { get; set; }

	// Token: 0x17002756 RID: 10070
	// (get) Token: 0x0600E3BB RID: 58299 RVA: 0x0020F6F2 File Offset: 0x0020D8F2
	// (set) Token: 0x0600E3BC RID: 58300 RVA: 0x0020F6FA File Offset: 0x0020D8FA
	public List<GClass3714> ItemPresetsTree { get; set; }

	// Token: 0x0600E3BD RID: 58301 RVA: 0x0020F703 File Offset: 0x0020D903
	public GClass664()
	{
		this.Init(true);
	}

	// Token: 0x0600E3BE RID: 58302 RVA: 0x005A1CDC File Offset: 0x0059FEDC
	public void Init(bool forceInitialize)
	{
		if (this.Bool_0)
		{
			return;
		}
		if (forceInitialize)
		{
			this.Int_1 = 1;
		}
		if (this.Int_1 <= 0)
		{
			return;
		}
		this.Int_1--;
		this.Bool_0 = true;
		try
		{
			GClass664.smethod_0("Инициализация сервиса точек лута", "Загрузка предметов...", 0f);
			this.Gclass663_0 = GClass662<GClass663>.Instance;
			GClass664.smethod_0("Инициализация сервиса точек лута", "Загрузка графики...", 0.89f);
			this.LootPointTexture = Resources.Load<Texture>("loot_point_icon");
			GClass664.smethod_0("Инициализация сервиса точек лута", "Загрузка наборов лута...", 0.9f);
			this.method_0();
			GClass664.smethod_0("Инициализация сервиса точек лута", "Инициализация иерархии предметов...", 0.99f);
			this.method_1();
			this.method_2();
		}
		catch (Exception message)
		{
			this.Initialized = false;
			Debug.LogError(message);
			return;
		}
		finally
		{
			this.Bool_0 = false;
			GClass664.smethod_1();
		}
		this.Initialized = true;
	}

	// Token: 0x0600E3BF RID: 58303 RVA: 0x0020F724 File Offset: 0x0020D924
	public static void smethod_0(string header, string message, float progress)
	{
	}

	// Token: 0x0600E3C0 RID: 58304 RVA: 0x0020F726 File Offset: 0x0020D926
	public static void smethod_1()
	{
	}

	// Token: 0x0600E3C1 RID: 58305 RVA: 0x005A1DD8 File Offset: 0x0059FFD8
	public void method_0()
	{
		string address = BackendConfigAbstractClass.BackendUrl + "/api/loot/sets";
		GClass846 gclass = new GClass845
		{
			Encoding = Encoding.UTF8
		}.DownloadString(address).ParseJsonTo(Array.Empty<JsonConverter>());
		this.LootSets = gclass.JToken["data"].ToString().ParseJsonTo(Array.Empty<JsonConverter>());
		this.LootSetsPerId.Clear();
		foreach (LootPointTemplate lootPointTemplate in this.LootSets)
		{
			this.LootSetsPerId[lootPointTemplate.Id] = lootPointTemplate;
		}
	}

	// Token: 0x0600E3C2 RID: 58306 RVA: 0x005A1E98 File Offset: 0x005A0098
	public void method_1()
	{
		GClass664.Class2707 @class = new GClass664.Class2707();
		GClass1408 itemTemplates = this.Gclass663_0.ItemTemplates;
		@class.nodes = itemTemplates.ToDictionary(new Func<KeyValuePair<MongoID, ItemTemplate>, MongoID>(GClass664.Class2706.class2706_0.method_0), new Func<KeyValuePair<MongoID, ItemTemplate>, GClass3714>(GClass664.Class2706.class2706_0.method_1));
		foreach (KeyValuePair<MongoID, GClass3714> keyValuePair in @class.nodes)
		{
			MongoID? parentId = keyValuePair.Value.Template.ParentId;
			if (parentId != null)
			{
				GClass3714 gclass;
				if (@class.nodes.TryGetValue(parentId.Value, out gclass))
				{
					gclass.Children.Add(keyValuePair.Value);
				}
				else
				{
					string str = "Parent it not found in nodes: (";
					MongoID? mongoID = parentId;
					Debug.LogError(str + ((mongoID != null) ? mongoID.GetValueOrDefault() : null) + ")");
				}
			}
		}
		this.ItemTemplatesTree = itemTemplates.Where(new Func<KeyValuePair<MongoID, ItemTemplate>, bool>(GClass664.Class2706.class2706_0.method_2)).Select(new Func<KeyValuePair<MongoID, ItemTemplate>, GClass3714>(@class.method_0)).ToList<GClass3714>();
	}

	// Token: 0x0600E3C3 RID: 58307 RVA: 0x005A1FFC File Offset: 0x005A01FC
	public void method_2()
	{
		Dictionary<string, GClass1405> itemPresets = this.Gclass663_0.ItemPresets;
		GClass3714 gclass = new GClass3714
		{
			Template = new ItemTemplate(),
			Id = "PresetTemplateId",
			Name = "Preset"
		};
		Dictionary<string, GClass3714> dictionary = new Dictionary<string, GClass3714>();
		foreach (GClass1405 gclass2 in itemPresets.Values)
		{
			Item item = gclass2.Item;
			string id = gclass2.Id;
			string name = gclass2.Name;
			if (item == null)
			{
				Debug.LogError("Can't create LootPoint (Item is null) for preset with id: " + id + "; name: " + name);
			}
			else
			{
				GClass3714 value = new GClass3714
				{
					Template = item.Template,
					Id = id,
					Name = name
				};
				dictionary.Add(id, value);
			}
		}
		IEnumerable<MongoID> enumerable = dictionary.Select(new Func<KeyValuePair<string, GClass3714>, MongoID>(GClass664.Class2706.class2706_0.method_3)).Distinct<MongoID>();
		Dictionary<MongoID, GClass3714> dictionary2 = new Dictionary<MongoID, GClass3714>();
		using (IEnumerator<MongoID> enumerator2 = enumerable.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				GClass664.Class2708 @class = new GClass664.Class2708();
				@class.id = enumerator2.Current;
				GClass3714 value2 = new GClass3714
				{
					Template = new ItemTemplate(@class.id),
					Id = @class.id,
					Name = dictionary.FirstOrDefault(new Func<KeyValuePair<string, GClass3714>, bool>(@class.method_0)).Value.Template.ShortName
				};
				dictionary2.Add(@class.id, value2);
			}
		}
		foreach (KeyValuePair<MongoID, GClass3714> keyValuePair in dictionary2)
		{
			MongoID mongoID;
			GClass3714 gclass3;
			keyValuePair.Deconstruct(out mongoID, out gclass3);
			MongoID b = mongoID;
			GClass3714 gclass4 = gclass3;
			gclass.Children.Add(gclass4);
			foreach (KeyValuePair<string, GClass3714> keyValuePair2 in dictionary)
			{
				string text;
				keyValuePair2.Deconstruct(out text, out gclass3);
				GClass3714 gclass5 = gclass3;
				if (gclass5.Template._id == b)
				{
					gclass4.Children.Add(gclass5);
				}
			}
		}
		this.ItemPresetsTree = new List<GClass3714>
		{
			gclass
		};
	}

	// Token: 0x0400AC04 RID: 44036
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400AC05 RID: 44037
	[NonSerialized]
	public const string String_0 = "loot_point_icon";

	// Token: 0x0400AC06 RID: 44038
	[NonSerialized]
	public const string String_1 = "";

	// Token: 0x0400AC07 RID: 44039
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400AC08 RID: 44040
	[NonSerialized]
	public GClass663 Gclass663_0;

	// Token: 0x0400AC09 RID: 44041
	[NonSerialized]
	public int Int_1 = 1;

	// Token: 0x0400AC0A RID: 44042
	[CompilerGenerated]
	[NonSerialized]
	public List<LootPointTemplate> List_0;

	// Token: 0x0400AC0B RID: 44043
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<string, LootPointTemplate> Dictionary_0;

	// Token: 0x0400AC0C RID: 44044
	[CompilerGenerated]
	[NonSerialized]
	public Texture Texture_0;

	// Token: 0x0400AC0D RID: 44045
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400AC0E RID: 44046
	[CompilerGenerated]
	[NonSerialized]
	public List<GClass3714> List_1;

	// Token: 0x0400AC0F RID: 44047
	[CompilerGenerated]
	[NonSerialized]
	public List<GClass3714> List_2;

	// Token: 0x0200337A RID: 13178
	[CompilerGenerated]
	[Serializable]
	public class Class2706
	{
		// Token: 0x06014873 RID: 84083 RVA: 0x00256DF6 File Offset: 0x00254FF6
		public MongoID method_0(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return x.Key;
		}

		// Token: 0x06014874 RID: 84084 RVA: 0x00256DFF File Offset: 0x00254FFF
		public GClass3714 method_1(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return new GClass3714
			{
				Template = x.Value,
				Id = x.Value._id,
				Name = x.Value._name
			};
		}

		// Token: 0x06014875 RID: 84085 RVA: 0x006F1154 File Offset: 0x006EF354
		public bool method_2(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return x.Value.ParentId == null;
		}

		// Token: 0x06014876 RID: 84086 RVA: 0x00256E3C File Offset: 0x0025503C
		public MongoID method_3(KeyValuePair<string, GClass3714> x)
		{
			return x.Value.Template._id;
		}

		// Token: 0x040112FB RID: 70395
		public static readonly GClass664.Class2706 class2706_0 = new GClass664.Class2706();

		// Token: 0x040112FC RID: 70396
		public static Func<KeyValuePair<MongoID, ItemTemplate>, MongoID> func_0;

		// Token: 0x040112FD RID: 70397
		public static Func<KeyValuePair<MongoID, ItemTemplate>, GClass3714> func_1;

		// Token: 0x040112FE RID: 70398
		public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> func_2;

		// Token: 0x040112FF RID: 70399
		public static Func<KeyValuePair<string, GClass3714>, MongoID> func_3;
	}

	// Token: 0x0200337B RID: 13179
	[CompilerGenerated]
	public class Class2707
	{
		// Token: 0x06014878 RID: 84088 RVA: 0x00256E57 File Offset: 0x00255057
		public GClass3714 method_0(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return this.nodes[x.Key];
		}

		// Token: 0x04011300 RID: 70400
		public Dictionary<MongoID, GClass3714> nodes;
	}

	// Token: 0x0200337C RID: 13180
	[CompilerGenerated]
	public class Class2708
	{
		// Token: 0x0601487A RID: 84090 RVA: 0x00256E73 File Offset: 0x00255073
		public bool method_0(KeyValuePair<string, GClass3714> x)
		{
			return x.Value.Template._id == this.id;
		}

		// Token: 0x04011301 RID: 70401
		public MongoID id;
	}
}
