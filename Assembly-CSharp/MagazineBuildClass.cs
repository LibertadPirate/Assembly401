using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;

// Token: 0x0200151A RID: 5402
public class MagazineBuildClass
{
	// Token: 0x17001A1E RID: 6686
	// (get) Token: 0x0600ABCC RID: 43980 RVA: 0x001EA3E3 File Offset: 0x001E85E3
	public IEnumerable<MagazineBuildPresetClass> Presets
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x0600ABCD RID: 43981 RVA: 0x00500CCC File Offset: 0x004FEECC
	public MagazineBuildClass(ISession session, List<MagazineBuildPresetClass> presets)
	{
		this.ISession = session;
		this.List_0 = presets;
		Dictionary<MongoID, AmmoItemClass> dictionary = new Dictionary<MongoID, AmmoItemClass>();
		this.IreadOnlyDictionary_0 = dictionary;
		Dictionary<string, List<AmmoItemClass>> dictionary2 = new Dictionary<string, List<AmmoItemClass>>();
		this.IreadOnlyDictionary_1 = dictionary2;
		foreach (AmmoTemplate ammoTemplate in Singleton<ItemFactoryClass>.Instance.ItemTemplates.Values.OfType<AmmoTemplate>())
		{
			AmmoItemClass ammoItemClass = new AmmoItemClass(ammoTemplate._id, ammoTemplate);
			string caliber = ammoItemClass.AmmoTemplate.Caliber;
			dictionary.Add(ammoTemplate._id, ammoItemClass);
			List<AmmoItemClass> list;
			if (!dictionary2.TryGetValue(caliber, out list))
			{
				list = new List<AmmoItemClass>();
				dictionary2.Add(caliber, list);
			}
			list.Add(ammoItemClass);
		}
	}

	// Token: 0x0600ABCE RID: 43982 RVA: 0x001EA3EB File Offset: 0x001E85EB
	public AmmoTemplate GetAmmoTemplate(MongoID templateId)
	{
		return this.GetAmmoByTemplate(templateId).AmmoTemplate;
	}

	// Token: 0x0600ABCF RID: 43983 RVA: 0x001EA3F9 File Offset: 0x001E85F9
	public AmmoItemClass GetAmmoByTemplate(MongoID templateId)
	{
		return this.IreadOnlyDictionary_0[templateId];
	}

	// Token: 0x0600ABD0 RID: 43984 RVA: 0x001EA407 File Offset: 0x001E8607
	public IEnumerable<AmmoItemClass> GetAvailableAmmo(string caliber)
	{
		MagazineBuildClass.Class2076 @class = new MagazineBuildClass.Class2076(-2);
		@class.MagazineBuildClass = this;
		@class.string_1 = caliber;
		return @class;
	}

	// Token: 0x0600ABD1 RID: 43985 RVA: 0x00500DB0 File Offset: 0x004FEFB0
	public IEnumerable<string> GetAvailableCalibers()
	{
		foreach (AmmoItemClass ammoItemClass in this.GetAvailableAmmo(null))
		{
			this.HashSet_0.Add(ammoItemClass.AmmoTemplate.Caliber);
		}
		return this.HashSet_0;
	}

	// Token: 0x0600ABD2 RID: 43986 RVA: 0x00500E18 File Offset: 0x004FF018
	public MagazineBuildPresetClass CreateNewPreset()
	{
		string defaultPresetName = this.GetDefaultPresetName();
		return new MagazineBuildPresetClass(new MongoID(this.ISession.Profile), defaultPresetName);
	}

	// Token: 0x0600ABD3 RID: 43987 RVA: 0x00500E44 File Offset: 0x004FF044
	public string GetDefaultPresetName()
	{
		string text = "MAGAZINE LOADOUT";
		int num = 1;
		MagazineBuildPresetClass magazineBuildPresetClass;
		while (this.TryFindPresetByName(text, out magazineBuildPresetClass))
		{
			num++;
			text = string.Format("{0} {1}", "MAGAZINE LOADOUT", num);
		}
		return text;
	}

	// Token: 0x0600ABD4 RID: 43988 RVA: 0x00500E84 File Offset: 0x004FF084
	public bool TryFindPresetByName(string name, out MagazineBuildPresetClass preset)
	{
		foreach (MagazineBuildPresetClass magazineBuildPresetClass in this.List_0)
		{
			if (!(magazineBuildPresetClass.Name != name))
			{
				preset = magazineBuildPresetClass;
				return true;
			}
		}
		preset = null;
		return false;
	}

