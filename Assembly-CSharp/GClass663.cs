using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001D02 RID: 7426
public class GClass663 : GClass662<GClass663>
{
	// Token: 0x1700274B RID: 10059
	// (get) Token: 0x0600E38C RID: 58252 RVA: 0x0020F47C File Offset: 0x0020D67C
	// (set) Token: 0x0600E38D RID: 58253 RVA: 0x0020F484 File Offset: 0x0020D684
	public PoolManagerClass ObjectFactory { get; set; }

	// Token: 0x0600E38E RID: 58254 RVA: 0x0020F48D File Offset: 0x0020D68D
	public GClass663()
	{
		if (Application.isPlaying)
		{
			return;
		}
		this.Init();
	}

	// Token: 0x0600E38F RID: 58255 RVA: 0x005A1670 File Offset: 0x0059F870
	public void Init()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		this.Int_1 = 1;
		GClass663.smethod_0("Инициализация сервиса предметов", "Загрузка предметов...", 0f);
		this.method_1();
		GClass663.smethod_0("Инициализация сервиса предметов", "Инициализация фабрики предметов...", 0.49f);
		this.method_0();
		GClass663.smethod_0("Инициализация сервиса предметов", "Загрузка пресетов...", 0.5f);
		this.method_2();
		GClass663.smethod_0("Инициализация сервиса предметов", "Cоздание фабрики предметов...", 0.99f);
		this.ObjectFactory = new PoolManagerClass(Singleton<IEasyAssets>.Instance, Singleton<ItemFactoryClass>.Instance.ItemTemplates, null);
		GClass663.smethod_1();
		Debug.Log("EditorItemService initialized");
		this.Bool_0 = false;
	}

	// Token: 0x0600E390 RID: 58256 RVA: 0x005A1728 File Offset: 0x0059F928
	public Item GetItem(string templateId)
	{
		GClass663.Class2704 @class = new GClass663.Class2704();
		@class.templateId = templateId;
		ItemFactoryClass instance = Singleton<ItemFactoryClass>.Instance;
		GClass1405 gclass = this.ItemPresets.Values.FirstOrDefault(new Func<GClass1405, bool>(@class.method_0));
		Item result;
		if (gclass != null)
		{
			if ((result = gclass.Item) != null)
			{
				return result;
			}
		}
		result = instance.CreateItem(MongoID.Generate(true), @class.templateId, null);
		return result;
	}

	// Token: 0x0600E391 RID: 58257 RVA: 0x0020F4AA File Offset: 0x0020D6AA
	public static void smethod_0(string header, string message, float progress)
	{
	}

	// Token: 0x0600E392 RID: 58258 RVA: 0x0020F4AC File Offset: 0x0020D6AC
	public static void smethod_1()
	{
	}

	// Token: 0x0600E393 RID: 58259 RVA: 0x0020F4AE File Offset: 0x0020D6AE
	public void method_0()
	{
		if (!Singleton<ItemFactoryClass>.Instantiated)
		{
			Singleton<ItemFactoryClass>.Create(new ItemFactoryClass(this.ItemTemplates));
		}
	}

	// Token: 0x0600E394 RID: 58260 RVA: 0x005A178C File Offset: 0x0059F98C
	public void method_1()
	{
		GClass1408 itemTemplates = null;
		try
		{
			itemTemplates = GClass861.Load<TextAsset>("TestItemTemplates").text.ParseJsonTo(Array.Empty<JsonConverter>()).data;
		}
		catch (Exception message)
		{
			if (this.Int_1 <= 0)
			{
				this.Bool_0 = false;
				GClass663.smethod_1();
				Debug.LogError(message);
				return;
			}
			this.Int_1--;
			GClass794.LoadTemplates(new List<ETemplateIds>
			{
				ETemplateIds.ItemTemplates
			});
			this.method_1();
			return;
		}
		this.Int_1 = 1;
		this.ItemTemplates = itemTemplates;
	}

	// Token: 0x0600E395 RID: 58261 RVA: 0x005A1820 File Offset: 0x0059FA20
	public void method_2()
	{
		Dictionary<string, GClass1405> itemPresets = null;
		try
		{
			itemPresets = GClass861.Load<TextAsset>("TestItemPresets").text.ParseJsonTo(Array.Empty<JsonConverter>()).data;
		}
		catch (Exception message)
		{
			if (this.Int_1 <= 0)
			{
				this.Bool_0 = false;
				GClass663.smethod_1();
				Debug.LogError(message);
				return;
			}
			this.Int_1--;
			GClass794.LoadTemplates(new List<ETemplateIds>
			{
				ETemplateIds.Presets
			});
			this.method_2();
			return;
		}
		this.Int_1 = 1;
		this.ItemPresets = itemPresets;
	}

	// Token: 0x0400ABEF RID: 44015
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400ABF0 RID: 44016
	public GClass1408 ItemTemplates;

	// Token: 0x0400ABF1 RID: 44017
	public Dictionary<string, GClass1405> ItemPresets;

	// Token: 0x0400ABF2 RID: 44018
	[NonSerialized]
	public int Int_1 = 1;

	// Token: 0x0400ABF3 RID: 44019
	[CompilerGenerated]
	[NonSerialized]
	public PoolManagerClass PoolManagerClass;

	// Token: 0x0400ABF4 RID: 44020
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02003378 RID: 13176
	[CompilerGenerated]
	public class Class2704
	{
		// Token: 0x0601486C RID: 84076 RVA: 0x00256D9C File Offset: 0x00254F9C
		public bool method_0(GClass1405 preset)
		{
			return preset.Id == this.templateId;
		}

		// Token: 0x040112F7 RID: 70391
		public string templateId;
	}
}
