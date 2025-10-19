using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001A80 RID: 6784
public abstract class InteractionsHandlerClass
{
	// Token: 0x0600CF5E RID: 53086 RVA: 0x005639C4 File Offset: 0x00561BC4
	public static Task<GStruct155> QuickEmptyContainer(GClass3248 container, IEnumerable<CompoundItem> targetItems, InteractionsHandlerClass.EMoveItemOrder order, InventoryController controller)
	{
		InteractionsHandlerClass.Struct903 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct155>.Create();
		@struct.container = container;
		@struct.targetItems = targetItems;
		@struct.order = order;
		@struct.controller = controller;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<InteractionsHandlerClass.Struct903>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600CF5F RID: 53087 RVA: 0x00563A20 File Offset: 0x00561C20
	public static GStruct154<GInterface424> QuickFindAppropriatePlace(Item item, TraderControllerClass controller, IEnumerable<CompoundItem> targets, InteractionsHandlerClass.EMoveItemOrder order, bool simulate)
	{
		InteractionsHandlerClass.Class2464 @class = new InteractionsHandlerClass.Class2464();
		@class.item = item;
		@class.controller = controller;
		@class.order = order;
		@class.simulate = simulate;
		@class.noSpaceError = new GClass1549(@class.item);
		@class.noActionsError = new GClass1550(@class.item);
		if (@class.item.PinLockState == EItemPinLockState.Locked)
		{
			return new InteractionsHandlerClass.GClass1606(@class.item);
		}
		InventoryController inventoryController = @class.controller as InventoryController;
		if (inventoryController != null)
		{
			if (@class.item.QuestItem)
			{
				GClass3393 gclass = inventoryController.FindQuestGridToPickUp(@class.item);
				if (gclass == null)
				{
					return new GClass1522("No space for this quest item.");
				}
				return InteractionsHandlerClass.Move(@class.item, gclass, inventoryController, @class.simulate).Cast<GClass3411, GInterface424>();
			}
			else if (@class.order.HasFlag(InteractionsHandlerClass.EMoveItemOrder.TryEquip))
			{
				ItemAddress itemAddress = inventoryController.FindSlotToPickUp(@class.item);
				if (itemAddress != null)
				{
					GStruct154<GClass3411> source = InteractionsHandlerClass.Move(@class.item, itemAddress, inventoryController, @class.simulate);
					if (source.Succeeded)
					{
						return source.Cast<GClass3411, GInterface424>();
					}
				}
			}
		}
		IEnumerable<CompoundItem> enumerable2;
		if (!@class.order.HasFlag(InteractionsHandlerClass.EMoveItemOrder.IgnoreItemParent))
		{
			CompoundItem compoundItem = (@class.item.GetNotMergedParent() as CompoundItem) ?? (@class.item.GetRootMergedItem() as InventoryEquipment);
			IEnumerable<CompoundItem> enumerable = compoundItem.ToEnumerable<CompoundItem>();
			enumerable2 = ((compoundItem == null) ? targets : (@class.order.HasFlag(InteractionsHandlerClass.EMoveItemOrder.PrioritizeParent) ? enumerable.Concat(targets).Distinct<CompoundItem>() : targets.Concat(enumerable).Distinct<CompoundItem>()));
		}
		else
		{
			enumerable2 = targets;
		}
		if (@class.order.HasFlag(InteractionsHandlerClass.EMoveItemOrder.PrioritizeTargetsOrder))
		{
			Error error = null;
			foreach (CompoundItem compoundItem2 in enumerable2)
			{
				GStruct154<GInterface424> result = @class.method_1(@class.method_0(compoundItem2));
				if (result.Succeeded)
				{
					return result;
				}
				Error error2 = result.Error;
				if (error == null || (error2 != @class.noSpaceError && error2 != @class.noActionsError))
				{
					error = result.Error;
				}
			}
			return error ?? @class.noActionsError;
		}
		IEnumerable<EFT.InventoryLogic.IContainer> containersToPut = enumerable2.SelectMany(new Func<CompoundItem, IEnumerable<EFT.InventoryLogic.IContainer>>(@class.method_0));
		return @class.method_1(containersToPut);
	}

	// Token: 0x0600CF60 RID: 53088 RVA: 0x00563C94 File Offset: 0x00561E94
	public static bool smethod_0(IEnumerable<EFT.InventoryLogic.IContainer> containersToPut, Item itemToMerge, out StackableItemItemClass mergeableItem, int overrideCount = 0)
	{
		InteractionsHandlerClass.Class2465 @class = new InteractionsHandlerClass.Class2465();
		@class.itemToMerge = itemToMerge;
		@class.overrideCount = overrideCount;
		if (!(@class.itemToMerge is StackableItemItemClass))
		{
			mergeableItem = null;
			return false;
		}
		if (@class.overrideCount <= 0)
		{
			@class.overrideCount = @class.itemToMerge.StackObjectsCount;
		}
		mergeableItem = containersToPut.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(InteractionsHandlerClass.Class2461.class2461_0.method_1)).OfType<StackableItemItemClass>().Where(new Func<StackableItemItemClass, bool>(@class.method_0)).Where(new Func<StackableItemItemClass, bool>(@class.method_1)).Where(new Func<StackableItemItemClass, bool>(@class.method_2)).Where(new Func<StackableItemItemClass, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_2)).FirstOrDefault(new Func<StackableItemItemClass, bool>(@class.method_3));
		return mergeableItem != null;
	}

	// Token: 0x0600CF61 RID: 53089 RVA: 0x00563D7C File Offset: 0x00561F7C
	public static GStruct156<bool> DestinationCheck(ItemAddress fromAddress, ItemAddress to, TraderControllerClass itemController)
	{
		GStruct155 gstruct = to.CanAccept(null);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		IItemOwner owner = to.GetOwner();
		EFT.InventoryLogic.IContainer container = InteractionsHandlerClass.smethod_4(to);
		if (container != null && !InteractionsHandlerClass.smethod_5(container, fromAddress.Container))
		{
			return new InteractionsHandlerClass.GClass1599();
		}
		if (!owner.InboundTransfer && owner.ID != fromAddress.GetOwner().ID)
		{
			return new InteractionsHandlerClass.GClass1595(to);
		}
		EOwnerType ownerType = itemController.OwnerType;
		EOwnerType ownerType2 = owner.OwnerType;
		if (ownerType2 == ownerType)
		{
			return true;
		}
		if (ownerType == EOwnerType.Profile && ownerType2 != EOwnerType.ExfilPoint)
		{
			return new InteractionsHandlerClass.GClass1594(to);
		}
		return true;
	}

	// Token: 0x0600CF62 RID: 53090 RVA: 0x00563E34 File Offset: 0x00562034
	public static bool smethod_1(Item item, ItemAddress toAddress, out int deep)
	{
		deep = 0;
		BackpackItemClass backpackItemClass = item as BackpackItemClass;
		if (backpackItemClass == null)
		{
			return false;
		}
		int num = 0;
		using (IEnumerator<Item> enumerator = toAddress.GetAllParentItems(false).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is BackpackItemClass)
				{
					num++;
				}
			}
		}
		int num2 = InteractionsHandlerClass.smethod_2(backpackItemClass);
		deep = num + 1 + num2;
		return true;
	}

	// Token: 0x0600CF63 RID: 53091 RVA: 0x00563EA8 File Offset: 0x005620A8
	public static int smethod_2(BackpackItemClass backpack)
	{
		int num = 0;
		foreach (EFT.InventoryLogic.IContainer container in backpack.Containers)
		{
			foreach (Item item in container.Items)
			{
				BackpackItemClass backpackItemClass = item as BackpackItemClass;
				if (backpackItemClass != null)
				{
					int num2 = 1 + InteractionsHandlerClass.smethod_2(backpackItemClass);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x0600CF64 RID: 53092 RVA: 0x00563F40 File Offset: 0x00562140
	public static GStruct156<bool> CheckMoveIgnoringTargetItem(Item item, Slot toSlot, TraderControllerClass itemController)
	{
		ItemAddress itemAddress = toSlot.CreateItemAddress();
		if (item.Parent.Equals(itemAddress))
		{
			return new InteractionsHandlerClass.GClass1592(item);
		}
		Item containedItem = toSlot.ContainedItem;
		GStruct153 gstruct = default(GStruct153);
		if (containedItem != null)
		{
			gstruct = InteractionsHandlerClass.Remove(containedItem, itemController, false);
			if (gstruct.Failed)
			{
				return gstruct.Error;
			}
		}
		GStruct154<GClass3411> gstruct2 = InteractionsHandlerClass.Move(item, itemAddress, itemController, true);
		IRaiseEvents value = gstruct.Value;
		if (value != null)
		{
			value.RollBack();
		}
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return true;
	}

	// Token: 0x0600CF65 RID: 53093 RVA: 0x00563FDC File Offset: 0x005621DC
	public static GStruct156<GClass1616> smethod_3(Item item, ItemAddress to, TraderControllerClass itemController)
	{
		if (to.Container.ID == "Dogtag")
		{
			return new GClass1522("Cannot move to Dogtag slot");
		}
		if (GClass2340.InRaid)
		{
			Mod mod = item as Mod;
			if (mod != null && !mod.RaidModdable && (to is GClass3391 || item.Parent is GClass3391))
			{
				return new GClass1554(mod);
			}
			GClass3391 gclass = to as GClass3391;
			if (gclass != null && gclass.Slot.Required)
			{
				return new GClass1556(gclass.Slot);
			}
			GClass3391 gclass2 = item.Parent as GClass3391;
			if (gclass2 != null && gclass2.Slot.Required)
			{
				return new GClass1556(gclass2.Slot);
			}
		}
		if (item is CompoundItem && item.Parent is GClass3391)
		{
			CantRemoveFromSlotsDuringRaidComponent itemComponent = item.GetItemComponent<CantRemoveFromSlotsDuringRaidComponent>();
			EFT.InventoryLogic.IContainer container = item.Parent.Container;
			if (itemComponent != null && !(container is IItemOwner) && container.ParentItem is InventoryEquipment && !itemComponent.CanRemoveFromSlotDuringRaid(container.ID))
			{
				return new InteractionsHandlerClass.GClass1600(item, container.ID);
			}
		}
		GStruct156<bool> gstruct = InteractionsHandlerClass.DestinationCheck(item.Parent, to, itemController);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return GClass1616._;
	}

	// Token: 0x0600CF66 RID: 53094 RVA: 0x00564138 File Offset: 0x00562338
	public static EFT.InventoryLogic.IContainer smethod_4(ItemAddress to)
	{
		EFT.InventoryLogic.IContainer container = to.Container;
		while (!(container is IItemOwner))
		{
			CantPutIntoDuringRaidComponent itemComponent = container.ParentItem.GetItemComponent<CantPutIntoDuringRaidComponent>();
			if (itemComponent != null && !itemComponent.CanPutInto())
			{
				return container;
			}
			container = container.ParentItem.Parent.Container;
		}
		return null;
	}

	// Token: 0x0600CF67 RID: 53095 RVA: 0x00564184 File Offset: 0x00562384
	public static bool smethod_5(EFT.InventoryLogic.IContainer parent, EFT.InventoryLogic.IContainer child)
	{
		EFT.InventoryLogic.IContainer container = child;
		while (!(container is IItemOwner))
		{
			if (container == parent)
			{
				return true;
			}
			container = container.ParentItem.Parent.Container;
		}
		return false;
	}

	// Token: 0x0600CF68 RID: 53096 RVA: 0x005641B8 File Offset: 0x005623B8
	public static GStruct154<GClass3411> Move(Item item, ItemAddress to, TraderControllerClass itemController, bool simulate = false)
	{
		ItemAddress parent = item.Parent;
		if (parent.Equals(to))
		{
			return new InteractionsHandlerClass.GClass1592(item);
		}
		GStruct156<GClass1616> gstruct = InteractionsHandlerClass.smethod_3(item, to, itemController);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
		BackendConfigSettingsClass.GClass1749 gclass = (instance != null) ? instance.ItemsSettings : null;
		int num;
		if (gclass != null && gclass.MaxBackpackInserting > 0 && InteractionsHandlerClass.smethod_1(item, to, out num) && num > gclass.MaxBackpackInserting)
		{
			return new InteractionsHandlerClass.GClass1596(to, gclass.MaxBackpackInserting);
		}
		GStruct154<IDestroyResult> gstruct2 = InteractionsHandlerClass.smethod_17(item, item.StackObjectsCount, to, itemController);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		if (gstruct2.Value.DestroysMainItem)
		{
			gstruct2.Value.RollBack();
			return new GClass1583(item, gstruct2.Value.ItemsToDestroy);
		}
		List<GClass3534> list = null;
		InventoryController inventoryController = itemController as InventoryController;
		if (inventoryController != null && (parent.Container.ParentItem != to.Container.ParentItem || !(to is GClass3393)))
		{
			if (item.PinLockState == EItemPinLockState.Pinned)
			{
				GStruct154<GClass3534> gstruct3 = InteractionsHandlerClass.SetPinLockState(inventoryController, item, EItemPinLockState.Free, simulate);
				if (gstruct3.Failed)
				{
					return gstruct3.Error;
				}
				list = new List<GClass3534>
				{
					gstruct3.Value
				};
			}
			if (!InteractionsHandlerClass.IsPinLockStateAllowed(EItemPinLockState.Pinned, to, inventoryController))
			{
				using (IEnumerator<Item> enumerator = item.GetNotMergedItems().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Item item2 = enumerator.Current;
						if (item2 != item && item2.PinLockState == EItemPinLockState.Pinned)
						{
							GStruct154<GClass3534> gstruct4 = InteractionsHandlerClass.SetPinLockState(inventoryController, item2, EItemPinLockState.Free, simulate);
							if (gstruct4.Failed)
							{
								return gstruct4.Error;
							}
							list = list.AddElement(gstruct4.Value);
						}
					}
					goto IL_1CB;
				}
				GStruct154<GClass3411> result;
				return result;
			}
		}
		IL_1CB:
		TraderControllerClass itemController2 = (TraderControllerClass)parent.GetOwner();
		GStruct154<GClass3410> gstruct5 = InteractionsHandlerClass.Remove(item, itemController, false);
		if (gstruct5.Failed)
		{
			gstruct2.Value.RollBack();
			return gstruct5.Error;
		}
		GStruct154<GClass3405> gstruct6 = InteractionsHandlerClass.Add(item, to, itemController, false);
		if (gstruct6.Failed)
		{
			gstruct5.Value.RollBack();
			gstruct2.Value.RollBack();
			return gstruct6.Error;
		}
		List<GClass3432> unbindResults = new List<GClass3432>();
		List<GClass3441> setTagResults = new List<GClass3441>();
		if (!(item is AmmoItemClass))
		{
			InteractionsHandlerClass.smethod_8(itemController2, item, unbindResults, simulate);
			CompoundItem compoundItem = parent.Container.ParentItem.GetRootItem() as CompoundItem;
			if (compoundItem != null && compoundItem.MissingVitalParts.Any<Slot>())
			{
				InteractionsHandlerClass.smethod_8(itemController2, compoundItem, unbindResults, simulate);
			}
			compoundItem = (to.Container.ParentItem.GetRootItem() as CompoundItem);
			if (compoundItem != null && compoundItem.MissingVitalParts.Any<Slot>())
			{
				InteractionsHandlerClass.smethod_8(itemController2, compoundItem, unbindResults, simulate);
			}
		}
		if (item is CompoundItem && parent.GetOwner().ID != to.GetOwner().ID)
		{
			InteractionsHandlerClass.smethod_10(item, setTagResults, simulate);
		}
		if (simulate)
		{
			gstruct6.Value.RollBack();
			gstruct5.Value.RollBack();
			gstruct2.Value.RollBack();
		}
		return new GClass3411(item, parent, to, itemController, gstruct2.Value, gstruct5.Value, gstruct6.Value, list, unbindResults, setTagResults);
	}

	// Token: 0x0600CF69 RID: 53097 RVA: 0x00564518 File Offset: 0x00562718
	public static GStruct154<GClass3433> AcceptQuest(QuestClass quest, AbstractQuestControllerClass questController, bool simulate)
	{
		if (quest.QuestStatus != EQuestStatus.AvailableForStart)
		{
			return new GClass1522("incorrect quest status");
		}
		if (simulate)
		{
			return new GClass3433(quest, questController);
		}
		questController.SetConditionalStatus(quest, EQuestStatus.Started);
		quest.CheckForStatusChange(true, false);
		return new GClass3433(quest, questController);
	}

	// Token: 0x0600CF6A RID: 53098 RVA: 0x0056456C File Offset: 0x0056276C
	public static GStruct154<GClass3434> HandoverQuest(QuestClass quest, Item[] items, ConditionItem itemCondition, TraderControllerClass itemController, AbstractQuestControllerClass questController, bool simulate)
	{
		if (quest == null)
		{
			return new GClass1522("Quest is null");
		}
		if (quest.QuestStatus != EQuestStatus.Started)
		{
			return new GClass1522("Incorrect quest status");
		}
		List<GStruct153> list = new List<GStruct153>();
		GStruct153 item = default(GStruct153);
		for (int i = 0; i < items.Length; i++)
		{
			item = InteractionsHandlerClass.Discard(items[i], itemController, simulate);
			if (item.Failed)
			{
				break;
			}
			if (!simulate)
			{
				list.Add(item);
			}
		}
		if (simulate || item.Failed)
		{
			list.RollBack();
		}
		if (item.Failed)
		{
			return item.Error;
		}
		return new GClass3434(quest, questController, items, itemCondition, list);
	}

	// Token: 0x0600CF6B RID: 53099 RVA: 0x00564624 File Offset: 0x00562824
	public static GStruct154<GStruct426<TConditional>> FinishConditional<TConditional>(TConditional conditional, TraderControllerClass itemController, GClass3999<TConditional> conditionalController, bool simulate) where TConditional : AbstractQuestClass<TConditional>
	{
		if (conditional == null)
		{
			return new GClass1522("Conditional is null");
		}
		if (conditional.QuestStatus != EQuestStatus.AvailableForFinish)
		{
			return new GClass1522("Incorrect conditional status");
		}
		IReadOnlyList<QuestRewardDataClass> readOnlyList;
		if (!conditional.Rewards.TryGetValue(EQuestStatus.Success, out readOnlyList))
		{
			readOnlyList = new List<QuestRewardDataClass>();
		}
		List<GClass3411> list = new List<GClass3411>();
		int num = 0;
		Dictionary<string, float> standingsAccumulator = new Dictionary<string, float>();
		float num2 = 0f;
		GStruct153 gstruct = default(GStruct153);
		foreach (QuestRewardDataClass questRewardDataClass in readOnlyList)
		{
			int num3;
			gstruct = questRewardDataClass.TryAppendClaimResults(itemController, list, out num3);
			questRewardDataClass.TryAddStandingToAccumulator(ref standingsAccumulator);
			questRewardDataClass.TryAddXPToAccumulator(ref num2);
			num += num3;
			if (gstruct.Failed)
			{
				break;
			}
		}
		if (simulate || gstruct.Failed)
		{
			list.RollBack<GClass3411>();
			for (int i = 0; i < num; i++)
			{
				((IIdGenerator)itemController).RollBack();
			}
		}
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		if (!simulate && gstruct.Succeeded)
		{
			conditionalController.Profile.Experience += (int)num2;
			QuestRewardDataClass.ApplyStandingsFromAccumulator(standingsAccumulator, conditionalController.Profile);
			InteractionsHandlerClass.smethod_6<TConditional>(conditionalController, readOnlyList);
			conditionalController.SetConditionalStatus(conditional, EQuestStatus.Success);
		}
		return new GStruct426<TConditional>(conditional, conditionalController, itemController, list, num);
	}

	// Token: 0x0600CF6C RID: 53100 RVA: 0x00564790 File Offset: 0x00562990
	public static void smethod_6<T>(GClass3999<T> conditionalController, IEnumerable<QuestRewardDataClass> rewards) where T : AbstractQuestClass<T>
	{
		QuestRewardDataClass questRewardDataClass = rewards.FirstOrDefault(new Func<QuestRewardDataClass, bool>(InteractionsHandlerClass.Class2462<T>.class2462_0.method_0));
		if (questRewardDataClass != null)
		{
			conditionalController.CallAchievementUnlockedEvent(questRewardDataClass.target);
		}
	}

	// Token: 0x0600CF6D RID: 53101 RVA: 0x005647D4 File Offset: 0x005629D4
	public static void smethod_7(InventoryController controller, Item item, [NotNull] in List<GClass3432> unbindResults, bool simulate)
	{
		InteractionsHandlerClass.Class2463 @class = new InteractionsHandlerClass.Class2463();
		@class.item = item;
		EBoundItem eboundItem;
		Item item2;
		controller.Inventory.FastAccess.BoundItems.FirstOrDefault(new Func<KeyValuePair<EBoundItem, Item>, bool>(@class.method_0)).Deconstruct(out eboundItem, out item2);
		EBoundItem index = eboundItem;
		if (item2 != null && !controller.IsAtBindablePlace(@class.item))
		{
			GStruct154<GClass3432> gstruct = GClass3432.Run(controller, @class.item, index, simulate);
			if (gstruct.Succeeded)
			{
				unbindResults.Add(gstruct.Value);
			}
			return;
		}
	}

	// Token: 0x0600CF6E RID: 53102 RVA: 0x00564858 File Offset: 0x00562A58
	public static void smethod_8(TraderControllerClass itemController, Item item, [NotNull] in List<GClass3432> unbindResults, bool simulate)
	{
		InventoryController inventoryController = itemController as InventoryController;
		if (inventoryController != null)
		{
			InteractionsHandlerClass.smethod_9(inventoryController, item, unbindResults, simulate);
		}
	}

	// Token: 0x0600CF6F RID: 53103 RVA: 0x00564878 File Offset: 0x00562A78
	public static void smethod_9(InventoryController controller, Item item, [NotNull] in List<GClass3432> unbindResults, bool simulate)
	{
		InteractionsHandlerClass.smethod_7(controller, item, unbindResults, simulate);
		GClass3248 gclass = item as GClass3248;
		if (gclass == null)
		{
			return;
		}
		foreach (Item item2 in gclass.Containers.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(InteractionsHandlerClass.Class2461.class2461_0.method_3)))
		{
			InteractionsHandlerClass.smethod_9(controller, item2, unbindResults, simulate);
		}
	}

	// Token: 0x0600CF70 RID: 53104 RVA: 0x00564900 File Offset: 0x00562B00
	public static void smethod_10(Item item, [NotNull] in List<GClass3441> setTagResults, bool simulate)
	{
		foreach (TagComponent tag in item.GetItemComponentsInChildren(false))
		{
			InteractionsHandlerClass.smethod_11(tag, setTagResults, simulate);
		}
	}

	// Token: 0x0600CF71 RID: 53105 RVA: 0x00564950 File Offset: 0x00562B50
	public static void smethod_11(TagComponent tag, [NotNull] in List<GClass3441> setTagResults, bool simulate)
	{
		if (tag.IsEmpty)
		{
			return;
		}
		GStruct154<GClass3441> gstruct = tag.Set(string.Empty, 0, simulate);
		if (gstruct.Succeeded)
		{
			setTagResults.Add(gstruct.Value);
		}
	}

	// Token: 0x0600CF72 RID: 53106 RVA: 0x002007BB File Offset: 0x001FE9BB
	public static GStruct156<GClass1616> smethod_12(Item item, ItemAddress to)
	{
		if (to.GetAllParentItems(false).Contains(item))
		{
			return new InteractionsHandlerClass.GClass1608(item, to);
		}
		return GClass1616._;
	}

	// Token: 0x0600CF73 RID: 53107 RVA: 0x0056498C File Offset: 0x00562B8C
	public static GStruct155 CheckItemForLocked(Item item)
	{
		foreach (Item item2 in item.GetAllParentItemsAndSelf(false))
		{
			Error error;
			if (InteractionsHandlerClass.smethod_14(item, out error))
			{
				return error;
			}
		}
		return default(GStruct155);
	}

	// Token: 0x0600CF74 RID: 53108 RVA: 0x005649F4 File Offset: 0x00562BF4
	public static GStruct155 smethod_13(ItemAddress to)
	{
		using (IEnumerator<Item> enumerator = to.GetAllParentItems(false).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Error error;
				if (InteractionsHandlerClass.smethod_14(enumerator.Current, out error))
				{
					return error;
				}
			}
		}
		return default(GStruct155);
	}

	// Token: 0x0600CF75 RID: 53109 RVA: 0x00564A58 File Offset: 0x00562C58
	public static bool smethod_14(Item item, out Error error)
	{
		LockableComponent lockableComponent;
		LockableLootContainerComponent lockableLootContainerComponent;
		if (item.TryGetItemComponent<LockableComponent>(out lockableComponent) && lockableComponent.Locked)
		{
			error = new InteractionsHandlerClass.GClass1593(lockableComponent);
		}
		else if (item.TryGetItemComponent<LockableLootContainerComponent>(out lockableLootContainerComponent) && lockableLootContainerComponent.IsLocked)
		{
			error = new InteractionsHandlerClass.GClass1593(lockableLootContainerComponent);
		}
		else
		{
			error = null;
		}
		return error != null;
	}

	// Token: 0x0600CF76 RID: 53110 RVA: 0x00564AA8 File Offset: 0x00562CA8
	public static bool smethod_15(Item item, ItemAddress to, TraderControllerClass itemController, out InteractionsHandlerClass.GClass1609 limitError)
	{
		bool result;
		using (GClass4062.BeginSampleWithToken("ItemManipulator::CheckItemCountLimit", "CheckItemCountLimit"))
		{
			int num;
			if (!(item is CompoundItem) && !itemController.IsLimitedAtAddress(item, to, out num))
			{
				limitError = null;
				result = true;
			}
			else
			{
				result = itemController.CheckOverLimit(item.GetAllItems(), to, true, out limitError);
			}
		}
		return result;
	}

	// Token: 0x0600CF77 RID: 53111 RVA: 0x002007E3 File Offset: 0x001FE9E3
	public static GStruct154<GClass3405> Add(Item item, ItemAddress to, TraderControllerClass itemController, bool simulate = false)
	{
		return InteractionsHandlerClass.smethod_19(item, to, itemController, simulate, false);
	}

	// Token: 0x0600CF78 RID: 53112 RVA: 0x002007EF File Offset: 0x001FE9EF
	public static GStruct154<GClass3405> AddWithoutRestrictions(Item item, ItemAddress to, TraderControllerClass itemController)
	{
		return InteractionsHandlerClass.smethod_19(item, to, itemController, false, true);
	}

	// Token: 0x0600CF79 RID: 53113 RVA: 0x00564B14 File Offset: 0x00562D14
	public static bool CheckMissingParts(Item item, ItemAddress to, TraderControllerClass itemController, out Slot.GClass1577 error)
	{
		error = null;
		CompoundItem compoundItem = item as CompoundItem;
		if (compoundItem != null)
		{
			Slot slot = ((to != null) ? to.Container : null) as Slot;
			if (slot != null)
			{
				InventoryController inventoryController = itemController as InventoryController;
				if (inventoryController != null && inventoryController.EquipmentItems.Contains(slot.ParentItem.GetRootItem()))
				{
					List<Slot> list = compoundItem.MissingVitalParts.ToList<Slot>();
					if (!list.Any<Slot>())
					{
						return true;
					}
					error = new Slot.GClass1577(compoundItem, slot, list);
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600CF7A RID: 53114 RVA: 0x00564B88 File Offset: 0x00562D88
	public static GStruct154<IDestroyResult> smethod_16(Item item, int count, ItemAddress to, TraderControllerClass controller)
	{
		GStruct154<IDestroyResult> gstruct = InteractionsHandlerClass.smethod_17(item, count, to, controller);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		if (!gstruct.Value.ItemsDestroyRequired)
		{
			return gstruct;
		}
		gstruct.Value.RollBack();
		return new GClass1583(item, new DestroyedItemsStruct(item, count, 0).ToEnumerable<DestroyedItemsStruct>());
	}

	// Token: 0x0600CF7B RID: 53115 RVA: 0x00564BE8 File Offset: 0x00562DE8
	public static GStruct154<IDestroyResult> smethod_17(Item item, int count, [CanBeNull] ItemAddress to, TraderControllerClass itemController)
	{
		IItemOwner owner = item.Owner;
		IItemOwner itemOwner = (to != null) ? to.GetOwner() : null;
		if (owner == itemOwner || (itemOwner != null && !itemOwner.AffectsDiscardLimits()))
		{
			return new GClass3402();
		}
		GInterface416 ginterface = itemOwner as GInterface416;
		GInterface416 ginterface2 = owner as GInterface416;
		GStruct154<IDestroyResult> gstruct = (ginterface2 != null) ? InteractionsHandlerClass.smethod_18(item, count, ginterface2, to, itemController) : new GClass3403(item, count, null, to);
		if (gstruct.Failed)
		{
			return gstruct;
		}
		if (ginterface2 != null)
		{
			ginterface2.SubtractFromDiscardLimits(item, gstruct.Value.ItemsToDestroy);
		}
		if (ginterface != null)
		{
			ginterface.AddDiscardLimits(item, gstruct.Value.ItemsToDestroy);
		}
		return gstruct;
	}

	// Token: 0x0600CF7C RID: 53116 RVA: 0x00564C8C File Offset: 0x00562E8C
	public static IEnumerable<DestroyedItemsStruct> DestroyOverLimit(Item item, TraderControllerClass itemController)
	{
		GInterface416 ginterface = item.Owner as GInterface416;
		if (ginterface == null)
		{
			return Enumerable.Empty<DestroyedItemsStruct>();
		}
		GStruct154<IDestroyResult> gstruct = InteractionsHandlerClass.smethod_18(item, item.StackObjectsCount, ginterface, null, itemController);
		if (gstruct.Failed)
		{
			throw new Exception(gstruct.Error.ToString());
		}
		return gstruct.Value.ItemsToDestroy;
	}

	// Token: 0x0600CF7D RID: 53117 RVA: 0x00564CE4 File Offset: 0x00562EE4
	public static GStruct154<IDestroyResult> smethod_18(Item item, int count, GInterface416 from, [CanBeNull] ItemAddress to, TraderControllerClass itemController)
	{
		List<DestroyedItemsStruct> list = from.GetItemsOverDiscardLimit(item).ToList<DestroyedItemsStruct>();
		int stackObjectsCount = item.StackObjectsCount;
		List<GInterface425> list2 = null;
		foreach (DestroyedItemsStruct destroyedItemsStruct in list)
		{
			Item item2 = destroyedItemsStruct.Item;
			int num = destroyedItemsStruct.NumberToDestroy;
			int num2 = destroyedItemsStruct.NumberToPreserve;
			int num3 = num + num2;
			int num4 = num3;
			if (item2 == item)
			{
				num4 = count;
				if (num2 > count)
				{
					num2 = count;
				}
				num = count - num2;
			}
			if (num != 0)
			{
				if (list2 == null)
				{
					list2 = new List<GInterface425>();
				}
				if (num == num3)
				{
					GStruct154<GClass3410> gstruct = InteractionsHandlerClass.RemoveWithoutRestrictions(item2, itemController);
					if (gstruct.Failed)
					{
						itemController.Logger.LogError(string.Format("Can not destroy limited item {0}. Item ignored", item2), Array.Empty<object>());
					}
					else
					{
						list2.Add(gstruct.Value);
					}
				}
				else
				{
					GStruct154<GClass3422> gstruct2 = InteractionsHandlerClass.SplitToNowhere(item2, num, itemController, itemController, false);
					if (gstruct2.Failed)
					{
						itemController.Logger.LogError(string.Format("Can not destroy a part of limited stack {0}. Item ignored", item2), Array.Empty<object>());
					}
					else
					{
						GClass3423 item3 = new GClass3423(gstruct2.Value, num4 - num);
						list2.Add(item3);
					}
				}
			}
		}
		if (list2 == null)
		{
			return new GClass3403(item, count, from, to);
		}
		return new GClass3404(item, stackObjectsCount, from, to, list2, itemController);
	}

	// Token: 0x0600CF7E RID: 53118 RVA: 0x00564E48 File Offset: 0x00563048
	public static GStruct154<GClass3405> smethod_19(Item item, ItemAddress to, TraderControllerClass itemController, bool simulate, bool ignoreRestrictions)
	{
		GStruct154<GClass3405> result;
		using (GClass4062.BeginSampleWithToken("ItemManipulator:392.Add", "Add"))
		{
			GStruct156<GClass1616> gstruct2 = InteractionsHandlerClass.smethod_12(item, to);
			Error error;
			if (gstruct2.Failed)
			{
				result = gstruct2.Error;
			}
			else if (!ignoreRestrictions && !InteractionsHandlerClass.smethod_24(to, itemController, out error))
			{
				result = error;
			}
			else
			{
				UnlootableComponent itemComponent = item.GetItemComponent<UnlootableComponent>();
				if (!ignoreRestrictions && itemComponent != null)
				{
					IItemOwner owner = to.GetOwner();
					if (owner.HasForeignEvents(item, itemController))
					{
						return new GClass1567(item);
					}
					if (owner != itemController && itemComponent.IsUnlootableFrom(to.Container))
					{
						return new InteractionsHandlerClass.GClass1601(itemComponent);
					}
				}
				if (!ignoreRestrictions)
				{
					GStruct155 gstruct3 = InteractionsHandlerClass.smethod_20(item);
					if (gstruct3.Failed)
					{
						return gstruct3.Error;
					}
					InventoryController inventoryController = itemController as InventoryController;
					if (inventoryController != null)
					{
						bool flag = to.IsChildOf(inventoryController.Inventory.QuestRaidItems, false) || to.IsChildOf(inventoryController.Inventory.QuestStashItems, false);
						if (item.QuestItem && !flag)
						{
							return new InteractionsHandlerClass.GClass1603(item);
						}
						if (!item.QuestItem && flag)
						{
							return new InteractionsHandlerClass.GClass1602(item);
						}
						GClass1540 error2;
						if (!InteractionsHandlerClass.IsPinLockStateAllowed(EItemPinLockState.Locked, to, inventoryController) && InteractionsHandlerClass.HasLockedContent(item, out error2))
						{
							return error2;
						}
					}
				}
				GStruct155 gstruct4 = InteractionsHandlerClass.smethod_13(to);
				if (gstruct4.Failed)
				{
					result = gstruct4.Error;
				}
				else
				{
					Item rootItem = to.GetRootItem();
					if (!ignoreRestrictions)
					{
						Mod mod = item as Mod;
						if (mod != null)
						{
							if (mod.GetAllItems().OfType<Mod>().Any(new Func<Mod, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_4)))
							{
								FoldableComponent foldableComponent;
								if (rootItem == null)
								{
									foldableComponent = null;
								}
								else
								{
									IEnumerable<FoldableComponent> itemComponentsInChildren = rootItem.GetItemComponentsInChildren(true);
									foldableComponent = ((itemComponentsInChildren != null) ? itemComponentsInChildren.FirstOrDefault<FoldableComponent>() : null);
								}
								FoldableComponent foldableComponent2 = foldableComponent;
								if (foldableComponent2 != null && foldableComponent2.Folded)
								{
									return new InteractionsHandlerClass.GClass1610(item);
								}
							}
						}
					}
					if (!ignoreRestrictions)
					{
						InteractionsHandlerClass.GClass1609 error3;
						if (!InteractionsHandlerClass.smethod_15(item, to, itemController, out error3))
						{
							return error3;
						}
						GStruct154<GClass3414> gstruct5 = to.Add(item, true);
						if (gstruct5.Failed)
						{
							return gstruct5.Error;
						}
						Slot.GClass1577 error4;
						if (!InteractionsHandlerClass.CheckMissingParts(item, to, itemController, out error4))
						{
							return error4;
						}
						if (gstruct5.Value != item.StackObjectsCount)
						{
							return new InteractionsHandlerClass.GClass1604(item, to, gstruct5.Value);
						}
					}
					GStruct154<GClass3416> gstruct6 = InteractionsHandlerClass.Resize_Helper(item, to, InteractionsHandlerClass.EResizeAction.Addition, false, false);
					if (gstruct6.Failed)
					{
						result = gstruct6.Error;
					}
					else
					{
						GStruct154<GClass3414> gstruct5;
						if (!simulate)
						{
							gstruct5 = (ignoreRestrictions ? to.AddWithoutRestrictions(item) : to.Add(item, false));
							if (gstruct5.Failed)
							{
								gstruct6.Value.RollBack();
								return gstruct5.Error;
							}
							if (gstruct5.Value != item.StackObjectsCount)
							{
								itemController.Logger.LogError(string.Format("Item {0} added with incorrect StackObjectsCount ({1} of {2})", item, gstruct5.Value, item.StackObjectsCount), Array.Empty<object>());
							}
						}
						else
						{
							gstruct5 = new GClass3414(item, to, item.StackObjectsCount, true);
							gstruct6.Value.RollBack();
						}
						GClass3409 changeVersionResult = null;
						Weapon weapon = rootItem as Weapon;
						if (weapon != null)
						{
							changeVersionResult = InteractionsHandlerClass.ChangeVersion(weapon, simulate);
						}
						result = new GClass3405(item, to, itemController, gstruct6.Value, gstruct5.Value, changeVersionResult, !simulate);
					}
				}
			}
		}
		return result;
	}

	// Token: 0x0600CF7F RID: 53119 RVA: 0x00565240 File Offset: 0x00563440
	public static GStruct155 smethod_20(Item item)
	{
		if (!item.CanBePickedUp)
		{
			return new InteractionsHandlerClass.GClass1611(item);
		}
		return default(GStruct155);
	}

	// Token: 0x0600CF80 RID: 53120 RVA: 0x0056526C File Offset: 0x0056346C
	public static GStruct154<GClass3416> Resize_Helper(Item item, ItemAddress location, InteractionsHandlerClass.EResizeAction resizeAction, bool backwards, bool simulate)
	{
		List<Item> list = simulate ? null : new List<Item>();
		if (location is GClass3390)
		{
			return new GClass3416(item, location, resizeAction, list, default(GStruct424));
		}
		Item item2 = (resizeAction == InteractionsHandlerClass.EResizeAction.Fold || resizeAction == InteractionsHandlerClass.EResizeAction.Unfold) ? item : location.Container.ParentItem;
		GInterface407 ginterface = default(GStruct424);
		CompoundItem compoundItem;
		XYCellSizeStruct oldSize;
		XYCellSizeStruct newSize;
		for (;;)
		{
			compoundItem = (item2 as CompoundItem);
			if (compoundItem == null || (!(compoundItem is Weapon) && !(compoundItem is Mod)) || compoundItem.Parent is GClass3390)
			{
				goto IL_1BA;
			}
			if (compoundItem.Parent is GClass3393)
			{
				XYCellSizeStruct xycellSizeStruct = compoundItem.CalculateCellSize();
				XYCellSizeStruct xycellSizeStruct2 = (resizeAction == InteractionsHandlerClass.EResizeAction.Addition) ? compoundItem.GetSizeAfterAttachment(location, item) : ((resizeAction == InteractionsHandlerClass.EResizeAction.Removal) ? compoundItem.GetSizeAfterDetachment(location, item) : ((resizeAction == InteractionsHandlerClass.EResizeAction.Fold) ? compoundItem.GetSizeAfterFolding(location, item.GetItemComponent<FoldableComponent>(), true) : ((resizeAction == InteractionsHandlerClass.EResizeAction.Unfold) ? compoundItem.GetSizeAfterFolding(location, item.GetItemComponent<FoldableComponent>(), false) : compoundItem.CalculateCellSize())));
				oldSize = (backwards ? xycellSizeStruct2 : xycellSizeStruct);
				newSize = (backwards ? xycellSizeStruct : xycellSizeStruct2);
				GStruct154<GInterface407> gstruct = InteractionsHandlerClass.smethod_21(compoundItem, oldSize, newSize, simulate);
				if (!gstruct.Succeeded)
				{
					break;
				}
				if (gstruct.Value.IsRealResize)
				{
					ginterface = gstruct.Value;
				}
				if (!simulate)
				{
					list.Add(compoundItem);
				}
			}
			item2 = compoundItem.Parent.Container.ParentItem;
		}
		if (!simulate)
		{
			foreach (Item item3 in list)
			{
				InteractionsHandlerClass.smethod_21(item3, oldSize, item3.CalculateCellSize(), false);
			}
			ginterface.RollBack();
		}
		return new InteractionsHandlerClass.GClass1605(item, compoundItem, location, newSize);
		IL_1BA:
		return new GClass3416(item, location, resizeAction, list, ginterface);
	}

	// Token: 0x0600CF81 RID: 53121 RVA: 0x00565454 File Offset: 0x00563654
	public static GStruct154<GInterface407> smethod_21(Item item, XYCellSizeStruct oldSize, XYCellSizeStruct newSize, bool simulate)
	{
		GClass3393 gclass = item.Parent as GClass3393;
		if (gclass == null)
		{
			return default(GStruct424);
		}
		return gclass.Grid.Resize(item, oldSize, newSize, simulate);
	}

	// Token: 0x0600CF82 RID: 53122 RVA: 0x00565494 File Offset: 0x00563694
	public static GStruct154<GClass3406> Throw(Item item, TraderControllerClass itemController, bool simulate = false)
	{
		ItemAddress parent = item.Parent;
		GStruct154<IDestroyResult> gstruct = InteractionsHandlerClass.smethod_17(item, item.StackObjectsCount, null, itemController);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		if (!gstruct.Value.DestroysMainItem)
		{
			AmmoBox ammoBox = item as AmmoBox;
			if (ammoBox == null || ammoBox.Cartridges.Count != 0)
			{
				goto IL_68;
			}
		}
		gstruct.Value.RollBack();
		gstruct = new GClass3401(item, parent);
		IL_68:
		GStruct154<GClass3408> gstruct2 = InteractionsHandlerClass.Discard(item, itemController, simulate);
		if (gstruct2.Failed)
		{
			gstruct.Value.RollBack();
			return gstruct2.Error;
		}
		if (simulate)
		{
			gstruct.Value.RollBack();
		}
		return new GClass3406(gstruct2.Value, gstruct.Value, itemController);
	}

	// Token: 0x0600CF83 RID: 53123 RVA: 0x002007FB File Offset: 0x001FE9FB
	public static GStruct154<GClass3408> DiscardWithoutRestrictions(Item item, TraderControllerClass itemController)
	{
		return InteractionsHandlerClass.smethod_22(item, itemController, true, false);
	}

	// Token: 0x0600CF84 RID: 53124 RVA: 0x00200806 File Offset: 0x001FEA06
	public static GStruct154<GClass3408> Discard(Item item, TraderControllerClass itemController, bool simulate = false)
	{
		return InteractionsHandlerClass.smethod_22(item, itemController, false, simulate);
	}

	// Token: 0x0600CF85 RID: 53125 RVA: 0x00565558 File Offset: 0x00563758
	public static GStruct154<GClass3408> smethod_22(Item item, TraderControllerClass itemController, bool ignoreRestrictions, bool simulate)
	{
		GClass1540 error;
		if (InteractionsHandlerClass.HasLockedContent(item, out error))
		{
			return error;
		}
		ItemAddress parent = item.Parent;
		TraderControllerClass itemController2 = (TraderControllerClass)parent.GetOwner();
		GStruct154<GClass3410> gstruct = InteractionsHandlerClass.smethod_23(item, itemController, false, ignoreRestrictions);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		List<GClass3432> unbindResults = new List<GClass3432>();
		List<GClass3441> setTagResults = new List<GClass3441>();
		InteractionsHandlerClass.smethod_10(item, setTagResults, simulate);
		InteractionsHandlerClass.smethod_8(itemController2, item, unbindResults, simulate);
		CompoundItem compoundItem = parent.Container.ParentItem.GetRootItem() as CompoundItem;
		if (compoundItem != null && compoundItem.MissingVitalParts.Any<Slot>())
		{
			InteractionsHandlerClass.smethod_8(itemController2, compoundItem, unbindResults, simulate);
		}
		if (simulate)
		{
			gstruct.Value.RollBack();
		}
		return new GClass3408(gstruct.Value, itemController, unbindResults, setTagResults);
	}

	// Token: 0x0600CF86 RID: 53126 RVA: 0x00565624 File Offset: 0x00563824
	public static GClass3409 ChangeVersion(Item item, bool simulate)
	{
		int version = item.Version;
		if (!simulate)
		{
			item.Version++;
		}
		return new GClass3409(item, version);
	}

	// Token: 0x0600CF87 RID: 53127 RVA: 0x00200811 File Offset: 0x001FEA11
	public static GStruct154<GClass3410> Remove(Item item, TraderControllerClass itemController, bool simulate = false)
	{
		return InteractionsHandlerClass.smethod_23(item, itemController, simulate, false);
	}

	// Token: 0x0600CF88 RID: 53128 RVA: 0x0020081C File Offset: 0x001FEA1C
	public static GStruct154<GClass3410> RemoveWithoutRestrictions(Item item, TraderControllerClass itemController)
	{
		return InteractionsHandlerClass.smethod_23(item, itemController, false, true);
	}

	// Token: 0x0600CF89 RID: 53129 RVA: 0x00565650 File Offset: 0x00563850
	public static GStruct154<GClass3410> smethod_23(Item item, TraderControllerClass itemController, bool simulate, bool ignoreRestrictions)
	{
		GStruct154<GClass3410> result;
		using (GClass4062.BeginSampleWithToken("ItemManipulator:594.Remove", "Remove"))
		{
			ItemAddress parent = item.Parent;
			Error error;
			if (!ignoreRestrictions && !InteractionsHandlerClass.CanModifyItem(item, parent, itemController, out error))
			{
				result = error;
			}
			else
			{
				GStruct155 gstruct2 = InteractionsHandlerClass.smethod_13(parent);
				if (gstruct2.Failed)
				{
					result = gstruct2.Error;
				}
				else
				{
					IItemOwner owner = parent.GetOwner();
					if (owner.HasForeignEvents(item, itemController))
					{
						result = new GClass1567(item);
					}
					else if (itemController.OwnerType == EOwnerType.Profile && ((owner != null && owner.OwnerType == EOwnerType.RagFair) || (owner != null && owner.OwnerType == EOwnerType.RagFairRequirement)))
					{
						result = new InteractionsHandlerClass.GClass1597(parent);
					}
					else
					{
						UnlootableComponent itemComponent = item.GetItemComponent<UnlootableComponent>();
						if (!ignoreRestrictions && itemComponent != null && owner != itemController && itemComponent.IsUnlootableFrom(parent.Container))
						{
							result = new InteractionsHandlerClass.GClass1598(itemComponent);
						}
						else
						{
							if (item is CompoundItem && item.Parent is GClass3391)
							{
								CantRemoveFromSlotsDuringRaidComponent itemComponent2 = item.GetItemComponent<CantRemoveFromSlotsDuringRaidComponent>();
								EFT.InventoryLogic.IContainer container = item.Parent.Container;
								if (!ignoreRestrictions && itemComponent2 != null && !(container is IItemOwner) && container.ParentItem is InventoryEquipment && !itemComponent2.CanRemoveFromSlotDuringRaid(container.ID))
								{
									return new InteractionsHandlerClass.GClass1600(item, container.ID);
								}
							}
							GStruct154<GClass3416> gstruct3 = InteractionsHandlerClass.Resize_Helper(item, parent, InteractionsHandlerClass.EResizeAction.Removal, false, false);
							if (gstruct3.Failed)
							{
								result = gstruct3.Error;
							}
							else
							{
								GStruct154<GClass3413> gstruct4 = (!ignoreRestrictions) ? parent.Remove(item, simulate) : parent.RemoveWithoutRestrictions(item);
								if (gstruct4.Failed)
								{
									gstruct3.Value.RollBack();
									result = gstruct4.Error;
								}
								else
								{
									if (simulate)
									{
										gstruct3.Value.RollBack();
									}
									GClass3409 changeVersionResult = null;
									Weapon weapon = parent.GetRootItem() as Weapon;
									if (weapon != null)
									{
										changeVersionResult = InteractionsHandlerClass.ChangeVersion(weapon, simulate);
									}
									result = new GClass3410(item, parent, itemController, gstruct3.Value, gstruct4.Value, changeVersionResult, !simulate);
								}
							}
						}
					}
				}
			}
		}
		return result;
	}

	// Token: 0x0600CF8A RID: 53130 RVA: 0x00565898 File Offset: 0x00563A98
	public static bool CanModifyItem(Item item, ItemAddress from, TraderControllerClass controller, out Error error)
	{
		using (IEnumerator<Item> enumerator = item.GetAllParentItems(true).Prepend(item).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.PinLockState == EItemPinLockState.Locked)
				{
					error = new InteractionsHandlerClass.GClass1606(item);
					return false;
				}
			}
		}
		if (from.GetOwner() != controller && from.IsSpecialSlotAddress())
		{
			error = new InteractionsHandlerClass.GClass1600(item, from.Container.ID);
			return false;
		}
		EObserverItemState observerItemState = controller.SearchController.GetObserverItemState(item, from);
		error = ((observerItemState == EObserverItemState.Known) ? null : new GClass1566(item, observerItemState));
		return error == null;
	}

	// Token: 0x0600CF8B RID: 53131 RVA: 0x00565948 File Offset: 0x00563B48
	public static bool smethod_24(ItemAddress to, TraderControllerClass controller, out Error error)
	{
		foreach (Item item in to.GetAllParentItems(true))
		{
			if (item.PinLockState == EItemPinLockState.Locked)
			{
				error = new InteractionsHandlerClass.GClass1606(item);
				return false;
			}
		}
		InteractionsHandlerClass.GClass3394 gclass = to as InteractionsHandlerClass.GClass3394;
		GClass1802 gclass2;
		if ((gclass == null || !gclass.Searched) && controller.SearchController.TryFindChangedContainer(to, out gclass2))
		{
			error = new GClass1565(to);
			return false;
		}
		error = null;
		return true;
	}

	// Token: 0x0600CF8C RID: 53132 RVA: 0x005659DC File Offset: 0x00563BDC
	public static GStruct154<GClass3424> SplitMax(Item item, int count, ItemAddress to, TraderControllerClass itemController, IIdGenerator idGenerator, bool simulate)
	{
		GStruct156<int> maxAddCount = to.GetMaxAddCount(item);
		if (maxAddCount.Failed)
		{
			return maxAddCount.Error;
		}
		int num = InteractionsHandlerClass.smethod_26(item);
		if (num == 0)
		{
			return new GClass1522("Cannot split item");
		}
		InteractionsHandlerClass.GClass1609 gclass;
		if (!InteractionsHandlerClass.smethod_15(item, to, itemController, out gclass) && gclass.AvailableCount < count)
		{
			count = gclass.AvailableCount;
		}
		int num2;
		if (item.HasDiscardLimits(to, out num2) && count > num2)
		{
			count = num2;
		}
		int count2 = Mathf.Min(new int[]
		{
			num,
			maxAddCount.Value,
			count
		});
		return InteractionsHandlerClass.SplitExact(item, count2, to, itemController, idGenerator, simulate);
	}

	// Token: 0x0600CF8D RID: 53133 RVA: 0x00565A80 File Offset: 0x00563C80
	public static GStruct154<GClass3424> SplitExact(Item item, int count, ItemAddress to, TraderControllerClass itemController, IIdGenerator idGenerator, bool simulate)
	{
		if (item.Parent.Equals(to))
		{
			return new InteractionsHandlerClass.GClass1592(item);
		}
		Error error;
		if (!InteractionsHandlerClass.smethod_24(to, itemController, out error))
		{
			return error;
		}
		GStruct155 gstruct = InteractionsHandlerClass.smethod_13(item.Parent);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct156<bool> gstruct2 = InteractionsHandlerClass.DestinationCheck(item.Parent, to, itemController);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		GStruct156<int> maxAddCount = to.GetMaxAddCount(item);
		if (maxAddCount.Failed)
		{
			return maxAddCount.Error;
		}
		if (maxAddCount.Value < count)
		{
			return new GClass1522("Result cannot hold as much");
		}
		GStruct154<IDestroyResult> gstruct3 = InteractionsHandlerClass.smethod_16(item, count, to, itemController);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		GStruct156<GClass3421> gstruct4 = InteractionsHandlerClass.smethod_25<Item>(item, count, idGenerator, itemController);
		if (gstruct4.Failed)
		{
			gstruct3.Value.RollBack();
			return gstruct4.Error;
		}
		GStruct154<GClass3405> gstruct5 = InteractionsHandlerClass.Add(gstruct4.Value.ResultItem, to, itemController, simulate);
		if (simulate || gstruct5.Failed)
		{
			gstruct4.Value.RollBack();
			gstruct3.Value.RollBack();
		}
		if (gstruct5.Succeeded)
		{
			return new GClass3424(gstruct4.Value, to, gstruct5.Value, gstruct3.Value);
		}
		return gstruct5.Error;
	}

	// Token: 0x0600CF8E RID: 53134 RVA: 0x00565BF8 File Offset: 0x00563DF8
	public static GStruct154<GClass3417> Merge(Item item, Item targetItem, TraderControllerClass itemController, bool simulate)
	{
		if (item.StackMaxSize > 1 && targetItem.StackMaxSize > 1)
		{
			if (item != targetItem)
			{
				GStruct156<bool> gstruct = InteractionsHandlerClass.DestinationCheck(targetItem.Parent, targetItem.Parent, itemController);
				if (gstruct.Failed)
				{
					return gstruct.Error;
				}
				int stackObjectsCount = item.StackObjectsCount;
				InteractionsHandlerClass.GClass1609 gclass;
				if (!InteractionsHandlerClass.smethod_15(item, targetItem.CurrentAddress, itemController, out gclass) && stackObjectsCount > gclass.AvailableCount)
				{
					return gclass;
				}
				GStruct154<GClass3425> gstruct2 = InteractionsHandlerClass.TransferMaxStackCount(item, targetItem, item.StackObjectsCount, itemController, simulate);
				if (gstruct2.Failed)
				{
					return gstruct2.Error;
				}
				if (gstruct2.Value.Count < stackObjectsCount)
				{
					if (!simulate)
					{
						gstruct2.Value.RollBack();
					}
					return new GClass1522("Cannot merge");
				}
				GStruct154<GClass3410> gstruct3 = InteractionsHandlerClass.Remove(item, itemController, simulate);
				if (gstruct3.Failed)
				{
					if (!simulate)
					{
						gstruct2.Value.RollBack();
					}
					return gstruct3.Error;
				}
				return new GClass3417(item, targetItem, itemController, gstruct2.Value, gstruct3.Value);
			}
		}
		return new GClass1522("Cannot merge");
	}

	// Token: 0x0600CF8F RID: 53135 RVA: 0x00565D24 File Offset: 0x00563F24
	public static GStruct154<GClass3425> TransferMax(Item item, Item targetItem, int count, TraderControllerClass itemController, bool simulate)
	{
		if (count >= 1 && item.StackMaxSize > 1 && targetItem.StackMaxSize > 1)
		{
			if (item != targetItem)
			{
				int b = InteractionsHandlerClass.smethod_26(item);
				return InteractionsHandlerClass.TransferMaxStackCount(item, targetItem, Mathf.Min(count, b), itemController, simulate);
			}
		}
		return new GClass1522("Cannot transfer");
	}

	// Token: 0x0600CF90 RID: 53136 RVA: 0x00565D78 File Offset: 0x00563F78
	public static GStruct154<GClass3425> TransferExact(Item item, int count, Item targetItem, TraderControllerClass itemController, bool simulate)
	{
		GStruct154<GClass3425> gstruct = InteractionsHandlerClass.TransferMax(item, targetItem, count, itemController, simulate);
		if (!gstruct.Failed)
		{
			if (gstruct.Value.Count != count)
			{
				if (!simulate)
				{
					gstruct.Value.RollBack();
				}
				return new GClass1522(string.Format("You're trying to transfer {0} when you can only transfer {1}", count, gstruct.Value.Count));
			}
		}
		return gstruct;
	}

	// Token: 0x0600CF91 RID: 53137 RVA: 0x00565DE8 File Offset: 0x00563FE8
	public static GStruct154<GClass3426> Swap(Item item, ItemAddress toLocation, Item item1, ItemAddress toLocation1, TraderControllerClass itemController, bool simulate = false)
	{
		if (item == item1)
		{
			return new GClass1522("Cannot swap the item with itself");
		}
		GStruct156<GClass1616> gstruct = InteractionsHandlerClass.smethod_3(item, toLocation, itemController);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct156<GClass1616> gstruct2 = InteractionsHandlerClass.smethod_3(item1, toLocation1, itemController);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		ItemAddress parent = item.Parent;
		ItemAddress parent2 = item1.Parent;
		Slot.GClass1577 error;
		if (InteractionsHandlerClass.CheckMissingParts(item as CompoundItem, toLocation, itemController as InventoryController, out error) && InteractionsHandlerClass.CheckMissingParts(item1 as CompoundItem, toLocation1, itemController as InventoryController, out error))
		{
			GStruct154<GClass3410> gstruct3 = default(GStruct154<GClass3410>);
			GStruct154<GClass3410> gstruct4 = default(GStruct154<GClass3410>);
			GStruct154<GClass3405> gstruct5 = default(GStruct154<GClass3405>);
			GStruct154<GClass3405> gstruct6 = default(GStruct154<GClass3405>);
			GStruct154<IDestroyResult> gstruct7 = default(GStruct154<IDestroyResult>);
			GStruct154<IDestroyResult> gstruct8 = default(GStruct154<IDestroyResult>);
			GClass1583 gclass = null;
			GStruct154<GClass3426> result;
			try
			{
				gstruct7 = InteractionsHandlerClass.smethod_17(item, item.StackObjectsCount, toLocation, itemController);
				if (gstruct7.Failed)
				{
					result = gstruct7.Error;
				}
				else if (gstruct7.Value.DestroysMainItem)
				{
					gclass = new GClass1583(item, gstruct7.Value.ItemsToDestroy);
					result = gclass;
				}
				else
				{
					gstruct8 = InteractionsHandlerClass.smethod_17(item1, item1.StackObjectsCount, toLocation1, itemController);
					if (gstruct8.Failed)
					{
						result = gstruct8.Error;
					}
					else if (gstruct8.Value.DestroysMainItem)
					{
						gclass = new GClass1583(item1, gstruct8.Value.ItemsToDestroy);
						result = gclass;
					}
					else
					{
						gstruct3 = InteractionsHandlerClass.Remove(item, itemController, false);
						if (gstruct3.Failed)
						{
							result = gstruct3.Error;
						}
						else
						{
							gstruct4 = InteractionsHandlerClass.Remove(item1, itemController, false);
							if (gstruct4.Failed)
							{
								result = gstruct4.Error;
							}
							else
							{
								gstruct5 = InteractionsHandlerClass.Add(item, toLocation, itemController, simulate);
								if (gstruct5.Failed)
								{
									result = gstruct5.Error;
								}
								else
								{
									gstruct6 = InteractionsHandlerClass.Add(item1, toLocation1, itemController, simulate);
									if (gstruct6.Failed)
									{
										result = gstruct6.Error;
									}
									else
									{
										result = new GClass3426(item, parent, toLocation, item1, parent2, toLocation1, itemController, gstruct7.Value, gstruct8.Value, gstruct3.Value, gstruct4.Value, gstruct5.Value, gstruct6.Value);
									}
								}
							}
						}
					}
				}
			}
			finally
			{
				int num;
				if (!gstruct5.Failed && !gstruct6.Failed && !gstruct4.Failed && !gstruct3.Failed && !gstruct7.Failed && !gstruct8.Failed)
				{
					if ((num = ((gclass != null) ? 1 : 0)) == 0)
					{
						goto IL_2BD;
					}
				}
				else
				{
					num = 1;
				}
				if (!simulate)
				{
					GClass3405 value = gstruct5.Value;
					if (value != null)
					{
						value.RollBack();
					}
				}
				IL_2BD:
				if ((num | (simulate ? 1 : 0)) != 0)
				{
					GClass3410 value2 = gstruct4.Value;
					if (value2 != null)
					{
						value2.RollBack();
					}
					GClass3410 value3 = gstruct3.Value;
					if (value3 != null)
					{
						value3.RollBack();
					}
					IDestroyResult value4 = gstruct8.Value;
					if (value4 != null)
					{
						value4.RollBack();
					}
					IDestroyResult value5 = gstruct7.Value;
					if (value5 != null)
					{
						value5.RollBack();
					}
				}
			}
			return result;
		}
		return error;
	}

	// Token: 0x0600CF92 RID: 53138 RVA: 0x00566128 File Offset: 0x00564328
	public static GStruct154<GClass3425> TransferMaxStackCount(Item source, Item target, int count, TraderControllerClass itemController, bool simulate)
	{
		Error error;
		if (!InteractionsHandlerClass.CanModifyItem(source, source.Parent, itemController, out error))
		{
			return error;
		}
		Error error2;
		if (!InteractionsHandlerClass.CanModifyItem(target, target.Parent, itemController, out error2))
		{
			return error2;
		}
		if (target.TemplateId != source.TemplateId)
		{
			return new GClass1522("Cannot transfer to different templates");
		}
		AmmoItemClass ammoItemClass = target as AmmoItemClass;
		if (ammoItemClass != null)
		{
			AmmoItemClass ammoItemClass2 = source as AmmoItemClass;
			if (ammoItemClass2 != null && ammoItemClass.IsUsed != ammoItemClass2.IsUsed)
			{
				return new GClass1522("Cannot transfer used ammo to unused and vice versa");
			}
		}
		if (source.CurrentAddress == null || target.CurrentAddress == null)
		{
			return new GClass1522("Cannot transfer an item without a parent");
		}
		GStruct155 gstruct = InteractionsHandlerClass.smethod_13(source.Parent);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct155 gstruct2 = InteractionsHandlerClass.smethod_13(target.Parent);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		GStruct156<bool> gstruct3 = InteractionsHandlerClass.DestinationCheck(source.Parent, target.Parent, itemController);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		InteractionsHandlerClass.GClass1609 gclass;
		if (!InteractionsHandlerClass.smethod_15(source, target.CurrentAddress, itemController, out gclass) && gclass.AvailableCount < count)
		{
			count = gclass.AvailableCount;
		}
		int num = int.MaxValue;
		Slot slot = target.Parent.Container as Slot;
		if (slot != null)
		{
			GStruct154<GClass3414> gstruct4 = slot.Add(source, true, false);
			if (gstruct4.Failed)
			{
				return gstruct4.Error;
			}
			num = gstruct4.Value;
		}
		int num2 = Mathf.Min(new int[]
		{
			count,
			source.StackObjectsCount,
			source.StackMaxSize - target.StackObjectsCount,
			num
		});
		if (num2 <= 0)
		{
			return new GClass1522("Not enough space in target");
		}
		int num3;
		if (source.HasDiscardLimits(target.Parent, out num3) && num2 > num3)
		{
			num2 = num3;
		}
		if (num2 <= 0)
		{
			return new GClass1583(source, new DestroyedItemsStruct(source, 0, count).ToEnumerable<DestroyedItemsStruct>());
		}
		GStruct154<IDestroyResult> gstruct5 = InteractionsHandlerClass.smethod_16(source, num2, target.Parent, itemController);
		if (gstruct5.Failed)
		{
			return gstruct5.Error;
		}
		if (!simulate)
		{
			source.StackObjectsCount -= num2;
			target.StackObjectsCount += num2;
			target.SpawnedInSession = (source.SpawnedInSession && target.SpawnedInSession);
		}
		else
		{
			gstruct5.Value.RollBack();
		}
		return new GClass3425(source, num2, target, gstruct5.Value, itemController);
	}

	// Token: 0x0600CF93 RID: 53139 RVA: 0x005663C4 File Offset: 0x005645C4
	public static GStruct156<GClass3421> smethod_25<T>(T item, int count, IIdGenerator idGenerator, TraderControllerClass itemController) where T : Item
	{
		Error error;
		if (!InteractionsHandlerClass.CanModifyItem(item, item.Parent, itemController, out error))
		{
			return error;
		}
		if (count > 0 && item.StackObjectsCount - count > 0)
		{
			T t = item.CloneItem(idGenerator);
			AmmoItemClass ammoItemClass = t as AmmoItemClass;
			if (ammoItemClass != null)
			{
				AmmoItemClass ammoItemClass2 = item as AmmoItemClass;
				if (ammoItemClass2 != null)
				{
					ammoItemClass.IsUsed = ammoItemClass2.IsUsed;
				}
			}
			t.StackObjectsCount = count;
			item.StackObjectsCount -= count;
			return new GClass3421(item, t, itemController, idGenerator);
		}
		return new GClass1522("Cannot split");
	}

	// Token: 0x0600CF94 RID: 53140 RVA: 0x00566480 File Offset: 0x00564680
	public static GStruct154<GClass3422> SplitToNowhere(Item item, int count, TraderControllerClass itemController, IIdGenerator idGenerator, bool simulate)
	{
		GStruct155 gstruct = InteractionsHandlerClass.smethod_13(item.Parent);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		if (item.StackObjectsCount < count)
		{
			return new GClass1522("Result cannot hold as much");
		}
		GStruct156<GClass3421> gstruct2 = InteractionsHandlerClass.smethod_25<Item>(item, count, idGenerator, itemController);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		if (simulate)
		{
			gstruct2.Value.RollBack();
		}
		return new GClass3422(gstruct2.Value);
	}

	// Token: 0x0600CF95 RID: 53141 RVA: 0x00200827 File Offset: 0x001FEA27
	public static int smethod_26(Item item)
	{
		return Mathf.Clamp(item.StackObjectsCount - 1, 0, item.StackMaxSize);
	}

	// Token: 0x0600CF96 RID: 53142 RVA: 0x00566508 File Offset: 0x00564708
	public static bool CanFold(Item item, out FoldableComponent foldable)
	{
		foldable = item.GetItemComponentsInChildren(true).FirstOrDefault<FoldableComponent>();
		if (foldable == null)
		{
			return false;
		}
		if (!foldable.CanBeFolded)
		{
			return false;
		}
		Weapon weapon = item as Weapon;
		if (weapon != null)
		{
			return !weapon.Mods.Any(new Func<Mod, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_5));
		}
		return true;
	}

	// Token: 0x0600CF97 RID: 53143 RVA: 0x00566570 File Offset: 0x00564770
	public static GStruct154<GClass3428> Fold(FoldableComponent foldable, bool folded, bool simulate)
	{
		GStruct154<GClass3416> gstruct = InteractionsHandlerClass.Resize_Helper(foldable.Item, foldable.Item.Parent, folded ? InteractionsHandlerClass.EResizeAction.Fold : InteractionsHandlerClass.EResizeAction.Unfold, false, simulate);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		if (!simulate)
		{
			foldable.SetFolded(folded);
			foldable.Item.RaiseRefreshEvent(true, true);
		}
		return new GClass3428(foldable, folded, gstruct.Value);
	}

	// Token: 0x0600CF98 RID: 53144 RVA: 0x0020083D File Offset: 0x001FEA3D
	public static GStruct154<GClass3429> Recode(RecodableComponent recodable, bool encoded, string visitorId, bool simulate)
	{
		if (!simulate)
		{
			recodable.SetEncoded(encoded);
			recodable.Item.RaiseRefreshEvent(true, true);
		}
		return new GClass3429(recodable, encoded, visitorId);
	}

	// Token: 0x0600CF99 RID: 53145 RVA: 0x005665DC File Offset: 0x005647DC
	public static GStruct154<GClass3532> PurchaseTraderService(BackendConfigSettingsClass.ServiceData serviceData, string subServiceId, AbstractQuestControllerClass questController, InventoryController inventoryController, bool simulate)
	{
		ServiceRequirements traderServiceRequirements = serviceData.TraderServiceRequirements;
		if (traderServiceRequirements.Standings != null)
		{
			foreach (KeyValuePair<string, float> keyValuePair in traderServiceRequirements.Standings)
			{
				string text;
				float num;
				keyValuePair.Deconstruct(out text, out num);
				string id = text;
				float num2 = num;
				Profile.TraderInfo traderInfo = inventoryController.Profile.TradersInfo[id];
				if (traderInfo.Standing < (double)num2)
				{
					return new GClass1522(string.Format("Not enough reputation: have {0}, need{1}", traderInfo.Standing, num2));
				}
			}
		}
		if (traderServiceRequirements.Standings != null)
		{
			foreach (string text2 in traderServiceRequirements.CompletedQuests)
			{
				QuestClass conditional = questController.Quests.GetConditional(text2);
				if (conditional == null)
				{
					return new GClass1522("Can't find quest with id: " + text2);
				}
				if (conditional.QuestStatus != EQuestStatus.Success)
				{
					return new GClass1522(string.Concat(new string[]
					{
						"Wrong quest status for quest ",
						text2,
						":",
						string.Format(" have {0},", conditional.QuestStatus),
						string.Format(" need {0}", EQuestStatus.Success)
					}));
				}
			}
		}
		List<Item> list = inventoryController.Inventory.Equipment.PaymentSlots.Where(new Func<Slot, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_6)).SelectMany(new Func<Slot, IEnumerable<Item>>(InteractionsHandlerClass.Class2461.class2461_0.method_7)).Reverse<Item>().ToList<Item>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		List<IRaiseEvents> list2 = new List<IRaiseEvents>();
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
		GStruct154<GClass3532> gstruct = new GClass1522("Not enough items for payment");
		GStruct154<GClass3532> result;
		try
		{
			if (!subServiceId.IsNullOrEmpty())
			{
				if (serviceData.ServiceType == ETraderServiceType.PlayerTaxi)
				{
					int playerTaxiPriceForProfile = BTRControllerClass.Instance.GetPlayerTaxiPriceForProfile(subServiceId, inventoryController.Profile.ProfileId);
					dictionary3.Add(GClass3130.ROUBLE_ID, playerTaxiPriceForProfile);
				}
			}
			else
			{
				if (serviceData.ServiceType == ETraderServiceType.BtrItemsDelivery)
				{
					using (Dictionary<string, int>.Enumerator enumerator3 = serviceData.ServiceItemCost.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							KeyValuePair<string, int> keyValuePair2 = enumerator3.Current;
							string text;
							int i;
							keyValuePair2.Deconstruct(out text, out i);
							string key = text;
							int value = i;
							dictionary3.Add(key, value);
						}
						goto IL_3F2;
					}
				}
				if (serviceData.ServiceType == ETraderServiceType.TransitItemsDelivery)
				{
					using (Dictionary<string, int>.Enumerator enumerator3 = serviceData.ServiceItemCost.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							KeyValuePair<string, int> keyValuePair2 = enumerator3.Current;
							string text;
							int i;
							keyValuePair2.Deconstruct(out text, out i);
							string key2 = text;
							int value2 = i;
							dictionary3.Add(key2, value2);
						}
						goto IL_3F2;
					}
				}
				if (serviceData.ServiceType == ETraderServiceType.BtrBotCover)
				{
					int botCoverPriceForProfile = BTRControllerClass.Instance.GetBotCoverPriceForProfile(inventoryController.Profile.ProfileId);
					dictionary3.Add(GClass3130.ROUBLE_ID, botCoverPriceForProfile);
				}
				else
				{
					MarkOfUnknownItemClass markOfUnknownItemClass = inventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment).FirstOrDefault(new Func<Item, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_8)) as MarkOfUnknownItemClass;
					foreach (KeyValuePair<string, int> keyValuePair2 in serviceData.ServiceItemCost)
					{
						string text;
						int i;
						keyValuePair2.Deconstruct(out text, out i);
						string text3 = text;
						int num3 = i;
						int value3 = num3;
						if (markOfUnknownItemClass != null && GClass3130.IsCurrencyId(text3))
						{
							value3 = Mathf.CeilToInt((float)num3 * markOfUnknownItemClass.TradersDiscount);
						}
						dictionary3.Add(text3, value3);
					}
				}
			}
			IL_3F2:
			dictionary.Clear();
			list2.Clear();
			foreach (KeyValuePair<string, int> keyValuePair2 in dictionary3)
			{
				string text;
				KeyValuePair<string, int> keyValuePair2;
				int i;
				keyValuePair2.Deconstruct(out text, out i);
				string key3 = text;
				int value4 = i;
				dictionary[key3] = value4;
			}
			foreach (Item item in list)
			{
				if (serviceData.ServiceType == ETraderServiceType.CultistsAid)
				{
					CultistAmuletItemClass cultistAmuletItemClass = item as CultistAmuletItemClass;
					if (cultistAmuletItemClass != null)
					{
						GStruct154<GInterface424> gstruct2 = InteractionsHandlerClass.Discard(cultistAmuletItemClass, inventoryController, false).Cast<GClass3408, GInterface424>();
						if (gstruct2.Succeeded)
						{
							list2.Add(gstruct2.Value);
						}
					}
				}
				MongoID templateId = item.TemplateId;
				int num4;
				if (dictionary.TryGetValue(templateId, out num4))
				{
					int stackObjectsCount = item.StackObjectsCount;
					GClass3248 gclass = item as GClass3248;
					if (gclass != null && gclass.GetAllItems().Any<Item>())
					{
						if (dictionary2.ContainsKey(templateId))
						{
							Dictionary<string, int> dictionary4 = dictionary2;
							string text = templateId;
							dictionary4[text] += stackObjectsCount;
						}
						else
						{
							dictionary2[templateId] = stackObjectsCount;
						}
					}
					else
					{
						if (num4 > 0)
						{
							GStruct154<GInterface424> gstruct3 = (stackObjectsCount > num4) ? InteractionsHandlerClass.SplitToNowhere(item, num4, inventoryController, inventoryController, false).Cast<GClass3422, GInterface424>() : InteractionsHandlerClass.Discard(item, inventoryController, false).Cast<GClass3408, GInterface424>();
							if (gstruct3.Failed)
							{
								continue;
							}
							list2.Add(gstruct3.Value);
						}
						if (stackObjectsCount >= num4)
						{
							dictionary.Remove(templateId);
						}
						else
						{
							Dictionary<string, int> dictionary4 = dictionary;
							string text = templateId;
							dictionary4[text] -= stackObjectsCount;
						}
					}
				}
			}
			if (dictionary.Count != 0)
			{
				foreach (string text4 in dictionary.Keys)
				{
					int num5;
					if (dictionary2.TryGetValue(text4, out num5))
					{
						Dictionary<string, int> dictionary4 = dictionary;
						string text = text4;
						dictionary4[text] -= num5;
					}
				}
				using (Dictionary<string, int>.ValueCollection.Enumerator enumerator6 = dictionary.Values.GetEnumerator())
				{
					while (enumerator6.MoveNext())
					{
						if (enumerator6.Current > 0)
						{
							gstruct = new GClass1522("Not enough items for payment");
							return gstruct;
						}
					}
				}
				gstruct = new GClass1563();
				result = gstruct;
			}
			else
			{
				IEnumerable<CompoundItem> collections = inventoryController.Inventory.Equipment.GetCollections(InventoryEquipment.TraderServicesEligibleSlots);
				StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
				StashGridClass stashGridClass = new StashGridClass("fake stash for trader services items", 15, 15, false, Array.Empty<ItemFilter>(), stashItemClass);
				stashItemClass.Grids[0] = stashGridClass;
				stashItemClass.CurrentAddress = inventoryController.CreateItemAddress();
				foreach (MongoID mongoId in serviceData.UniqueItems)
				{
					Item item2 = Singleton<ItemFactoryClass>.Instance.CreateItem(((IIdGenerator)inventoryController).NextId, mongoId, null);
					list2.Add(new GClass3443(inventoryController));
					GStruct154<GClass3415> gstruct4 = stashGridClass.AddAnywhere(item2, EErrorHandlingType.Ignore);
					if (gstruct4.Failed)
					{
						gstruct = gstruct4.Error;
						return gstruct;
					}
				}
				foreach (Item item3 in stashGridClass.Items.ToList<Item>())
				{
					GStruct154<GInterface424> gstruct5 = InteractionsHandlerClass.QuickFindAppropriatePlace(item3, inventoryController, collections, InteractionsHandlerClass.EMoveItemOrder.PickUp, false);
					if (gstruct5.Failed)
					{
						gstruct = gstruct5.Error;
						return gstruct;
					}
					list2.Add(gstruct5.Value);
				}
				gstruct = new GClass3532(serviceData, subServiceId, questController, inventoryController, list2);
				result = gstruct;
			}
		}
		finally
		{
			if (gstruct.Failed || simulate)
			{
				list2.RollBack<IRaiseEvents>();
			}
		}
		return result;
	}

	// Token: 0x0600CF9A RID: 53146 RVA: 0x00566EF8 File Offset: 0x005650F8
	public static GStruct154<GInterface424> ApplySingleItemToAddress(Item item, IIdGenerator idGenerator, TraderControllerClass itemController, ItemAddress to)
	{
		GClass3391 gclass = to as GClass3391;
		Item item2;
		if (gclass == null)
		{
			GClass3392 gclass2 = to as GClass3392;
			if (gclass2 == null)
			{
				GClass3393 gclass3 = to as GClass3393;
				item2 = ((gclass3 != null) ? gclass3.Grid.GetItemAt(gclass3.LocationInGrid) : null);
			}
			else
			{
				item2 = gclass2.StackSlot.Last;
			}
		}
		else
		{
			item2 = gclass.Slot.ContainedItem;
		}
		Item item3 = item2;
		if (item3 != null)
		{
			GStruct154<GInterface424> result = (item.StackObjectsCount == 1) ? InteractionsHandlerClass.Merge(item, item3, itemController, false).Cast<GClass3417, GInterface424>() : InteractionsHandlerClass.TransferExact(item, 1, item3, itemController, false).Cast<GClass3425, GInterface424>();
			if (result.Succeeded)
			{
				return result;
			}
		}
		if (item.StackObjectsCount != 1)
		{
			return InteractionsHandlerClass.SplitExact(item, 1, to, itemController, idGenerator, false).Cast<GClass3424, GInterface424>();
		}
		return InteractionsHandlerClass.Move(item, to, itemController, false).Cast<GClass3411, GInterface424>();
	}

	// Token: 0x0600CF9B RID: 53147 RVA: 0x00566FB4 File Offset: 0x005651B4
	public static GStruct154<GClass3442> Sort(CompoundItem sortedItem, InventoryController controller, bool simulate)
	{
		foreach (StashGridClass stashGridClass in sortedItem.Grids)
		{
			foreach (Item item in stashGridClass.Items)
			{
				if (!stashGridClass.CanAccept(item))
				{
					return new GClass1560(sortedItem, item);
				}
			}
		}
		if (!controller.IsAllowedToSort(sortedItem))
		{
			return new GClass1558(sortedItem);
		}
		List<GClass3413> list = new List<GClass3413>();
		List<Item> list2 = sortedItem.Grids.SelectMany(new Func<StashGridClass, IEnumerable<Item>>(InteractionsHandlerClass.Class2461.class2461_0.method_9)).Where(new Func<Item, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_10)).ToList<Item>();
		foreach (Item item2 in list2)
		{
			GStruct154<GClass3413> gstruct = item2.Parent.Remove(item2, false);
			if (gstruct.Failed)
			{
				list.RollBack<GClass3413>();
				return gstruct.Error;
			}
			list.Add(gstruct.Value);
		}
		List<Item> list3 = GClass3381.Sort(list2);
		int num = 5;
		List<GClass3415> list4 = new List<GClass3415>();
		IL_234:
		while (list3.Count > 0 && num > 0)
		{
			Item item3 = list3[0];
			list3.RemoveAt(0);
			bool flag = false;
			StashGridClass[] grids = sortedItem.Grids;
			int i = 0;
			while (i < grids.Length)
			{
				GStruct154<GClass3415> gstruct2 = grids[i].AddAnywhere(item3, EErrorHandlingType.Ignore);
				if (gstruct2.Failed)
				{
					i++;
				}
				else
				{
					flag = true;
					list4.Add(gstruct2.Value);
					IL_1C3:
					if (!flag)
					{
						num--;
						while (list4.Count > 0)
						{
							GClass3415 gclass = list4.Last<GClass3415>();
							Item item4 = gclass.Item;
							StashGridClass grid = gclass.Grid;
							gclass.RollBack();
							list4.Remove(gclass);
							list3.Insert(0, item4);
							GStruct154<GClass3415> gstruct3 = grid.AddAnywhere(item3, EErrorHandlingType.Ignore);
							if (!gstruct3.Failed)
							{
								flag = true;
								list4.Add(gstruct3.Value);
								IL_230:
								if (flag)
								{
									goto IL_234;
								}
								list3.Insert(0, item3);
								goto IL_24B;
							}
						}
						goto IL_230;
					}
					goto IL_234;
				}
			}
			goto IL_1C3;
		}
		IL_24B:
		bool flag2 = list3.Count == 0;
		if (!flag2 || simulate)
		{
			list4.RollBack<GClass3415>();
			list.RollBack<GClass3413>();
		}
		if (!flag2)
		{
			return new GClass1559(sortedItem);
		}
		return new GClass3442(sortedItem, list, list4, controller);
	}

	// Token: 0x0600CF9C RID: 53148 RVA: 0x00567268 File Offset: 0x00565468
	public static GStruct154<GInterface429> TransferOrMerge(Item item, Item targetItem, TraderControllerClass itemController, bool simulate)
	{
		GStruct154<GClass3417> source = InteractionsHandlerClass.Merge(item, targetItem, itemController, simulate);
		if (source.Succeeded)
		{
			return source.Cast<GClass3417, GInterface429>();
		}
		GStruct154<GClass3425> source2 = InteractionsHandlerClass.TransferMax(item, targetItem, int.MaxValue, itemController, simulate);
		if (source2.Succeeded)
		{
			return source2.Cast<GClass3425, GInterface429>();
		}
		return source2.Error;
	}

	// Token: 0x0600CF9D RID: 53149 RVA: 0x005672BC File Offset: 0x005654BC
	public static void UpdateAreaStashes(Dictionary<EAreaType, HideoutAreaStashInfo> addedHideoutAreaStashes, InventoryController inventoryController, ItemFactoryClass itemFactory)
	{
		if (addedHideoutAreaStashes.IsNullOrEmpty<KeyValuePair<EAreaType, HideoutAreaStashInfo>>())
		{
			return;
		}
		Dictionary<EAreaType, CompoundItem> hideoutAreaStashes = inventoryController.Inventory.HideoutAreaStashes;
		foreach (KeyValuePair<EAreaType, HideoutAreaStashInfo> keyValuePair in addedHideoutAreaStashes)
		{
			EAreaType eareaType;
			HideoutAreaStashInfo hideoutAreaStashInfo;
			keyValuePair.Deconstruct(out eareaType, out hideoutAreaStashInfo);
			EAreaType eareaType2 = eareaType;
			HideoutAreaStashInfo hideoutAreaStashInfo2 = hideoutAreaStashInfo;
			CompoundItem compoundItem = (CompoundItem)itemFactory.CreateItem(hideoutAreaStashInfo2.Id, hideoutAreaStashInfo2.Tpl, null);
			compoundItem.CurrentAddress = inventoryController.CreateItemAddress();
			CompoundItem oldStash;
			if (hideoutAreaStashes.TryGetValue(eareaType2, out oldStash))
			{
				InteractionsHandlerClass.smethod_27(inventoryController, oldStash, compoundItem);
			}
			hideoutAreaStashes[eareaType2] = compoundItem;
			Action<EAreaType, CompoundItem> onAreaStashUpdate = inventoryController.Inventory.OnAreaStashUpdate;
			if (onAreaStashUpdate != null)
			{
				onAreaStashUpdate(eareaType2, compoundItem);
			}
		}
	}

	// Token: 0x0600CF9E RID: 53150 RVA: 0x0056738C File Offset: 0x0056558C
	public static void smethod_27(TraderControllerClass inventoryController, CompoundItem oldStash, CompoundItem newStash)
	{
		InteractionsHandlerClass.Class2466 @class = new InteractionsHandlerClass.Class2466();
		@class.oldStash = oldStash;
		foreach (Item item in @class.oldStash.GetAllItems(new Predicate<GClass3248>(@class.method_0)).ToList<Item>())
		{
			InteractionsHandlerClass.Class2467 class2 = new InteractionsHandlerClass.Class2467();
			ItemAddress currentAddress = item.CurrentAddress;
			class2.<oldGridAddress>5__2 = (currentAddress as GClass3393);
			ItemAddress to;
			if (class2.<oldGridAddress>5__2 == null)
			{
				class2.<oldSlotAddress>5__3 = (currentAddress as GClass3391);
				if (class2.<oldSlotAddress>5__3 == null)
				{
					if (!(currentAddress is GClass3390))
					{
						throw new NullReferenceException("new item address is null");
					}
					continue;
				}
				else
				{
					to = newStash.Slots.First(new Func<Slot, bool>(class2.method_1)).CreateItemAddress();
				}
			}
			else
			{
				to = newStash.Grids.First(new Func<StashGridClass, bool>(class2.method_0)).CreateItemAddress(class2.<oldGridAddress>5__2.LocationInGrid);
			}
			if (InteractionsHandlerClass.RemoveWithoutRestrictions(item, inventoryController).Failed)
			{
				throw new Exception("remove item failed");
			}
			if (InteractionsHandlerClass.AddWithoutRestrictions(item, to, inventoryController).Failed)
			{
				throw new Exception("add item failed");
			}
		}
	}

	// Token: 0x0600CF9F RID: 53151 RVA: 0x005674E0 File Offset: 0x005656E0
	public static IEnumerable<Item> GetItemsForAddress(ItemAddress itemAddress, InventoryController inventoryController)
	{
		InteractionsHandlerClass.Class2468 @class = new InteractionsHandlerClass.Class2468();
		@class.itemAddress = itemAddress;
		IEnumerable<Item> notMergedItems = inventoryController.Inventory.Stash.GetNotMergedItems();
		return inventoryController.Inventory.SortingTable.GetNotMergedItems().Concat(notMergedItems).Where(new Func<Item, bool>(@class.method_0)).Where(new Func<Item, bool>(@class.itemAddress.Container.CanAccept)).Where(new Func<Item, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_11)).OrderByDescending(new Func<Item, MongoID>(InteractionsHandlerClass.Class2461.class2461_0.method_12));
	}

	// Token: 0x0600CFA0 RID: 53152 RVA: 0x00567598 File Offset: 0x00565798
	public static GStruct154<IRaiseEvents> EquipItemInSlot(Slot slot, Item item, InventoryController inventoryController, bool simulate)
	{
		Item containedItem = slot.ContainedItem;
		ItemAddress itemAddress = slot.CreateItemAddress();
		if (containedItem == null)
		{
			return InteractionsHandlerClass.Move(item, itemAddress, inventoryController, simulate).Cast<GClass3411, IRaiseEvents>();
		}
		GStruct154<GClass3410> gstruct = InteractionsHandlerClass.Remove(item, inventoryController, false);
		if (gstruct.Failed)
		{
			return gstruct.Cast<GClass3410, IRaiseEvents>();
		}
		GClass3393 gclass = inventoryController.Inventory.Stash.Grid.FindLocationForItem(containedItem);
		gstruct.Value.RollBack();
		if (gclass == null)
		{
			return new GClass1549(item);
		}
		return InteractionsHandlerClass.Swap(item, itemAddress, containedItem, gclass, inventoryController, simulate).Cast<GClass3426, IRaiseEvents>();
	}

	// Token: 0x0600CFA1 RID: 53153 RVA: 0x00567620 File Offset: 0x00565820
	public static GStruct156<IEnumerable<GInterface424>> smethod_28(Item item, IEnumerable<CompoundItem> to, TraderControllerClass inventoryController, IEnumerable<string> ignoreSlotsList = null, InteractionsHandlerClass.EMoveItemOrder moveItemOrder = InteractionsHandlerClass.EMoveItemOrder.ForcePush, bool simulate = false)
	{
		CompoundItem compoundItem = item as CompoundItem;
		if (compoundItem == null)
		{
			return new GStruct156<IEnumerable<GInterface424>>(Enumerable.Empty<GInterface424>());
		}
		List<GInterface424> list = new List<GInterface424>();
		foreach (Item item2 in ((item is IAmmoContainer) ? compoundItem.GetFirstLevelItems().Reverse<Item>() : compoundItem.GetFirstLevelItems()).ToList<Item>())
		{
			if ((ignoreSlotsList.IsNullOrEmpty<string>() || !ignoreSlotsList.Contains(item2.Parent.Container.ID)) && !item2.Parent.IsSpecialSlotAddress())
			{
				GClass3391 gclass = item2.Parent as GClass3391;
				if (gclass == null || !gclass.Slot.Locked)
				{
					GStruct154<GInterface424> gstruct = InteractionsHandlerClass.QuickFindAppropriatePlace(item2, inventoryController, to, moveItemOrder, simulate);
					if (gstruct.Failed)
					{
						list.RollBack<GInterface424>();
						return gstruct.Error;
					}
					list.Add(gstruct.Value);
				}
			}
		}
		return list;
	}

	// Token: 0x0600CFA2 RID: 53154 RVA: 0x00567734 File Offset: 0x00565934
	public static GStruct156<IEnumerable<IRaiseEvents>> TransferContent(CompoundItem presetItem, CompoundItem toItem, IEnumerable<CompoundItem> transferContainers, CompoundItem transferSource, InventoryController inventoryController, [CanBeNull] List<Item> preAllocatedNotFoundItems, IEnumerable<string> transferIgnoreSlotsList, bool createFakeItems, bool simulate)
	{
		InteractionsHandlerClass.Struct902 @struct;
		@struct.transferSource = transferSource;
		@struct.inventoryController = inventoryController;
		@struct.createFakeItems = createFakeItems;
		@struct.preAllocatedNotFoundItems = preAllocatedNotFoundItems;
		@struct.transferContainers = transferContainers;
		@struct.transferIgnoreSlotsList = transferIgnoreSlotsList;
		@struct.operationResults = new List<IRaiseEvents>();
		bool flag = false;
		GStruct156<IEnumerable<IRaiseEvents>> result;
		try
		{
			InteractionsHandlerClass.Class2469 @class = new InteractionsHandlerClass.Class2469();
			GStruct156<IEnumerable<GInterface424>> gstruct = InteractionsHandlerClass.smethod_28(toItem, @struct.transferContainers, @struct.inventoryController, @struct.transferIgnoreSlotsList, InteractionsHandlerClass.EMoveItemOrder.ForcePush, false);
			if (gstruct.Failed)
			{
				flag = true;
				result = gstruct.Error;
			}
			else
			{
				@struct.operationResults.AddRange(gstruct.Value);
				@class.ammoContainer = (presetItem as IAmmoContainer);
				if (@class.ammoContainer != null)
				{
					foreach (Item itemToFind in @class.ammoContainer.Cartridges.Items)
					{
						IEnumerable<EFT.InventoryLogic.IContainer> containers = toItem.Containers;
						Func<EFT.InventoryLogic.IContainer, bool> predicate;
						if ((predicate = @class.func_0) == null)
						{
							predicate = (@class.func_0 = new Func<EFT.InventoryLogic.IContainer, bool>(@class.method_0));
						}
						ItemAddress toAddress = ((StackSlot)containers.First(predicate)).CreateItemAddress();
						GStruct156<IEnumerable<IRaiseEvents>> gstruct2 = InteractionsHandlerClass.smethod_32(itemToFind, toAddress, ref @struct);
						if (gstruct2.Failed)
						{
							flag = true;
							return gstruct2.Error;
						}
					}
				}
				Slot[] array = presetItem.Slots;
				Slot[] array2 = toItem.Slots;
				IWeapon weapon = presetItem as IWeapon;
				if (weapon != null)
				{
					array = array.Concat(weapon.Chambers).ToArray<Slot>();
					array2 = array2.Concat(((IWeapon)toItem).Chambers).ToArray<Slot>();
				}
				Slot[] array3 = array;
				for (int i = 0; i < array3.Length; i++)
				{
					InteractionsHandlerClass.Class2470 class2 = new InteractionsHandlerClass.Class2470();
					class2.presetSlot = array3[i];
					Item containedItem = class2.presetSlot.ContainedItem;
					if (containedItem != null && !@struct.transferIgnoreSlotsList.Contains(class2.presetSlot.ID) && !class2.presetSlot.IsSpecial && (!class2.presetSlot.Locked || !(class2.presetSlot.ID != EquipmentSlot.Pockets.ToStringNoBox<EquipmentSlot>())))
					{
						Slot slot = array2.First(new Func<Slot, bool>(class2.method_0));
						if (containedItem.ShownInSlot)
						{
							ItemAddress toAddress2 = slot.CreateItemAddress();
							GStruct156<IEnumerable<IRaiseEvents>> gstruct3 = InteractionsHandlerClass.smethod_32(containedItem, toAddress2, ref @struct);
							if (gstruct3.Failed)
							{
								flag = true;
								return gstruct3.Error;
							}
						}
						else
						{
							CompoundItem compoundItem = slot.ContainedItem as CompoundItem;
							if (compoundItem != null)
							{
								GStruct156<IEnumerable<IRaiseEvents>> gstruct4 = InteractionsHandlerClass.TransferContent((CompoundItem)containedItem, compoundItem, @struct.transferContainers, @struct.transferSource, @struct.inventoryController, @struct.preAllocatedNotFoundItems, @struct.transferIgnoreSlotsList, @struct.createFakeItems, false);
								if (!gstruct4.Succeeded)
								{
									flag = true;
									return gstruct4.Error;
								}
								@struct.operationResults.AddRange(gstruct4.Value);
							}
						}
					}
				}
				StashGridClass[] grids = presetItem.Grids;
				for (int i = 0; i < grids.Length; i++)
				{
					InteractionsHandlerClass.Class2471 class3 = new InteractionsHandlerClass.Class2471();
					class3.presetGrid = grids[i];
					foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in class3.presetGrid.ItemCollection)
					{
						Item item;
						LocationInGrid locationInGrid;
						keyValuePair.Deconstruct(out item, out locationInGrid);
						Item itemToFind2 = item;
						LocationInGrid locationInGrid2 = locationInGrid;
						IEnumerable<StashGridClass> grids2 = toItem.Grids;
						Func<StashGridClass, bool> predicate2;
						if ((predicate2 = class3.func_0) == null)
						{
							predicate2 = (class3.func_0 = new Func<StashGridClass, bool>(class3.method_0));
						}
						GClass3393 toAddress3 = grids2.First(predicate2).CreateItemAddress(locationInGrid2.Clone());
						GStruct156<IEnumerable<IRaiseEvents>> gstruct5 = InteractionsHandlerClass.smethod_32(itemToFind2, toAddress3, ref @struct);
						if (gstruct5.Failed)
						{
							flag = true;
							return gstruct5.Error;
						}
					}
				}
				result = @struct.operationResults;
			}
		}
		finally
		{
			if (simulate || flag)
			{
				@struct.operationResults.RollBack<IRaiseEvents>();
			}
		}
		return result;
	}

	// Token: 0x0600CFA3 RID: 53155 RVA: 0x00567B84 File Offset: 0x00565D84
	public static IEnumerable<Item> smethod_29(Item presetItem, IEnumerable<Item> foundItems)
	{
		InteractionsHandlerClass.Class2472 @class = new InteractionsHandlerClass.Class2472();
		@class.presetItem = presetItem;
		IOrderedEnumerable<Item> orderedEnumerable = foundItems.OrderByDescending(new Func<Item, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_14));
		IRelativeComponent relativeComponent;
		if (@class.presetItem.TryGetItemComponent<IRelativeComponent>(out relativeComponent))
		{
			return orderedEnumerable.ThenByDescending(new Func<Item, float>(InteractionsHandlerClass.Class2461.class2461_0.method_15));
		}
		if (@class.presetItem is GClass3248)
		{
			orderedEnumerable = orderedEnumerable.ThenByDescending(new Func<Item, bool>(@class.method_0));
			ArmorHolderComponent armorHolderComponent;
			if (@class.presetItem.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent))
			{
				orderedEnumerable = orderedEnumerable.ThenByDescending(new Func<Item, int>(InteractionsHandlerClass.Class2461.class2461_0.method_16));
			}
			return orderedEnumerable.ThenBy(new Func<Item, int>(InteractionsHandlerClass.Class2461.class2461_0.method_17));
		}
		if (@class.presetItem.StackMaxSize == 1)
		{
			return orderedEnumerable;
		}
		return orderedEnumerable.ThenBy(new Func<Item, int>(InteractionsHandlerClass.Class2461.class2461_0.method_18)).ThenBy(new Func<Item, bool>(@class.method_1));
	}

	// Token: 0x0600CFA4 RID: 53156 RVA: 0x00567CBC File Offset: 0x00565EBC
	public static GStruct156<IEnumerable<IRaiseEvents>> smethod_30(Item presetItem, IEnumerable<Item> foundItems, ItemAddress toAddress, IEnumerable<CompoundItem> transferContainers, CompoundItem transferSource, InventoryController inventoryController, [CanBeNull] List<Item> preAllocatedNotFoundItems, IEnumerable<string> transferIgnoreSlotsList, bool createFakeItems)
	{
		List<IRaiseEvents> list = new List<IRaiseEvents>();
		bool flag = presetItem is CompoundItem;
		foundItems = InteractionsHandlerClass.smethod_29(presetItem, foundItems);
		Item item = foundItems.First<Item>();
		bool flag2;
		if (flag)
		{
			flag2 = ((CompoundItem)item).GetAllItems().Any(new Func<Item, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_19));
		}
		else
		{
			flag2 = false;
		}
		bool flag3 = flag2;
		bool flag4 = flag && item.Compare(presetItem) && !flag3;
		bool flag5 = flag && presetItem is Weapon;
		if (presetItem.StackMaxSize > 1 && presetItem.StackObjectsCount < item.StackObjectsCount)
		{
			GStruct154<GClass3424> gstruct = InteractionsHandlerClass.SplitExact(item, presetItem.StackObjectsCount, toAddress, inventoryController, inventoryController, false);
			if (gstruct.Failed)
			{
				list.RollBack<IRaiseEvents>();
				return gstruct.Error;
			}
			item = gstruct.Value.ResultItem;
			list.Add(gstruct.Value);
		}
		if (!toAddress.Equals(item.CurrentAddress))
		{
			if (!flag4 && flag5)
			{
				Slot buildSlot = inventoryController.Inventory.SortingTable.BuildSlot;
				if (buildSlot.ContainedItem != null)
				{
					GClass3393 to = inventoryController.Inventory.SortingTable.Grid.FindLocationForItem(buildSlot.ContainedItem);
					GStruct154<GClass3411> gstruct2 = InteractionsHandlerClass.Move(buildSlot.ContainedItem, to, inventoryController, false);
					if (gstruct2.Failed)
					{
						list.RollBack<IRaiseEvents>();
						return gstruct2.Error;
					}
					list.Add(gstruct2.Value);
				}
				ItemAddress to2 = buildSlot.CreateItemAddress();
				GStruct154<GClass3411> gstruct3 = InteractionsHandlerClass.Move(item, to2, inventoryController, false);
				if (gstruct3.Failed)
				{
					list.RollBack<IRaiseEvents>();
					return gstruct3.Error;
				}
				list.Add(gstruct3.Value);
			}
			else
			{
				GStruct154<GClass3411> gstruct4 = InteractionsHandlerClass.Move(item, toAddress, inventoryController, false);
				if (gstruct4.Failed)
				{
					list.RollBack<IRaiseEvents>();
					return gstruct4.Error;
				}
				list.Add(gstruct4.Value);
			}
			TogglableComponent togglableComponent = item.GetItemComponentsInChildren(true).FirstOrDefault<TogglableComponent>();
			if (togglableComponent != null)
			{
				TogglableComponent togglableComponent2 = presetItem.GetItemComponentsInChildren(true).FirstOrDefault<TogglableComponent>();
				if (togglableComponent2 != null && togglableComponent.On != togglableComponent2.On)
				{
					GStruct154<GClass3430> gstruct5 = togglableComponent.Set(togglableComponent2.On, false, false);
					if (gstruct5.Failed)
					{
						list.RollBack<IRaiseEvents>();
						return gstruct5.Error;
					}
					list.Add(gstruct5.Value);
				}
			}
		}
		while (presetItem.StackObjectsCount > item.StackObjectsCount)
		{
			foreach (Item item2 in foundItems.Skip(1))
			{
				int num = presetItem.StackObjectsCount - item.StackObjectsCount;
				GStruct154<GInterface424> gstruct6;
				if (item2.StackObjectsCount > num)
				{
					gstruct6 = InteractionsHandlerClass.TransferExact(item2, num, item, inventoryController, false).Cast<GClass3425, GInterface424>();
				}
				else
				{
					gstruct6 = InteractionsHandlerClass.Merge(item2, item, inventoryController, false).Cast<GClass3417, GInterface424>();
				}
				if (gstruct6.Failed)
				{
					list.RollBack<IRaiseEvents>();
					return gstruct6.Error;
				}
				list.Add(gstruct6.Value);
				if (presetItem.StackObjectsCount == item.StackObjectsCount)
				{
					break;
				}
			}
		}
		CompoundItem compoundItem = item as CompoundItem;
		if (compoundItem == null || flag4)
		{
			return list;
		}
		GStruct156<IEnumerable<IRaiseEvents>> gstruct7 = InteractionsHandlerClass.TransferContent((CompoundItem)presetItem, compoundItem, transferContainers, transferSource, inventoryController, preAllocatedNotFoundItems, transferIgnoreSlotsList, createFakeItems, false);
		if (gstruct7.Failed)
		{
			list.RollBack<IRaiseEvents>();
			return gstruct7.Error;
		}
		list.AddRange(gstruct7.Value);
		if (flag5)
		{
			Weapon weapon = item as Weapon;
			FoldableComponent foldable = ((Weapon)presetItem).GetFoldable();
			FoldableComponent foldable2 = weapon.GetFoldable();
			if (foldable2 != null && foldable.Folded != foldable2.Folded)
			{
				GStruct154<GClass3428> gstruct8 = InteractionsHandlerClass.Fold(foldable2, foldable.Folded, false);
				if (gstruct8.Failed)
				{
					list.RollBack<IRaiseEvents>();
					return gstruct8.Error;
				}
				list.Add(gstruct8.Value);
			}
			if (toAddress is GClass3391 && weapon.MissingVitalParts.Any<Slot>())
			{
				toAddress = inventoryController.Inventory.SortingTable.Grid.FindLocationForItem(item);
			}
			GStruct154<GClass3411> gstruct9 = InteractionsHandlerClass.Move(item, toAddress, inventoryController, false);
			if (gstruct9.Failed)
			{
				list.RollBack<IRaiseEvents>();
				return gstruct9.Error;
			}
			list.Add(gstruct9.Value);
		}
		return list;
	}

	// Token: 0x0600CFA5 RID: 53157 RVA: 0x00568144 File Offset: 0x00566344
	public static IEnumerable<Item> smethod_31(Item presetItem, CompoundItem stashItem, SortingTableItemClass sortingTable)
	{
		InteractionsHandlerClass.Class2473 @class = new InteractionsHandlerClass.Class2473();
		@class.presetItem = presetItem;
		IEnumerable<Item> second = (stashItem is InventoryEquipment) ? stashItem.GetFirstLevelItems() : stashItem.GetNotMergedItems();
		return sortingTable.GetNotMergedItems().Concat(second).Where(new Func<Item, bool>(@class.method_0)).Where(new Func<Item, bool>(@class.method_1));
	}

	// Token: 0x0600CFA6 RID: 53158 RVA: 0x005681A4 File Offset: 0x005663A4
	public static GStruct156<IEnumerable<IRaiseEvents>> SwapEquipment(InventoryController inventoryController, InventoryEquipment equipment2, [CanBeNull] IEnumerable<string> ignoreSlotsList = null)
	{
		InteractionsHandlerClass.Class2474 @class = new InteractionsHandlerClass.Class2474();
		@class.ignoreSlotsList = ignoreSlotsList;
		if (@class.ignoreSlotsList == null)
		{
			@class.ignoreSlotsList = Array.Empty<string>();
		}
		List<IRaiseEvents> list = new List<IRaiseEvents>();
		InventoryEquipment equipment3 = inventoryController.Inventory.Equipment;
		Dictionary<Item, ItemAddress> value = equipment3.GetFirstLevelItems().Where(new Func<Item, bool>(@class.method_0)).ToDictionary(new Func<Item, Item>(InteractionsHandlerClass.Class2461.class2461_0.method_21), new Func<Item, ItemAddress>(InteractionsHandlerClass.Class2461.class2461_0.method_22));
		Dictionary<Item, ItemAddress> value2 = equipment2.GetFirstLevelItems().Where(new Func<Item, bool>(@class.method_1)).ToDictionary(new Func<Item, Item>(InteractionsHandlerClass.Class2461.class2461_0.method_23), new Func<Item, ItemAddress>(InteractionsHandlerClass.Class2461.class2461_0.method_24));
		GStruct156<IEnumerable<GInterface424>> gstruct = InteractionsHandlerClass.smethod_28(equipment3, inventoryController.Inventory.SortingTable.ToEnumerable<SortingTableItemClass>(), inventoryController, @class.ignoreSlotsList, InteractionsHandlerClass.EMoveItemOrder.ForcePush, false);
		if (gstruct.Failed)
		{
			list.RollBack<IRaiseEvents>();
			return gstruct.Error;
		}
		list.AddRange(gstruct.Value);
		foreach (KeyValuePair<InventoryEquipment, Dictionary<Item, ItemAddress>> keyValuePair in new Dictionary<InventoryEquipment, Dictionary<Item, ItemAddress>>
		{
			{
				equipment3,
				value2
			},
			{
				equipment2,
				value
			}
		})
		{
			InventoryEquipment inventoryEquipment;
			Dictionary<Item, ItemAddress> dictionary;
			keyValuePair.Deconstruct(out inventoryEquipment, out dictionary);
			GClass3248 rootItem = inventoryEquipment;
			Dictionary<Item, ItemAddress> dictionary2 = dictionary;
			List<EFT.InventoryLogic.IContainer> source = rootItem.GetFirstLevelContainers().ToList<EFT.InventoryLogic.IContainer>();
			foreach (KeyValuePair<Item, ItemAddress> keyValuePair2 in dictionary2)
			{
				Item item;
				ItemAddress itemAddress;
				keyValuePair2.Deconstruct(out item, out itemAddress);
				Item item2 = item;
				ItemAddress itemAddress2 = itemAddress;
				InteractionsHandlerClass.Class2475 class2 = new InteractionsHandlerClass.Class2475();
				class2.containerId = itemAddress2.Container.ID;
				EFT.InventoryLogic.IContainer container = source.First(new Func<EFT.InventoryLogic.IContainer, bool>(class2.method_0));
				StashGridClass stashGridClass = container as StashGridClass;
				ItemAddress itemAddress3;
				if (stashGridClass == null)
				{
					Slot slot = container as Slot;
					if (slot == null)
					{
						throw new Exception("not supported container!!!");
					}
					itemAddress3 = slot.CreateItemAddress();
				}
				else
				{
					itemAddress3 = stashGridClass.CreateItemAddress(((GClass3393)itemAddress2).LocationInGrid.Clone());
				}
				ItemAddress to = itemAddress3;
				GStruct154<IRaiseEvents> gstruct2 = InteractionsHandlerClass.Move(item2, to, inventoryController, false).Cast<GClass3411, IRaiseEvents>();
				if (gstruct2.Failed)
				{
					list.RollBack<IRaiseEvents>();
					return gstruct2.Error;
				}
				list.Add(gstruct2.Value);
			}
		}
		list.RollBack<IRaiseEvents>();
		return list;
	}

	// Token: 0x0600CFA7 RID: 53159 RVA: 0x00568488 File Offset: 0x00566688
	public static GStruct154<GClass3407> SimulatePlantTripwire(InventoryController controller, ThrowWeapItemClass tripwire, [CanBeNull] PlantingKitsItemClass plantingKit)
	{
		GStruct154<GClass3408> gstruct = InteractionsHandlerClass.Discard(tripwire, controller, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		List<GInterface433> list = new List<GInterface433>(2)
		{
			gstruct.Value
		};
		if (plantingKit != null)
		{
			GStruct154<GClass3408> gstruct2 = InteractionsHandlerClass.Discard(plantingKit, controller, true);
			if (gstruct2.Failed)
			{
				return gstruct2.Error;
			}
			list.Add(gstruct2.Value);
		}
		return new GClass3407(tripwire, plantingKit, new GClass3400(list.ToArray()));
	}

	// Token: 0x0600CFA8 RID: 53160 RVA: 0x00200863 File Offset: 0x001FEA63
	public static GStruct154<GClass3408> SimulateRechamberWeapon(InventoryController inventoryController, Weapon weapon)
	{
		return InteractionsHandlerClass.Discard(weapon.Chambers[0].ContainedItem as AmmoItemClass, inventoryController, true);
	}

	// Token: 0x0600CFA9 RID: 53161 RVA: 0x0056850C File Offset: 0x0056670C
	public static GStruct154<GClass3534> SetPinLockState(InventoryController controller, Item item, EItemPinLockState state, bool simulate)
	{
		EItemPinLockState pinLockState = item.PinLockState;
		if (state == pinLockState)
		{
			return new InteractionsHandlerClass.Class1026(item, state);
		}
		if (!InteractionsHandlerClass.IsPinLockStateAllowed(state, item.Parent, controller))
		{
			return new InteractionsHandlerClass.Class1027(state);
		}
		if (!simulate)
		{
			item.PinLockState = state;
		}
		return new GClass3534(controller, item, state, pinLockState);
	}

	// Token: 0x0600CFAA RID: 53162 RVA: 0x00568564 File Offset: 0x00566764
	public static bool IsPinLockStateAllowed(EItemPinLockState state, ItemAddress address, InventoryController controller)
	{
		if (state == EItemPinLockState.Free)
		{
			return true;
		}
		if (!(address is GClass3393))
		{
			return false;
		}
		if (address.IsChildOf(controller.Inventory.Stash, false))
		{
			return true;
		}
		SortingTableItemClass sortingTable = controller.Inventory.SortingTable;
		return address.IsChildOf(sortingTable, false) && (address.Container.ParentItem != sortingTable || state == EItemPinLockState.Pinned);
	}

	// Token: 0x0600CFAB RID: 53163 RVA: 0x005685C4 File Offset: 0x005667C4
	public static bool HasLockedContent(Item item, out GClass1540 error)
	{
		foreach (Item item2 in item.GetNotMergedItems())
		{
			if (item2.PinLockState == EItemPinLockState.Locked)
			{
				if (item2 != item)
				{
					CompoundItem compoundItem = item as CompoundItem;
					if (compoundItem != null)
					{
						error = new InteractionsHandlerClass.GClass1607(compoundItem, item2);
						goto IL_4C;
					}
				}
				error = new InteractionsHandlerClass.GClass1606(item2);
				IL_4C:
				return true;
			}
		}
		error = null;
		return false;
	}

	// Token: 0x0600CFAC RID: 53164 RVA: 0x00568644 File Offset: 0x00566844
	[CompilerGenerated]
	public static GStruct156<IEnumerable<IRaiseEvents>> smethod_32(Item itemToFind, ItemAddress toAddress, ref InteractionsHandlerClass.Struct902 struct902_0)
	{
		List<Item> list = InteractionsHandlerClass.smethod_31(itemToFind, struct902_0.transferSource, struct902_0.inventoryController.Inventory.SortingTable).ToList<Item>();
		int num = list.Sum(new Func<Item, int>(InteractionsHandlerClass.Class2461.class2461_0.method_13));
		bool flag = list.Count > 0 && num >= itemToFind.StackObjectsCount;
		if (list.Count == 0 || (itemToFind.StackMaxSize > 1 && !flag))
		{
			if (!struct902_0.createFakeItems)
			{
				return new GStruct156<IEnumerable<IRaiseEvents>>(Enumerable.Empty<IRaiseEvents>());
			}
			Item item = Singleton<ItemFactoryClass>.Instance.CreateItem(itemToFind.Id, itemToFind.TemplateId, null);
			if (struct902_0.preAllocatedNotFoundItems != null && !flag)
			{
				item.StackObjectsCount = itemToFind.StackObjectsCount - num;
				struct902_0.preAllocatedNotFoundItems.Add(item);
			}
			else
			{
				List<Item> preAllocatedNotFoundItems = struct902_0.preAllocatedNotFoundItems;
				if (preAllocatedNotFoundItems != null)
				{
					preAllocatedNotFoundItems.Add(itemToFind);
				}
			}
			list.Add(item);
			GClass3393 to = struct902_0.inventoryController.Inventory.SortingTable.Grid.FindLocationForItem(item);
			GStruct154<GClass3405> gstruct = InteractionsHandlerClass.Add(item, to, struct902_0.inventoryController, false);
			if (gstruct.Failed)
			{
				return gstruct.Error;
			}
			struct902_0.operationResults.Add(gstruct.Value);
		}
		GStruct156<IEnumerable<IRaiseEvents>> gstruct2 = InteractionsHandlerClass.smethod_30(itemToFind, list, toAddress, struct902_0.transferContainers, struct902_0.transferSource, struct902_0.inventoryController, struct902_0.preAllocatedNotFoundItems, struct902_0.transferIgnoreSlotsList, struct902_0.createFakeItems);
		if (gstruct2.Succeeded)
		{
			struct902_0.operationResults.AddRange(gstruct2.Value);
		}
		return gstruct2;
	}

	// Token: 0x020031B0 RID: 12720
	[Flags]
	public enum EMoveItemOrder
	{
		// Token: 0x04010C7E RID: 68734
		TryMerge = 1,
		// Token: 0x04010C7F RID: 68735
		TryTransfer = 3,
		// Token: 0x04010C80 RID: 68736
		PrioritizeParent = 4,
		// Token: 0x04010C81 RID: 68737
		PrioritizeTargetsOrder = 8,
		// Token: 0x04010C82 RID: 68738
		IgnoreItemParent = 16,
		// Token: 0x04010C83 RID: 68739
		TryEquip = 32,
		// Token: 0x04010C84 RID: 68740
		MoveToAnotherSide = 11,
		// Token: 0x04010C85 RID: 68741
		UnloadAmmo = 15,
		// Token: 0x04010C86 RID: 68742
		Apply = 19,
		// Token: 0x04010C87 RID: 68743
		PickUp = 51,
		// Token: 0x04010C88 RID: 68744
		UnloadWeapon = 12,
		// Token: 0x04010C89 RID: 68745
		ForcePush = 25
	}

	// Token: 0x020031B1 RID: 12721
	public enum EResizeAction
	{
		// Token: 0x04010C8B RID: 68747
		Addition,
		// Token: 0x04010C8C RID: 68748
		Removal,
		// Token: 0x04010C8D RID: 68749
		Fold,
		// Token: 0x04010C8E RID: 68750
		Unfold
	}

	// Token: 0x020031B2 RID: 12722
	public class GClass3394 : ItemAddress
	{
		// Token: 0x06014255 RID: 82517 RVA: 0x00252DF6 File Offset: 0x00250FF6
		public GClass3394(ItemAddress sourceAddress, bool searched) : base(sourceAddress.Container)
		{
			this.ItemAddress_0 = sourceAddress;
			this.Searched = searched;
		}

		// Token: 0x1700328C RID: 12940
		// (get) Token: 0x06014256 RID: 82518 RVA: 0x00252E12 File Offset: 0x00251012
		public override string ContainerName
		{
			get
			{
				return this.ItemAddress_0.ContainerName;
			}
		}

		// Token: 0x06014257 RID: 82519 RVA: 0x00252E1F File Offset: 0x0025101F
		public override GStruct156<int> GetMaxAddCount(Item item)
		{
			return this.ItemAddress_0.GetMaxAddCount(item);
		}

		// Token: 0x06014258 RID: 82520 RVA: 0x00252E2D File Offset: 0x0025102D
		public override GStruct154<GClass3414> Add(Item item, bool simulate)
		{
			return this.ItemAddress_0.Add(item, simulate);
		}

		// Token: 0x06014259 RID: 82521 RVA: 0x00252E3C File Offset: 0x0025103C
		public override GStruct154<GClass3414> AddWithoutRestrictions(Item item)
		{
			return this.ItemAddress_0.AddWithoutRestrictions(item);
		}

		// Token: 0x0601425A RID: 82522 RVA: 0x00252E4A File Offset: 0x0025104A
		public override GStruct154<GClass3413> Remove(Item item, bool simulate)
		{
			return this.ItemAddress_0.Remove(item, simulate);
		}

		// Token: 0x0601425B RID: 82523 RVA: 0x00252E59 File Offset: 0x00251059
		public override GStruct154<GClass3413> RemoveWithoutRestrictions(Item item)
		{
			return this.ItemAddress_0.RemoveWithoutRestrictions(item);
		}

		// Token: 0x0601425C RID: 82524 RVA: 0x00252E67 File Offset: 0x00251067
		public override GClass1950 ToDescriptor()
		{
			return this.ItemAddress_0.ToDescriptor();
		}

		// Token: 0x04010C8F RID: 68751
		public readonly bool Searched;

		// Token: 0x04010C90 RID: 68752
		[NonSerialized]
		public ItemAddress ItemAddress_0;
	}

	// Token: 0x020031B3 RID: 12723
	public class GClass1591 : InventoryError
	{
		// Token: 0x0601425D RID: 82525 RVA: 0x00252E74 File Offset: 0x00251074
		public GClass1591(Item item, Weapon weapon)
		{
			this.Item = item;
			this.Weapon = weapon;
		}

		// Token: 0x0601425E RID: 82526 RVA: 0x00252E8A File Offset: 0x0025108A
		public override string ToString()
		{
			return string.Format("Trying to manipulate a component {0} of inoperative weapon {1}.", this.Item, this.Weapon);
		}

		// Token: 0x0601425F RID: 82527 RVA: 0x00252EA2 File Offset: 0x002510A2
		public override string GetLocalizedDescription()
		{
			return "InventoryErrors/MalfunctionError".Localized(null);
		}

		// Token: 0x04010C91 RID: 68753
		public readonly Item Item;

		// Token: 0x04010C92 RID: 68754
		public readonly Weapon Weapon;
	}

	// Token: 0x020031B4 RID: 12724
	public class GClass1592 : InventoryError
	{
		// Token: 0x06014260 RID: 82528 RVA: 0x00252EAF File Offset: 0x002510AF
		public GClass1592(Item item)
		{
			this.Item = item;
		}

		// Token: 0x06014261 RID: 82529 RVA: 0x00252EBE File Offset: 0x002510BE
		public override string ToString()
		{
			return string.Format("Trying to move {0} to the same place where it is: {1}", this.Item, this.Item.Parent);
		}

		// Token: 0x06014262 RID: 82530 RVA: 0x00252EDB File Offset: 0x002510DB
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Same place".Localized(null);
		}

		// Token: 0x04010C93 RID: 68755
		public readonly Item Item;
	}

	// Token: 0x020031B5 RID: 12725
	public class GClass1593 : InventoryError
	{
		// Token: 0x06014263 RID: 82531 RVA: 0x00252EE8 File Offset: 0x002510E8
		public GClass1593(GClass3379 itemComponent)
		{
			this.Gclass3379_0 = itemComponent;
		}

		// Token: 0x06014264 RID: 82532 RVA: 0x00252EF7 File Offset: 0x002510F7
		public override string ToString()
		{
			return "Container " + this.Gclass3379_0.Item.ShortName.Localized(null) + " is locked.";
		}

		// Token: 0x04010C94 RID: 68756
		[NonSerialized]
		public GClass3379 Gclass3379_0;
	}

	// Token: 0x020031B6 RID: 12726
	public class GClass1594 : InventoryError
	{
		// Token: 0x06014265 RID: 82533 RVA: 0x00252F1E File Offset: 0x0025111E
		public GClass1594(ItemAddress address)
		{
			this.Address = address;
		}

		// Token: 0x06014266 RID: 82534 RVA: 0x00252F2D File Offset: 0x0025112D
		public override string ToString()
		{
			return string.Format("Trying to move item to trader's slot: {0}", this.Address);
		}

		// Token: 0x06014267 RID: 82535 RVA: 0x00252F3F File Offset: 0x0025113F
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Moving to trader".Localized(null);
		}

		// Token: 0x04010C95 RID: 68757
		public readonly ItemAddress Address;
	}

	// Token: 0x020031B7 RID: 12727
	public class GClass1595 : InventoryError
	{
		// Token: 0x06014268 RID: 82536 RVA: 0x00252F4C File Offset: 0x0025114C
		public GClass1595(ItemAddress address)
		{
			this.Address = address;
		}

		// Token: 0x06014269 RID: 82537 RVA: 0x00252F5B File Offset: 0x0025115B
		public override string ToString()
		{
			return string.Format("Trying to move item to SCAV's slot: {0}", this.Address);
		}

		// Token: 0x0601426A RID: 82538 RVA: 0x00252F6D File Offset: 0x0025116D
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Moving to scav".Localized(null);
		}

		// Token: 0x04010C96 RID: 68758
		public readonly ItemAddress Address;
	}

	// Token: 0x020031B8 RID: 12728
	public class GClass1596 : InventoryError
	{
		// Token: 0x0601426B RID: 82539 RVA: 0x00252F7A File Offset: 0x0025117A
		public GClass1596(ItemAddress address, int max)
		{
			this.ItemAddress_0 = address;
			this.Int_0 = max;
		}

		// Token: 0x0601426C RID: 82540 RVA: 0x00252F90 File Offset: 0x00251190
		public override string ToString()
		{
			return string.Format("Trying to move item to {0} (not allowed for deep move). Max: {1}", this.ItemAddress_0, this.Int_0);
		}

		// Token: 0x0601426D RID: 82541 RVA: 0x00252FAD File Offset: 0x002511AD
		public override string GetLocalizedDescription()
		{
			return string.Format("Inventory Errors/OverMaxBackbackDeep".Localized(null), this.Int_0);
		}

		// Token: 0x04010C97 RID: 68759
		[NonSerialized]
		public ItemAddress ItemAddress_0;

		// Token: 0x04010C98 RID: 68760
		[NonSerialized]
		public int Int_0;
	}

	// Token: 0x020031B9 RID: 12729
	public class GClass1597 : InventoryError
	{
		// Token: 0x0601426E RID: 82542 RVA: 0x00252FCA File Offset: 0x002511CA
		public GClass1597(ItemAddress address)
		{
			this.Address = address;
		}

		// Token: 0x0601426F RID: 82543 RVA: 0x00252FD9 File Offset: 0x002511D9
		public override string ToString()
		{
			return string.Format("Trying to take item to ragfair: {0}", this.Address);
		}

		// Token: 0x06014270 RID: 82544 RVA: 0x00252FEB File Offset: 0x002511EB
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Taking from ragfair".Localized(null);
		}

		// Token: 0x04010C99 RID: 68761
		public readonly ItemAddress Address;
	}

	// Token: 0x020031BA RID: 12730
	public class GClass1598 : InventoryError
	{
		// Token: 0x06014271 RID: 82545 RVA: 0x00252FF8 File Offset: 0x002511F8
		public GClass1598(UnlootableComponent unlootable)
		{
			this.Unlootable = unlootable;
		}

		// Token: 0x06014272 RID: 82546 RVA: 0x00253007 File Offset: 0x00251207
		public override string ToString()
		{
			return string.Format("Cannot loot unlootable {0}", this.Unlootable.Item);
		}

		// Token: 0x06014273 RID: 82547 RVA: 0x0025301E File Offset: 0x0025121E
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Looting unlootable".Localized(null);
		}

		// Token: 0x04010C9A RID: 68762
		public readonly UnlootableComponent Unlootable;
	}

	// Token: 0x020031BB RID: 12731
	public class GClass1599 : InventoryError
	{
		// Token: 0x06014274 RID: 82548 RVA: 0x0025302B File Offset: 0x0025122B
		public override string ToString()
		{
			return "Cannot put item to safe container";
		}

		// Token: 0x06014275 RID: 82549 RVA: 0x00253032 File Offset: 0x00251232
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Cannot put item to safe container".Localized(null);
		}
	}

	// Token: 0x020031BC RID: 12732
	public class GClass1600 : InventoryError
	{
		// Token: 0x06014277 RID: 82551 RVA: 0x00253047 File Offset: 0x00251247
		public GClass1600(Item item, string containerId)
		{
			this.Item_0 = item;
			this.String_0 = containerId;
		}

		// Token: 0x06014278 RID: 82552 RVA: 0x0025305D File Offset: 0x0025125D
		public override string ToString()
		{
			return string.Format("Cannot move item {0} during the raid from slot {1}", this.Item_0, this.String_0);
		}

		// Token: 0x06014279 RID: 82553 RVA: 0x00253075 File Offset: 0x00251275
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Cannot move item during the raid".Localized(null);
		}

		// Token: 0x04010C9B RID: 68763
		[NonSerialized]
		public Item Item_0;

		// Token: 0x04010C9C RID: 68764
		[NonSerialized]
		public string String_0;
	}

	// Token: 0x020031BD RID: 12733
	public class GClass1601 : InventoryError
	{
		// Token: 0x0601427A RID: 82554 RVA: 0x00253082 File Offset: 0x00251282
		public GClass1601(UnlootableComponent unlootable)
		{
			this.Unlootable = unlootable;
		}

		// Token: 0x0601427B RID: 82555 RVA: 0x00253091 File Offset: 0x00251291
		public override string ToString()
		{
			return string.Format("Cannot put unlootable {0}", this.Unlootable.Item);
		}

		// Token: 0x0601427C RID: 82556 RVA: 0x002530A8 File Offset: 0x002512A8
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Putting unlootable".Localized(null);
		}

		// Token: 0x04010C9D RID: 68765
		public readonly UnlootableComponent Unlootable;
	}

	// Token: 0x020031BE RID: 12734
	public class GClass1602 : InventoryError
	{
		// Token: 0x0601427D RID: 82557 RVA: 0x002530B5 File Offset: 0x002512B5
		public GClass1602(Item item)
		{
			this.Item_0 = item;
		}

		// Token: 0x0601427E RID: 82558 RVA: 0x002530C4 File Offset: 0x002512C4
		public override string ToString()
		{
			return string.Format("Cannot put a regular item {0} in a quest stash.", this.Item_0);
		}

		// Token: 0x0601427F RID: 82559 RVA: 0x002530D6 File Offset: 0x002512D6
		public override string GetLocalizedDescription()
		{
			return this.ToString();
		}

		// Token: 0x04010C9E RID: 68766
		[NonSerialized]
		public Item Item_0;
	}

	// Token: 0x020031BF RID: 12735
	public class GClass1603 : InventoryError
	{
		// Token: 0x06014280 RID: 82560 RVA: 0x002530DE File Offset: 0x002512DE
		public GClass1603(Item item)
		{
			this.Item_0 = item;
		}

		// Token: 0x06014281 RID: 82561 RVA: 0x002530ED File Offset: 0x002512ED
		public override string ToString()
		{
			return string.Format("Cannot put a quest item {0} in a regular container.", this.Item_0);
		}

		// Token: 0x06014282 RID: 82562 RVA: 0x002530FF File Offset: 0x002512FF
		public override string GetLocalizedDescription()
		{
			return this.ToString();
		}

		// Token: 0x04010C9F RID: 68767
		[NonSerialized]
		public Item Item_0;
	}

	// Token: 0x020031C0 RID: 12736
	public class GClass1604 : InventoryError
	{
		// Token: 0x06014283 RID: 82563 RVA: 0x00253107 File Offset: 0x00251307
		public GClass1604(Item item, ItemAddress location, int maxAllowedCount)
		{
			this.Item = item;
			this.Location = location;
			this.MaxAllowedCount = maxAllowedCount;
		}

		// Token: 0x06014284 RID: 82564 RVA: 0x006E4344 File Offset: 0x006E2544
		public override string ToString()
		{
			return string.Format("{0} cannot be added to {1} because its stack count is too large ({2} > {3})", new object[]
			{
				this.Item,
				this.Location,
				this.Item.StackObjectsCount,
				this.MaxAllowedCount
			});
		}

		// Token: 0x04010CA0 RID: 68768
		public readonly Item Item;

		// Token: 0x04010CA1 RID: 68769
		public readonly ItemAddress Location;

		// Token: 0x04010CA2 RID: 68770
		public readonly int MaxAllowedCount;
	}

	// Token: 0x020031C1 RID: 12737
	public class GClass1605 : InventoryError
	{
		// Token: 0x06014285 RID: 82565 RVA: 0x00253124 File Offset: 0x00251324
		public GClass1605(Item item, Item conflictingItem, ItemAddress to, XYCellSizeStruct newSize)
		{
			this.Item = item;
			this.To = to;
			this.NewSize = newSize;
			this.ConflictingItem = conflictingItem;
		}

		// Token: 0x06014286 RID: 82566 RVA: 0x00253149 File Offset: 0x00251349
		public override string ToString()
		{
			return string.Format("Cannot add/remove {0} to {1} because of resizing", this.Item, this.To);
		}

		// Token: 0x06014287 RID: 82567 RVA: 0x00253161 File Offset: 0x00251361
		public override string GetLocalizedDescription()
		{
			string format = "Inventory Errors/Cannot resize {0} {1}".Localized(null);
			object arg = this.Item.ShortName.Localized(null);
			ItemAddress to = this.To;
			return string.Format(format, arg, (to != null) ? to.ContainerName.Localized(null) : null);
		}

		// Token: 0x04010CA3 RID: 68771
		public readonly Item Item;

		// Token: 0x04010CA4 RID: 68772
		public readonly Item ConflictingItem;

		// Token: 0x04010CA5 RID: 68773
		public readonly ItemAddress To;

		// Token: 0x04010CA6 RID: 68774
		public readonly XYCellSizeStruct NewSize;
	}

	// Token: 0x020031C2 RID: 12738
	public class Class1026 : InventoryError
	{
		// Token: 0x06014288 RID: 82568 RVA: 0x0025319C File Offset: 0x0025139C
		public Class1026(Item item, EItemPinLockState state)
		{
			this.Item_0 = item;
			this.EitemPinLockState_0 = state;
		}

		// Token: 0x06014289 RID: 82569 RVA: 0x006E4394 File Offset: 0x006E2594
		public override string GetLocalizedDescription()
		{
			string id;
			switch (this.EitemPinLockState_0)
			{
			case EItemPinLockState.Free:
				id = "InventoryErrors/PinLock/ItemAlreadyUnlocked{0}";
				break;
			case EItemPinLockState.Pinned:
				id = "InventoryErrors/PinLock/ItemAlreadyPinned{0}";
				break;
			case EItemPinLockState.Locked:
				id = "InventoryErrors/PinLock/ItemAlreadyLocked{0}";
				break;
			default:
				throw new ArgumentOutOfRangeException(this.EitemPinLockState_0.ToString());
			}
			return string.Format(id.Localized(null), this.Item_0.TemplateId.LocalizedName());
		}

		// Token: 0x04010CA7 RID: 68775
		[NonSerialized]
		public const string String_0 = "InventoryErrors/PinLock/ItemAlreadyUnlocked{0}";

		// Token: 0x04010CA8 RID: 68776
		[NonSerialized]
		public const string String_1 = "InventoryErrors/PinLock/ItemAlreadyPinned{0}";

		// Token: 0x04010CA9 RID: 68777
		[NonSerialized]
		public const string String_2 = "InventoryErrors/PinLock/ItemAlreadyLocked{0}";

		// Token: 0x04010CAA RID: 68778
		[NonSerialized]
		public Item Item_0;

		// Token: 0x04010CAB RID: 68779
		[NonSerialized]
		public EItemPinLockState EitemPinLockState_0;
	}

	// Token: 0x020031C3 RID: 12739
	public class Class1027 : InventoryError
	{
		// Token: 0x0601428A RID: 82570 RVA: 0x002531B2 File Offset: 0x002513B2
		public Class1027(EItemPinLockState state)
		{
			this.EitemPinLockState_0 = state;
		}

		// Token: 0x0601428B RID: 82571 RVA: 0x006E4404 File Offset: 0x006E2604
		public override string GetLocalizedDescription()
		{
			EItemPinLockState eitemPinLockState_ = this.EitemPinLockState_0;
			if (eitemPinLockState_ == EItemPinLockState.Pinned)
			{
				return "InventoryErrors/PinLock/ItemPinInWrongContainer".Localized(null);
			}
			if (eitemPinLockState_ == EItemPinLockState.Locked)
			{
				return "InventoryErrors/PinLock/ItemLockInWrongContainer".Localized(null);
			}
			throw new ArgumentOutOfRangeException(this.EitemPinLockState_0.ToString());
		}

		// Token: 0x04010CAC RID: 68780
		[NonSerialized]
		public const string String_0 = "InventoryErrors/PinLock/ItemLockInWrongContainer";

		// Token: 0x04010CAD RID: 68781
		[NonSerialized]
		public const string String_1 = "InventoryErrors/PinLock/ItemPinInWrongContainer";

		// Token: 0x04010CAE RID: 68782
		[NonSerialized]
		public EItemPinLockState EitemPinLockState_0;
	}

	// Token: 0x020031C4 RID: 12740
	public class GClass1606 : InventoryError
	{
		// Token: 0x0601428C RID: 82572 RVA: 0x002531C1 File Offset: 0x002513C1
		public GClass1606(Item item)
		{
			this.Item_0 = item;
		}

		// Token: 0x0601428D RID: 82573 RVA: 0x002531D0 File Offset: 0x002513D0
		public override string ToString()
		{
			return string.Format("Cannot manipulate locked item {0}", this.Item_0);
		}

		// Token: 0x0601428E RID: 82574 RVA: 0x002531E2 File Offset: 0x002513E2
		public override string GetLocalizedDescription()
		{
			return "InventoryErrors/PinLock/ItemLocked".Localized(null);
		}

		// Token: 0x04010CAF RID: 68783
		[NonSerialized]
		public Item Item_0;
	}

	// Token: 0x020031C5 RID: 12741
	public class GClass1607 : InventoryError
	{
		// Token: 0x0601428F RID: 82575 RVA: 0x002531EF File Offset: 0x002513EF
		public GClass1607(CompoundItem container, Item lockedItem)
		{
			this.CompoundItem_0 = container;
			this.Item_0 = lockedItem;
		}

		// Token: 0x06014290 RID: 82576 RVA: 0x00253205 File Offset: 0x00251405
		public override string ToString()
		{
			return string.Format("Cannot manipulate a container {0} witch a locked item {1} inside", this.CompoundItem_0, this.Item_0);
		}

		// Token: 0x06014291 RID: 82577 RVA: 0x0025321D File Offset: 0x0025141D
		public override string GetLocalizedDescription()
		{
			return string.Format("InventoryErrors/PinLock/ContainerHasLockedItem{0}".Localized(null), this.Item_0.Name.Localized(null));
		}

		// Token: 0x04010CB0 RID: 68784
		[NonSerialized]
		public CompoundItem CompoundItem_0;

		// Token: 0x04010CB1 RID: 68785
		[NonSerialized]
		public Item Item_0;
	}

	// Token: 0x020031C6 RID: 12742
	public class GClass1608 : InventoryError
	{
		// Token: 0x06014292 RID: 82578 RVA: 0x00253240 File Offset: 0x00251440
		public GClass1608(Item item, ItemAddress to)
		{
			this.Item = item;
			this.To = to;
		}

		// Token: 0x06014293 RID: 82579 RVA: 0x00253256 File Offset: 0x00251456
		public override string ToString()
		{
			return string.Format("Cannot add {0} to {1} because it would create infinite cycle", this.Item, this.To);
		}

		// Token: 0x06014294 RID: 82580 RVA: 0x0025326E File Offset: 0x0025146E
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Infinite item cycle".Localized(null);
		}

		// Token: 0x04010CB2 RID: 68786
		public readonly Item Item;

		// Token: 0x04010CB3 RID: 68787
		public readonly ItemAddress To;
	}

	// Token: 0x020031C7 RID: 12743
	public class GClass1609 : InventoryError
	{
		// Token: 0x06014295 RID: 82581 RVA: 0x0025327B File Offset: 0x0025147B
		public GClass1609(Item item, int limit, int availableCount)
		{
			this.Item = item;
			this.Limit = limit;
			this.AvailableCount = availableCount;
		}

		// Token: 0x06014296 RID: 82582 RVA: 0x006E4450 File Offset: 0x006E2650
		public override string ToString()
		{
			return string.Format("Exceeded the maximum limit of item {0} in the inventory ({1} max)", this.Item, this.Limit.ToString());
		}

		// Token: 0x06014297 RID: 82583 RVA: 0x006E447C File Offset: 0x006E267C
		public override string GetLocalizedDescription()
		{
			return string.Format("Inventory Errors/Exceeded the maximum limit of item {0} in the inventory ({1} max)".Localized(null), this.Item.Name.Localized(null), this.Limit.ToString());
		}

		// Token: 0x04010CB4 RID: 68788
		public readonly Item Item;

		// Token: 0x04010CB5 RID: 68789
		public readonly int Limit;

		// Token: 0x04010CB6 RID: 68790
		public readonly int AvailableCount;
	}

	// Token: 0x020031C8 RID: 12744
	public class GClass1610 : InventoryError
	{
		// Token: 0x06014298 RID: 82584 RVA: 0x00253298 File Offset: 0x00251498
		public GClass1610(Item item)
		{
			this.Item = item;
		}

		// Token: 0x06014299 RID: 82585 RVA: 0x002532A7 File Offset: 0x002514A7
		public override string ToString()
		{
			return string.Format("Mod {0} cannot be installed to folded weapon", this.Item);
		}

		// Token: 0x0601429A RID: 82586 RVA: 0x002532B9 File Offset: 0x002514B9
		public override string GetLocalizedDescription()
		{
			return string.Format("Inventory Errors/Mod {0} cannot be installed to folded weapon".Localized(null), this.Item.ShortName.Localized(null));
		}

		// Token: 0x04010CB7 RID: 68791
		public readonly Item Item;
	}

	// Token: 0x020031C9 RID: 12745
	public class GClass1611 : InventoryError
	{
		// Token: 0x0601429B RID: 82587 RVA: 0x002532DC File Offset: 0x002514DC
		public GClass1611(Item item)
		{
			this.Item = item;
		}

		// Token: 0x0601429C RID: 82588 RVA: 0x002532EB File Offset: 0x002514EB
		public override string ToString()
		{
			return string.Format("Trying to loot item [{0}] that can never be looted (item type: [{1}])", this.Item, this.Item.GetType());
		}

		// Token: 0x0601429D RID: 82589 RVA: 0x00253308 File Offset: 0x00251508
		public override string GetLocalizedDescription()
		{
			return string.Format("Inventory Errors/Trying to loot item [{0}] that can never be looted (item type: [{1}])".Localized(null), this.Item.ShortName.Localized(null), this.Item.GetType());
		}

		// Token: 0x04010CB8 RID: 68792
		public readonly Item Item;
	}

	// Token: 0x020031CA RID: 12746
	[CompilerGenerated]
	[Serializable]
	public class Class2461
	{
		// Token: 0x060142A0 RID: 82592 RVA: 0x0025334A File Offset: 0x0025154A
		public bool method_0(EFT.InventoryLogic.IContainer container)
		{
			return !(container.ParentItem is MobContainerItemClass);
		}

		// Token: 0x060142A1 RID: 82593 RVA: 0x0025335D File Offset: 0x0025155D
		public IEnumerable<Item> method_1(EFT.InventoryLogic.IContainer x)
		{
			return x.Items;
		}

		// Token: 0x060142A2 RID: 82594 RVA: 0x00253365 File Offset: 0x00251565
		public bool method_2(StackableItemItemClass x)
		{
			return x.StackObjectsCount < x.StackMaxSize;
		}

		// Token: 0x060142A3 RID: 82595 RVA: 0x00253375 File Offset: 0x00251575
		public IEnumerable<Item> method_3(EFT.InventoryLogic.IContainer x)
		{
			return x.Items;
		}

		// Token: 0x060142A4 RID: 82596 RVA: 0x0025337D File Offset: 0x0025157D
		public bool method_4(Mod x)
		{
			return x.BlocksFolding;
		}

		// Token: 0x060142A5 RID: 82597 RVA: 0x00253385 File Offset: 0x00251585
		public bool method_5(Mod x)
		{
			return x.BlocksFolding;
		}

		// Token: 0x060142A6 RID: 82598 RVA: 0x0025338D File Offset: 0x0025158D
		public bool method_6(Slot slot)
		{
			return slot.ContainedItem != null;
		}

		// Token: 0x060142A7 RID: 82599 RVA: 0x00253398 File Offset: 0x00251598
		public IEnumerable<Item> method_7(Slot slot)
		{
			return slot.ContainedItem.GetAllItems();
		}

		// Token: 0x060142A8 RID: 82600 RVA: 0x002533A5 File Offset: 0x002515A5
		public bool method_8(Item x)
		{
			return x is MarkOfUnknownItemClass;
		}

		// Token: 0x060142A9 RID: 82601 RVA: 0x002533B0 File Offset: 0x002515B0
		public IEnumerable<Item> method_9(StashGridClass grid)
		{
			return grid.Items;
		}

		// Token: 0x060142AA RID: 82602 RVA: 0x002533B8 File Offset: 0x002515B8
		public bool method_10(Item gridItem)
		{
			return gridItem.PinLockState == EItemPinLockState.Free;
		}

		// Token: 0x060142AB RID: 82603 RVA: 0x006E44B8 File Offset: 0x006E26B8
		public bool method_11(Item item)
		{
			Weapon weapon = item as Weapon;
			return weapon == null || !weapon.MissingVitalParts.Any<Slot>();
		}

		// Token: 0x060142AC RID: 82604 RVA: 0x002533C3 File Offset: 0x002515C3
		public MongoID method_12(Item item)
		{
			return item.TemplateId;
		}

		// Token: 0x060142AD RID: 82605 RVA: 0x002533CB File Offset: 0x002515CB
		public int method_13(Item stackItem)
		{
			return stackItem.StackObjectsCount;
		}

		// Token: 0x060142AE RID: 82606 RVA: 0x006E44E0 File Offset: 0x006E26E0
		public bool method_14(Item item)
		{
			GClass1540 gclass;
			return !InteractionsHandlerClass.HasLockedContent(item, out gclass);
		}

		// Token: 0x060142AF RID: 82607 RVA: 0x002533D3 File Offset: 0x002515D3
		public float method_15(Item item)
		{
			return item.GetItemComponent<IRelativeComponent>().RelativeValue;
		}

		// Token: 0x060142B0 RID: 82608 RVA: 0x002533E0 File Offset: 0x002515E0
		public int method_16(Item x)
		{
			return x.GetItemComponent<ArmorHolderComponent>().MoveAbleArmorPlates.Count<ArmorPlateItemClass>();
		}

		// Token: 0x060142B1 RID: 82609 RVA: 0x002533F2 File Offset: 0x002515F2
		public int method_17(Item x)
		{
			return x.GetAllItems().Count<Item>();
		}

		// Token: 0x060142B2 RID: 82610 RVA: 0x002533FF File Offset: 0x002515FF
		public int method_18(Item itemStack)
		{
			return itemStack.StackObjectsCount;
		}

		// Token: 0x060142B3 RID: 82611 RVA: 0x00253407 File Offset: 0x00251607
		public bool method_19(Item item)
		{
			return item.Components.Any(new Func<IItemComponent, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_20));
		}

		// Token: 0x060142B4 RID: 82612 RVA: 0x00253433 File Offset: 0x00251633
		public bool method_20(IItemComponent component)
		{
			return component is IRelativeComponent;
		}

		// Token: 0x060142B5 RID: 82613 RVA: 0x0025343E File Offset: 0x0025163E
		public Item method_21(Item item)
		{
			return item;
		}

		// Token: 0x060142B6 RID: 82614 RVA: 0x00253441 File Offset: 0x00251641
		public ItemAddress method_22(Item item)
		{
			return item.Parent;
		}

		// Token: 0x060142B7 RID: 82615 RVA: 0x00253449 File Offset: 0x00251649
		public Item method_23(Item item)
		{
			return item;
		}

		// Token: 0x060142B8 RID: 82616 RVA: 0x0025344C File Offset: 0x0025164C
		public ItemAddress method_24(Item item)
		{
			return item.Parent;
		}

		// Token: 0x04010CB9 RID: 68793
		public static readonly InteractionsHandlerClass.Class2461 class2461_0 = new InteractionsHandlerClass.Class2461();

		// Token: 0x04010CBA RID: 68794
		public static Func<EFT.InventoryLogic.IContainer, bool> func_0;

		// Token: 0x04010CBB RID: 68795
		public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_1;

		// Token: 0x04010CBC RID: 68796
		public static Func<StackableItemItemClass, bool> func_2;

		// Token: 0x04010CBD RID: 68797
		public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_3;

		// Token: 0x04010CBE RID: 68798
		public static Func<Mod, bool> func_4;

		// Token: 0x04010CBF RID: 68799
		public static Func<Mod, bool> func_5;

		// Token: 0x04010CC0 RID: 68800
		public static Func<Slot, bool> func_6;

		// Token: 0x04010CC1 RID: 68801
		public static Func<Slot, IEnumerable<Item>> func_7;

		// Token: 0x04010CC2 RID: 68802
		public static Func<Item, bool> func_8;

		// Token: 0x04010CC3 RID: 68803
		public static Func<StashGridClass, IEnumerable<Item>> func_9;

		// Token: 0x04010CC4 RID: 68804
		public static Func<Item, bool> func_10;

		// Token: 0x04010CC5 RID: 68805
		public static Func<Item, bool> func_11;

		// Token: 0x04010CC6 RID: 68806
		public static Func<Item, MongoID> func_12;

		// Token: 0x04010CC7 RID: 68807
		public static Func<Item, int> func_13;

		// Token: 0x04010CC8 RID: 68808
		public static Func<Item, bool> func_14;

		// Token: 0x04010CC9 RID: 68809
		public static Func<Item, float> func_15;

		// Token: 0x04010CCA RID: 68810
		public static Func<Item, int> func_16;

		// Token: 0x04010CCB RID: 68811
		public static Func<Item, int> func_17;

		// Token: 0x04010CCC RID: 68812
		public static Func<Item, int> func_18;

		// Token: 0x04010CCD RID: 68813
		public static Func<IItemComponent, bool> func_19;

		// Token: 0x04010CCE RID: 68814
		public static Func<Item, bool> func_20;

		// Token: 0x04010CCF RID: 68815
		public static Func<Item, Item> func_21;

		// Token: 0x04010CD0 RID: 68816
		public static Func<Item, ItemAddress> func_22;

		// Token: 0x04010CD1 RID: 68817
		public static Func<Item, Item> func_23;

		// Token: 0x04010CD2 RID: 68818
		public static Func<Item, ItemAddress> func_24;
	}

	// Token: 0x020031CB RID: 12747
	[CompilerGenerated]
	[Serializable]
	public class Class2462<TConditional> where TConditional : AbstractQuestClass<TConditional>
	{
		// Token: 0x060142BB RID: 82619 RVA: 0x00253468 File Offset: 0x00251668
		public bool method_0(QuestRewardDataClass r)
		{
			return r.type == ERewardType.Achievement;
		}

		// Token: 0x04010CD3 RID: 68819
		public static readonly InteractionsHandlerClass.Class2462<TConditional> class2462_0 = new InteractionsHandlerClass.Class2462<TConditional>();

		// Token: 0x04010CD4 RID: 68820
		public static Func<QuestRewardDataClass, bool> func_0;
	}

	// Token: 0x020031CC RID: 12748
	[CompilerGenerated]
	public class Class2463
	{
		// Token: 0x060142BD RID: 82621 RVA: 0x0025347C File Offset: 0x0025167C
		public bool method_0(KeyValuePair<EBoundItem, Item> x)
		{
			return x.Value == this.item;
		}

		// Token: 0x04010CD5 RID: 68821
		public Item item;
	}

	// Token: 0x020031CD RID: 12749
	[CompilerGenerated]
	public class Class2464
	{
		// Token: 0x060142BF RID: 82623 RVA: 0x006E44F8 File Offset: 0x006E26F8
		public IEnumerable<EFT.InventoryLogic.IContainer> method_0(CompoundItem compoundItem)
		{
			StashItemClass stashItemClass = compoundItem as StashItemClass;
			if (stashItemClass != null)
			{
				return stashItemClass.Grids;
			}
			InventoryEquipment inventoryEquipment = compoundItem as InventoryEquipment;
			if (inventoryEquipment == null)
			{
				return compoundItem.Containers;
			}
			IEnumerable<EFT.InventoryLogic.IContainer> prioritizedContainersForLoot = inventoryEquipment.GetPrioritizedContainersForLoot(this.item);
			if (this.controller != inventoryEquipment.Owner)
			{
				return prioritizedContainersForLoot.Where(new Func<EFT.InventoryLogic.IContainer, bool>(InteractionsHandlerClass.Class2461.class2461_0.method_0));
			}
			return prioritizedContainersForLoot;
		}

		// Token: 0x060142C0 RID: 82624 RVA: 0x006E456C File Offset: 0x006E276C
		public GStruct154<GInterface424> method_1(IEnumerable<EFT.InventoryLogic.IContainer> containersToPut)
		{
			Error error = containersToPut.IsNullOrEmpty<EFT.InventoryLogic.IContainer>() ? this.noActionsError : this.noSpaceError;
			StackableItemItemClass targetItem2;
			if (this.order.HasFlag(InteractionsHandlerClass.EMoveItemOrder.TryTransfer))
			{
				StackableItemItemClass targetItem;
				if (InteractionsHandlerClass.smethod_0(containersToPut, this.item, out targetItem, 1))
				{
					GStruct154<GInterface429> source = InteractionsHandlerClass.TransferOrMerge(this.item, targetItem, this.controller, this.simulate);
					if (source.Succeeded)
					{
						return source.Cast<GInterface429, GInterface424>();
					}
					error = source.Error;
				}
			}
			else if (this.order.HasFlag(InteractionsHandlerClass.EMoveItemOrder.TryMerge) && InteractionsHandlerClass.smethod_0(containersToPut, this.item, out targetItem2, 0))
			{
				GStruct154<GClass3417> source2 = InteractionsHandlerClass.Merge(this.item, targetItem2, this.controller, this.simulate);
				if (source2.Succeeded)
				{
					return source2.Cast<GClass3417, GInterface424>();
				}
				error = source2.Error;
			}
			using (IEnumerator<EFT.InventoryLogic.IContainer> enumerator = containersToPut.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemAddress itemAddress;
					if (enumerator.Current.TryFindLocationForItem(this.item, out itemAddress) && !this.item.Parent.Equals(itemAddress))
					{
						GStruct154<GClass3411> gstruct = InteractionsHandlerClass.Move(this.item, itemAddress, this.controller, this.simulate);
						if (gstruct.Failed)
						{
							error = gstruct.Error;
							break;
						}
						if (!gstruct.Value.ItemsDestroyRequired)
						{
							return gstruct.Cast<GClass3411, GInterface424>();
						}
						error = new GClass1583(this.item, gstruct.Value.ItemsToDestroy);
						break;
					}
				}
				goto IL_182;
			}
			GStruct154<GInterface424> result;
			return result;
			IL_182:
			return error;
		}

		// Token: 0x04010CD6 RID: 68822
		public Item item;

		// Token: 0x04010CD7 RID: 68823
		public TraderControllerClass controller;

		// Token: 0x04010CD8 RID: 68824
		public Error noActionsError;

		// Token: 0x04010CD9 RID: 68825
		public Error noSpaceError;

		// Token: 0x04010CDA RID: 68826
		public InteractionsHandlerClass.EMoveItemOrder order;

		// Token: 0x04010CDB RID: 68827
		public bool simulate;
	}

	// Token: 0x020031CE RID: 12750
	[CompilerGenerated]
	public class Class2465
	{
		// Token: 0x060142C2 RID: 82626 RVA: 0x0025349D File Offset: 0x0025169D
		public bool method_0(StackableItemItemClass x)
		{
			return x != this.itemToMerge;
		}

		// Token: 0x060142C3 RID: 82627 RVA: 0x002534AB File Offset: 0x002516AB
		public bool method_1(StackableItemItemClass x)
		{
			return x.TemplateId == this.itemToMerge.TemplateId;
		}

		// Token: 0x060142C4 RID: 82628 RVA: 0x002534C3 File Offset: 0x002516C3
		public bool method_2(StackableItemItemClass x)
		{
			return x.SpawnedInSession == this.itemToMerge.SpawnedInSession;
		}

		// Token: 0x060142C5 RID: 82629 RVA: 0x002534D8 File Offset: 0x002516D8
		public bool method_3(StackableItemItemClass item)
		{
			return this.overrideCount <= item.StackMaxSize - item.StackObjectsCount;
		}

		// Token: 0x04010CDC RID: 68828
		public Item itemToMerge;

		// Token: 0x04010CDD RID: 68829
		public int overrideCount;
	}

	// Token: 0x020031CF RID: 12751
	[CompilerGenerated]
	public class Class2466
	{
		// Token: 0x060142C7 RID: 82631 RVA: 0x002534FA File Offset: 0x002516FA
		public bool method_0(GClass3248 containerCollection)
		{
			return containerCollection == this.oldStash;
		}

		// Token: 0x04010CDE RID: 68830
		public CompoundItem oldStash;
	}

	// Token: 0x020031D0 RID: 12752
	[CompilerGenerated]
	public class Class2467
	{
		// Token: 0x060142C9 RID: 82633 RVA: 0x0025350D File Offset: 0x0025170D
		public bool method_0(StashGridClass newGrid)
		{
			return newGrid.ID == this.<oldGridAddress>5__2.Grid.ID;
		}

		// Token: 0x060142CA RID: 82634 RVA: 0x0025352A File Offset: 0x0025172A
		public bool method_1(Slot newSlot)
		{
			return newSlot.ID == this.<oldSlotAddress>5__3.Slot.ID;
		}

		// Token: 0x04010CDF RID: 68831
		public GClass3393 <oldGridAddress>5__2;

		// Token: 0x04010CE0 RID: 68832
		public GClass3391 <oldSlotAddress>5__3;
	}

	// Token: 0x020031D1 RID: 12753
	[CompilerGenerated]
	public class Class2468
	{
		// Token: 0x060142CC RID: 82636 RVA: 0x0025354F File Offset: 0x0025174F
		public bool method_0(Item item)
		{
			return !object.Equals(item.Parent, this.itemAddress);
		}

		// Token: 0x04010CE1 RID: 68833
		public ItemAddress itemAddress;
	}

	// Token: 0x020031D2 RID: 12754
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct902
	{
		// Token: 0x04010CE2 RID: 68834
		public CompoundItem transferSource;

		// Token: 0x04010CE3 RID: 68835
		public InventoryController inventoryController;

		// Token: 0x04010CE4 RID: 68836
		public bool createFakeItems;

		// Token: 0x04010CE5 RID: 68837
		public List<Item> preAllocatedNotFoundItems;

		// Token: 0x04010CE6 RID: 68838
		public List<IRaiseEvents> operationResults;

		// Token: 0x04010CE7 RID: 68839
		public IEnumerable<CompoundItem> transferContainers;

		// Token: 0x04010CE8 RID: 68840
		public IEnumerable<string> transferIgnoreSlotsList;
	}

	// Token: 0x020031D3 RID: 12755
	[CompilerGenerated]
	public class Class2469
	{
		// Token: 0x060142CE RID: 82638 RVA: 0x0025356D File Offset: 0x0025176D
		public bool method_0(EFT.InventoryLogic.IContainer foundGrid)
		{
			return foundGrid.ID == this.ammoContainer.Cartridges.ID;
		}

		// Token: 0x04010CE9 RID: 68841
		public IAmmoContainer ammoContainer;

		// Token: 0x04010CEA RID: 68842
		public Func<EFT.InventoryLogic.IContainer, bool> func_0;
	}

	// Token: 0x020031D4 RID: 12756
	[CompilerGenerated]
	public class Class2470
	{
		// Token: 0x060142D0 RID: 82640 RVA: 0x00253592 File Offset: 0x00251792
		public bool method_0(Slot foundSlot)
		{
			return foundSlot.ID == this.presetSlot.ID;
		}

		// Token: 0x04010CEB RID: 68843
		public Slot presetSlot;
	}

	// Token: 0x020031D5 RID: 12757
	[CompilerGenerated]
	public class Class2471
	{
		// Token: 0x060142D2 RID: 82642 RVA: 0x002535B2 File Offset: 0x002517B2
		public bool method_0(StashGridClass foundGrid)
		{
			return foundGrid.ID == this.presetGrid.ID;
		}

		// Token: 0x04010CEC RID: 68844
		public StashGridClass presetGrid;

		// Token: 0x04010CED RID: 68845
		public Func<StashGridClass, bool> func_0;
	}

	// Token: 0x020031D6 RID: 12758
	[CompilerGenerated]
	public class Class2472
	{
		// Token: 0x060142D4 RID: 82644 RVA: 0x002535D2 File Offset: 0x002517D2
		public bool method_0(Item x)
		{
			return x.Compare(this.presetItem);
		}

		// Token: 0x060142D5 RID: 82645 RVA: 0x002535E0 File Offset: 0x002517E0
		public bool method_1(Item itemStack)
		{
			return itemStack.StackObjectsCount == this.presetItem.StackObjectsCount;
		}

		// Token: 0x04010CEE RID: 68846
		public Item presetItem;
	}

	// Token: 0x020031D7 RID: 12759
	[CompilerGenerated]
	public class Class2473
	{
		// Token: 0x060142D7 RID: 82647 RVA: 0x002535FD File Offset: 0x002517FD
		public bool method_0(Item availableItem)
		{
			return availableItem.TemplateId == this.presetItem.TemplateId;
		}

		// Token: 0x060142D8 RID: 82648 RVA: 0x00253615 File Offset: 0x00251815
		public bool method_1(Item availableItem)
		{
			return availableItem.TemplateId == this.presetItem.TemplateId;
		}

		// Token: 0x04010CEF RID: 68847
		public Item presetItem;
	}

	// Token: 0x020031D8 RID: 12760
	[CompilerGenerated]
	public class Class2474
	{
		// Token: 0x060142DA RID: 82650 RVA: 0x00253635 File Offset: 0x00251835
		public bool method_0(Item item)
		{
			return !this.ignoreSlotsList.Contains(item.Parent.Container.ID) && !item.Parent.IsSpecialSlotAddress();
		}

		// Token: 0x060142DB RID: 82651 RVA: 0x00253664 File Offset: 0x00251864
		public bool method_1(Item item)
		{
			return !this.ignoreSlotsList.Contains(item.Parent.Container.ID) && !item.Parent.IsSpecialSlotAddress();
		}

		// Token: 0x04010CF0 RID: 68848
		public IEnumerable<string> ignoreSlotsList;
	}

	// Token: 0x020031D9 RID: 12761
	[CompilerGenerated]
	public class Class2475
	{
		// Token: 0x060142DD RID: 82653 RVA: 0x0025369B File Offset: 0x0025189B
		public bool method_0(EFT.InventoryLogic.IContainer container)
		{
			return container.ID == this.containerId;
		}

		// Token: 0x04010CF1 RID: 68849
		public string containerId;
	}
}
