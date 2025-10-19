using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Hideout;
using EFT.Hideout.ShootingRange;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.SynchronizableObjects;
using EFT.UI;
using EFT.UI.Screens;
using EFT.Vehicle;
using JetBrains.Annotations;
using UI.Hideout;
using UnityEngine;

// Token: 0x020012C6 RID: 4806
public class GetActionsClass
{
	// Token: 0x06009AC8 RID: 39624 RVA: 0x004CE47C File Offset: 0x004CC67C
	[CanBeNull]
	public static ActionsReturnClass GetAvailableActions(GamePlayerOwner owner, [CanBeNull] GInterface177 interactive)
	{
		if (interactive == null)
		{
			return null;
		}
		InteractableObject interactableObject = interactive as InteractableObject;
		if (interactableObject != null)
		{
			ActionsReturnClass actionsReturnClass = GetActionsClass.smethod_23(owner, interactableObject);
			if (actionsReturnClass != null)
			{
				return actionsReturnClass;
			}
		}
		LootItem lootItem = interactive as LootItem;
		if (lootItem != null)
		{
			return GetActionsClass.smethod_8(owner, lootItem);
		}
		KeycardDoor keycardDoor = interactive as KeycardDoor;
		if (keycardDoor != null)
		{
			return GetActionsClass.smethod_13(owner, keycardDoor, owner.Player.InteractableObjectIsProxy);
		}
		Door door = interactive as Door;
		if (door != null)
		{
			return GetActionsClass.smethod_14(owner, door);
		}
		Trunk trunk = interactive as Trunk;
		if (trunk != null)
		{
			return GetActionsClass.smethod_15(owner, trunk);
		}
		LootableContainer lootableContainer = interactive as LootableContainer;
		if (lootableContainer != null)
		{
			return GetActionsClass.smethod_16(owner, lootableContainer);
		}
		PlaceItemTrigger placeItemTrigger = interactive as PlaceItemTrigger;
		if (placeItemTrigger != null)
		{
			return GetActionsClass.smethod_3(owner, placeItemTrigger);
		}
		ExfiltrationPoint exfiltrationPoint = interactive as ExfiltrationPoint;
		if (exfiltrationPoint != null)
		{
			return GetActionsClass.smethod_4(owner, exfiltrationPoint);
		}
		BufferGateSwitcher bufferGateSwitcher = interactive as BufferGateSwitcher;
		if (bufferGateSwitcher != null)
		{
			return GetActionsClass.smethod_12(owner, bufferGateSwitcher);
		}
		Switch @switch = interactive as Switch;
		if (@switch != null)
		{
			return GetActionsClass.smethod_11(owner, @switch);
		}
		StationaryWeapon stationaryWeapon = interactive as StationaryWeapon;
		if (stationaryWeapon != null)
		{
			return GetActionsClass.smethod_17(owner, stationaryWeapon);
		}
		NoPowerTip noPowerTip = interactive as NoPowerTip;
		if (noPowerTip != null)
		{
			return GetActionsClass.smethod_18(noPowerTip);
		}
		GInterface245 ginterface = interactive as GInterface245;
		if (ginterface != null)
		{
			return GetActionsClass.GetAvailableActions(owner, ginterface.Area);
		}
		Appliance appliance = interactive as Appliance;
		if (appliance != null)
		{
			return GetActionsClass.GetAvailableActions(owner, appliance);
		}
		BTRSide btrside = interactive as BTRSide;
		if (btrside != null)
		{
			return GetActionsClass.smethod_2(owner, btrside);
		}
		TripwireInteractionTrigger tripwireInteractionTrigger = interactive as TripwireInteractionTrigger;
		if (tripwireInteractionTrigger != null)
		{
			return GetActionsClass.smethod_1(owner, tripwireInteractionTrigger);
		}
		EventObjectInteractive eventObjectInteractive = interactive as EventObjectInteractive;
		if (eventObjectInteractive != null)
		{
			return GetActionsClass.smethod_0(owner, eventObjectInteractive);
		}
		if (!(interactive is LookAtProxy))
		{
			throw new Exception(string.Format("No interactions defined for {0}", interactive.GetType()));
		}
		return new ActionsReturnClass();
	}

	// Token: 0x06009AC9 RID: 39625 RVA: 0x004CE644 File Offset: 0x004CC844
	[CanBeNull]
	public static ActionsReturnClass smethod_0(GamePlayerOwner owner, EventObjectInteractive eventObjectInteractive)
	{
		if (eventObjectInteractive == null)
		{
			return null;
		}
		RunddansControllerClass runddansControllerClass;
		if (!RunddansControllerAbstractClass.Exist<RunddansControllerClass>(out runddansControllerClass))
		{
			return null;
		}
		return runddansControllerClass.GetAvailableInteraction(owner, eventObjectInteractive.Id);
	}

