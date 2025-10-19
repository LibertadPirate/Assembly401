using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT;
using EFT.Builds;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x0200151B RID: 5403
public class MagazineBuildPresetClass : GInterface267
{
	// Token: 0x14000294 RID: 660
	// (add) Token: 0x0600ABDB RID: 43995 RVA: 0x005010B0 File Offset: 0x004FF2B0
	// (remove) Token: 0x0600ABDC RID: 43996 RVA: 0x005010E8 File Offset: 0x004FF2E8
	public event Action<int> OnItemChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.action_0;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = this.action_0;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000295 RID: 661
	// (add) Token: 0x0600ABDD RID: 43997 RVA: 0x00501120 File Offset: 0x004FF320
	// (remove) Token: 0x0600ABDE RID: 43998 RVA: 0x00501158 File Offset: 0x004FF358
	public event Action OnNameChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000296 RID: 662
	// (add) Token: 0x0600ABDF RID: 43999 RVA: 0x00501190 File Offset: 0x004FF390
	// (remove) Token: 0x0600ABE0 RID: 44000 RVA: 0x005011C8 File Offset: 0x004FF3C8
	public event Action OnCaliberChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000297 RID: 663
	// (add) Token: 0x0600ABE1 RID: 44001 RVA: 0x00501200 File Offset: 0x004FF400
	// (remove) Token: 0x0600ABE2 RID: 44002 RVA: 0x00501238 File Offset: 0x004FF438
	public event Action OnCompositionChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001A1F RID: 6687
	// (get) Token: 0x0600ABE3 RID: 44003 RVA: 0x001EA431 File Offset: 0x001E8631
	[JsonProperty("Id")]
	public MongoID Id { get; }

	// Token: 0x17001A20 RID: 6688
	// (get) Token: 0x0600ABE4 RID: 44004 RVA: 0x001EA439 File Offset: 0x001E8639
	// (set) Token: 0x0600ABE5 RID: 44005 RVA: 0x001EA441 File Offset: 0x001E8641
	[JsonProperty("Name")]
	public string Name { get; set; }

	// Token: 0x17001A21 RID: 6689
	// (get) Token: 0x0600ABE6 RID: 44006 RVA: 0x001EA44A File Offset: 0x001E864A
	// (set) Token: 0x0600ABE7 RID: 44007 RVA: 0x001EA452 File Offset: 0x001E8652
	[JsonProperty("Caliber")]
	public string Caliber { get; set; }

	// Token: 0x17001A22 RID: 6690
	// (get) Token: 0x0600ABE8 RID: 44008 RVA: 0x001EA45B File Offset: 0x001E865B
	// (set) Token: 0x0600ABE9 RID: 44009 RVA: 0x001EA463 File Offset: 0x001E8663
	[JsonIgnore]
	public EEquipmentBuildType BuildType { get; set; }

	// Token: 0x17001A23 RID: 6691
	// (get) Token: 0x0600ABEA RID: 44010 RVA: 0x001EA46C File Offset: 0x001E866C
	[JsonProperty("Items")]
	public IReadOnlyList<MagazineBuildPresetClass.GClass2578> Items
	{
		get
		{
			return this.Gclass2578_0;
		}
	}

	// Token: 0x17001A24 RID: 6692
	// (get) Token: 0x0600ABEB RID: 44011 RVA: 0x001EA474 File Offset: 0x001E8674
	[JsonIgnore]
	public IEnumerable<MagazineBuildPresetClass.GClass2578> Bottom
	{
		get
		{
			MagazineBuildPresetClass.Class2078 @class = new MagazineBuildPresetClass.Class2078(-2);
			@class.MagazineBuildPresetClass = this;
			return @class;
		}
	}

	// Token: 0x17001A25 RID: 6693
	// (get) Token: 0x0600ABEC RID: 44012 RVA: 0x001EA484 File Offset: 0x001E8684
	[JsonIgnore]
	public IEnumerable<MagazineBuildPresetClass.GClass2578> Loop
	{
		get
		{
			MagazineBuildPresetClass.Class2079 @class = new MagazineBuildPresetClass.Class2079(-2);
			@class.MagazineBuildPresetClass = this;
			return @class;
		}
	}

