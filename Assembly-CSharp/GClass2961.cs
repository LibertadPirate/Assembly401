using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using EFT.Visual;
using UnityEngine;

// Token: 0x02001793 RID: 6035
public class GClass2961 : IDisposable
{
	// Token: 0x17001E47 RID: 7751
	// (get) Token: 0x0600BE3E RID: 48702 RVA: 0x001F6348 File Offset: 0x001F4548
	public InventoryEquipment Equipment
	{
		get
		{
			return this.Gclass3386_0.Inventory.Equipment;
		}
	}

	// Token: 0x17001E48 RID: 7752
	// (get) Token: 0x0600BE3F RID: 48703 RVA: 0x001F635A File Offset: 0x001F455A
	// (set) Token: 0x0600BE40 RID: 48704 RVA: 0x001F6362 File Offset: 0x001F4562
	public BindableStateClass<Item> ItemInHands { get; set; }

	// Token: 0x0600BE41 RID: 48705 RVA: 0x00534C90 File Offset: 0x00532E90
	public void Initialize(PlayerBody playerBody, HandsControllerClass handsController, GClass3386 inventoryController, GStruct330 spawnMessage, ObservedPlayerView player)
	{
		this.ObservedPlayerView_0 = player;
		this.PlayerBody_0 = playerBody;
		this.PlayerBones_0 = player.PlayerBones;
		this.Gclass3386_0 = inventoryController;
		this.HandsControllerClass = handsController;
		this.ItemInHands = new BindableStateClass<Item>();
		this.ItemInHands.Value = handsController.ItemInHands;
		GClass2197 customization = GClass1856.Default.FilterCustomization(new GClass2197(spawnMessage.Customization));
		this.PlayerBody_0.Init(customization, this.Gclass3386_0.Inventory.Equipment, this.ItemInHands, LayerMaskClass.PlayerLayer, spawnMessage.Side, player.ProfileId, null, false);
		this.PlayerBody_0.PlayerBones.SetArmorPlateCollidersState(spawnMessage.ArmorPlateColliderMask);
		this.HandsControllerClass.OnChangeInHandItem += this.method_8;
		this.CompositeDisposableClass.AddDisposable(new Action(this.method_9));
		this.PlayerBody_0.SlotViews.GetByKey(EquipmentSlot.Headwear).ParentedModel.Bind(new Action<GameObject>(this.method_0));
	}

	// Token: 0x0600BE42 RID: 48706 RVA: 0x00534DA0 File Offset: 0x00532FA0
	public void method_0(GameObject parentModel)
	{
		this.Dictionary_0 = this.PlayerBones_0.Head.Original.GetComponentsInChildrenActiveIgnoreFirstLevel<TacticalComboVisualController>().ToDictionary(new Func<TacticalComboVisualController, string>(GClass2961.Class2173.class2173_0.method_0), new Func<TacticalComboVisualController, TacticalComboVisualController>(GClass2961.Class2173.class2173_0.method_1));
		foreach (KeyValuePair<string, TacticalComboVisualController> keyValuePair in this.Dictionary_0)
		{
			string text;
			TacticalComboVisualController tacticalComboVisualController;
			keyValuePair.Deconstruct(out text, out tacticalComboVisualController);
			string key = text;
			TacticalComboVisualController tacticalComboVisualController2 = tacticalComboVisualController;
			FirearmLightStateStruct lightState;
			if (this.Dictionary_1.TryGetValue(key, out lightState))
			{
				tacticalComboVisualController2.LightMod.SetLightState(lightState);
			}
		}
	}

