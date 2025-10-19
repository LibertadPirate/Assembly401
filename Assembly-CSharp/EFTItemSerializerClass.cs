using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200105B RID: 4187
public abstract class EFTItemSerializerClass
{
	// Token: 0x06008096 RID: 32918 RVA: 0x00478C28 File Offset: 0x00476E28
	public static GClass1921 SerializeNestedItem([NotNull] Item item, ItemAddress newAddress, ISearchController searchController)
	{
		ItemAddress itemAddress = newAddress ?? item.Parent;
		return new GClass1921
		{
			Item = EFTItemSerializerClass.smethod_0(item, itemAddress, searchController),
			Address = GClass2061.FromItemAddress(itemAddress)
		};
	}

	// Token: 0x06008097 RID: 32919 RVA: 0x001CD8A1 File Offset: 0x001CBAA1
	public static InventoryDescriptorClass smethod_0(Item item, ItemAddress address, ISearchController searchController)
	{
		return EFTItemSerializerClass.SerializeItem(item, searchController);
	}

	// Token: 0x06008098 RID: 32920 RVA: 0x00478C60 File Offset: 0x00476E60
	[CanBeNull]
	public static InventoryDescriptorClass SerializeItem([CanBeNull] Item item, ISearchController searchController)
	{
		if (item == null)
		{
			return null;
		}
		List<GClass1923> list = null;
		if (item.Components.Count > 0)
		{
			list = new List<GClass1923>(item.Components.Count);
			foreach (IItemComponent component in item.Components)
			{
				GClass1923 gclass = EFTItemSerializerClass.smethod_2(component);
				if (gclass != null)
				{
					list.Add(gclass);
				}
			}
		}
		List<GClass1915> list2 = null;
		List<GClass1919> list3 = null;
		List<GClass1920> list4 = null;
		GClass1924 unsearchedInfo = null;
		int num = 0;
		bool isUnderBarrelDeviceActive = false;
		List<GClass1916> list5 = null;
		GClass3248 gclass2 = item as GClass3248;
		if (gclass2 != null)
		{
			byte b = 0;
			bool flag = true;
			foreach (EFT.InventoryLogic.IContainer container in gclass2.Containers)
			{
				byte b2 = b;
				b = b2 + 1;
				byte b3 = b2;
				if (container.Items.Any<Item>())
				{
					EFT.InventoryLogic.IContainer container2 = container;
					Slot slot;
					StashGridClass stashGridClass;
					if (!(container2 is GInterface215))
					{
						slot = (container2 as Slot);
						if (slot != null)
						{
							goto IL_21B;
						}
						stashGridClass = (container2 as StashGridClass);
						if (stashGridClass == null)
						{
							StackSlot stackSlot = container2 as StackSlot;
							if (stackSlot != null)
							{
								List<InventoryDescriptorClass> list6 = new List<InventoryDescriptorClass>();
								foreach (Item item2 in stackSlot.Items)
								{
									InventoryDescriptorClass item3 = EFTItemSerializerClass.smethod_0(item2, item2.CurrentAddress, searchController);
									list6.Add(item3);
								}
								list4 = list4.AddElement(new GClass1920(b3, list6));
								continue;
							}
							continue;
						}
					}
					else
					{
						if (!flag)
						{
							continue;
						}
						slot = (container2 as Slot);
						if (slot != null)
						{
							goto IL_21B;
						}
						stashGridClass = (container2 as StashGridClass);
						if (stashGridClass == null)
						{
							continue;
						}
					}
					List<GClass1918> list7 = new List<GClass1918>(stashGridClass.ItemCollection.Values.Count);
					foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in stashGridClass.ContainedItems)
					{
						Item item4;
						LocationInGrid locationInGrid;
						keyValuePair.Deconstruct(out item4, out locationInGrid);
						Item item5 = item4;
						LocationInGrid location = locationInGrid;
						InventoryDescriptorClass item6 = EFTItemSerializerClass.smethod_0(item5, item5.CurrentAddress, searchController);
						list7.Add(new GClass1918(item6, location));
					}
					list3 = list3.AddElement(new GClass1919(b3, list7));
					continue;
					IL_21B:
					InventoryDescriptorClass containedItem = EFTItemSerializerClass.smethod_0(slot.ContainedItem, slot.ContainedItem.CurrentAddress, searchController);
					list2 = list2.AddElement(new GClass1915(b3, containedItem));
				}
			}
		}
		GClass1917 malfunction = null;
		Weapon weapon = item as Weapon;
		if (weapon != null)
		{
			AmmoItemClass ammoToFire = weapon.MalfState.AmmoToFire;
			MongoID? ammoToFireTemplateId = (ammoToFire != null) ? new MongoID?(ammoToFire.TemplateId) : null;
			AmmoItemClass ammoWillBeLoadedToChamber = weapon.MalfState.AmmoWillBeLoadedToChamber;
			MongoID? ammoWillBeLoadedToChamberTemplateId = (ammoWillBeLoadedToChamber != null) ? new MongoID?(ammoWillBeLoadedToChamber.TemplateId) : null;
			AmmoItemClass malfunctionedAmmo = weapon.MalfState.MalfunctionedAmmo;
			MongoID? ammoMalfunctionedTemplateId = (malfunctionedAmmo != null) ? new MongoID?(malfunctionedAmmo.TemplateId) : null;
			Dictionary<string, byte> dictionary = new Dictionary<string, byte>();
			isUnderBarrelDeviceActive = weapon.IsUnderBarrelDeviceActive;
			foreach (KeyValuePair<string, Weapon.EMalfunctionSource> keyValuePair2 in weapon.MalfState.PlayersReducedMalfChances)
			{
				dictionary.Add(keyValuePair2.Key, (byte)keyValuePair2.Value);
			}
			GClass1917 gclass3 = new GClass1917();
			gclass3.Malfunction = (byte)weapon.MalfState.State;
			gclass3.SlideOnOverheatReached = weapon.MalfState.SlideOnOverheatReached;
			gclass3.LastShotOverheat = weapon.MalfState.LastShotOverheat;
			gclass3.LastShotTime = weapon.MalfState.LastShotTime;
			gclass3.PlayersWhoKnowAboutMalfunction = weapon.MalfState.PlayersWhoKnowAboutMalfunction.Select(new Func<string, MongoID>(EFTItemSerializerClass.Class1200.class1200_0.method_0)).ToList<MongoID>();
			gclass3.PlayersWhoKnowMalfType = weapon.MalfState.PlayersWhoKnowMalfType.Select(new Func<string, MongoID>(EFTItemSerializerClass.Class1200.class1200_0.method_1)).ToList<MongoID>();
			gclass3.PlayersReducedMalfChances = dictionary.ToDictionary(new Func<KeyValuePair<string, byte>, MongoID>(EFTItemSerializerClass.Class1200.class1200_0.method_2), new Func<KeyValuePair<string, byte>, byte>(EFTItemSerializerClass.Class1200.class1200_0.method_3));
			gclass3.AmmoToFireTemplateId = ammoToFireTemplateId;
			gclass3.AmmoWillBeLoadedToChamberTemplateId = ammoWillBeLoadedToChamberTemplateId;
			gclass3.AmmoMalfunctionedTemplateId = ammoMalfunctionedTemplateId;
			malfunction = gclass3;
			foreach (AmmoTemplate ammoTemplate in weapon.ShellsInChambers)
			{
				if (ammoTemplate != null)
				{
					list5 = (list5 ?? new List<GClass1916>());
					list5.Add(new GClass1916
					{
						AmmoTemplateId = ammoTemplate._id
					});
				}
			}
			if (weapon is RevolverItemClass)
			{
				CylinderMagazineItemClass cylinderMagazineItemClass = weapon.GetCurrentMagazine() as CylinderMagazineItemClass;
				if (cylinderMagazineItemClass != null)
				{
					num = cylinderMagazineItemClass.CurrentCamoraIndex;
				}
			}
		}
		return new InventoryDescriptorClass
		{
			Id = item.Id,
			TemplateId = item.TemplateId,
			StackCount = item.StackObjectsCount,
			SpawnedInSession = item.SpawnedInSession,
			Components = list,
			UnsearchedInfo = unsearchedInfo,
			Slots = list2,
			Grids = list3,
			StackSlots = list4,
			ShellsInWeapon = list5,
			Malfunction = malfunction,
			ActiveCamora = (byte)num,
			IsUnderBarrelDeviceActive = isUnderBarrelDeviceActive
		};
	}

	// Token: 0x06008099 RID: 32921 RVA: 0x00479248 File Offset: 0x00477448
	[CanBeNull]
	public static Item DeserializeItem(InventoryDescriptorClass itemDescriptor, ItemFactoryClass itemFactory, Dictionary<MongoID, Item> items)
	{
		Item result;
		try
		{
			result = EFTItemSerializerClass.smethod_1(itemFactory, items, itemDescriptor);
		}
		catch (Exception ex)
		{
			MongoID mongoID = (itemDescriptor != null) ? itemDescriptor.Id : "NullDescriptor";
			MongoID mongoID2 = (itemDescriptor != null) ? itemDescriptor.TemplateId : "NullDescriptor";
			Debug.LogError(string.Format("{0} while {1} itemId:{2} templateId:{3}", new object[]
			{
				ex.Message,
				"DeserializeItem",
				mongoID,
				mongoID2
			}));
			throw;
		}
		return result;
	}

	// Token: 0x0600809A RID: 32922 RVA: 0x004792D8 File Offset: 0x004774D8
	[CanBeNull]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Item smethod_1(ItemFactoryClass itemFactory, Dictionary<MongoID, Item> items, [CanBeNull] InventoryDescriptorClass itemDescriptor)
	{
		if (itemDescriptor == null)
		{
			return null;
		}
		if (itemDescriptor.UnsearchedInfo != null && itemDescriptor.TemplateId == ItemFactoryClass.UNKNOWN_TEMPLATE_ID)
		{
			return new GClass3367(new GClass1802(itemDescriptor.UnsearchedInfo));
		}
		Item item = itemFactory.CreateItem(itemDescriptor.Id, itemDescriptor.TemplateId, null);
		if (items != null)
		{
			items.Add(itemDescriptor.Id, item);
		}
		List<GClass1923> components = itemDescriptor.Components;
		if (components != null)
		{
			foreach (GClass1923 descriptor in components)
			{
				EFTItemSerializerClass.DeserializeComponent(descriptor, item);
			}
		}
		item.StackObjectsCount = itemDescriptor.StackCount;
		item.SpawnedInSession = itemDescriptor.SpawnedInSession;
		List<GClass1916> shellsInWeapon = itemDescriptor.ShellsInWeapon;
		if (shellsInWeapon != null && shellsInWeapon.Count > 0)
		{
			Weapon weapon = item as Weapon;
			if (weapon != null)
			{
				int count = shellsInWeapon.Count;
				if (weapon.ReloadMode != Weapon.EReloadMode.OnlyBarrel && !(weapon is RevolverItemClass))
				{
					Debug.LogErrorFormat("Attempting to add shells to non-onlybarrel weapon {0}({1})", new object[]
					{
						item.Id,
						item.Template._name
					});
				}
				AmmoTemplate[] shellsInChambers = weapon.ShellsInChambers;
				if (shellsInChambers.Length < count)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						"ShellsInWeapon mismatch for ",
						item.Id,
						"(",
						item.Template.Name,
						")! ",
						string.Format("ShellsInChambers:{0} ", shellsInChambers.Length),
						string.Format("DescriptorCount:{0}", count)
					}));
					Array.Resize<AmmoTemplate>(ref shellsInChambers, count);
					weapon.ShellsInChambers = shellsInChambers;
				}
				for (int i = 0; i < shellsInWeapon.Count; i++)
				{
					MongoID ammoTemplateId = shellsInWeapon[i].AmmoTemplateId;
					shellsInChambers[i] = (AmmoTemplate)itemFactory.ItemTemplates[ammoTemplateId];
				}
			}
		}
		if (itemDescriptor.Malfunction != null)
		{
			Weapon weapon2 = item as Weapon;
			if (weapon2 != null)
			{
				weapon2.MalfState.CopyFrom(itemDescriptor.Malfunction, itemFactory);
			}
		}
		List<GClass1915> slots = itemDescriptor.Slots;
		if (slots != null)
		{
			foreach (GClass1915 gclass in slots)
			{
				Weapon weapon3 = item as Weapon;
				if (weapon3 != null)
				{
					if (weapon3 is RevolverItemClass)
					{
						CylinderMagazineItemClass cylinderMagazineItemClass = weapon3.GetCurrentMagazine() as CylinderMagazineItemClass;
						if (cylinderMagazineItemClass != null)
						{
							cylinderMagazineItemClass.SetCurrentCamoraIndex((int)itemDescriptor.ActiveCamora);
						}
					}
					weapon3.IsUnderBarrelDeviceActive = itemDescriptor.IsUnderBarrelDeviceActive;
				}
				Slot slot = ((GClass3248)item).Containers.ElementAtOrDefault((int)gclass.SlotNumber) as Slot;
				if (slot == null)
				{
					Debug.LogErrorFormat("Binary deserializer error: Could not find slot with number: {0}", new object[]
					{
						gclass.SlotNumber
					});
				}
				else
				{
					Item item2 = EFTItemSerializerClass.DeserializeItem(gclass.ContainedItem, itemFactory, items);
					slot.AddWithoutRestrictions(item2);
				}
			}
		}
		List<GClass1919> grids = itemDescriptor.Grids;
		if (grids != null)
		{
			foreach (GClass1919 gclass2 in grids)
			{
				StashGridClass stashGridClass = ((GClass3248)item).Containers.ElementAtOrDefault((int)gclass2.GridNumber) as StashGridClass;
				if (stashGridClass == null)
				{
					Debug.LogError("Binary deserializer error: Could not find grid number: " + gclass2.GridNumber.ToString());
				}
				foreach (GClass1918 gclass3 in gclass2.ContainedItems)
				{
					Item item3 = EFTItemSerializerClass.DeserializeItem(gclass3.Item, itemFactory, items);
					stashGridClass.AddItemWithoutRestrictions(item3, gclass3.Location);
				}
			}
		}
		List<GClass1920> stackSlots = itemDescriptor.StackSlots;
		if (stackSlots != null)
		{
			foreach (GClass1920 gclass4 in stackSlots)
			{
				StackSlot stackSlot = ((GClass3248)item).Containers.ElementAtOrDefault((int)gclass4.SlotNumber) as StackSlot;
				if (stackSlot == null)
				{
					Debug.LogErrorFormat("Binary deserializer error: Could not find stackslot number: {0}", new object[]
					{
						gclass4.SlotNumber
					});
				}
				foreach (InventoryDescriptorClass inventoryDescriptorClass in gclass4.ContainedItems)
				{
					AmmoItemClass item4 = inventoryDescriptorClass.Deserialize<AmmoItemClass>(items);
					stackSlot.Add(item4, false);
				}
			}
		}
		if (itemDescriptor.UnsearchedInfo != null)
		{
			((GInterface171)item).SetItemInfo(new GClass1802(itemDescriptor.UnsearchedInfo));
		}
		return item;
	}

	// Token: 0x0600809B RID: 32923 RVA: 0x004797D0 File Offset: 0x004779D0
	[CanBeNull]
	public static GClass1923 smethod_2(IItemComponent component)
	{
		if (!component.Serialized)
		{
			return null;
		}
		if (component is IReadonlyItemComponent)
		{
			return null;
		}
		if (component is ArmorComponent)
		{
			return null;
		}
		if (component is ArmorHolderComponent)
		{
			return null;
		}
		if (component is EquipmentPenaltyComponent)
		{
			return null;
		}
		if (component is ProtrudableComponent)
		{
			return null;
		}
		if (component is NightVisionComponent)
		{
			return null;
		}
		if (component is ThermalVisionComponent)
		{
			return null;
		}
		FireModeComponent fireModeComponent = component as FireModeComponent;
		if (fireModeComponent != null)
		{
			return new GClass1937
			{
				FireMode = fireModeComponent.FireMode
			};
		}
		if (component is GridLayoutComponent)
		{
			return null;
		}
		if (component is SlotBlockerComponent)
		{
			return null;
		}
		if (component is HelmetComponent)
		{
			return null;
		}
		if (component is MuzzleComponent)
		{
			return null;
		}
		if (component is BarrelComponent)
		{
			return null;
		}
		if (component is CantPutIntoDuringRaidComponent)
		{
			return null;
		}
		if (component is CantRemoveFromSlotsDuringRaidComponent)
		{
			return null;
		}
		if (component is SilencerComponent)
		{
			return null;
		}
		KeyComponent keyComponent = component as KeyComponent;
		if (keyComponent != null)
		{
			return new GClass1940
			{
				NumberOfUsages = keyComponent.NumberOfUsages
			};
		}
		if (component is KeycardComponent)
		{
			return null;
		}
		if (component is HealthEffectsComponent)
		{
			return null;
		}
		if (component is KnifeComponent)
		{
			return null;
		}
		if (component is UnlootableComponent)
		{
			return null;
		}
		FoodDrinkComponent foodDrinkComponent = component as FoodDrinkComponent;
		if (foodDrinkComponent != null)
		{
			return new GClass1925
			{
				HpPercent = foodDrinkComponent.HpPercent
			};
		}
		LightComponent lightComponent = component as LightComponent;
		if (lightComponent != null)
		{
			return new GClass1928
			{
				IsActive = lightComponent.IsActive,
				SelectedMode = lightComponent.SelectedMode
			};
		}
		LockableComponent lockableComponent = component as LockableComponent;
		if (lockableComponent != null)
		{
			return new GClass1929
			{
				Locked = lockableComponent.Locked
			};
		}
		MapComponent mapComponent = component as MapComponent;
		if (mapComponent != null)
		{
			return new GClass1930
			{
				Markers = mapComponent.Markers
			};
		}
		MedKitComponent medKitComponent = component as MedKitComponent;
		if (medKitComponent != null)
		{
			return new GClass1931
			{
				HpResource = medKitComponent.HpResource
			};
		}
		SideEffectComponent sideEffectComponent = component as SideEffectComponent;
		if (sideEffectComponent != null)
		{
			return new GClass1926
			{
				Resource = sideEffectComponent.Value
			};
		}
		ResourceComponent resourceComponent = component as ResourceComponent;
		if (resourceComponent != null)
		{
			return new GClass1927
			{
				Resource = resourceComponent.Value
			};
		}
		if (component is StimulatorBuffsComponent)
		{
			return null;
		}
		RepairableComponent repairableComponent = component as RepairableComponent;
		if (repairableComponent != null)
		{
			return new GClass1932
			{
				Durability = repairableComponent.Durability,
				MaxDurability = repairableComponent.MaxDurability
			};
		}
		SightComponent sightComponent = component as SightComponent;
		if (sightComponent != null)
		{
			GClass1933 gclass = new GClass1933
			{
				SelectedSightScope = sightComponent.SelectedScope,
				ScopesSelectedModes = new int[sightComponent.ScopesSelectedModes.Length],
				ScopesSelectedCalibPoints = new int[sightComponent.ScopesCurrentCalibPointIndexes.Length],
				ScopeZoomValue = sightComponent.ScopeZoomValue
			};
			Array.Copy(sightComponent.ScopesSelectedModes, gclass.ScopesSelectedModes, sightComponent.ScopesSelectedModes.Length);
			Array.Copy(sightComponent.ScopesCurrentCalibPointIndexes, gclass.ScopesSelectedCalibPoints, sightComponent.ScopesCurrentCalibPointIndexes.Length);
			return gclass;
		}
		TogglableComponent togglableComponent = component as TogglableComponent;
		if (togglableComponent != null)
		{
			return new GClass1934
			{
				IsOn = togglableComponent.On
			};
		}
		FaceShieldComponent faceShieldComponent = component as FaceShieldComponent;
		if (faceShieldComponent != null)
		{
			return new GClass1935
			{
				Hits = faceShieldComponent.Hits,
				HitSeed = faceShieldComponent.HitSeed
			};
		}
		FoldableComponent foldableComponent = component as FoldableComponent;
		if (foldableComponent != null)
		{
			return new GClass1936
			{
				Folded = foldableComponent.Folded
			};
		}
		DogtagComponent dogtagComponent = component as DogtagComponent;
		if (dogtagComponent != null)
		{
			return new GClass1938
			{
				AccountId = dogtagComponent.AccountId,
				ProfileId = dogtagComponent.ProfileId,
				Nickname = dogtagComponent.Nickname,
				Side = dogtagComponent.Side,
				Level = dogtagComponent.Level,
				Time = dogtagComponent.Time.ToUnixTime(),
				Status = dogtagComponent.Status,
				KillerAccountId = dogtagComponent.KillerAccountId,
				KillerProfileId = dogtagComponent.KillerProfileId,
				KillerName = dogtagComponent.KillerName,
				WeaponName = dogtagComponent.WeaponName,
				CarriedByGroupMember = dogtagComponent.CarriedByGroupMember
			};
		}
		TagComponent tagComponent = component as TagComponent;
		if (tagComponent != null)
		{
			return new GClass1939
			{
				Name = tagComponent.Name,
				Color = tagComponent.Color
			};
		}
		if (component is AnimationVariantsComponent)
		{
			return null;
		}
		if (component is EyeGuardComponent)
		{
			return null;
		}
		RepairKitComponent repairKitComponent = component as RepairKitComponent;
		if (repairKitComponent != null)
		{
			return new GClass1941
			{
				Resource = repairKitComponent.Resource
			};
		}
		BuffComponent buffComponent = component as BuffComponent;
		if (buffComponent != null)
		{
			ERepairBuffType buffType = buffComponent.BuffType;
			EBuffRarity rarity = buffComponent.Rarity;
			return new GClass1942
			{
				BuffType = (GClass866<ERepairBuffType>.IsDefined(buffType) ? new ERepairBuffType?(buffType) : null),
				BuffRarity = (GClass866<EBuffRarity>.IsDefined(rarity) ? new EBuffRarity?(rarity) : null),
				Value = (float)buffComponent.Value,
				ThresholdDurability = (float)buffComponent.ThresholdDurability
			};
		}
		RecodableComponent recodableComponent = component as RecodableComponent;
		if (recodableComponent != null)
		{
			return new GClass1943
			{
				IsEncoded = recodableComponent.IsEncoded
			};
		}
		CultistAmuletComponent cultistAmuletComponent = component as CultistAmuletComponent;
		if (cultistAmuletComponent != null)
		{
			return new GClass1944
			{
				NumberOfUsages = cultistAmuletComponent.NumberOfUsages
			};
		}
		if (!(component is SecretExitRequirementComponent))
		{
			string str = "Unknown component type ";
			Type type = component.GetType();
			throw new ArgumentException(str + ((type != null) ? type.ToString() : null));
		}
		return null;
	}

	// Token: 0x0600809C RID: 32924 RVA: 0x00479CF4 File Offset: 0x00477EF4
	public static void DeserializeComponent(GClass1923 descriptor, Item item)
	{
		GClass1926 gclass = descriptor as GClass1926;
		if (gclass != null)
		{
			item.GetItemComponent<SideEffectComponent>().Value = gclass.Resource;
			return;
		}
		GClass1925 gclass2 = descriptor as GClass1925;
		if (gclass2 != null)
		{
			item.GetItemComponent<FoodDrinkComponent>().HpPercent = gclass2.HpPercent;
			return;
		}
		GClass1927 gclass3 = descriptor as GClass1927;
		if (gclass3 != null)
		{
			item.GetItemComponent<ResourceComponent>().Value = gclass3.Resource;
			return;
		}
		GClass1928 gclass4 = descriptor as GClass1928;
		if (gclass4 != null)
		{
			LightComponent itemComponent = item.GetItemComponent<LightComponent>();
			itemComponent.IsActive = gclass4.IsActive;
			itemComponent.SelectedMode = gclass4.SelectedMode;
			return;
		}
		GClass1929 gclass5 = descriptor as GClass1929;
		if (gclass5 != null)
		{
			item.GetItemComponent<LockableComponent>().Locked = gclass5.Locked;
			return;
		}
		GClass1937 gclass6 = descriptor as GClass1937;
		if (gclass6 != null)
		{
			item.GetItemComponent<FireModeComponent>().FireMode = gclass6.FireMode;
			return;
		}
		GClass1930 gclass7 = descriptor as GClass1930;
		if (gclass7 != null)
		{
			item.GetItemComponent<MapComponent>().Markers = gclass7.Markers;
			return;
		}
		GClass1931 gclass8 = descriptor as GClass1931;
		if (gclass8 != null)
		{
			item.GetItemComponent<MedKitComponent>().HpResource = gclass8.HpResource;
			return;
		}
		GClass1932 gclass9 = descriptor as GClass1932;
		if (gclass9 != null)
		{
			RepairableComponent itemComponent2 = item.GetItemComponent<RepairableComponent>();
			itemComponent2.Durability = gclass9.Durability;
			itemComponent2.MaxDurability = gclass9.MaxDurability;
			return;
		}
		GClass1933 gclass10 = descriptor as GClass1933;
		if (gclass10 != null)
		{
			SightComponent itemComponent3 = item.GetItemComponent<SightComponent>();
			int[] scopesSelectedModes = gclass10.ScopesSelectedModes;
			int[] scopesSelectedCalibPoints = gclass10.ScopesSelectedCalibPoints;
			itemComponent3.ScopesSelectedModes = new int[scopesSelectedModes.Length];
			itemComponent3.ScopesCurrentCalibPointIndexes = new int[scopesSelectedCalibPoints.Length];
			Array.Copy(scopesSelectedModes, itemComponent3.ScopesSelectedModes, scopesSelectedModes.Length);
			Array.Copy(scopesSelectedCalibPoints, itemComponent3.ScopesCurrentCalibPointIndexes, scopesSelectedCalibPoints.Length);
			itemComponent3.SelectedScope = gclass10.SelectedSightScope;
			itemComponent3.ScopeZoomValue = gclass10.ScopeZoomValue;
			return;
		}
		GClass1934 gclass11 = descriptor as GClass1934;
		if (gclass11 != null)
		{
			item.GetItemComponent<TogglableComponent>().On = gclass11.IsOn;
			return;
		}
		GClass1935 gclass12 = descriptor as GClass1935;
		if (gclass12 != null)
		{
			FaceShieldComponent itemComponent4 = item.GetItemComponent<FaceShieldComponent>();
			itemComponent4.Hits = gclass12.Hits;
			itemComponent4.HitSeed = gclass12.HitSeed;
			return;
		}
		GClass1936 gclass13 = descriptor as GClass1936;
		if (gclass13 != null)
		{
			item.GetItemComponent<FoldableComponent>().Folded = gclass13.Folded;
			return;
		}
		GClass1938 gclass14 = descriptor as GClass1938;
		if (gclass14 != null)
		{
			DogtagComponent itemComponent5 = item.GetItemComponent<DogtagComponent>();
			itemComponent5.AccountId = gclass14.AccountId;
			itemComponent5.ProfileId = gclass14.ProfileId;
			itemComponent5.Nickname = gclass14.Nickname;
			itemComponent5.Side = gclass14.Side;
			itemComponent5.Level = gclass14.Level;
			itemComponent5.Time = EFTDateTimeClass.UniversalDateTimeFromUnixTime(gclass14.Time);
			itemComponent5.Status = gclass14.Status;
			itemComponent5.KillerAccountId = gclass14.KillerAccountId;
			itemComponent5.KillerProfileId = gclass14.KillerProfileId;
			itemComponent5.KillerName = gclass14.KillerName;
			itemComponent5.WeaponName = gclass14.WeaponName;
			itemComponent5.CarriedByGroupMember = gclass14.CarriedByGroupMember;
			return;
		}
		GClass1939 gclass15 = descriptor as GClass1939;
		if (gclass15 != null)
		{
			TagComponent itemComponent6 = item.GetItemComponent<TagComponent>();
			itemComponent6.Name = gclass15.Name;
			itemComponent6.Color = gclass15.Color;
			return;
		}
		GClass1940 gclass16 = descriptor as GClass1940;
		if (gclass16 != null)
		{
			item.GetItemComponent<KeyComponent>().NumberOfUsages = gclass16.NumberOfUsages;
			return;
		}
		GClass1941 gclass17 = descriptor as GClass1941;
		if (gclass17 != null)
		{
			item.GetItemComponent<RepairKitComponent>().Resource = gclass17.Resource;
			return;
		}
		GClass1942 gclass18 = descriptor as GClass1942;
		if (gclass18 != null)
		{
			BuffComponent itemComponent7 = item.GetItemComponent<BuffComponent>();
			if (gclass18.BuffType != null)
			{
				itemComponent7.BuffType = gclass18.BuffType.Value;
			}
			if (gclass18.BuffRarity != null)
			{
				itemComponent7.Rarity = gclass18.BuffRarity.Value;
			}
			itemComponent7.Value = (double)gclass18.Value;
			itemComponent7.ThresholdDurability = (double)gclass18.ThresholdDurability;
			return;
		}
		GClass1943 gclass19 = descriptor as GClass1943;
		if (gclass19 != null)
		{
			item.GetItemComponent<RecodableComponent>().IsEncoded = gclass19.IsEncoded;
			return;
		}
		GClass1944 gclass20 = descriptor as GClass1944;
		if (gclass20 == null)
		{
			string str = "unknown component type ";
			Type type = descriptor.GetType();
			throw new ArgumentException(str + ((type != null) ? type.ToString() : null));
		}
		item.GetItemComponent<CultistAmuletComponent>().NumberOfUsages = gclass20.NumberOfUsages;
	}

	// Token: 0x0600809D RID: 32925 RVA: 0x0047A134 File Offset: 0x00478334
	public static GClass1947 SerializeLootData(IEnumerable<LootItemPositionClass> lootData, ISearchController searchController)
	{
		EFTItemSerializerClass.Class1201 @class = new EFTItemSerializerClass.Class1201();
		@class.searchController = searchController;
		return new GClass1947
		{
			Items = lootData.Select(new Func<LootItemPositionClass, GClass1945>(@class.method_0)).ToList<GClass1945>()
		};
	}

	// Token: 0x0600809E RID: 32926 RVA: 0x001CD8AA File Offset: 0x001CBAAA
	public static GClass1404 DeserializeLootData(GClass1947 lootDataDescriptor)
	{
		return new GClass1404(lootDataDescriptor.Items.Select(new Func<GClass1945, LootItemPositionClass>(EFTItemSerializerClass.smethod_4)).ToList<LootItemPositionClass>());
	}

	// Token: 0x0600809F RID: 32927 RVA: 0x0047A170 File Offset: 0x00478370
	public static GClass1945 smethod_3(LootItemPositionClass t, ISearchController searchController)
	{
		GClass1402 gclass = t as GClass1402;
		if (gclass == null)
		{
			return new GClass1945
			{
				Id = t.Id,
				Position = t.Position,
				Rotation = t.Rotation,
				Item = EFTItemSerializerClass.SerializeItem(t.Item, searchController),
				ValidProfiles = t.ValidProfiles,
				IsContainer = t.IsContainer,
				UseGravity = t.useGravity,
				RandomRotation = t.randomRotation,
				Shift = t.Shift,
				PlatformId = t.PlatformId
			};
		}
		GClass1946 gclass2 = new GClass1946();
		gclass2.Id = gclass.Id;
		gclass2.Position = gclass.Position;
		gclass2.Rotation = gclass.Rotation;
		gclass2.Item = EFTItemSerializerClass.SerializeItem(gclass.Item, searchController);
		gclass2.IsContainer = gclass.IsContainer;
		gclass2.ValidProfiles = gclass.ValidProfiles;
		gclass2.UseGravity = gclass.useGravity;
		gclass2.RandomRotation = gclass.randomRotation;
		gclass2.Customization = gclass.Customization.ToDictionary(new Func<KeyValuePair<EBodyModelPart, MongoID>, int>(EFTItemSerializerClass.Class1200.class1200_0.method_4), new Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID>(EFTItemSerializerClass.Class1200.class1200_0.method_5));
		gclass2.Side = gclass.Side;
		gclass2.PlayerProfileID = gclass.ProfileID;
		gclass2.Bones = ClassTransformSync.FromUnity(gclass.Bones);
		gclass2.PlatformId = gclass.PlatformId;
		gclass2.IsZombieCorpse = gclass.IsZombieCorpse;
		return gclass2;
	}

	// Token: 0x060080A0 RID: 32928 RVA: 0x0047A324 File Offset: 0x00478524
	public static LootItemPositionClass smethod_4(GClass1945 t)
	{
		GClass1946 gclass = t as GClass1946;
		if (gclass == null)
		{
			return new LootItemPositionClass
			{
				Id = t.Id,
				Position = t.Position,
				Rotation = t.Rotation,
				Item = t.Item.Deserialize(null),
				ValidProfiles = t.ValidProfiles,
				IsContainer = t.IsContainer,
				useGravity = t.UseGravity,
				randomRotation = t.RandomRotation,
				Shift = t.Shift,
				PlatformId = t.PlatformId
			};
		}
		GClass1402 gclass2 = new GClass1402();
		gclass2.Id = gclass.Id;
		gclass2.Position = gclass.Position;
		gclass2.Rotation = gclass.Rotation;
		gclass2.Item = gclass.Item.Deserialize(null);
		gclass2.IsContainer = gclass.IsContainer;
		gclass2.ValidProfiles = gclass.ValidProfiles;
		gclass2.useGravity = gclass.UseGravity;
		gclass2.randomRotation = gclass.RandomRotation;
		gclass2.Customization = new GClass2197(gclass.Customization.ToDictionary(new Func<KeyValuePair<int, MongoID>, EBodyModelPart>(EFTItemSerializerClass.Class1200.class1200_0.method_6), new Func<KeyValuePair<int, MongoID>, MongoID>(EFTItemSerializerClass.Class1200.class1200_0.method_7)));
		gclass2.Side = gclass.Side;
		gclass2.ProfileID = gclass.PlayerProfileID;
		gclass2.Bones = ClassTransformSync.ToUnity(gclass.Bones);
		gclass2.PlatformId = gclass.PlatformId;
		gclass2.IsZombieCorpse = gclass.IsZombieCorpse;
		return gclass2;
	}

	// Token: 0x0200297C RID: 10620
	[CompilerGenerated]
	[Serializable]
	public class Class1200
	{
		// Token: 0x060122FB RID: 74491 RVA: 0x0023DD9F File Offset: 0x0023BF9F
		public MongoID method_0(string id)
		{
			return new MongoID(id);
		}

		// Token: 0x060122FC RID: 74492 RVA: 0x0023DDA7 File Offset: 0x0023BFA7
		public MongoID method_1(string id)
		{
			return new MongoID(id);
		}

		// Token: 0x060122FD RID: 74493 RVA: 0x0023DDAF File Offset: 0x0023BFAF
		public MongoID method_2(KeyValuePair<string, byte> pair)
		{
			return new MongoID(pair.Key);
		}

		// Token: 0x060122FE RID: 74494 RVA: 0x0023DDBD File Offset: 0x0023BFBD
		public byte method_3(KeyValuePair<string, byte> pair)
		{
			return pair.Value;
		}

		// Token: 0x060122FF RID: 74495 RVA: 0x0023DDC6 File Offset: 0x0023BFC6
		public int method_4(KeyValuePair<EBodyModelPart, MongoID> x)
		{
			return (int)x.Key;
		}

		// Token: 0x06012300 RID: 74496 RVA: 0x0023DDCF File Offset: 0x0023BFCF
		public MongoID method_5(KeyValuePair<EBodyModelPart, MongoID> x)
		{
			return x.Value;
		}

		// Token: 0x06012301 RID: 74497 RVA: 0x0023DDD8 File Offset: 0x0023BFD8
		public EBodyModelPart method_6(KeyValuePair<int, MongoID> x)
		{
			return (EBodyModelPart)x.Key;
		}

		// Token: 0x06012302 RID: 74498 RVA: 0x0023DDE1 File Offset: 0x0023BFE1
		public MongoID method_7(KeyValuePair<int, MongoID> x)
		{
			return x.Value;
		}

		// Token: 0x0400ED52 RID: 60754
		public static readonly EFTItemSerializerClass.Class1200 class1200_0 = new EFTItemSerializerClass.Class1200();

		// Token: 0x0400ED53 RID: 60755
		public static Func<string, MongoID> func_0;

		// Token: 0x0400ED54 RID: 60756
		public static Func<string, MongoID> func_1;

		// Token: 0x0400ED55 RID: 60757
		public static Func<KeyValuePair<string, byte>, MongoID> func_2;

		// Token: 0x0400ED56 RID: 60758
		public static Func<KeyValuePair<string, byte>, byte> func_3;

		// Token: 0x0400ED57 RID: 60759
		public static Func<KeyValuePair<EBodyModelPart, MongoID>, int> func_4;

		// Token: 0x0400ED58 RID: 60760
		public static Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID> func_5;

		// Token: 0x0400ED59 RID: 60761
		public static Func<KeyValuePair<int, MongoID>, EBodyModelPart> func_6;

		// Token: 0x0400ED5A RID: 60762
		public static Func<KeyValuePair<int, MongoID>, MongoID> func_7;
	}

	// Token: 0x0200297D RID: 10621
	[CompilerGenerated]
	public class Class1201
	{
		// Token: 0x06012304 RID: 74500 RVA: 0x0023DDF2 File Offset: 0x0023BFF2
		public GClass1945 method_0(LootItemPositionClass item)
		{
			return EFTItemSerializerClass.smethod_3(item, this.searchController);
		}

		// Token: 0x0400ED5B RID: 60763
		public ISearchController searchController;
	}
}