	// Token: 0x17001A26 RID: 6694
	// (get) Token: 0x0600ABED RID: 44013 RVA: 0x001EA494 File Offset: 0x001E8694
	[JsonIgnore]
	public IEnumerable<MagazineBuildPresetClass.GClass2578> Top
	{
		get
		{
			MagazineBuildPresetClass.Class2080 @class = new MagazineBuildPresetClass.Class2080(-2);
			@class.MagazineBuildPresetClass = this;
			return @class;
		}
	}

	// Token: 0x17001A27 RID: 6695
	// (get) Token: 0x0600ABEE RID: 44014 RVA: 0x001EA4A4 File Offset: 0x001E86A4
	// (set) Token: 0x0600ABEF RID: 44015 RVA: 0x00501270 File Offset: 0x004FF470
	[JsonProperty("TopCount")]
	public int TopCount
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			if (value < 0 || value >= 5)
			{
				Debug.LogError(string.Format("[{0} error] Top loop index is out of range ({1})", "MagPreset", value));
				return;
			}
			this.Int_0 = value;
			if (this.Int_0 + this.Int_1 >= 5)
			{
				this.Int_1 = 5 - this.Int_0 - 1;
			}
			Action action = this.action_3;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x17001A28 RID: 6696
	// (get) Token: 0x0600ABF0 RID: 44016 RVA: 0x001EA4AC File Offset: 0x001E86AC
	// (set) Token: 0x0600ABF1 RID: 44017 RVA: 0x005012D8 File Offset: 0x004FF4D8
	[JsonProperty("BottomCount")]
	public int BottomCount
	{
		get
		{
			return this.Int_1;
		}
		set
		{
			if (value < 0 || value >= 5)
			{
				Debug.LogError(string.Format("[{0} error] Bottom loop index is out of range ({1})", "MagPreset", value));
				return;
			}
			this.Int_1 = value;
			if (this.Int_0 + this.Int_1 >= 5)
			{
				this.Int_0 = 5 - this.Int_1 - 1;
			}
			Action action = this.action_3;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600ABF2 RID: 44018 RVA: 0x001EA4B4 File Offset: 0x001E86B4
	public MagazineBuildPresetClass(MongoID id, string name)
	{
		this.Id = id;
		this.Name = name;
		this.BuildType = EEquipmentBuildType.Custom;
		this.Gclass2578_0 = Enumerable.Repeat<MagazineBuildPresetClass.GClass2578>(null, 5).ToArray<MagazineBuildPresetClass.GClass2578>();
	}

	// Token: 0x0600ABF3 RID: 44019 RVA: 0x001EA4F1 File Offset: 0x001E86F1
	[JsonConstructor]
	public MagazineBuildPresetClass([JsonProperty("Id")] MongoID id, [JsonProperty("Name")] string name, [JsonProperty("Caliber")] string caliber, [JsonProperty("BuildType")] EEquipmentBuildType buildType, [JsonProperty("Items")] MagazineBuildPresetClass.GClass2578[] items)
	{
		this.Id = id;
		this.Name = name;
		this.Caliber = caliber;
		this.BuildType = buildType;
		this.Gclass2578_0 = items;
	}

	// Token: 0x0600ABF4 RID: 44020 RVA: 0x00501340 File Offset: 0x004FF540
	public void SetItem(AmmoTemplate template, ushort count, int index)
	{
		string caliber = template.Caliber;
		if (!this.Caliber.IsNullOrEmpty() && caliber != this.Caliber)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"Wrong caliber: \"",
				caliber,
				"\" instead of \"",
				this.Caliber,
				"\""
			}));
			return;
		}
		if (this.Caliber.IsNullOrEmpty())
		{
			this.SetCaliber(template.Caliber);
		}
		this.Gclass2578_0[index] = new MagazineBuildPresetClass.GClass2578(template._id, count);
		Action<int> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(index);
	}

	// Token: 0x0600ABF5 RID: 44021 RVA: 0x005013E4 File Offset: 0x004FF5E4
	public void RemoveItem(int index)
	{
		if (this.Gclass2578_0[index] == null)
		{
			return;
		}
		this.Gclass2578_0[index] = null;
		bool flag = false;
		foreach (MagazineBuildPresetClass.GClass2578 gclass in this.Gclass2578_0)
		{
			flag |= (gclass != null);
		}
		Action<int> action = this.action_0;
		if (action != null)
		{
			action(index);
		}
		if (!flag)
		{
			this.SetCaliber(null);
		}
	}

	// Token: 0x0600ABF6 RID: 44022 RVA: 0x00501444 File Offset: 0x004FF644
	public void SetCaliber(string caliber)
	{
		if (caliber == this.Caliber)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			this.RemoveItem(i);
		}
		this.Caliber = caliber;
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600ABF7 RID: 44023 RVA: 0x0050148C File Offset: 0x004FF68C
	public GStruct155 SetName(string name, bool forced = false)
	{
		if (name == this.Name)
		{
			return default(GStruct155);
		}
		Error error = null;
		if (name.Length < MagazineBuildPresetClass.NameLengthRange.start)
		{
			name = "InvalidName (" + name + ")";
			error = new MagazineBuildPresetClass.Class1024(name);
		}
		else if (name.Length > MagazineBuildPresetClass.NameLengthRange.length)
		{
			name = name.Substring(0, MagazineBuildPresetClass.NameLengthRange.length);
			error = new MagazineBuildPresetClass.Class1024(name);
		}
		if (error != null && !forced)
		{
			return error;
		}
		if (name != this.Name)
		{
			this.Name = name;
			Action action = this.action_1;
			if (action != null)
			{
				action();
			}
		}
		if (error != null)
		{
			return error;
		}
		return default(GStruct155);
	}

	// Token: 0x0600ABF8 RID: 44024 RVA: 0x00501558 File Offset: 0x004FF758
	[OnDeserialized]
	public void method_0(StreamingContext context)
	{
		GStruct155 gstruct = this.SetName(this.Name, true);
		if (gstruct.Failed)
		{
			Debug.LogError(gstruct.ToString());
		}
		if (!this.Caliber.IsNullOrEmpty() && this.Caliber.Length > MagazineBuildPresetClass.NameLengthRange.length)
		{
			this.Caliber = this.Caliber.Substring(0, MagazineBuildPresetClass.NameLengthRange.length);
		}
		int num = this.Gclass2578_0.Length;
		if (num == 5)
		{
			return;
		}
		List<MagazineBuildPresetClass.GClass2578> list = this.Gclass2578_0.ToList<MagazineBuildPresetClass.GClass2578>();
		if (num < 5)
		{
			list.AddRange(Enumerable.Repeat<MagazineBuildPresetClass.GClass2578>(null, 5 - num));
		}
		else
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (list[i] == null)
				{
					list.RemoveAt(i);
					if (list.Count == 5)
					{
						break;
					}
				}
			}
			if (list.Count > 5)
			{
				list.RemoveRange(5, list.Count - 5);
			}
		}
		this.Gclass2578_0 = list.ToArray();
		if (this.Loop.All(new Func<MagazineBuildPresetClass.GClass2578, bool>(MagazineBuildPresetClass.Class2077.class2077_0.method_0)))
		{
			Debug.LogError("[MagPreset deserialization error] Loop does not contain items.");
		}
	}

	// Token: 0x0600ABF9 RID: 44025 RVA: 0x00501684 File Offset: 0x004FF884
	public Task<GStruct155> Apply(IReadOnlyCollection<MagazineItemClass> magazines, InventoryController inventoryController)
	{
		MagazineBuildPresetClass.Struct788 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct155>.Create();
		@struct.MagazineBuildPresetClass = this;
		@struct.magazines = magazines;
		@struct.inventoryController = inventoryController;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MagazineBuildPresetClass.Struct788>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600ABFA RID: 44026 RVA: 0x005016D8 File Offset: 0x004FF8D8
	public IReadOnlyDictionary<MongoID, int> FindMissingItems(IReadOnlyCollection<MagazineItemClass> magazines, Inventory inventory)
	{
		List<CompoundItem> containers = MagazineBuildPresetClass.smethod_0(inventory);
		Dictionary<MongoID, int> result;
		this.method_2(magazines, containers, out result);
		return result;
	}

	// Token: 0x0600ABFB RID: 44027 RVA: 0x001EA52C File Offset: 0x001E872C
	public IEnumerable<MagazineBuildPresetClass.GClass2578> method_1(MagazineItemClass magazine)
	{
		return this.method_3(magazine);
	}

	// Token: 0x0600ABFC RID: 44028 RVA: 0x005016F8 File Offset: 0x004FF8F8
	public static List<CompoundItem> smethod_0(Inventory inventory)
	{
		StashItemClass stash = inventory.Stash;
		InventoryEquipment equipment = inventory.Equipment;
		SortingTableItemClass sortingTable = inventory.SortingTable;
		MagazineBuildPresetClass.List_0.Clear();
		if (stash != null)
		{
			MagazineBuildPresetClass.List_0.Add(stash);
		}
		if (sortingTable != null)
		{
			MagazineBuildPresetClass.List_0.Add(sortingTable);
		}
		if (MagazineBuildPresetClass.List_0.Count == 0)
		{
			MagazineBuildPresetClass.List_0.Add(equipment);
		}
		return MagazineBuildPresetClass.List_0;
	}

	// Token: 0x0600ABFD RID: 44029 RVA: 0x0050175C File Offset: 0x004FF95C
	public Dictionary<MongoID, List<Item>> method_2(IEnumerable<MagazineItemClass> magazines, IEnumerable<CompoundItem> containers, out Dictionary<MongoID, int> missingItems)
	{
		MagazineBuildPresetClass.Dictionary_0.Clear();
		foreach (List<Item> list in MagazineBuildPresetClass.Dictionary_1.Values)
		{
			list.Clear();
		}
		IEnumerable<MagazineBuildPresetClass.GClass2578> enumerable = Enumerable.Empty<MagazineBuildPresetClass.GClass2578>();
		foreach (MagazineItemClass magazine in magazines)
		{
			IEnumerable<MagazineBuildPresetClass.GClass2578> second = this.method_1(magazine);
			enumerable = enumerable.Concat(second);
		}
		foreach (MagazineBuildPresetClass.GClass2578 gclass in enumerable)
		{
			int num;
			MagazineBuildPresetClass.Dictionary_0.TryGetValue(gclass.TemplateId, out num);
			num += (int)gclass.Count;
			MagazineBuildPresetClass.Dictionary_0[gclass.TemplateId] = num;
		}
		IEnumerable<Item> first = magazines.SelectMany(new Func<MagazineItemClass, IEnumerable<Item>>(MagazineBuildPresetClass.Class2077.class2077_0.method_3));
		IEnumerable<Item> second2 = containers.SelectMany(new Func<CompoundItem, IEnumerable<Item>>(GClass3380.GetNotMergedItems));
		foreach (Item item in first.Concat(second2))
		{
			if (MagazineBuildPresetClass.Dictionary_0.Count == 0)
			{
				break;
			}
			if (item.PinLockState != EItemPinLockState.Locked)
			{
				MongoID templateId = item.TemplateId;
				if (MagazineBuildPresetClass.Dictionary_0.ContainsKey(templateId))
				{
					List<Item> list2;
					if (!MagazineBuildPresetClass.Dictionary_1.TryGetValue(templateId, out list2))
					{
						list2 = new List<Item>(1);
						MagazineBuildPresetClass.Dictionary_1[templateId] = list2;
					}
					list2.Add(item);
					Dictionary<MongoID, int> dictionary_ = MagazineBuildPresetClass.Dictionary_0;
					MongoID key = templateId;
					dictionary_[key] -= item.StackObjectsCount;
					if (MagazineBuildPresetClass.Dictionary_0[templateId] <= 0)
					{
						MagazineBuildPresetClass.Dictionary_0.Remove(templateId);
					}
				}
			}
		}
		missingItems = MagazineBuildPresetClass.Dictionary_0;
		return MagazineBuildPresetClass.Dictionary_1;
	}

	// Token: 0x0600ABFE RID: 44030 RVA: 0x0050199C File Offset: 0x004FFB9C
	public List<MagazineBuildPresetClass.GClass2578> method_3(MagazineItemClass magazine)
	{
		MagazineBuildPresetClass.Struct787 @struct;
		@struct.freeSpace = magazine.MaxCount;
		int num = 0;
		MagazineBuildPresetClass.List_1.Clear();
		foreach (MagazineBuildPresetClass.GClass2578 presetItem in this.Bottom)
		{
			MagazineBuildPresetClass.smethod_1(presetItem, ref @struct);
		}
		foreach (MagazineBuildPresetClass.GClass2578 gclass in this.Top)
		{
			num += (int)((gclass != null) ? gclass.Count : 0);
		}
		@struct.freeSpace -= num;
		while (@struct.freeSpace > 0)
		{
			foreach (MagazineBuildPresetClass.GClass2578 presetItem2 in this.Loop)
			{
				MagazineBuildPresetClass.smethod_1(presetItem2, ref @struct);
			}
		}
		@struct.freeSpace += num;
		foreach (MagazineBuildPresetClass.GClass2578 presetItem3 in this.Top)
		{
			MagazineBuildPresetClass.smethod_1(presetItem3, ref @struct);
		}
		return MagazineBuildPresetClass.List_1;
	}

	// Token: 0x0600ABFF RID: 44031 RVA: 0x00501AF0 File Offset: 0x004FFCF0
	public bool Equivalent(MagazineBuildPresetClass anotherPreset)
	{
		if (anotherPreset == this)
		{
			return true;
		}
		if (anotherPreset != null && !(anotherPreset.Name != this.Name) && !(anotherPreset.Caliber != this.Caliber) && anotherPreset.TopCount == this.TopCount && anotherPreset.BottomCount == this.BottomCount)
		{
			if (anotherPreset.BuildType == this.BuildType)
			{
				for (int i = 0; i < 5; i++)
				{
					MagazineBuildPresetClass.GClass2578 gclass = this.Gclass2578_0[i];
					MagazineBuildPresetClass.GClass2578 gclass2 = anotherPreset.Gclass2578_0[i];
					if ((gclass != null || gclass2 != null) && (gclass == null || !gclass.Equivalent(gclass2)))
					{
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600AC00 RID: 44032 RVA: 0x00501B90 File Offset: 0x004FFD90
	public MagazineBuildPresetClass Clone(MongoID? newId = null)
	{
		MagazineBuildPresetClass magazineBuildPresetClass = new MagazineBuildPresetClass(newId ?? this.Id, this.Name);
		int num = 0;
		foreach (MagazineBuildPresetClass.GClass2578 gclass in this.Gclass2578_0)
		{
			magazineBuildPresetClass.Gclass2578_0[num++] = ((gclass != null) ? gclass.Clone(int.MaxValue) : null);
		}
		magazineBuildPresetClass.BuildType = this.BuildType;
		magazineBuildPresetClass.Caliber = this.Caliber;
		magazineBuildPresetClass.Int_0 = this.TopCount;
		magazineBuildPresetClass.Int_1 = this.Int_1;
		return magazineBuildPresetClass;
	}

	// Token: 0x0600AC02 RID: 44034 RVA: 0x00501C34 File Offset: 0x004FFE34
	[CompilerGenerated]
	public static void smethod_1(MagazineBuildPresetClass.GClass2578 presetItem, ref MagazineBuildPresetClass.Struct787 struct787_0)
	{
		if (presetItem != null && struct787_0.freeSpace > 0)
		{
			presetItem = presetItem.Clone(struct787_0.freeSpace);
			struct787_0.freeSpace -= (int)presetItem.Count;
			MagazineBuildPresetClass.GClass2578 gclass = MagazineBuildPresetClass.List_1.LastOrDefault<MagazineBuildPresetClass.GClass2578>();
			if (gclass == null || !gclass.TryMerge(presetItem))
			{
				MagazineBuildPresetClass.List_1.Add(presetItem);
			}
			return;
		}
	}

	// Token: 0x04008A40 RID: 35392
	public const int MAX_ITEMS_COUNT = 5;

	// Token: 0x04008A41 RID: 35393
	public static readonly RangeInt NameLengthRange = new RangeInt(3, 25);

	// Token: 0x04008A42 RID: 35394
	[CompilerGenerated]
	private Action<int> action_0;

	// Token: 0x04008A43 RID: 35395
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04008A44 RID: 35396
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x04008A45 RID: 35397
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x04008A46 RID: 35398
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x04008A47 RID: 35399
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x04008A48 RID: 35400
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x04008A49 RID: 35401
	[CompilerGenerated]
	[NonSerialized]
	public EEquipmentBuildType EequipmentBuildType_0;

	// Token: 0x04008A4A RID: 35402
	[NonSerialized]
	public MagazineBuildPresetClass.GClass2578[] Gclass2578_0;

	// Token: 0x04008A4B RID: 35403
	[NonSerialized]
	public int Int_0 = 1;

	// Token: 0x04008A4C RID: 35404
	[NonSerialized]
	public int Int_1 = 1;

	// Token: 0x04008A4D RID: 35405
	[NonSerialized]
	public static List<CompoundItem> List_0 = new List<CompoundItem>();

	// Token: 0x04008A4E RID: 35406
	[NonSerialized]
	public static Dictionary<MongoID, int> Dictionary_0 = new Dictionary<MongoID, int>();

	// Token: 0x04008A4F RID: 35407
	[NonSerialized]
	public static Dictionary<MongoID, List<Item>> Dictionary_1 = new Dictionary<MongoID, List<Item>>();

	// Token: 0x04008A50 RID: 35408
	[NonSerialized]
	public static List<MagazineBuildPresetClass.GClass2578> List_1 = new List<MagazineBuildPresetClass.GClass2578>();

	// Token: 0x02002EC5 RID: 11973
	public class Class1023 : InventoryError
	{
		// Token: 0x06013721 RID: 79649 RVA: 0x0024B318 File Offset: 0x00249518
		public Class1023(IReadOnlyDictionary<MongoID, int> missingAmmo)
		{
			this.IreadOnlyDictionary_0 = missingAmmo;
		}

		// Token: 0x06013722 RID: 79650 RVA: 0x006CA240 File Offset: 0x006C8440
		public override string GetLocalizedDescription()
		{
			string result;
			if ((result = this.String_1) == null)
			{
				result = (this.String_1 = this.method_0());
			}
			return result;
		}

		// Token: 0x06013723 RID: 79651 RVA: 0x006CA268 File Offset: 0x006C8468
		public string method_0()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.IreadOnlyDictionary_0.IsNullOrEmpty<KeyValuePair<MongoID, int>>())
			{
				stringBuilder.AppendLine("MagPreset/Error/ContainsMissingItems".Localized(null));
				int num = 0;
				foreach (KeyValuePair<MongoID, int> keyValuePair in this.IreadOnlyDictionary_0)
				{
					MongoID mongoID;
					int num2;
					keyValuePair.Deconstruct(out mongoID, out num2);
					MongoID mongoID2 = mongoID;
					int num3 = num2;
					stringBuilder.AppendLine("- ");
					stringBuilder.Append(string.Format("{0} Name", mongoID2).Localized(null));
					if (num3 > 1)
					{
						stringBuilder.Append(string.Format(" ({0})", num3));
					}
					if (num >= 10)
					{
						stringBuilder.AppendLine("...");
						break;
					}
					num++;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0401030B RID: 66315
		[NonSerialized]
		public const string String_0 = "MagPreset/Error/ContainsMissingItems";

		// Token: 0x0401030C RID: 66316
		[NonSerialized]
		public IReadOnlyDictionary<MongoID, int> IreadOnlyDictionary_0;

		// Token: 0x0401030D RID: 66317
		[NonSerialized]
		public string String_1;
	}

	// Token: 0x02002EC6 RID: 11974
	public class Class1024 : InventoryError
	{
		// Token: 0x06013724 RID: 79652 RVA: 0x0024B327 File Offset: 0x00249527
		public Class1024(string name)
		{
			this.String_1 = name;
		}

		// Token: 0x06013725 RID: 79653 RVA: 0x0024B336 File Offset: 0x00249536
		public override string GetLocalizedDescription()
		{
			return string.Format("MagPreset/InvalidName{0}".Localized(null), this.String_1);
		}

		// Token: 0x0401030E RID: 66318
		[NonSerialized]
		public const string String_0 = "MagPreset/InvalidName{0}";

		// Token: 0x0401030F RID: 66319
		[NonSerialized]
		public string String_1;
	}

	// Token: 0x02002EC7 RID: 11975
	public class GClass2578
	{
		// Token: 0x1400049A RID: 1178
		// (add) Token: 0x06013726 RID: 79654 RVA: 0x006CA350 File Offset: 0x006C8550
		// (remove) Token: 0x06013727 RID: 79655 RVA: 0x006CA388 File Offset: 0x006C8588
		public event Action OnCountChanged
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170030BA RID: 12474
		// (get) Token: 0x06013728 RID: 79656 RVA: 0x0024B34E File Offset: 0x0024954E
		// (set) Token: 0x06013729 RID: 79657 RVA: 0x0024B356 File Offset: 0x00249556
		[JsonProperty("Count")]
		public ushort Count { get; set; }

		// Token: 0x0601372A RID: 79658 RVA: 0x0024B35F File Offset: 0x0024955F
		[JsonConstructor]
		public GClass2578([JsonProperty("TemplateId")] MongoID templateId, [JsonProperty("Count")] ushort count)
		{
			this.TemplateId = templateId;
			this.Count = count;
		}

		// Token: 0x0601372B RID: 79659 RVA: 0x006CA3C0 File Offset: 0x006C85C0
		public void SetCount(int count)
		{
			int num = Mathf.Clamp(count, 0, 65535);
			if ((int)this.Count == num)
			{
				return;
			}
			this.Count = (ushort)num;
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0601372C RID: 79660 RVA: 0x0024B375 File Offset: 0x00249575
		public bool TryMerge(MagazineBuildPresetClass.GClass2578 anotherItem)
		{
			if (anotherItem.TemplateId != this.TemplateId)
			{
				return false;
			}
			this.SetCount((int)(this.Count + anotherItem.Count));
			return true;
		}

		// Token: 0x0601372D RID: 79661 RVA: 0x006CA3FC File Offset: 0x006C85FC
		public MagazineBuildPresetClass.GClass2578 Clone(int maxCount)
		{
			ushort count = ((int)this.Count > maxCount) ? ((ushort)maxCount) : this.Count;
			return new MagazineBuildPresetClass.GClass2578(this.TemplateId, count);
		}

		// Token: 0x0601372E RID: 79662 RVA: 0x0024B3A0 File Offset: 0x002495A0
		public bool Equivalent(MagazineBuildPresetClass.GClass2578 anotherItem)
		{
			return anotherItem != null && (anotherItem == this || (anotherItem.TemplateId == this.TemplateId && anotherItem.Count == this.Count));
		}

		// Token: 0x04010310 RID: 66320
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04010311 RID: 66321
		[JsonProperty("TemplateId")]
		public readonly MongoID TemplateId;

		// Token: 0x04010312 RID: 66322
		[CompilerGenerated]
		[NonSerialized]
		public ushort Ushort_0;
	}

	// Token: 0x02002EC8 RID: 11976
	[CompilerGenerated]
	[Serializable]
	public class Class2077
	{
		// Token: 0x06013731 RID: 79665 RVA: 0x0024B3E4 File Offset: 0x002495E4
		public bool method_0(MagazineBuildPresetClass.GClass2578 item)
		{
			return item == null;
		}

		// Token: 0x06013732 RID: 79666 RVA: 0x0024B3EA File Offset: 0x002495EA
		public MongoID method_1(KeyValuePair<MongoID, int> itemData)
		{
			return itemData.Key;
		}

		// Token: 0x06013733 RID: 79667 RVA: 0x0024B3F3 File Offset: 0x002495F3
		public int method_2(KeyValuePair<MongoID, int> itemData)
		{
			return itemData.Value;
		}

		// Token: 0x06013734 RID: 79668 RVA: 0x0024B3FC File Offset: 0x002495FC
		public IEnumerable<Item> method_3(MagazineItemClass mag)
		{
			return mag.Cartridges.Items;
		}

		// Token: 0x04010313 RID: 66323
		public static readonly MagazineBuildPresetClass.Class2077 class2077_0 = new MagazineBuildPresetClass.Class2077();

		// Token: 0x04010314 RID: 66324
		public static Func<MagazineBuildPresetClass.GClass2578, bool> func_0;

		// Token: 0x04010315 RID: 66325
		public static Func<KeyValuePair<MongoID, int>, MongoID> func_1;

		// Token: 0x04010316 RID: 66326
		public static Func<KeyValuePair<MongoID, int>, int> func_2;

		// Token: 0x04010317 RID: 66327
		public static Func<MagazineItemClass, IEnumerable<Item>> func_3;
	}

	// Token: 0x02002EC9 RID: 11977
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct787
	{
		// Token: 0x04010318 RID: 66328
		public int freeSpace;
	}
}