	// Token: 0x0600BE43 RID: 48707 RVA: 0x00534E7C File Offset: 0x0053307C
	public void Execute(ICommandMessage command)
	{
		CommandMessageType type = command.Type;
		if (type != CommandMessageType.EquipChanged)
		{
			switch (type)
			{
			case CommandMessageType.HeadGearToggle:
				if (this.Bool_0)
				{
					this.method_4(command as GClass2815);
					return;
				}
				break;
			case CommandMessageType.TacticalModeToggle:
				this.method_1(command as GClass2842).HandleExceptions();
				break;
			case CommandMessageType.ScopeModeToggle:
				break;
			case CommandMessageType.ModChanged:
				this.method_3(command as GClass2804);
				return;
			default:
				return;
			}
		}
		else if (this.Bool_0)
		{
			this.method_5(command as GClass2803);
			return;
		}
	}

	// Token: 0x0600BE44 RID: 48708 RVA: 0x00534EFC File Offset: 0x005330FC
	public Task method_1(GClass2842 command)
	{
		GClass2961.Struct825 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2961_0 = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2961.Struct825>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE45 RID: 48709 RVA: 0x00534F48 File Offset: 0x00533148
	public void ApplyDeath()
	{
		this.Bool_0 = false;
		foreach (EquipmentSlot equipmentSlot in InventoryEquipment.AllVisualSlotNames.Concat(new EquipmentSlot[]
		{
			EquipmentSlot.FirstPrimaryWeapon,
			EquipmentSlot.SecondPrimaryWeapon,
			EquipmentSlot.Holster
		}))
		{
			Slot slot = this.Gclass3386_0.Inventory.Equipment.GetSlot(equipmentSlot);
			this.method_2(equipmentSlot, slot);
		}
	}

	// Token: 0x0600BE46 RID: 48710 RVA: 0x00534FC8 File Offset: 0x005331C8
	public void method_2(EquipmentSlot slotType, Slot slot)
	{
		GClass2961.Class2174 @class = new GClass2961.Class2174();
		@class.slot = slot;
		@class.gclass2961_0 = this;
		@class.slotType = slotType;
		@class.slot.OnAddOrRemoveItem += @class.method_1;
		this.CompositeDisposableClass.AddDisposable(new Action(@class.method_0));
	}

	// Token: 0x0600BE47 RID: 48711 RVA: 0x00535020 File Offset: 0x00533220
	public void method_3(GClass2804 command)
	{
		foreach (EquipmentSlot equipmentSlot in GClass2961.List_0)
		{
			Slot slot = this.Gclass3386_0.Inventory.Equipment.GetSlot(equipmentSlot);
			GClass1949 container = command.Address.Container;
			CompoundItem compoundItem = ((slot != null) ? slot.ContainedItem : null) as CompoundItem;
			if (compoundItem != null && this.ItemInHands.Value != null && !(compoundItem.Id == this.ItemInHands.Value.Id) && !(compoundItem.Id != command.RootItemId))
			{
				GClass3248 collection = compoundItem;
				string containerId = container.ContainerId;
				MongoID? parentId = container.ParentId;
				EFT.InventoryLogic.IContainer container2;
				if (collection.TryFindContainer(containerId, (parentId != null) ? parentId.GetValueOrDefault() : null, out container2))
				{
					Slot slot2 = container2 as Slot;
					if (slot2 != null)
					{
						GClass768 containerCollectionView = this.PlayerBody_0.SlotViews.GetByKey(equipmentSlot).Model.GetComponent<AssetPoolObject>().ContainerCollectionView;
						if (command.ModAdded)
						{
							GClass768.GClass769 viewForSlot = containerCollectionView.GetViewForSlot(slot2);
							if (viewForSlot == null)
							{
								break;
							}
							Item item = command.ModItem.Deserialize(null);
							GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(item, true);
							slot2.RemoveItem(false);
							slot2.AddWithoutRestrictions(item);
							viewForSlot.InsertItem(slot2.ContainedItem, gameObject);
							containerCollectionView.AddChildBones(gameObject.transform);
							Transform parent = gameObject.transform.parent;
							HelmetDress helmetDress;
							if (parent == null)
							{
								helmetDress = null;
							}
							else
							{
								Transform parent2 = parent.parent;
								helmetDress = ((parent2 != null) ? parent2.GetComponent<HelmetDress>() : null);
							}
							HelmetDress helmetDress2 = helmetDress;
							if (helmetDress2 != null)
							{
								helmetDress2.Init(item, true);
							}
							TacticalComboVisualController value;
							if (equipmentSlot == EquipmentSlot.Headwear && slot2.ContainedItem != null && gameObject.TryGetComponent<TacticalComboVisualController>(out value))
							{
								this.Dictionary_0[slot2.ContainedItem.Id] = value;
							}
						}
						else
						{
							GClass768.GClass769 viewForSlot2 = containerCollectionView.GetViewForSlot(slot2);
							if (viewForSlot2 == null)
							{
								break;
							}
							if (equipmentSlot == EquipmentSlot.Headwear && slot2.ContainedItem != null)
							{
								this.Dictionary_0.Remove(slot2.ContainedItem.Id);
							}
							GClass3248 gclass = slot2.ContainedItem as GClass3248;
							if (gclass != null)
							{
								containerCollectionView.RemoveBones(gclass.GetAllItemsFromCollection().Concat(new Item[]
								{
									slot2.ContainedItem
								}).OfType<GClass3248>().SelectMany(new Func<GClass3248, IEnumerable<EFT.InventoryLogic.IContainer>>(GClass2961.Class2173.class2173_0.method_2)));
							}
							int index = viewForSlot2.Bone.childCount - 1;
							Transform child = viewForSlot2.Bone.GetChild(index);
							viewForSlot2.RemoveItem();
							slot2.RemoveItem(false);
							AssetPoolObject.ReturnToPool(child.gameObject, true);
						}
						GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3558>().Invoke(this.ObservedPlayerView_0.ProfileId);
					}
				}
			}
		}
	}

	// Token: 0x0600BE48 RID: 48712 RVA: 0x00535340 File Offset: 0x00533540
	public void method_4(GClass2815 headGearToggleCommand)
	{
		CompoundItem compoundItem = this.Gclass3386_0.Inventory.Equipment.GetSlot(EquipmentSlot.Headwear).ContainedItem as CompoundItem;
		Item thisItem;
		if (compoundItem == null || !compoundItem.TryFindItem(headGearToggleCommand.ItemId, out thisItem))
		{
			return;
		}
		TogglableComponent togglableComponent = thisItem.GetItemComponentsInChildren(true).FirstOrDefault<TogglableComponent>();
		if (togglableComponent == null)
		{
			return;
		}
		togglableComponent.ForceToggle(headGearToggleCommand.State);
	}

	// Token: 0x0600BE49 RID: 48713 RVA: 0x005353A4 File Offset: 0x005335A4
	public void method_5(GClass2803 changeEquipCommandMessaged)
	{
		if (changeEquipCommandMessaged.SlotType == EquipmentSlot.Holster && !this.PlayerBody_0.HaveHolster)
		{
			return;
		}
		Slot slot = this.Gclass3386_0.Inventory.Equipment.GetSlot(changeEquipCommandMessaged.SlotType);
		if (slot.ContainedItem != null)
		{
			GStruct154<GClass3413> gstruct = slot.RemoveItem(false);
			if (gstruct.Failed)
			{
				Debug.LogError(gstruct.Error);
				return;
			}
		}
		if (changeEquipCommandMessaged.Item != null)
		{
			Item item = changeEquipCommandMessaged.Item.Deserialize(null);
			GStruct154<GClass3414> gstruct2 = slot.AddWithoutRestrictions(item);
			if (gstruct2.Failed)
			{
				Debug.LogError(gstruct2.Error);
			}
		}
		this.method_6(changeEquipCommandMessaged.SlotType, slot);
	}

	// Token: 0x0600BE4A RID: 48714 RVA: 0x0053544C File Offset: 0x0053364C
	public void method_6(EquipmentSlot slotType, Slot slot)
	{
		Transform slotBone = this.PlayerBody_0.GetSlotBone(slotType);
		Transform alternativeHolsterBone = this.PlayerBody_0.GetAlternativeHolsterBone(slotType);
		if (slot.ContainedItem != null)
		{
			PlayerBody.EquipmentSlotClass equipmentSlotClass = new PlayerBody.EquipmentSlotClass(this.PlayerBody_0, slot, slotBone, slotType, this.Gclass3386_0.Inventory.Equipment.GetSlot(EquipmentSlot.Backpack), alternativeHolsterBone, false);
			PlayerBody.EquipmentSlotClass equipmentSlotClass2 = this.PlayerBody_0.SlotViews.AddOrReplace(slotType, equipmentSlotClass);
			if (equipmentSlotClass2 != null)
			{
				this.method_7(equipmentSlotClass2);
			}
			if (equipmentSlotClass2 != null)
			{
				equipmentSlotClass2.Dispose();
			}
			if (slotType == EquipmentSlot.Headwear)
			{
				equipmentSlotClass.ParentedModel.Bind(new Action<GameObject>(this.method_0));
			}
		}
		else
		{
			PlayerBody.EquipmentSlotClass equipmentSlotClass3;
			if (this.PlayerBody_0.SlotViews.TryGetByKey(slotType, out equipmentSlotClass3))
			{
				if (equipmentSlotClass3 != null)
				{
					this.method_7(equipmentSlotClass3);
				}
				if (equipmentSlotClass3 != null)
				{
					equipmentSlotClass3.Dispose();
				}
			}
			foreach (EquipmentSlot key in GClass2961.List_1)
			{
				PlayerBody.EquipmentSlotClass equipmentSlotClass4;
				if (this.PlayerBody_0.SlotViews.TryGetByKey(key, out equipmentSlotClass4))
				{
					equipmentSlotClass4.ChangePositionAfterBackpackChanged();
				}
			}
		}
		this.PlayerBody_0.ValidateHoodedDress(slotType);
		GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3558>().Invoke(this.ObservedPlayerView_0.ProfileId);
	}

	// Token: 0x0600BE4B RID: 48715 RVA: 0x0053559C File Offset: 0x0053379C
	public void method_7(PlayerBody.EquipmentSlotClass slotView)
	{
		for (int i = 0; i < slotView.Renderers.Length; i++)
		{
			slotView.Renderers[i].forceRenderingOff = false;
		}
		if (slotView.Dresses != null)
		{
			Dress[] dresses = slotView.Dresses;
			for (int j = 0; j < dresses.Length; j++)
			{
				BodyRendererDataStruct bodyRenderer = dresses[j].GetBodyRenderer();
				for (int k = 0; k < bodyRenderer.Renderers.Length; k++)
				{
					bodyRenderer.Renderers[k].forceRenderingOff = false;
				}
			}
		}
	}

	// Token: 0x0600BE4C RID: 48716 RVA: 0x00535618 File Offset: 0x00533818
	public void method_8(ValueTuple<Item, WeaponPrefab> prev, ValueTuple<Item, WeaponPrefab> next)
	{
		foreach (EquipmentSlot slotName in GClass2961.List_1)
		{
			Slot slot = this.Gclass3386_0.Inventory.Equipment.GetSlot(slotName);
			Item containedItem = slot.ContainedItem;
			if (((containedItem != null) ? containedItem.Id : null) == this.ItemInHands.Value.Id)
			{
				slot.ChangeContainedItemDirectly(this.ItemInHands.Value);
				slot.ApplyContainedItem();
				break;
			}
		}
		this.ItemInHands.Value = next.Item1;
	}

	// Token: 0x0600BE4D RID: 48717 RVA: 0x001F636B File Offset: 0x001F456B
	public void Dispose()
	{
		this.CompositeDisposableClass.Dispose();
	}

	// Token: 0x0600BE50 RID: 48720 RVA: 0x001F63A8 File Offset: 0x001F45A8
	[CompilerGenerated]
	public void method_9()
	{
		this.HandsControllerClass.OnChangeInHandItem -= this.method_8;
	}

	// Token: 0x040097B1 RID: 38833
	[CompilerGenerated]
	[NonSerialized]
	public BindableStateClass<Item> Gclass1643_0;

	// Token: 0x040097B2 RID: 38834
	[NonSerialized]
	public PlayerBody PlayerBody_0;

	// Token: 0x040097B3 RID: 38835
	[NonSerialized]
	public PlayerBones PlayerBones_0;

	// Token: 0x040097B4 RID: 38836
	[NonSerialized]
	public GClass3386 Gclass3386_0;

	// Token: 0x040097B5 RID: 38837
	[NonSerialized]
	public HandsControllerClass HandsControllerClass;

	// Token: 0x040097B6 RID: 38838
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x040097B7 RID: 38839
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x040097B8 RID: 38840
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x040097B9 RID: 38841
	[NonSerialized]
	public Dictionary<string, TacticalComboVisualController> Dictionary_0 = new Dictionary<string, TacticalComboVisualController>();

	// Token: 0x040097BA RID: 38842
	[NonSerialized]
	public Dictionary<string, FirearmLightStateStruct> Dictionary_1 = new Dictionary<string, FirearmLightStateStruct>();

	// Token: 0x040097BB RID: 38843
	[NonSerialized]
	public static List<EquipmentSlot> List_0 = new List<EquipmentSlot>
	{
		EquipmentSlot.Headwear,
		EquipmentSlot.FirstPrimaryWeapon,
		EquipmentSlot.SecondPrimaryWeapon,
		EquipmentSlot.Holster
	};

	// Token: 0x040097BC RID: 38844
	[NonSerialized]
	public static List<EquipmentSlot> List_1 = new List<EquipmentSlot>
	{
		EquipmentSlot.FirstPrimaryWeapon,
		EquipmentSlot.SecondPrimaryWeapon,
		EquipmentSlot.Holster
	};

	// Token: 0x02002F5F RID: 12127
	[CompilerGenerated]
	[Serializable]
	public class Class2173
	{
		// Token: 0x060138F3 RID: 80115 RVA: 0x0024C659 File Offset: 0x0024A859
		public string method_0(TacticalComboVisualController k)
		{
			return k.LightMod.Item.Id;
		}

		// Token: 0x060138F4 RID: 80116 RVA: 0x0024C66B File Offset: 0x0024A86B
		public TacticalComboVisualController method_1(TacticalComboVisualController v)
		{
			return v;
		}

		// Token: 0x060138F5 RID: 80117 RVA: 0x0024C66E File Offset: 0x0024A86E
		public IEnumerable<EFT.InventoryLogic.IContainer> method_2(GClass3248 x)
		{
			return x.Containers;
		}

		// Token: 0x0401054B RID: 66891
		public static readonly GClass2961.Class2173 class2173_0 = new GClass2961.Class2173();

		// Token: 0x0401054C RID: 66892
		public static Func<TacticalComboVisualController, string> func_0;

		// Token: 0x0401054D RID: 66893
		public static Func<TacticalComboVisualController, TacticalComboVisualController> func_1;

		// Token: 0x0401054E RID: 66894
		public static Func<GClass3248, IEnumerable<EFT.InventoryLogic.IContainer>> func_2;
	}

	// Token: 0x02002F60 RID: 12128
	[CompilerGenerated]
	public class Class2174
	{
		// Token: 0x060138F7 RID: 80119 RVA: 0x0024C67E File Offset: 0x0024A87E
		public void method_0()
		{
			this.slot.OnAddOrRemoveItem -= this.method_1;
		}

		// Token: 0x060138F8 RID: 80120 RVA: 0x0024C697 File Offset: 0x0024A897
		public void method_1(Item item)
		{
			this.gclass2961_0.method_6(this.slotType, this.slot);
		}

		// Token: 0x0401054F RID: 66895
		public Slot slot;

		// Token: 0x04010550 RID: 66896
		public GClass2961 gclass2961_0;

		// Token: 0x04010551 RID: 66897
		public EquipmentSlot slotType;
	}
}