	// Token: 0x06009ACA RID: 39626 RVA: 0x004CE674 File Offset: 0x004CC874
	[CanBeNull]
	public static ActionsReturnClass smethod_1(GamePlayerOwner owner, TripwireInteractionTrigger tripwireInteraction)
	{
		GetActionsClass.Class1768 @class = new GetActionsClass.Class1768();
		@class.owner = owner;
		if (tripwireInteraction == null)
		{
			return null;
		}
		@class.tripwire = tripwireInteraction.Tripwire;
		IEnumerable<Item> playerItems = @class.owner.Player.Profile.Inventory.GetPlayerItems(EPlayerItems.All);
		@class.hasMultiTool = (playerItems.OfType<MultitoolsItemClass>().FirstOrDefault<MultitoolsItemClass>() != null);
		BackendConfigSettingsClass.TripwiresGlobalSettings tripwiresSettings = Singleton<BackendConfigSettingsClass>.Instance.TripwiresSettings;
		@class.plantTime = (@class.hasMultiTool ? tripwiresSettings.MultitoolDefuseTimeSeconds : tripwiresSettings.DefuseTimeSeconds);
		ActionsReturnClass actionsReturnClass = new ActionsReturnClass();
		if (@class.tripwire.TripwireState == ETripwireState.Wait)
		{
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "Tripwire/Interaction/Disable",
				Action = new Action(@class.method_0),
				Disabled = (@class.tripwire.TripwireState != ETripwireState.Wait)
			});
		}
		return actionsReturnClass;
	}

	// Token: 0x06009ACB RID: 39627 RVA: 0x004CE758 File Offset: 0x004CC958
	[CanBeNull]
	public static ActionsReturnClass smethod_2(GamePlayerOwner owner, BTRSide btr)
	{
		GetActionsClass.Class1769 @class = new GetActionsClass.Class1769();
		@class.btr = btr;
		@class.owner = owner;
		if (@class.btr == null)
		{
			return null;
		}
		ActionsReturnClass actionsReturnClass = new ActionsReturnClass();
		EPlayerBtrState btrState = @class.owner.Player.BtrState;
		if (btrState != EPlayerBtrState.Outside)
		{
			if (btrState != EPlayerBtrState.Inside)
			{
				return null;
			}
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "Btr/Interaction/GoOut",
				Action = new Action(@class.method_1),
				Disabled = (@class.btr.BtrView.BtrState == EBtrState.Running)
			});
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "Btr/Interaction/Dialog",
				Action = new Action(@class.method_2),
				Disabled = false
			});
		}
		else
		{
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "Btr/Interaction/GoIn",
				Action = new Action(@class.method_0),
				Disabled = (@class.btr.BtrView.BtrState == EBtrState.Running)
			});
		}
		return actionsReturnClass;
	}

	// Token: 0x06009ACC RID: 39628 RVA: 0x004CE870 File Offset: 0x004CCA70
	[CanBeNull]
	public static ActionsReturnClass GetAvailableHideoutActions(HideoutPlayerOwner owner, [CanBeNull] GInterface177 interactive)
	{
		if (interactive == null)
		{
			return null;
		}
		GInterface245 ginterface = interactive as GInterface245;
		if (ginterface != null)
		{
			return GetActionsClass.smethod_21(owner, ginterface.Area);
		}
		Appliance appliance = interactive as Appliance;
		if (appliance != null)
		{
			return GetActionsClass.smethod_19(appliance);
		}
		InteractiveShootingRange interactiveShootingRange = interactive as InteractiveShootingRange;
		if (interactiveShootingRange == null)
		{
			return GetActionsClass.GetAvailableActions(owner, interactive);
		}
		return GetActionsClass.smethod_20(owner, interactiveShootingRange);
	}

	// Token: 0x06009ACD RID: 39629 RVA: 0x004CE8C4 File Offset: 0x004CCAC4
	[CanBeNull]
	public static ActionsReturnClass smethod_3(GamePlayerOwner owner, PlaceItemTrigger itemTrigger)
	{
		GetActionsClass.Class1772 @class = new GetActionsClass.Class1772();
		@class.owner = owner;
		@class.itemTrigger = itemTrigger;
		ActionsReturnClass actionsReturnClass = new ActionsReturnClass();
		Item[] source = @class.owner.Player.Profile.Inventory.GetPlayerItems(EPlayerItems.InRaidItems).ToArray<Item>();
		ConditionZone conditionZone = null;
		@class.resultItem = null;
		foreach (ConditionProgressChecker conditionProgressChecker in @class.owner.Player.AbstractQuestControllerClass.Quests.GetConditionHandlersByZone<ConditionZone>(@class.itemTrigger.Id))
		{
			GetActionsClass.Class1773 class2 = new GetActionsClass.Class1773();
			if (conditionProgressChecker.CurrentValue < (double)conditionProgressChecker.Condition.value)
			{
				class2.conditionZone = (ConditionZone)conditionProgressChecker.Condition;
				@class.resultItem = source.FirstOrDefault(new Func<Item, bool>(class2.method_0));
				if (@class.resultItem != null)
				{
					conditionZone = class2.conditionZone;
					break;
				}
			}
		}
		if (@class.resultItem == null)
		{
			return null;
		}
		@class.resultLeaveItem = (conditionZone as ConditionLeaveItemAtLocation);
		if (@class.resultLeaveItem != null)
		{
			GetActionsClass.Class1774 class3 = new GetActionsClass.Class1774();
			class3.class1772_0 = @class;
			class3.isMultitool = (class3.class1772_0.resultItem.TemplateId == "590c2e1186f77425357b6124");
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = (class3.isMultitool ? "REPAIR" : "PLACE"),
				Action = new Action(class3.method_0)
			});
		}
		else
		{
			GetActionsClass.Class1775 class4 = new GetActionsClass.Class1775();
			class4.class1772_0 = @class;
			class4.resultBeacon = (conditionZone as ConditionPlaceBeacon);
			if (class4.resultBeacon == null)
			{
				return null;
			}
			if (class4.class1772_0.owner.Player.HandsController is Player.QuickUseItemController)
			{
				return null;
			}
			actionsReturnClass = new ActionsReturnClass();
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "Plant",
				Action = new Action(class4.method_0)
			});
		}
		return actionsReturnClass;
	}

	// Token: 0x06009ACE RID: 39630 RVA: 0x004CEAE0 File Offset: 0x004CCCE0
	[CanBeNull]
	public static ActionsReturnClass smethod_4(GamePlayerOwner owner, ExfiltrationPoint exfiltrationPoint)
	{
		GetActionsClass.Class1778 @class = new GetActionsClass.Class1778();
		@class.owner = owner;
		@class.exfiltrationPoint = exfiltrationPoint;
		@class.player = @class.owner.Player;
		if (!@class.exfiltrationPoint.InfiltrationMatch(@class.player) || @class.player.InteractingWithExfiltrationPoint.Value)
		{
			return null;
		}
		@class.secretExfiltrationPoint = (@class.exfiltrationPoint as SecretExfiltrationPoint);
		if (@class.secretExfiltrationPoint != null)
		{
			GetActionsClass.Class1779 class2 = new GetActionsClass.Class1779();
			class2.class1778_0 = @class;
			class2.secretItemReq = class2.class1778_0.secretExfiltrationPoint.SecretTransferItemRequirement;
			if (class2.secretItemReq == null || class2.class1778_0.secretExfiltrationPoint.ItemTransferred)
			{
				return null;
			}
			class2.secretItemFound = class2.class1778_0.player.Profile.Inventory.GetAllItemByTemplate(class2.secretItemReq.Id).FirstOrDefault<Item>();
			if (class2.secretItemFound == null)
			{
				return null;
			}
			class2.class1778_0.shortName = class2.secretItemFound.ShortName.Localized(null);
			return new ActionsReturnClass
			{
				Actions = 
				{
					new ActionsTypesClass
					{
						Name = string.Format("EXFIL_Transfer".Localized(null), class2.class1778_0.shortName, class2.secretItemReq.Count),
						Action = new Action(class2.method_0)
					}
				}
			};
		}
		else
		{
			TransferItemRequirement transferItemRequirement = @class.exfiltrationPoint.TransferItemRequirement;
			if (transferItemRequirement == null || @class.exfiltrationPoint.QueuedPlayers.Contains(@class.player.ProfileId))
			{
				return null;
			}
			MarkOfUnknownItemClass markOfUnknown;
			@class.player.HasMarkOfUnknown(out markOfUnknown);
			@class.count = Mathf.Max(1, @class.player.Profile.GetExfiltrationPrice(transferItemRequirement.Count, markOfUnknown));
			@class.foundItem = @class.player.Profile.Inventory.GetAllItemByTemplate(transferItemRequirement.Id).FirstOrDefault(new Func<Item, bool>(@class.method_0));
			if (@class.foundItem == null)
			{
				return null;
			}
			@class.shortName = @class.foundItem.ShortName.Localized(null);
			return new ActionsReturnClass
			{
				Actions = 
				{
					new ActionsTypesClass
					{
						Name = string.Format("EXFIL_Transfer".Localized(null), @class.shortName, @class.count),
						Action = new Action(@class.method_1)
					}
				}
			};
		}
	}

	// Token: 0x06009ACF RID: 39631 RVA: 0x004CED58 File Offset: 0x004CCF58
	[CanBeNull]
	public static ActionsReturnClass smethod_5(GamePlayerOwner owner, WorldInteractiveObject worldInteractiveObject)
	{
		List<ActionsTypesClass> list = new List<ActionsTypesClass>();
		ActionsReturnClass actionsReturnClass = new ActionsReturnClass
		{
			Actions = list
		};
		if (worldInteractiveObject.DoorState == EDoorState.Interacting)
		{
			return null;
		}
		if (worldInteractiveObject.DoorState != EDoorState.Locked)
		{
			return actionsReturnClass;
		}
		IResult result = GetActionsClass.smethod_6(owner, worldInteractiveObject, list);
		if (result.Failed && !string.IsNullOrEmpty(result.Error))
		{
			actionsReturnClass.Error = result.Error.Localized(null);
		}
		if (list.Count == 0)
		{
			actionsReturnClass.Error = "Locked".Localized(null);
		}
		return actionsReturnClass;
	}

	// Token: 0x06009AD0 RID: 39632 RVA: 0x004CEDD8 File Offset: 0x004CCFD8
	public static IResult smethod_6(GamePlayerOwner owner, WorldInteractiveObject worldInteractiveObject, List<ActionsTypesClass> actions)
	{
		GetActionsClass.Class1780 @class = new GetActionsClass.Class1780();
		@class.owner = owner;
		@class.worldInteractiveObject = worldInteractiveObject;
		if (string.IsNullOrEmpty(@class.worldInteractiveObject.KeyId))
		{
			return new FailedResult(string.Empty, 0);
		}
		@class.key = @class.owner.GetKey(@class.worldInteractiveObject);
		if (@class.key == null)
		{
			return new FailedResult(string.Empty, 0);
		}
		IResult result = GetActionsClass.smethod_7(@class.owner, @class.worldInteractiveObject);
		if (result.Failed)
		{
			return result;
		}
		actions.Add(new ActionsTypesClass
		{
			Name = "Unlock",
			Action = new Action(@class.method_0),
			Disabled = !@class.worldInteractiveObject.Operatable
		});
		return new SuccessfulResult();
	}

	// Token: 0x06009AD1 RID: 39633 RVA: 0x004CEEA0 File Offset: 0x004CD0A0
	public static IResult smethod_7(GamePlayerOwner owner, WorldInteractiveObject worldInteractiveObject)
	{
		if (!worldInteractiveObject.HasSkillRequirement)
		{
			return new SuccessfulResult();
		}
		SkillClass skillClass;
		if (!owner.Player.Skills.TryGetSkill(worldInteractiveObject.SkillRequirement, out skillClass))
		{
			return new FailedResult(string.Empty, 0);
		}
		if (skillClass.Level < worldInteractiveObject.SkillMinLevelRequirement)
		{
			return new FailedResult(string.Format("{0} low level", worldInteractiveObject.SkillRequirement), 0);
		}
		return new SuccessfulResult();
	}

	// Token: 0x06009AD2 RID: 39634 RVA: 0x004CEF10 File Offset: 0x004CD110
	[CanBeNull]
	public static ActionsReturnClass smethod_8(GamePlayerOwner owner, LootItem lootItem)
	{
		TraderControllerClass itemOwner = lootItem.ItemOwner;
		Item rootItem = itemOwner.RootItem;
		string itemId = lootItem.ItemId;
		string name = lootItem.Name;
		IPlayer lastOwner = lootItem.LastOwner;
		Corpse corpse = lootItem as Corpse;
		if (corpse != null && corpse.IsZombieCorpse)
		{
			return null;
		}
		return GetActionsClass.smethod_9(owner, rootItem, itemOwner, itemId, name, lastOwner);
	}

	// Token: 0x06009AD3 RID: 39635 RVA: 0x004CEF64 File Offset: 0x004CD164
	public static ActionsReturnClass smethod_9(GamePlayerOwner owner, Item rootItem, TraderControllerClass lootItemOwner, string lootItemId, string lootItemName, IPlayer lootItemLastOwner)
	{
		GetActionsClass.Class1748 @class = new GetActionsClass.Class1748();
		@class.owner = owner;
		@class.rootItem = rootItem;
		@class.lootItemLastOwner = lootItemLastOwner;
		@class.lootItemOwner = lootItemOwner;
		List<ActionsTypesClass> list = new List<ActionsTypesClass>();
		@class.controller = @class.owner.Player.InventoryController;
		bool flag = @class.rootItem is InventoryEquipment;
		bool flag2 = @class.controller.Examined(@class.rootItem);
		if (!flag && @class.owner.Player.HandsController.SupportPickup())
		{
			GetActionsClass.Class1749 class2 = new GetActionsClass.Class1749();
			class2.class1748_0 = @class;
			class2.pickUpResult = InteractionsHandlerClass.QuickFindAppropriatePlace(class2.class1748_0.rootItem, class2.class1748_0.controller, class2.class1748_0.controller.Inventory.Equipment.ToEnumerable<InventoryEquipment>(), InteractionsHandlerClass.EMoveItemOrder.PickUp, true);
			if (class2.pickUpResult.Succeeded && class2.class1748_0.controller.CanExecute(class2.pickUpResult.Value))
			{
				if (class2.class1748_0.rootItem.StackObjectsCount > 1)
				{
					lootItemName = string.Format("{0} ({1})", lootItemName.Localized(null), class2.class1748_0.rootItem.StackObjectsCount);
				}
				list.Add(new ActionsTypesClass
				{
					Name = "Take",
					TargetName = (flag2 ? lootItemName : "Unknown item".Localized(null)),
					Action = new Action(class2.method_0)
				});
			}
		}
		if (!flag && !flag2)
		{
			list.Add(new ActionsTypesClass
			{
				Name = "Examine",
				TargetName = "Unknown item".Localized(null),
				Action = new Action(@class.method_0)
			});
		}
		if (!@class.rootItem.QuestItem && @class.rootItem.IsContainer)
		{
			list.Add(new ActionsTypesClass
			{
				Name = "Search",
				TargetName = ((flag2 || flag) ? lootItemName : "Unknown item".Localized(null)),
				Action = new Action(@class.method_3)
			});
		}
		@class.compoundItem = (@class.rootItem as CompoundItem);
		bool flag3;
		if (@class.compoundItem != null && !(@class.rootItem is HeadwearItemClass))
		{
			flag3 = @class.compoundItem.Slots.Any(new Func<Slot, bool>(GetActionsClass.Class1747.class1747_0.method_3));
		}
		else
		{
			flag3 = false;
		}
		if (flag3 && flag2)
		{
			list.Add(new ActionsTypesClass
			{
				Name = "MODDING",
				TargetName = lootItemName,
				Action = new Action(@class.method_5)
			});
		}
		if (list.Count <= 0)
		{
			return new ActionsReturnClass
			{
				Error = string.Format("No Space ({0})".Localized(null), lootItemName.Localized(null))
			};
		}
		return new ActionsReturnClass
		{
			Actions = list
		};
	}

	// Token: 0x06009AD4 RID: 39636 RVA: 0x004CF258 File Offset: 0x004CD458
	public static void smethod_10(Player owner, GInterface424 possibleAction, Item rootItem, IPlayer lootItemLastOwner)
	{
		GetActionsClass.Class1750 @class = new GetActionsClass.Class1750();
		@class.possibleAction = possibleAction;
		@class.rootItem = rootItem;
		@class.lootItemLastOwner = lootItemLastOwner;
		@class.owner = owner;
		@class.owner.SaveInteractionRayInfo();
		@class.owner.CurrentManagedState.Pickup(true, new Action(@class.method_0));
	}

	// Token: 0x06009AD5 RID: 39637 RVA: 0x004CF2B0 File Offset: 0x004CD4B0
	[CanBeNull]
	public static ActionsReturnClass smethod_11(GamePlayerOwner owner, Switch interactiveSwitch)
	{
		GetActionsClass.Class1751 @class = new GetActionsClass.Class1751();
		@class.owner = owner;
		@class.interactiveSwitch = interactiveSwitch;
		if (!@class.interactiveSwitch.Operatable)
		{
			return null;
		}
		if (@class.interactiveSwitch.DoorState != EDoorState.Shut && @class.interactiveSwitch.DoorState != EDoorState.Locked)
		{
			return null;
		}
		if (@class.interactiveSwitch.DoorState == EDoorState.Shut)
		{
			return new ActionsReturnClass
			{
				Actions = new List<ActionsTypesClass>
				{
					new ActionsTypesClass
					{
						Name = @class.interactiveSwitch.ContextMenuTip.Localized(null),
						Action = new Action(@class.method_0)
					}
				}
			};
		}
		if (@class.interactiveSwitch.DoorState != EDoorState.Locked)
		{
			return null;
		}
		GetActionsClass.Class1752 class2 = new GetActionsClass.Class1752();
		class2.class1751_0 = @class;
		class2.key = class2.class1751_0.owner.GetKey(class2.class1751_0.interactiveSwitch);
		if (class2.key == null)
		{
			return null;
		}
		return new ActionsReturnClass
		{
			Actions = new List<ActionsTypesClass>
			{
				new ActionsTypesClass
				{
					Name = "Apply",
					Action = new Action(class2.method_0),
					Disabled = !class2.class1751_0.interactiveSwitch.Operatable
				}
			}
		};
	}

	// Token: 0x06009AD6 RID: 39638 RVA: 0x004CF3F0 File Offset: 0x004CD5F0
	[CanBeNull]
	public static ActionsReturnClass smethod_12(GamePlayerOwner owner, BufferGateSwitcher interactiveSwitch)
	{
		GetActionsClass.Class1753 @class = new GetActionsClass.Class1753();
		@class.owner = owner;
		@class.interactiveSwitch = interactiveSwitch;
		if ((@class.interactiveSwitch.DoorState != EDoorState.Shut && @class.interactiveSwitch.DoorState != EDoorState.Open) || !@class.interactiveSwitch.Operatable)
		{
			return null;
		}
		ActionsReturnClass actionsReturnClass = new ActionsReturnClass
		{
			Actions = new List<ActionsTypesClass>()
		};
		if (@class.interactiveSwitch.BufferGatesState == EDoorState.Shut)
		{
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "OpenBufferGates".Localized(null),
				Action = new Action(@class.method_0)
			});
		}
		else
		{
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "CloseBufferGates".Localized(null),
				Action = new Action(@class.method_1)
			});
		}
		return actionsReturnClass;
	}

	// Token: 0x06009AD7 RID: 39639 RVA: 0x004CF4C4 File Offset: 0x004CD6C4
	[CanBeNull]
	public static ActionsReturnClass smethod_13(GamePlayerOwner owner, KeycardDoor door, bool isProxy)
	{
		GetActionsClass.Class1754 @class = new GetActionsClass.Class1754();
		@class.owner = owner;
		@class.door = door;
		List<ActionsTypesClass> list = new List<ActionsTypesClass>();
		ActionsReturnClass actionsReturnClass = new ActionsReturnClass
		{
			Actions = list
		};
		if (@class.door.DoorState == EDoorState.Locked)
		{
			if (isProxy)
			{
				KeycardComponent[] source = @class.owner.GetAllKeyCards().ToArray<KeycardComponent>();
				list.AddRange(source.Select(new Func<KeycardComponent, Class87<KeycardComponent, KeycardComponent>>(GetActionsClass.Class1747.class1747_0.method_5)).Select(new Func<Class87<KeycardComponent, KeycardComponent>, Class88<Class87<KeycardComponent, KeycardComponent>, string>>(GetActionsClass.Class1747.class1747_0.method_6)).Select(new Func<Class88<Class87<KeycardComponent, KeycardComponent>, string>, ActionsTypesClass>(@class.method_0)));
				if (actionsReturnClass.Actions.Count < 1)
				{
					actionsReturnClass.Error = "No keycards".Localized(null);
				}
			}
			else
			{
				actionsReturnClass.Error = "Locked".Localized(null);
			}
		}
		else
		{
			if (!isProxy)
			{
				return GetActionsClass.smethod_14(@class.owner, @class.door);
			}
			actionsReturnClass.Error = "Unlocked".Localized(null);
		}
		return actionsReturnClass;
	}

	// Token: 0x06009AD8 RID: 39640 RVA: 0x004CF5DC File Offset: 0x004CD7DC
	[CanBeNull]
	public static ActionsReturnClass smethod_14(GamePlayerOwner owner, Door door)
	{
		GetActionsClass.Class1757 @class = new GetActionsClass.Class1757();
		@class.owner = owner;
		@class.door = door;
		ActionsReturnClass actionsReturnClass = GetActionsClass.smethod_5(@class.owner, @class.door);
		if (actionsReturnClass == null)
		{
			return null;
		}
		List<ActionsTypesClass> actions = actionsReturnClass.Actions;
		if (@class.door.DoorState != EDoorState.Open)
		{
			if (@class.door.DoorState == EDoorState.Shut)
			{
				actions.Add(new ActionsTypesClass
				{
					Name = "OpenDoor",
					Action = new Action(@class.method_0),
					Disabled = !@class.door.Operatable
				});
			}
			if (@class.door.DoorState == EDoorState.Shut || @class.door.DoorState == EDoorState.Locked)
			{
				List<ActionsTypesClass> list = actions;
				ActionsTypesClass actionsTypesClass = new ActionsTypesClass();
				actionsTypesClass.Name = "Breach";
				actionsTypesClass.Action = new Action(@class.method_1);
				bool disabled;
				if (@class.door.IsBreachAngle(@class.owner.Player.Position) && @class.door.CanInteractWithBreach)
				{
					EPlayerState name = @class.owner.Player.MovementContext.CurrentState.Name;
					disabled = (name == EPlayerState.ProneIdle || name == EPlayerState.ProneMove || name == EPlayerState.Prone2Stand);
				}
				else
				{
					disabled = true;
				}
				actionsTypesClass.Disabled = disabled;
				list.Add(actionsTypesClass);
				actions.Add(new ActionsTypesClass
				{
					Name = "Bang & clear",
					Action = new Action(@class.method_2),
					Disabled = true
				});
				actions.Add(new ActionsTypesClass
				{
					Name = "Flash & clear",
					Action = new Action(@class.method_3),
					Disabled = true
				});
				actions.Add(new ActionsTypesClass
				{
					Name = "Move in",
					Action = new Action(@class.method_4),
					Disabled = true
				});
			}
		}
		else
		{
			actions.Add(new ActionsTypesClass
			{
				Name = "CloseDoor",
				Action = new Action(@class.method_5),
				Disabled = !@class.door.Operatable
			});
		}
		if (actionsReturnClass.Actions.Count > 0)
		{
			actionsReturnClass.Error = null;
		}
		return actionsReturnClass;
	}

	// Token: 0x06009AD9 RID: 39641 RVA: 0x004CF804 File Offset: 0x004CDA04
	[CanBeNull]
	public static ActionsReturnClass smethod_15(GamePlayerOwner owner, Trunk door)
	{
		GetActionsClass.Class1758 @class = new GetActionsClass.Class1758();
		@class.owner = owner;
		@class.door = door;
		ActionsReturnClass actionsReturnClass = GetActionsClass.smethod_5(@class.owner, @class.door);
		if (actionsReturnClass == null)
		{
			return null;
		}
		List<ActionsTypesClass> actions = actionsReturnClass.Actions;
		if (@class.door.DoorState != EDoorState.Open)
		{
			if (@class.door.DoorState == EDoorState.Shut)
			{
				actions.Add(new ActionsTypesClass
				{
					Name = "OpenDoor",
					Action = new Action(@class.method_0),
					Disabled = !@class.door.Operatable
				});
			}
		}
		else
		{
			actions.Add(new ActionsTypesClass
			{
				Name = "CloseDoor",
				Action = new Action(@class.method_1),
				Disabled = !@class.door.Operatable
			});
		}
		return actionsReturnClass;
	}

	// Token: 0x06009ADA RID: 39642 RVA: 0x004CF8DC File Offset: 0x004CDADC
	[CanBeNull]
	public static ActionsReturnClass smethod_16(GamePlayerOwner owner, LootableContainer container)
	{
		GetActionsClass.Class1759 @class = new GetActionsClass.Class1759();
		@class.owner = owner;
		@class.container = container;
		ActionsReturnClass actionsReturnClass = GetActionsClass.smethod_5(@class.owner, @class.container);
		if (actionsReturnClass == null)
		{
			return null;
		}
		List<ActionsTypesClass> list = actionsReturnClass.Actions ?? new List<ActionsTypesClass>();
		if (@class.container.DoorState != EDoorState.Open)
		{
			if (@class.container.DoorState == EDoorState.Shut)
			{
				list.Add(new ActionsTypesClass
				{
					Name = "Search",
					Action = new Action(@class.method_0),
					Disabled = !@class.container.Operatable
				});
			}
		}
		else
		{
			list.Add(new ActionsTypesClass
			{
				Name = "CloseDoor",
				Action = new Action(@class.method_2),
				Disabled = !@class.container.Operatable
			});
		}
		return actionsReturnClass;
	}

	// Token: 0x06009ADB RID: 39643 RVA: 0x004CF9BC File Offset: 0x004CDBBC
	public static ActionsReturnClass smethod_17(GamePlayerOwner owner, StationaryWeapon stationaryWeapon)
	{
		GetActionsClass.Class1761 @class = new GetActionsClass.Class1761();
		@class.stationaryWeapon = stationaryWeapon;
		@class.owner = owner;
		List<ActionsTypesClass> list = new List<ActionsTypesClass>();
		ActionsReturnClass result = new ActionsReturnClass
		{
			Actions = list
		};
		if (@class.owner.Player.IsInPronePose)
		{
			return result;
		}
		list.Add(new ActionsTypesClass
		{
			Name = "Operate",
			Action = new Action(@class.method_0)
		});
		return result;
	}

	// Token: 0x06009ADC RID: 39644 RVA: 0x004CFA30 File Offset: 0x004CDC30
	public static ActionsReturnClass smethod_18(NoPowerTip noPowerTip)
	{
		List<ActionsTypesClass> actions = new List<ActionsTypesClass>();
		return new ActionsReturnClass
		{
			Actions = actions,
			Error = noPowerTip.Tip.Localized(null)
		};
	}

	// Token: 0x06009ADD RID: 39645 RVA: 0x004CFA64 File Offset: 0x004CDC64
	[CanBeNull]
	public static ActionsReturnClass smethod_19(Appliance appliance)
	{
		ActionsReturnClass actionsReturnClass = new ActionsReturnClass
		{
			Actions = new List<ActionsTypesClass>()
		};
		if (appliance.Enabled)
		{
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "Turn Off",
				Action = new Action(appliance.TurnOff)
			});
		}
		else
		{
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "Turn On",
				Action = new Action(appliance.TurnOn)
			});
		}
		return actionsReturnClass;
	}

	// Token: 0x06009ADE RID: 39646 RVA: 0x001DEC5A File Offset: 0x001DCE5A
	public static ActionsReturnClass smethod_20(HideoutPlayerOwner owner, InteractiveShootingRange targetControl)
	{
		return targetControl.InteractionStates(owner);
	}

	// Token: 0x06009ADF RID: 39647 RVA: 0x004CFAE8 File Offset: 0x004CDCE8
	[CanBeNull]
	public static ActionsReturnClass GetAvailableActions(AreaData hideoutArea, InventoryController inventoryController)
	{
		GetActionsClass.Class1762 @class = new GetActionsClass.Class1762();
		@class.hideoutArea = hideoutArea;
		if (@class.hideoutArea != null && @class.hideoutArea.Status > EAreaStatus.LockedToConstruct && @class.hideoutArea.Enabled)
		{
			ActionsReturnClass actionsReturnClass = new ActionsReturnClass
			{
				Actions = new List<ActionsTypesClass>()
			};
			if (@class.hideoutArea.CurrentLevel > 0)
			{
				if (@class.hideoutArea.Template.Type == EAreaType.Stash)
				{
					List<ActionsTypesClass> actions = actionsReturnClass.Actions;
					ActionsTypesClass actionsTypesClass = new ActionsTypesClass();
					actionsTypesClass.Name = "Open stash";
					actionsTypesClass.Action = new Action(GetActionsClass.Class1747.class1747_0.method_7);
					actions.Add(actionsTypesClass);
				}
				CompoundItem compoundItem;
				if (inventoryController.Inventory.HideoutAreaStashes.TryGetValue(@class.hideoutArea.Template.Type, out compoundItem))
				{
					EAreaType type = @class.hideoutArea.Template.Type;
					string name;
					if (type != EAreaType.EquipmentPresetsStand)
					{
						if (type != EAreaType.CircleOfCultists)
						{
							name = "HideoutInteractions/TransferItems";
						}
						else
						{
							name = "HideoutInteractions/Sacrifice";
						}
					}
					else
					{
						name = "HideoutInteractions/EquipMannequins";
					}
					actionsReturnClass.Actions.Add(new ActionsTypesClass
					{
						Name = name,
						Action = new Action(@class.method_0)
					});
				}
			}
			return actionsReturnClass;
		}
		return null;
	}

	// Token: 0x06009AE0 RID: 39648 RVA: 0x004CFC28 File Offset: 0x004CDE28
	[CanBeNull]
	public static ActionsReturnClass smethod_21(HideoutPlayerOwner owner, HideoutArea hideoutArea)
	{
		GetActionsClass.Class1763 @class = new GetActionsClass.Class1763();
		@class.owner = owner;
		@class.hideoutArea = hideoutArea;
		if (@class.hideoutArea == null || @class.hideoutArea.Data.Status <= EAreaStatus.LockedToConstruct || !@class.hideoutArea.Data.Enabled)
		{
			return null;
		}
		bool isGuest = @class.owner.IsGuest;
		@class.interactionState = new ActionsReturnClass
		{
			Actions = new List<ActionsTypesClass>()
		};
		if (@class.hideoutArea.Data.CurrentLevel > 0)
		{
			GetActionsClass.Class1764 class2 = new GetActionsClass.Class1764();
			class2.class1763_0 = @class;
			EAreaType type = class2.class1763_0.hideoutArea.Data.Template.Type;
			if (type != EAreaType.Stash)
			{
				if (type == EAreaType.ShootingRange)
				{
					if (class2.class1763_0.owner.AvailableForInteractions)
					{
						class2.class1763_0.interactionState.Actions.Add(new ActionsTypesClass
						{
							Name = "Shoot with the range",
							Action = new Action(class2.class1763_0.method_1)
						});
					}
				}
			}
			else if (!isGuest)
			{
				class2.class1763_0.interactionState.Actions.Add(new ActionsTypesClass
				{
					Name = "Open stash",
					Action = new Action(class2.class1763_0.method_0)
				});
			}
			CompoundItem compoundItem;
			bool flag = class2.class1763_0.owner.HideoutPlayer.InventoryController.Inventory.HideoutAreaStashes.TryGetValue(class2.class1763_0.hideoutArea.Data.Template.Type, out compoundItem);
			if (class2.class1763_0.owner.AvailableForInteractions && flag && !isGuest)
			{
				class2.class1763_0.interactionState.Actions.Add(new ActionsTypesClass
				{
					Name = "HideoutInteractions/TransferItems",
					Action = new Action(class2.class1763_0.method_2)
				});
			}
			if (class2.class1763_0.owner.AvailableForInteractions)
			{
				GClass2447 areaBehaviour = class2.class1763_0.hideoutArea.Data.Template.AreaBehaviour;
				class2.qteBehaviour = (areaBehaviour as GInterface256);
				if (class2.qteBehaviour != null)
				{
					using (List<QteHandleData>.Enumerator enumerator = class2.class1763_0.hideoutArea.Data.CurrentStage.QteData.Data.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GetActionsClass.Class1765 class3 = new GetActionsClass.Class1765();
							class3.class1764_0 = class2;
							class3.qteData = enumerator.Current;
							class3.class1764_0.class1763_0.interactionState.Actions.Add(new ActionsTypesClass
							{
								Name = class3.qteData.Type.Localized(EStringCase.None),
								Action = new Action(class3.method_0)
							});
						}
					}
				}
			}
		}
		if (isGuest)
		{
			return @class.interactionState;
		}
		if (!@class.owner.InShootingRange)
		{
			string arg = @class.hideoutArea.Data.Template.Type.ToString().Localized(null);
			@class.interactionState.Actions.Add(new ActionsTypesClass
			{
				Name = string.Format("Switch to ({0})".Localized(null), arg),
				Action = new Action(@class.method_3)
			});
		}
		return @class.interactionState;
	}

	// Token: 0x06009AE1 RID: 39649 RVA: 0x004CFFA4 File Offset: 0x004CE1A4
	public static void smethod_22(GamePlayerOwner owner, Action callback, LootableContainer lootableContainer, float initialDistance)
	{
		GetActionsClass.Class1766 @class = new GetActionsClass.Class1766();
		@class.owner = owner;
		@class.lootableContainer = lootableContainer;
		@class.callback = callback;
		if (@class.lootableContainer.ItemOwner == null)
		{
			Debug.LogError(@class.lootableContainer.name + " has no item owner");
			return;
		}
		float num = Vector3.Distance(@class.owner.Player.Transform.position, @class.lootableContainer.transform.position) - initialDistance;
		if (@class.owner.Player.CurrentStateName != EPlayerState.Jump && num <= 0.25f)
		{
			@class.owner.Player.Interact(@class.lootableContainer.ItemOwner, new Callback(@class.method_0));
			return;
		}
		@class.lootableContainer.Interact(new InteractionResult(EInteractionType.Close));
	}

	// Token: 0x06009AE2 RID: 39650 RVA: 0x004D0078 File Offset: 0x004CE278
	[CanBeNull]
	public static ActionsReturnClass smethod_23(GamePlayerOwner owner, InteractableObject interactableObject)
	{
		if (interactableObject.specificInteractionContext != ESpecificInteractionContext.LighthouseKeeperDoor)
		{
			return null;
		}
		Door door = interactableObject as Door;
		if (door != null)
		{
			return GetActionsClass.smethod_24(owner, door);
		}
		return null;
	}

	// Token: 0x06009AE3 RID: 39651 RVA: 0x004D00A4 File Offset: 0x004CE2A4
	[CanBeNull]
	public static ActionsReturnClass smethod_24(GamePlayerOwner owner, Door door)
	{
		GetActionsClass.Class1767 @class = new GetActionsClass.Class1767();
		@class.owner = owner;
		@class.door = door;
		ActionsReturnClass actionsReturnClass = new ActionsReturnClass
		{
			Actions = new List<ActionsTypesClass>()
		};
		if (@class.door.DoorState == EDoorState.Shut)
		{
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "KeeperDoorOpen".Localized(null),
				Action = new Action(@class.method_0),
				Disabled = !@class.door.Operatable
			});
		}
		return actionsReturnClass;
	}

	// Token: 0x04007DBA RID: 32186
	[NonSerialized]
	public const string String_0 = "590c2e1186f77425357b6124";

	// Token: 0x02002C5F RID: 11359
	[CompilerGenerated]
	[Serializable]
	public class Class1747
	{
		// Token: 0x060130A1 RID: 77985 RVA: 0x00246DBE File Offset: 0x00244FBE
		public void method_0(Result<GInterface198> arg2)
		{
		}

		// Token: 0x060130A2 RID: 77986 RVA: 0x00246DC0 File Offset: 0x00244FC0
		public void method_1(Result<GInterface198> arg)
		{
		}

		// Token: 0x060130A3 RID: 77987 RVA: 0x00246DC2 File Offset: 0x00244FC2
		public void method_2()
		{
		}

		// Token: 0x060130A4 RID: 77988 RVA: 0x00246DC4 File Offset: 0x00244FC4
		public bool method_3(Slot slot)
		{
			return slot is GClass3125;
		}

		// Token: 0x060130A5 RID: 77989 RVA: 0x00246DCF File Offset: 0x00244FCF
		public void method_4()
		{
		}

		// Token: 0x060130A6 RID: 77990 RVA: 0x00246DD1 File Offset: 0x00244FD1
		public Class87<KeycardComponent, KeycardComponent> method_5(KeycardComponent keycard)
		{
			return new Class87<KeycardComponent, KeycardComponent>(keycard, keycard);
		}

		// Token: 0x060130A7 RID: 77991 RVA: 0x00246DDA File Offset: 0x00244FDA
		public Class88<Class87<KeycardComponent, KeycardComponent>, string> method_6(Class87<KeycardComponent, KeycardComponent> class87_0)
		{
			return new Class88<Class87<KeycardComponent, KeycardComponent>, string>(class87_0, string.Format("Try_keycard {0}".Localized(null), class87_0.keycard.Item.ShortName.Localized(null)));
		}

		// Token: 0x060130A8 RID: 77992 RVA: 0x00246E08 File Offset: 0x00245008
		public void method_7()
		{
			Singleton<HideoutClass>.Instance.ShowInventoryScreen(null);
		}

		// Token: 0x060130A9 RID: 77993 RVA: 0x00246E15 File Offset: 0x00245015
		public void method_8()
		{
		}

		// Token: 0x060130AA RID: 77994 RVA: 0x00246E17 File Offset: 0x00245017
		public void method_9()
		{
		}

		// Token: 0x0400FA05 RID: 64005
		public static readonly GetActionsClass.Class1747 class1747_0 = new GetActionsClass.Class1747();

		// Token: 0x0400FA06 RID: 64006
		public static Callback<GInterface198> callback_0;

		// Token: 0x0400FA07 RID: 64007
		public static Callback<GInterface198> callback_1;

		// Token: 0x0400FA08 RID: 64008
		public static Action action_0;

		// Token: 0x0400FA09 RID: 64009
		public static Func<Slot, bool> func_0;

		// Token: 0x0400FA0A RID: 64010
		public static Action action_1;

		// Token: 0x0400FA0B RID: 64011
		public static Func<KeycardComponent, Class87<KeycardComponent, KeycardComponent>> func_1;

		// Token: 0x0400FA0C RID: 64012
		public static Func<Class87<KeycardComponent, KeycardComponent>, Class88<Class87<KeycardComponent, KeycardComponent>, string>> func_2;

		// Token: 0x0400FA0D RID: 64013
		public static Action action_2;

		// Token: 0x0400FA0E RID: 64014
		public static Action action_3;

		// Token: 0x0400FA0F RID: 64015
		public static Action action_4;
	}

	// Token: 0x02002C60 RID: 11360
	[CompilerGenerated]
	public class Class1748
	{
		// Token: 0x060130AC RID: 77996 RVA: 0x006AF15C File Offset: 0x006AD35C
		public void method_0()
		{
			MovementState currentManagedState = this.owner.Player.CurrentManagedState;
			bool enabled = true;
			Action action;
			if ((action = this.action_0) == null)
			{
				action = (this.action_0 = new Action(this.method_1));
			}
			currentManagedState.Pickup(enabled, action);
		}

		// Token: 0x060130AD RID: 77997 RVA: 0x006AF1A0 File Offset: 0x006AD3A0
		public void method_1()
		{
			TraderControllerClass traderControllerClass = this.controller;
			Item item = this.rootItem;
			Callback callback;
			if ((callback = this.callback_0) == null)
			{
				callback = (this.callback_0 = new Callback(this.method_2));
			}
			traderControllerClass.Examine(item, callback);
		}

		// Token: 0x060130AE RID: 77998 RVA: 0x00246E21 File Offset: 0x00245021
		public void method_2(IResult result)
		{
			if (result.Succeed)
			{
				this.owner.Player.UpdateInteractionCast();
			}
			this.owner.Player.CurrentManagedState.Examine(false, null);
		}

		// Token: 0x060130AF RID: 77999 RVA: 0x006AF1E0 File Offset: 0x006AD3E0
		public void method_3()
		{
			this.owner.Player.SaveInteractionRayInfo();
			Player player = this.owner.Player;
			IItemOwner loot = this.lootItemOwner;
			Callback callback;
			if ((callback = this.callback_1) == null)
			{
				callback = (this.callback_1 = new Callback(this.method_4));
			}
			player.Interact(loot, callback);
		}

		// Token: 0x060130B0 RID: 78000 RVA: 0x006AF234 File Offset: 0x006AD434
		public void method_4(IResult result)
		{
			if (result.Failed)
			{
				Debug.LogError(result.Error);
				return;
			}
			this.owner.ShowInventoryScreenLoot((CompoundItem)this.rootItem, new Action(GetActionsClass.Class1747.class1747_0.method_2), false);
			this.owner.Player.StatisticsManager.OnInteractWithLootContainer(this.rootItem);
		}

		// Token: 0x060130B1 RID: 78001 RVA: 0x006AF2A8 File Offset: 0x006AD4A8
		public void method_5()
		{
			this.owner.Player.SaveInteractionRayInfo();
			Player player = this.owner.Player;
			IItemOwner loot = this.lootItemOwner;
			Callback callback;
			if ((callback = this.callback_2) == null)
			{
				callback = (this.callback_2 = new Callback(this.method_6));
			}
			player.Interact(loot, callback);
		}

		// Token: 0x060130B2 RID: 78002 RVA: 0x006AF2FC File Offset: 0x006AD4FC
		public void method_6(IResult result)
		{
			if (result.Failed)
			{
				Debug.LogError(result.Error);
				return;
			}
			this.owner.ShowInventoryScreenLoot(this.compoundItem, new Action(GetActionsClass.Class1747.class1747_0.method_4), true);
			this.owner.Player.StatisticsManager.OnInteractWithLootContainer(this.rootItem);
		}

		// Token: 0x0400FA10 RID: 64016
		public GamePlayerOwner owner;

		// Token: 0x0400FA11 RID: 64017
		public Item rootItem;

		// Token: 0x0400FA12 RID: 64018
		public IPlayer lootItemLastOwner;

		// Token: 0x0400FA13 RID: 64019
		public InventoryController controller;

		// Token: 0x0400FA14 RID: 64020
		public TraderControllerClass lootItemOwner;

		// Token: 0x0400FA15 RID: 64021
		public CompoundItem compoundItem;

		// Token: 0x0400FA16 RID: 64022
		public Callback callback_0;

		// Token: 0x0400FA17 RID: 64023
		public Action action_0;

		// Token: 0x0400FA18 RID: 64024
		public Callback callback_1;

		// Token: 0x0400FA19 RID: 64025
		public Callback callback_2;
	}

	// Token: 0x02002C61 RID: 11361
	[CompilerGenerated]
	public class Class1749
	{
		// Token: 0x060130B4 RID: 78004 RVA: 0x00246E5A File Offset: 0x0024505A
		public void method_0()
		{
			GetActionsClass.smethod_10(this.class1748_0.owner.Player, this.pickUpResult.Value, this.class1748_0.rootItem, this.class1748_0.lootItemLastOwner);
		}

		// Token: 0x0400FA1A RID: 64026
		public GStruct154<GInterface424> pickUpResult;

		// Token: 0x0400FA1B RID: 64027
		public GetActionsClass.Class1748 class1748_0;
	}

	// Token: 0x02002C62 RID: 11362
	[CompilerGenerated]
	public class Class1750
	{
		// Token: 0x060130B6 RID: 78006 RVA: 0x006AF36C File Offset: 0x006AD56C
		public void method_0()
		{
			if (!this.possibleAction.From.Equals(this.rootItem.CurrentAddress))
			{
				string error = string.Format("Item has changed its original position.\r\nFrom: {0}\r\nTo: {1}\r\nItem: {2}", this.possibleAction.From, this.rootItem.CurrentAddress, this.possibleAction.Item);
				this.method_1(new FailedResult(error, 0));
				return;
			}
			MagazineItemClass magazineItemClass = this.rootItem as MagazineItemClass;
			if (magazineItemClass != null && this.possibleAction is GClass3411 && this.lootItemLastOwner != null && this.lootItemLastOwner.ProfileId != this.owner.ProfileId)
			{
				this.owner.InventoryController.StrictCheckMagazine(magazineItemClass, false, 0, false, true);
			}
			this.owner.InventoryController.RunNetworkTransaction(this.possibleAction, new Callback(this.method_1));
		}

		// Token: 0x060130B7 RID: 78007 RVA: 0x006AF448 File Offset: 0x006AD648
		public void method_1(IResult result)
		{
			if (result.Succeed)
			{
				this.owner.UpdateInteractionCast();
			}
			PickupStateClass pickupStateClass = this.owner.CurrentState as PickupStateClass;
			if (pickupStateClass != null)
			{
				pickupStateClass.Pickup(false, null);
			}
		}

		// Token: 0x0400FA1C RID: 64028
		public GInterface424 possibleAction;

		// Token: 0x0400FA1D RID: 64029
		public Item rootItem;

		// Token: 0x0400FA1E RID: 64030
		public IPlayer lootItemLastOwner;

		// Token: 0x0400FA1F RID: 64031
		public Player owner;
	}

	// Token: 0x02002C63 RID: 11363
	[CompilerGenerated]
	public class Class1751
	{
		// Token: 0x060130B9 RID: 78009 RVA: 0x00246EA2 File Offset: 0x002450A2
		public void method_0()
		{
			this.owner.Player.vmethod_1(this.interactiveSwitch, new InteractionResult(EInteractionType.Open));
		}

		// Token: 0x0400FA20 RID: 64032
		public GamePlayerOwner owner;

		// Token: 0x0400FA21 RID: 64033
		public Switch interactiveSwitch;
	}

	// Token: 0x02002C64 RID: 11364
	[CompilerGenerated]
	public class Class1752
	{
		// Token: 0x060130BB RID: 78011 RVA: 0x006AF484 File Offset: 0x006AD684
		public void method_0()
		{
			GStruct156<KeyInteractionResultClass> gstruct = this.class1751_0.interactiveSwitch.UnlockOperation(this.key, this.class1751_0.owner.Player, this.class1751_0.interactiveSwitch);
			if (!gstruct.Succeeded)
			{
				return;
			}
			gstruct.Value.RaiseEvents(this.class1751_0.owner.Player.InventoryController, CommandStatus.Begin);
			gstruct.Value.RaiseEvents(this.class1751_0.owner.Player.InventoryController, CommandStatus.Succeed);
			this.class1751_0.owner.Player.vmethod_1(this.class1751_0.interactiveSwitch, gstruct.Value);
		}

		// Token: 0x0400FA22 RID: 64034
		public KeyComponent key;

		// Token: 0x0400FA23 RID: 64035
		public GetActionsClass.Class1751 class1751_0;
	}

	// Token: 0x02002C65 RID: 11365
	[CompilerGenerated]
	public class Class1753
	{
		// Token: 0x060130BD RID: 78013 RVA: 0x00246ED0 File Offset: 0x002450D0
		public void method_0()
		{
			this.owner.Player.vmethod_1(this.interactiveSwitch, new InteractionResult(EInteractionType.Open));
		}

		// Token: 0x060130BE RID: 78014 RVA: 0x00246EEE File Offset: 0x002450EE
		public void method_1()
		{
			this.owner.Player.vmethod_1(this.interactiveSwitch, new InteractionResult(EInteractionType.Close));
		}

		// Token: 0x0400FA24 RID: 64036
		public GamePlayerOwner owner;

		// Token: 0x0400FA25 RID: 64037
		public BufferGateSwitcher interactiveSwitch;
	}

	// Token: 0x02002C66 RID: 11366
	[CompilerGenerated]
	public class Class1754
	{
		// Token: 0x060130C0 RID: 78016 RVA: 0x006AF538 File Offset: 0x006AD738
		public ActionsTypesClass method_0(Class88<Class87<KeycardComponent, KeycardComponent>, string> class88_0)
		{
			GetActionsClass.Class1755 @class = new GetActionsClass.Class1755();
			@class.class1754_0 = this;
			@class.class88_0 = class88_0;
			return new ActionsTypesClass
			{
				Name = @class.class88_0.keyName,
				Action = new Action(@class.method_0),
				Disabled = !this.door.Operatable
			};
		}

		// Token: 0x0400FA26 RID: 64038
		public GamePlayerOwner owner;

		// Token: 0x0400FA27 RID: 64039
		public KeycardDoor door;
	}

	// Token: 0x02002C67 RID: 11367
	[CompilerGenerated]
	public class Class1755
	{
		// Token: 0x060130C2 RID: 78018 RVA: 0x006AF598 File Offset: 0x006AD798
		public void method_0()
		{
			GetActionsClass.Class1756 @class = new GetActionsClass.Class1756();
			@class.class1755_0 = this;
			this.class1754_0.owner.Player.MovementContext.ResetCanUsePropState();
			@class.unlockResult = this.class1754_0.door.UnlockOperation(this.class88_0.Prop_0.closureKeycard.Key, this.class1754_0.owner.Player, this.class1754_0.door);
			if (@class.unlockResult.Failed)
			{
				return;
			}
			@class.unlockResult.Value.RaiseEvents(this.class1754_0.owner.Player.InventoryController, CommandStatus.Begin);
			this.class1754_0.owner.Player.vmethod_0(this.class1754_0.door, @class.unlockResult.Value, new Action(@class.method_0));
		}

		// Token: 0x0400FA28 RID: 64040
		public Class88<Class87<KeycardComponent, KeycardComponent>, string> class88_0;

		// Token: 0x0400FA29 RID: 64041
		public GetActionsClass.Class1754 class1754_0;
	}

	// Token: 0x02002C68 RID: 11368
	[CompilerGenerated]
	public class Class1756
	{
		// Token: 0x060130C4 RID: 78020 RVA: 0x00246F24 File Offset: 0x00245124
		public void method_0()
		{
			this.unlockResult.Value.RaiseEvents(this.class1755_0.class1754_0.owner.Player.InventoryController, CommandStatus.Succeed);
		}

		// Token: 0x0400FA2A RID: 64042
		public GStruct156<KeyInteractionResultClass> unlockResult;

		// Token: 0x0400FA2B RID: 64043
		public GetActionsClass.Class1755 class1755_0;
	}

	// Token: 0x02002C69 RID: 11369
	[CompilerGenerated]
	public class Class1757
	{
		// Token: 0x060130C6 RID: 78022 RVA: 0x006AF680 File Offset: 0x006AD880
		public void method_0()
		{
			this.owner.Player.MovementContext.ResetCanUsePropState();
			GStruct156<InteractionResult> gstruct = Door.Interact(this.owner.Player, EInteractionType.Open);
			if (gstruct.Succeeded)
			{
				this.owner.Player.vmethod_1(this.door, gstruct.Value);
			}
		}

		// Token: 0x060130C7 RID: 78023 RVA: 0x006AF6DC File Offset: 0x006AD8DC
		public void method_1()
		{
			this.owner.Player.MovementContext.ResetCanUsePropState();
			GStruct156<InteractionResult> gstruct = Door.Interact(this.owner.Player, EInteractionType.Breach);
			if (gstruct.Succeeded)
			{
				this.owner.Player.vmethod_0(this.door, gstruct.Value, null);
			}
		}

		// Token: 0x060130C8 RID: 78024 RVA: 0x006AF738 File Offset: 0x006AD938
		public void method_2()
		{
			GStruct156<InteractionResult> gstruct = Door.Interact(this.owner.Player, EInteractionType.Breach);
			if (gstruct.Succeeded)
			{
				this.owner.Player.vmethod_0(this.door, gstruct.Value, null);
			}
		}

		// Token: 0x060130C9 RID: 78025 RVA: 0x006AF780 File Offset: 0x006AD980
		public void method_3()
		{
			GStruct156<InteractionResult> gstruct = Door.Interact(this.owner.Player, EInteractionType.Breach);
			if (gstruct.Succeeded)
			{
				this.owner.Player.vmethod_0(this.door, gstruct.Value, null);
			}
		}

		// Token: 0x060130CA RID: 78026 RVA: 0x006AF7C8 File Offset: 0x006AD9C8
		public void method_4()
		{
			GStruct156<InteractionResult> gstruct = Door.Interact(this.owner.Player, EInteractionType.Breach);
			if (gstruct.Succeeded)
			{
				this.owner.Player.vmethod_0(this.door, gstruct.Value, null);
			}
		}

		// Token: 0x060130CB RID: 78027 RVA: 0x006AF810 File Offset: 0x006ADA10
		public void method_5()
		{
			this.owner.Player.MovementContext.ResetCanUsePropState();
			GStruct156<InteractionResult> gstruct = Door.Interact(this.owner.Player, EInteractionType.Close);
			if (gstruct.Succeeded)
			{
				this.owner.Player.vmethod_1(this.door, gstruct.Value);
			}
		}

		// Token: 0x0400FA2C RID: 64044
		public GamePlayerOwner owner;

		// Token: 0x0400FA2D RID: 64045
		public Door door;
	}

	// Token: 0x02002C6A RID: 11370
	[CompilerGenerated]
	public class Class1758
	{
		// Token: 0x060130CD RID: 78029 RVA: 0x00246F61 File Offset: 0x00245161
		public void method_0()
		{
			this.owner.Player.vmethod_1(this.door, new InteractionResult(EInteractionType.Open));
		}

		// Token: 0x060130CE RID: 78030 RVA: 0x00246F7F File Offset: 0x0024517F
		public void method_1()
		{
			this.owner.Player.vmethod_1(this.door, new InteractionResult(EInteractionType.Close));
		}

		// Token: 0x0400FA2E RID: 64046
		public GamePlayerOwner owner;

		// Token: 0x0400FA2F RID: 64047
		public Trunk door;
	}

	// Token: 0x02002C6B RID: 11371
	[CompilerGenerated]
	public class Class1759
	{
		// Token: 0x060130D0 RID: 78032 RVA: 0x006AF86C File Offset: 0x006ADA6C
		public void method_0()
		{
			GetActionsClass.Class1760 @class = new GetActionsClass.Class1760();
			@class.class1759_0 = this;
			this.owner.Player.SaveInteractionRayInfo();
			this.owner.Player.vmethod_1(this.container, new InteractionResult(EInteractionType.Open));
			@class.initialDistance = Vector3.Distance(this.owner.Player.Transform.position, this.container.transform.position);
			this.owner.Player.SetCallbackForInteraction(new Action<Action>(@class.method_0));
			MonoBehaviour player = this.owner.Player;
			float delayToOpenContainer = EFTHardSettings.Instance.DelayToOpenContainer;
			Action action;
			if ((action = this.action_0) == null)
			{
				action = (this.action_0 = new Action(this.method_1));
			}
			player.StartBehaviourTimer(delayToOpenContainer, action);
		}

		// Token: 0x060130D1 RID: 78033 RVA: 0x00246FA5 File Offset: 0x002451A5
		public void method_1()
		{
			this.owner.Player.TryInteractionCallback(this.container);
		}

		// Token: 0x060130D2 RID: 78034 RVA: 0x00246FBD File Offset: 0x002451BD
		public void method_2()
		{
			this.owner.Player.vmethod_1(this.container, new InteractionResult(EInteractionType.Close));
		}

		// Token: 0x0400FA30 RID: 64048
		public GamePlayerOwner owner;

		// Token: 0x0400FA31 RID: 64049
		public LootableContainer container;

		// Token: 0x0400FA32 RID: 64050
		public Action action_0;
	}

	// Token: 0x02002C6C RID: 11372
	[CompilerGenerated]
	public class Class1760
	{
		// Token: 0x060130D4 RID: 78036 RVA: 0x00246FE3 File Offset: 0x002451E3
		public void method_0(Action callback)
		{
			GetActionsClass.smethod_22(this.class1759_0.owner, callback, this.class1759_0.container, this.initialDistance);
		}

		// Token: 0x0400FA33 RID: 64051
		public float initialDistance;

		// Token: 0x0400FA34 RID: 64052
		public GetActionsClass.Class1759 class1759_0;
	}

	// Token: 0x02002C6D RID: 11373
	[CompilerGenerated]
	public class Class1761
	{
		// Token: 0x060130D6 RID: 78038 RVA: 0x006AF938 File Offset: 0x006ADB38
		public void method_0()
		{
			if (this.stationaryWeapon.IsAvailable(this.owner.Player.ProfileId) && !this.owner.Player.IsInPronePose)
			{
				this.owner.Player.OperateStationaryWeapon(this.stationaryWeapon, StationaryPacketStruct.EStationaryCommand.Occupy);
			}
		}

		// Token: 0x0400FA35 RID: 64053
		public StationaryWeapon stationaryWeapon;

		// Token: 0x0400FA36 RID: 64054
		public GamePlayerOwner owner;
	}

	// Token: 0x02002C6E RID: 11374
	[CompilerGenerated]
	public class Class1762
	{
		// Token: 0x060130D8 RID: 78040 RVA: 0x00247017 File Offset: 0x00245217
		public void method_0()
		{
			Singleton<HideoutClass>.Instance.ShowAreaItemsTransferScreen(this.hideoutArea.Template.Type, null);
		}

		// Token: 0x0400FA37 RID: 64055
		public AreaData hideoutArea;
	}

	// Token: 0x02002C6F RID: 11375
	[CompilerGenerated]
	public class Class1763
	{
		// Token: 0x060130DA RID: 78042 RVA: 0x006AF98C File Offset: 0x006ADB8C
		public void method_0()
		{
			this.owner.ShowInventoryScreenLoot(this.owner.Player.InventoryController.Inventory.Stash, new Action(GetActionsClass.Class1747.class1747_0.method_8), false);
			this.owner.ClearInteractionState();
		}

		// Token: 0x060130DB RID: 78043 RVA: 0x0024703C File Offset: 0x0024523C
		public void method_1()
		{
			(this.hideoutArea.Data.Template.AreaBehaviour as ShootingRangeBehaviour).ManualEnterLocation(this.owner);
			this.owner.ClearInteractionState();
		}

		// Token: 0x060130DC RID: 78044 RVA: 0x006AF9EC File Offset: 0x006ADBEC
		public void method_2()
		{
			this.owner.SelectArea(this.hideoutArea);
			this.owner.ShowAreaItemsTransferScreen(this.hideoutArea.Data.Template.Type, new Action(GetActionsClass.Class1747.class1747_0.method_9));
			this.owner.ClearInteractionState();
		}

		// Token: 0x060130DD RID: 78045 RVA: 0x0024706E File Offset: 0x0024526E
		public void method_3()
		{
			this.owner.SelectArea(this.hideoutArea);
			this.interactionState.Actions.Clear();
		}

		// Token: 0x0400FA38 RID: 64056
		public HideoutPlayerOwner owner;

		// Token: 0x0400FA39 RID: 64057
		public HideoutArea hideoutArea;

		// Token: 0x0400FA3A RID: 64058
		public ActionsReturnClass interactionState;
	}

	// Token: 0x02002C70 RID: 11376
	[CompilerGenerated]
	public class Class1764
	{
		// Token: 0x0400FA3B RID: 64059
		public GInterface256 qteBehaviour;

		// Token: 0x0400FA3C RID: 64060
		public GetActionsClass.Class1763 class1763_0;
	}

	// Token: 0x02002C71 RID: 11377
	[CompilerGenerated]
	public class Class1765
	{
		// Token: 0x060130E0 RID: 78048 RVA: 0x002470A1 File Offset: 0x002452A1
		public void method_0()
		{
			this.class1764_0.qteBehaviour.StartQte(this.class1764_0.class1763_0.owner, this.qteData);
			this.class1764_0.class1763_0.owner.ClearInteractionState();
		}

		// Token: 0x0400FA3D RID: 64061
		public QteHandleData qteData;

		// Token: 0x0400FA3E RID: 64062
		public GetActionsClass.Class1764 class1764_0;
	}

	// Token: 0x02002C72 RID: 11378
	[CompilerGenerated]
	public class Class1766
	{
		// Token: 0x060130E2 RID: 78050 RVA: 0x006AFA54 File Offset: 0x006ADC54
		public void method_0(IResult result)
		{
			if (result.Failed)
			{
				Debug.LogError(result.Error);
				return;
			}
			this.owner.ShowInventoryScreenLoot((CompoundItem)this.lootableContainer.ItemOwner.RootItem, this.callback, false);
			this.owner.Player.StatisticsManager.OnInteractWithLootContainer(this.lootableContainer.ItemOwner.RootItem);
		}

		// Token: 0x0400FA3F RID: 64063
		public GamePlayerOwner owner;

		// Token: 0x0400FA40 RID: 64064
		public LootableContainer lootableContainer;

		// Token: 0x0400FA41 RID: 64065
		public Action callback;
	}

	// Token: 0x02002C73 RID: 11379
	[CompilerGenerated]
	public class Class1767
	{
		// Token: 0x060130E4 RID: 78052 RVA: 0x006AFAC4 File Offset: 0x006ADCC4
		public void method_0()
		{
			this.owner.Player.MovementContext.ResetCanUsePropState();
			GStruct156<InteractionResult> gstruct = Door.Interact(this.owner.Player, EInteractionType.Open);
			if (gstruct.Succeeded)
			{
				this.owner.Player.vmethod_1(this.door, gstruct.Value);
			}
		}

		// Token: 0x0400FA42 RID: 64066
		public GamePlayerOwner owner;

		// Token: 0x0400FA43 RID: 64067
		public Door door;
	}

	// Token: 0x02002C74 RID: 11380
	[CompilerGenerated]
	public class Class1768
	{
		// Token: 0x060130E6 RID: 78054 RVA: 0x006AFB20 File Offset: 0x006ADD20
		public void method_0()
		{
			if (this.owner.Player.CurrentState is IdleStateClass)
			{
				this.owner.ShowObjectivesPanel("Tripwire/Interaction/DisablingText{0:F1}".Localized(null), this.plantTime);
				this.tripwire.OnStateChanged += this.method_2;
				this.owner.Player.PlayTripwireInteractionSound(this.plantTime, this.hasMultiTool);
				MovementState currentManagedState = this.owner.Player.CurrentManagedState;
				bool enabled = true;
				bool multitool = true;
				float num = this.plantTime;
				Action<bool> action;
				if ((action = this.action_0) == null)
				{
					action = (this.action_0 = new Action<bool>(this.method_1));
				}
				currentManagedState.Plant(enabled, multitool, num, action);
				return;
			}
			this.owner.DisplayPreloaderUiNotification("Tripwire/Interaction/MustBeIdle".Localized(null));
		}

		// Token: 0x060130E7 RID: 78055 RVA: 0x006AFBEC File Offset: 0x006ADDEC
		public void method_1(bool successful)
		{
			this.tripwire.OnStateChanged -= this.method_2;
			this.owner.CloseObjectivesPanel();
			this.owner.ClearInteractionState();
			this.owner.Player.StopTripwireInteractionSound(successful, this.hasMultiTool);
			if (!successful)
			{
				return;
			}
			this.owner.Player.vmethod_4(this.tripwire);
		}

		// Token: 0x060130E8 RID: 78056 RVA: 0x002470F6 File Offset: 0x002452F6
		public void method_2(ETripwireState state)
		{
			this.owner.Player.CurrentManagedState.Cancel();
			this.owner.Player.StopTripwireInteractionSound(false, false);
		}

		// Token: 0x0400FA44 RID: 64068
		public GamePlayerOwner owner;

		// Token: 0x0400FA45 RID: 64069
		public float plantTime;

		// Token: 0x0400FA46 RID: 64070
		public TripwireSynchronizableObject tripwire;

		// Token: 0x0400FA47 RID: 64071
		public bool hasMultiTool;

		// Token: 0x0400FA48 RID: 64072
		public Action<bool> action_0;
	}

	// Token: 0x02002C75 RID: 11381
	[CompilerGenerated]
	public class Class1769
	{
		// Token: 0x060130EA RID: 78058 RVA: 0x006AFC58 File Offset: 0x006ADE58
		public void method_0()
		{
			byte placeId;
			if (this.btr.TryGetPlace(out placeId))
			{
				this.owner.Player.vmethod_2(this.btr, placeId, EInteractionType.GoIn);
			}
		}

		// Token: 0x060130EB RID: 78059 RVA: 0x006AFC8C File Offset: 0x006ADE8C
		public void method_1()
		{
			byte placeId;
			if (this.btr.TryGetCachedPlace(out placeId))
			{
				this.owner.Player.vmethod_2(this.btr, placeId, EInteractionType.GoOut);
			}
		}

		// Token: 0x060130EC RID: 78060 RVA: 0x006AFCC0 File Offset: 0x006ADEC0
		public void method_2()
		{
			if (Singleton<AbstractGame>.Instance.GameType != EGameType.Offline)
			{
				GetActionsClass.Class1770 @class = new GetActionsClass.Class1770();
				Player player = this.owner.Player;
				@class.clientPlayer = (player as ClientPlayer);
				if (@class.clientPlayer == null)
				{
					return;
				}
				@class.clientPlayer.GetTraderServicesDataFromServer("656f0f98d80a697f855d34b1");
				TraderDialogScreen.BTRDialogClass btrdialogClass = new TraderDialogScreen.BTRDialogClass(@class.clientPlayer.Profile, "656f0f98d80a697f855d34b1", @class.clientPlayer.AbstractQuestControllerClass, @class.clientPlayer.InventoryController, null, this.owner.Player.GClass3617_0, null);
				btrdialogClass.OnClose += @class.method_0;
				btrdialogClass.ShowScreen(EScreenState.Queued);
				return;
			}
			else
			{
				GetActionsClass.Class1771 class2 = new GetActionsClass.Class1771();
				class2.localPlayer = (this.owner.Player as LocalPlayer);
				if (class2.localPlayer == null)
				{
					return;
				}
				class2.localPlayer.UpdateBtrTraderServiceData().HandleExceptions();
				TraderDialogScreen.BTRDialogClass btrdialogClass2 = new TraderDialogScreen.BTRDialogClass(class2.localPlayer.Profile, "656f0f98d80a697f855d34b1", class2.localPlayer.AbstractQuestControllerClass, class2.localPlayer.InventoryController, null, this.owner.Player.GClass3617_0, null);
				btrdialogClass2.OnClose += class2.method_0;
				btrdialogClass2.ShowScreen(EScreenState.Queued);
				return;
			}
		}

		// Token: 0x0400FA49 RID: 64073
		public BTRSide btr;

		// Token: 0x0400FA4A RID: 64074
		public GamePlayerOwner owner;
	}

	// Token: 0x02002C76 RID: 11382
	[CompilerGenerated]
	public class Class1770
	{
		// Token: 0x060130EE RID: 78062 RVA: 0x0024712F File Offset: 0x0024532F
		public void method_0()
		{
			this.clientPlayer.UpdateInteractionCast();
		}

		// Token: 0x0400FA4B RID: 64075
		public ClientPlayer clientPlayer;
	}

	// Token: 0x02002C77 RID: 11383
	[CompilerGenerated]
	public class Class1771
	{
		// Token: 0x060130F0 RID: 78064 RVA: 0x00247144 File Offset: 0x00245344
		public void method_0()
		{
			this.localPlayer.UpdateInteractionCast();
		}

		// Token: 0x0400FA4C RID: 64076
		public LocalPlayer localPlayer;
	}

	// Token: 0x02002C78 RID: 11384
	[CompilerGenerated]
	public class Class1772
	{
		// Token: 0x060130F2 RID: 78066 RVA: 0x006AFE0C File Offset: 0x006AE00C
		public void method_0(bool successful)
		{
			this.owner.Player.vmethod_6(this.resultItem.TemplateId, this.itemTrigger.Id, successful);
			this.owner.CloseObjectivesPanel();
			if (successful)
			{
				TraderControllerClass inventoryController = this.owner.Player.InventoryController;
				GStruct153 operationResult = InteractionsHandlerClass.Remove(this.resultItem, this.owner.Player.InventoryController, true);
				Callback callback;
				if ((callback = this.callback_0) == null)
				{
					callback = (this.callback_0 = new Callback(this.method_1));
				}
				inventoryController.TryRunNetworkTransaction(operationResult, callback);
			}
		}

		// Token: 0x060130F3 RID: 78067 RVA: 0x00247159 File Offset: 0x00245359
		public void method_1(IResult discardResult)
		{
			if (discardResult.Succeed)
			{
				this.owner.ClearInteractionState();
			}
		}

		// Token: 0x0400FA4D RID: 64077
		public GamePlayerOwner owner;

		// Token: 0x0400FA4E RID: 64078
		public ConditionLeaveItemAtLocation resultLeaveItem;

		// Token: 0x0400FA4F RID: 64079
		public Item resultItem;

		// Token: 0x0400FA50 RID: 64080
		public PlaceItemTrigger itemTrigger;

		// Token: 0x0400FA51 RID: 64081
		public Callback callback_0;

		// Token: 0x0400FA52 RID: 64082
		public Action<bool> action_0;
	}

	// Token: 0x02002C79 RID: 11385
	[CompilerGenerated]
	public class Class1773
	{
		// Token: 0x060130F5 RID: 78069 RVA: 0x00247176 File Offset: 0x00245376
		public bool method_0(Item nextItem)
		{
			return (!(nextItem is ArmorPlateItemClass) || !(nextItem.Parent.Container is GClass3125)) && this.conditionZone.target.Contains(nextItem.StringTemplateId);
		}

		// Token: 0x0400FA53 RID: 64083
		public ConditionZone conditionZone;
	}

	// Token: 0x02002C7A RID: 11386
	[CompilerGenerated]
	public class Class1774
	{
		// Token: 0x060130F7 RID: 78071 RVA: 0x006AFEAC File Offset: 0x006AE0AC
		public void method_0()
		{
			if (this.class1772_0.owner.Player.CurrentState is IdleStateClass)
			{
				this.class1772_0.owner.ShowObjectivesPanel(this.isMultitool ? "Repairing objective {0:F1}" : "Hiding objective {0:F1}", this.class1772_0.resultLeaveItem.plantTime);
				MovementState currentManagedState = this.class1772_0.owner.Player.CurrentManagedState;
				bool enabled = true;
				bool multitool = this.isMultitool;
				float plantTime = this.class1772_0.resultLeaveItem.plantTime;
				Action<bool> action;
				if ((action = this.class1772_0.action_0) == null)
				{
					action = (this.class1772_0.action_0 = new Action<bool>(this.class1772_0.method_0));
				}
				currentManagedState.Plant(enabled, multitool, plantTime, action);
				return;
			}
			this.class1772_0.owner.DisplayPreloaderUiNotification("You can't plant quest item while moving".Localized(null));
		}

		// Token: 0x0400FA54 RID: 64084
		public bool isMultitool;

		// Token: 0x0400FA55 RID: 64085
		public GetActionsClass.Class1772 class1772_0;
	}

	// Token: 0x02002C7B RID: 11387
	[CompilerGenerated]
	public class Class1775
	{
		// Token: 0x060130F9 RID: 78073 RVA: 0x006AFF88 File Offset: 0x006AE188
		public void method_0()
		{
			GetActionsClass.Class1776 @class = new GetActionsClass.Class1776();
			@class.class1775_0 = this;
			if (!(this.class1772_0.owner.Player.CurrentState is IdleStateClass))
			{
				this.class1772_0.owner.DisplayPreloaderUiNotification("You can't plant a beacon while moving".Localized(null));
				return;
			}
			Vector3 position = this.class1772_0.owner.Player.PlayerBones.WeaponRoot.position + this.class1772_0.owner.Player.HandsRotation * new Vector3(0f, 0f, 1f);
			if (this.class1772_0.itemTrigger.BeaconDummy == null)
			{
				this.class1772_0.itemTrigger.SetBeaconDummy(this.class1772_0.owner.Player.CreateBeacon(this.class1772_0.resultItem, position));
				return;
			}
			if (!this.class1772_0.owner.Player.AllowToPlantBeacon)
			{
				this.class1772_0.owner.DisplayPreloaderUiNotification("Can't place beacon here".Localized(null));
				return;
			}
			@class.itemInHands = this.class1772_0.owner.Player.InventoryController.ItemInHands;
			this.class1772_0.itemTrigger.SetBeaconDummy(null);
			this.class1772_0.owner.Player.DestroyBeacon();
			this.class1772_0.owner.Player.UpdateInteractionCast();
			this.class1772_0.owner.ClearInteractionState();
			this.class1772_0.owner.Player.SetInHandsForQuickUse(this.class1772_0.resultItem, new Callback<IOnHandsUseCallback>(@class.method_1));
		}

		// Token: 0x060130FA RID: 78074 RVA: 0x002471BA File Offset: 0x002453BA
		public void method_1(IResult result)
		{
			if (result.Succeed)
			{
				this.class1772_0.owner.ShowObjectivesPanel("Protect objective {0:F1}", this.resultBeacon.plantTime);
			}
		}

		// Token: 0x0400FA56 RID: 64086
		public ConditionPlaceBeacon resultBeacon;

		// Token: 0x0400FA57 RID: 64087
		public GetActionsClass.Class1772 class1772_0;

		// Token: 0x0400FA58 RID: 64088
		public Callback callback_0;
	}

	// Token: 0x02002C7C RID: 11388
	[CompilerGenerated]
	public class Class1776
	{
		// Token: 0x060130FC RID: 78076 RVA: 0x006B0144 File Offset: 0x006AE344
		public void method_0()
		{
			GetActionsClass.Class1777 @class = new GetActionsClass.Class1777();
			@class.class1776_0 = this;
			InventoryController inventoryController = this.class1775_0.class1772_0.owner.Player.InventoryController;
			Item resultItem = this.class1775_0.class1772_0.resultItem;
			string id = this.class1775_0.class1772_0.itemTrigger.Id;
			Vector3 beaconPosition = this.class1775_0.class1772_0.owner.Player.BeaconPosition;
			Quaternion beaconRotation = this.class1775_0.class1772_0.owner.Player.BeaconRotation;
			float plantTime = this.class1775_0.resultBeacon.plantTime;
			Callback callback;
			if ((callback = this.class1775_0.callback_0) == null)
			{
				callback = (this.class1775_0.callback_0 = new Callback(this.class1775_0.method_1));
			}
			inventoryController.SetupItem(resultItem, id, beaconPosition, beaconRotation, plantTime, callback);
			@class.isInEquipment = (this.itemInHands != null && this.itemInHands.IsChildOf(this.class1775_0.class1772_0.owner.Player.InventoryController.Inventory.Equipment));
			if (@class.isInEquipment)
			{
				this.class1775_0.class1772_0.owner.Player.SetInHands(this.itemInHands, new Callback<IHandsController>(@class.method_0));
			}
			else
			{
				this.class1775_0.class1772_0.owner.Player.SetEmptyHands(new Callback<GInterface198>(GetActionsClass.Class1747.class1747_0.method_1));
			}
			this.class1775_0.class1772_0.owner.Player.UpdateInteractionCast();
			this.class1775_0.class1772_0.owner.ClearInteractionState();
		}

		// Token: 0x060130FD RID: 78077 RVA: 0x006B02F4 File Offset: 0x006AE4F4
		public void method_1(Result<IOnHandsUseCallback> result)
		{
			if (result.Succeed)
			{
				IOnHandsUseCallback value = result.Value;
				Callback<IOnHandsUseCallback> onUsedCallback;
				if ((onUsedCallback = this.callback_0) == null)
				{
					onUsedCallback = (this.callback_0 = new Callback<IOnHandsUseCallback>(this.method_2));
				}
				value.SetOnUsedCallback(onUsedCallback);
				return;
			}
			Debug.LogError(string.Format("Failed SetInHandsQuickUse, code: {0} - {1}", result.ErrorCode, result.Error));
		}

		// Token: 0x060130FE RID: 78078 RVA: 0x002471EC File Offset: 0x002453EC
		public void method_2(Result<IOnHandsUseCallback> result1)
		{
			this.method_0();
		}

		// Token: 0x0400FA59 RID: 64089
		public Item itemInHands;

		// Token: 0x0400FA5A RID: 64090
		public GetActionsClass.Class1775 class1775_0;

		// Token: 0x0400FA5B RID: 64091
		public Callback<IOnHandsUseCallback> callback_0;
	}

	// Token: 0x02002C7D RID: 11389
	[CompilerGenerated]
	public class Class1777
	{
		// Token: 0x06013100 RID: 78080 RVA: 0x006B0358 File Offset: 0x006AE558
		public void method_0(Result<IHandsController> arg1)
		{
			this.isInEquipment = this.class1776_0.itemInHands.IsChildOf(this.class1776_0.class1775_0.class1772_0.owner.Player.InventoryController.Inventory.Equipment);
			if (!this.isInEquipment)
			{
				this.class1776_0.class1775_0.class1772_0.owner.Player.SetEmptyHands(new Callback<GInterface198>(GetActionsClass.Class1747.class1747_0.method_0));
			}
			this.class1776_0.class1775_0.class1772_0.owner.Player.UpdateInteractionCast();
			this.class1776_0.class1775_0.class1772_0.owner.ClearInteractionState();
		}

		// Token: 0x0400FA5C RID: 64092
		public bool isInEquipment;

		// Token: 0x0400FA5D RID: 64093
		public GetActionsClass.Class1776 class1776_0;
	}

	// Token: 0x02002C7E RID: 11390
	[CompilerGenerated]
	public class Class1778
	{
		// Token: 0x06013102 RID: 78082 RVA: 0x00247204 File Offset: 0x00245404
		public bool method_0(Item x)
		{
			return x.StackObjectsCount >= this.count;
		}

		// Token: 0x06013103 RID: 78083 RVA: 0x006B0424 File Offset: 0x006AE624
		public void method_1()
		{
			if (this.player.CurrentState is IdleStateClass)
			{
				if (this.exfiltrationPoint.TransferExitItem(this.player, this.foundItem))
				{
					this.owner.DisplayPreloaderUiNotification(string.Concat(new string[]
					{
						"Has been transfered".Localized(null),
						": ",
						this.shortName,
						" (",
						this.count.ToString(),
						")"
					}));
					return;
				}
			}
			else
			{
				this.owner.DisplayPreloaderUiNotification("You can't transfer item while moving".Localized(null));
			}
		}

		// Token: 0x0400FA5E RID: 64094
		public Player player;

		// Token: 0x0400FA5F RID: 64095
		public SecretExfiltrationPoint secretExfiltrationPoint;

		// Token: 0x0400FA60 RID: 64096
		public GamePlayerOwner owner;

		// Token: 0x0400FA61 RID: 64097
		public string shortName;

		// Token: 0x0400FA62 RID: 64098
		public int count;

		// Token: 0x0400FA63 RID: 64099
		public ExfiltrationPoint exfiltrationPoint;

		// Token: 0x0400FA64 RID: 64100
		public Item foundItem;
	}

	// Token: 0x02002C7F RID: 11391
	[CompilerGenerated]
	public class Class1779
	{
		// Token: 0x06013105 RID: 78085 RVA: 0x006B04C8 File Offset: 0x006AE6C8
		public void method_0()
		{
			if (this.class1778_0.player.CurrentState is IdleStateClass)
			{
				if (this.class1778_0.secretExfiltrationPoint.TransferExitItem(this.class1778_0.player, this.secretItemFound))
				{
					this.class1778_0.owner.DisplayPreloaderUiNotification(string.Concat(new string[]
					{
						"Has been transfered".Localized(null),
						": ",
						this.class1778_0.shortName,
						" (",
						this.secretItemReq.Count.ToString(),
						")"
					}));
					return;
				}
			}
			else
			{
				this.class1778_0.owner.DisplayPreloaderUiNotification("You can't transfer item while moving".Localized(null));
			}
		}

		// Token: 0x0400FA65 RID: 64101
		public Item secretItemFound;

		// Token: 0x0400FA66 RID: 64102
		public GClass3696 secretItemReq;

		// Token: 0x0400FA67 RID: 64103
		public GetActionsClass.Class1778 class1778_0;
	}

	// Token: 0x02002C80 RID: 11392
	[CompilerGenerated]
	public class Class1780
	{
		// Token: 0x06013107 RID: 78087 RVA: 0x006B0590 File Offset: 0x006AE790
		public void method_0()
		{
			GetActionsClass.Class1781 @class = new GetActionsClass.Class1781();
			@class.class1780_0 = this;
			this.owner.Player.MovementContext.ResetCanUsePropState();
			@class.unlockResult = this.worldInteractiveObject.UnlockOperation(this.key, this.owner.Player, this.worldInteractiveObject);
			if (@class.unlockResult.Succeeded)
			{
				@class.unlockResult.Value.RaiseEvents(this.owner.Player.InventoryController, CommandStatus.Begin);
				this.owner.Player.vmethod_0(this.worldInteractiveObject, @class.unlockResult.Value, new Action(@class.method_0));
			}
		}

		// Token: 0x0400FA68 RID: 64104
		public GamePlayerOwner owner;

		// Token: 0x0400FA69 RID: 64105
		public WorldInteractiveObject worldInteractiveObject;

		// Token: 0x0400FA6A RID: 64106
		public KeyComponent key;
	}

	// Token: 0x02002C81 RID: 11393
	[CompilerGenerated]
	public class Class1781
	{
		// Token: 0x06013109 RID: 78089 RVA: 0x0024722F File Offset: 0x0024542F
		public void method_0()
		{
			this.unlockResult.Value.RaiseEvents(this.class1780_0.owner.Player.InventoryController, CommandStatus.Succeed);
		}

		// Token: 0x0400FA6B RID: 64107
		public GStruct156<KeyInteractionResultClass> unlockResult;

		// Token: 0x0400FA6C RID: 64108
		public GetActionsClass.Class1780 class1780_0;
	}
}