	// Token: 0x0600ABD5 RID: 43989 RVA: 0x00500EEC File Offset: 0x004FF0EC
	public bool TryFindPresetById(MongoID id, out MagazineBuildPresetClass preset)
	{
		foreach (MagazineBuildPresetClass magazineBuildPresetClass in this.List_0)
		{
			if (!(magazineBuildPresetClass.Id != id))
			{
				preset = magazineBuildPresetClass;
				return true;
			}
		}
		preset = null;
		return false;
	}

	// Token: 0x0600ABD6 RID: 43990 RVA: 0x00500F54 File Offset: 0x004FF154
	public Task<IResult> SavePreset(MagazineBuildPresetClass preset, bool rename)
	{
		MagazineBuildClass.Struct786 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.MagazineBuildClass = this;
		@struct.preset = preset;
		@struct.rename = rename;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MagazineBuildClass.Struct786>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600ABD7 RID: 43991 RVA: 0x00500FA8 File Offset: 0x004FF1A8
	public Task<IResult> DeletePreset(MongoID presetId)
	{
		MagazineBuildClass.Struct785 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.MagazineBuildClass = this;
		@struct.presetId = presetId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MagazineBuildClass.Struct785>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600ABD8 RID: 43992 RVA: 0x00500FF4 File Offset: 0x004FF1F4
	public void SearchBuildOnRagfair(BuildItemSearchValue buildSearch)
	{
		this.ISession.RagFair.CancellableFilters.Store();
		this.ISession.RagFair.CancellableFilters.Clear();
		this.ISession.RagFair.ExternalRagfairSearch(new GClass3943(EFilterType.BuildItems, buildSearch, true));
	}

	// Token: 0x0600ABD9 RID: 43993 RVA: 0x00501044 File Offset: 0x004FF244
	public static GStruct156<Item> TryFindPresetSource(Item selectedItem)
	{
		AmmoItemClass ammoItemClass = selectedItem as AmmoItemClass;
		if (ammoItemClass != null)
		{
			return ammoItemClass;
		}
		Weapon weapon = selectedItem as Weapon;
		MagazineItemClass magazineItemClass = (weapon != null) ? weapon.GetCurrentMagazine() : (selectedItem as MagazineItemClass);
		if (magazineItemClass != null && !(magazineItemClass is CylinderMagazineItemClass) && magazineItemClass.GetRootMergedItem().Parent.Container is StashGridClass)
		{
			return magazineItemClass;
		}
		return new MagazineBuildClass.Class1022(selectedItem);
	}

	// Token: 0x0600ABDA RID: 43994 RVA: 0x001EA41E File Offset: 0x001E861E
	public static string GetCaliberName(string caliber)
	{
		return Regex.Replace(caliber, "caliber", "", RegexOptions.IgnoreCase);
	}

	// Token: 0x04008A36 RID: 35382
	public const int MAX_PRESETS_COUNT = 30;

	// Token: 0x04008A37 RID: 35383
	public const int MAX_PRESETS_PER_CALIBER_COUNT = 5;

	// Token: 0x04008A38 RID: 35384
	[NonSerialized]
	public const string String_0 = "MAGAZINE LOADOUT";

	// Token: 0x04008A39 RID: 35385
	public Action<MagazineBuildPresetClass> OnPresetAdded;

	// Token: 0x04008A3A RID: 35386
	public Action<MagazineBuildPresetClass> OnPresetRemoved;

	// Token: 0x04008A3B RID: 35387
	[NonSerialized]
	public ISession ISession;

	// Token: 0x04008A3C RID: 35388
	[NonSerialized]
	public List<MagazineBuildPresetClass> List_0;

	// Token: 0x04008A3D RID: 35389
	[NonSerialized]
	public IReadOnlyDictionary<MongoID, AmmoItemClass> IreadOnlyDictionary_0;

	// Token: 0x04008A3E RID: 35390
	[NonSerialized]
	public IReadOnlyDictionary<string, List<AmmoItemClass>> IreadOnlyDictionary_1;

	// Token: 0x04008A3F RID: 35391
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x02002EC1 RID: 11969
	public class Class1022 : Error
	{
		// Token: 0x06013712 RID: 79634 RVA: 0x0024B286 File Offset: 0x00249486
		public Class1022(Item item)
		{
			this.Item_0 = item;
		}

		// Token: 0x06013713 RID: 79635 RVA: 0x0024B295 File Offset: 0x00249495
		public override string ToString()
		{
			return string.Format("Invalid MagPreset source: {0}", this.Item_0);
		}

		// Token: 0x040102F7 RID: 66295
		[NonSerialized]
		public Item Item_0;
	}
}
