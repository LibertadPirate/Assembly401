using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002016 RID: 8214
	public class ItemViewFactory : MonoBehaviour
	{
		// Token: 0x0600FEDC RID: 65244 RVA: 0x00224892 File Offset: 0x00222A92
		public static T CreateFromPool<T>(string prefabName) where T : UnityEngine.Object
		{
			return MonoBehaviourSingleton<UiPools>.Instance.GetGameObject<T>("Prefabs/UGUI/Layouts/" + prefabName);
		}

		// Token: 0x0600FEDD RID: 65245 RVA: 0x002248A9 File Offset: 0x00222AA9
		public static T CreateFromPrefab<T>(string prefabName) where T : UnityEngine.Object
		{
			return UnityEngine.Object.Instantiate<T>(CacheResourcesPopAbstractClass.Pop<T>("Prefabs/UGUI/Layouts/" + prefabName));
		}

		// Token: 0x0600FEDE RID: 65246 RVA: 0x002248C0 File Offset: 0x00222AC0
		public static XYCellSizeStruct GetCellPixelSize(XYCellSizeStruct size)
		{
			return new XYCellSizeStruct(size.X * 63 + 1, size.Y * 63 + 1);
		}

		// Token: 0x0600FEDF RID: 65247 RVA: 0x00608E88 File Offset: 0x00607088
		public static GClass929 LoadItemIcon(Item item, int scaleFactor = 1, bool forcedGeneration = false)
		{
			ResourceKey prefab = item.Prefab;
			if (!(prefab == null) && !string.IsNullOrEmpty(prefab.path))
			{
				GClass926 instance = Singleton<GClass926>.Instance;
				XYCellSizeStruct xycellSizeStruct = scaleFactor * ItemViewFactory.GetCellPixelSize(item.CalculateCellSize());
				return instance.GetItemIcon(item, xycellSizeStruct, forcedGeneration);
			}
			Sprite sprite = CacheResourcesPopAbstractClass.Pop<Sprite>("What");
			return new GClass929(GClass928.Default)
			{
				Sprite = sprite
			};
		}

		// Token: 0x0600FEE0 RID: 65248 RVA: 0x00608EF0 File Offset: 0x006070F0
		public static Task<Sprite> GetItemSpriteAsync(Item item, int scaleFactor = 1)
		{
			ItemViewFactory.Struct1225 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Sprite>.Create();
			@struct.item = item;
			@struct.scaleFactor = scaleFactor;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemViewFactory.Struct1225>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FEE1 RID: 65249 RVA: 0x002248DD File Offset: 0x00222ADD
		[CanBeNull]
		public static Sprite LoadModIconSprite(Item item)
		{
			return ItemViewFactory.LoadModIconSprite(item.GetType());
		}

		// Token: 0x0600FEE2 RID: 65250 RVA: 0x00608F3C File Offset: 0x0060713C
		[CanBeNull]
		public static Sprite LoadModIconSprite(Type type)
		{
			string modIconName = ItemViewFactory.GetModIconName(type);
			if (string.IsNullOrEmpty(modIconName))
			{
				return null;
			}
			return CacheResourcesPopAbstractClass.Pop<Sprite>("Mod Tactical Types/icon_mod_" + modIconName);
		}

		// Token: 0x0600FEE3 RID: 65251 RVA: 0x002248EA File Offset: 0x00222AEA
		public static string GetModIconName(Item item)
		{
			return ItemViewFactory.GetModIconName(item.GetType());
		}

		// Token: 0x0600FEE4 RID: 65252 RVA: 0x00608F6C File Offset: 0x0060716C
		public static string GetModIconName(Type type)
		{
			EModSubclass modSubclass = ItemViewFactory.GetModSubclass(type);
			if (modSubclass <= EModSubclass.Magazine)
			{
				if (modSubclass <= EModSubclass.MuzzleMod)
				{
					if (modSubclass <= EModSubclass.LightLaser)
					{
						switch (modSubclass)
						{
						case EModSubclass.Bipod:
							return "bipod";
						case EModSubclass.IronSight:
							return "ironsight";
						case EModSubclass.Bipod | EModSubclass.IronSight:
							break;
						case EModSubclass.Launcher:
							return "launcher";
						default:
							if (modSubclass == EModSubclass.LightLaser)
							{
								return "lightlaser";
							}
							break;
						}
					}
					else
					{
						if (modSubclass == EModSubclass.Mount)
						{
							return "mount";
						}
						if (modSubclass == EModSubclass.MuzzleMod)
						{
							return "muzzle";
						}
					}
				}
				else if (modSubclass <= EModSubclass.SightMod)
				{
					if (modSubclass == EModSubclass.Railcovers)
					{
						return "railcovers";
					}
					if (modSubclass == EModSubclass.SightMod)
					{
						return "sight";
					}
				}
				else
				{
					if (modSubclass == EModSubclass.TacticalCombo)
					{
						return "tactical";
					}
					if (modSubclass == EModSubclass.Magazine)
					{
						return "magazine";
					}
				}
			}
			else if (modSubclass <= EModSubclass.PistolGrip)
			{
				if (modSubclass <= EModSubclass.Handguard)
				{
					if (modSubclass == EModSubclass.Gasblock)
					{
						return "gasblock";
					}
					if (modSubclass == EModSubclass.Handguard)
					{
						return "handguard";
					}
				}
				else
				{
					if (modSubclass == EModSubclass.Receiver)
					{
						return "reciever";
					}
					if (modSubclass == EModSubclass.PistolGrip)
					{
						return "pistol_grip";
					}
				}
			}
			else if (modSubclass <= EModSubclass.Charge)
			{
				if (modSubclass == EModSubclass.Auxiliary)
				{
					return "aux";
				}
				if (modSubclass == EModSubclass.Charge)
				{
					return "charge";
				}
			}
			else
			{
				if (modSubclass == EModSubclass.Stock)
				{
					return "stock";
				}
				if (modSubclass == EModSubclass.Barrel)
				{
					return "barrel";
				}
				if (modSubclass == EModSubclass.ArmorPlate)
				{
					return "armor_plate";
				}
			}
			return "";
		}

		// Token: 0x0600FEE5 RID: 65253 RVA: 0x006090D0 File Offset: 0x006072D0
		public static EModSubclass GetModSubclass(Type modType)
		{
			if (typeof(BipodItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Bipod;
			}
			if (typeof(IronSightItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.IronSight;
			}
			if (typeof(LauncherItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Launcher;
			}
			if (typeof(LightLaserItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.LightLaser;
			}
			if (typeof(MountItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Mount;
			}
			if (typeof(MuzzleItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.MuzzleMod;
			}
			if (typeof(RailCoversItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Railcovers;
			}
			if (typeof(SightsItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.SightMod;
			}
			if (typeof(TacticalComboItemClass).IsAssignableFrom(modType) || typeof(ForegripItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.TacticalCombo;
			}
			if (typeof(MagazineItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Magazine;
			}
			if (typeof(GasblockItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Gasblock;
			}
			if (typeof(HandguardItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Handguard;
			}
			if (typeof(ReceiverItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Receiver;
			}
			if (typeof(PistolGripItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.PistolGrip;
			}
			if (typeof(FlashlightItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.LightLaser;
			}
			if (typeof(AuxiliaryModItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Auxiliary;
			}
			if (typeof(ChargeItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Charge;
			}
			if (typeof(StockItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Stock;
			}
			if (typeof(BarrelItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.Barrel;
			}
			if (typeof(ArmorPlateItemClass).IsAssignableFrom(modType))
			{
				return EModSubclass.ArmorPlate;
			}
			return EModSubclass.None;
		}

		// Token: 0x0600FEE6 RID: 65254 RVA: 0x002248F7 File Offset: 0x00222AF7
		[CanBeNull]
		public static Sprite LoadModClassIconSprite(Item item)
		{
			return ItemViewFactory.LoadModClassIconSprite(item.GetType());
		}

		// Token: 0x0600FEE7 RID: 65255 RVA: 0x006092BC File Offset: 0x006074BC
		[CanBeNull]
		public static Sprite LoadModClassIconSprite(Type type)
		{
			string modClassIconName = ItemViewFactory.GetModClassIconName(type);
			if (string.IsNullOrEmpty(modClassIconName))
			{
				return null;
			}
			return CacheResourcesPopAbstractClass.Pop<Sprite>("Mod Types/icon_type_mod_" + modClassIconName);
		}

		// Token: 0x0600FEE8 RID: 65256 RVA: 0x00224904 File Offset: 0x00222B04
		public static string GetModClassIconName(Item item)
		{
			return ItemViewFactory.GetModClassIconName(item.GetType());
		}

		// Token: 0x0600FEE9 RID: 65257 RVA: 0x006092EC File Offset: 0x006074EC
		public static string GetModClassIconName(Type type)
		{
			EModClass modClass = ItemViewFactory.GetModClass(type);
			switch (modClass)
			{
			case EModClass.Functional:
				return "generic";
			case EModClass.Master:
				return "vital";
			case EModClass.Functional | EModClass.Master:
				break;
			case EModClass.Gear:
				return "gear";
			default:
				if (modClass == EModClass.Auxiliary)
				{
					return "gear";
				}
				if (modClass == EModClass.ArmorPlate)
				{
					return "armor_plate";
				}
				break;
			}
			return "";
		}

		// Token: 0x0600FEEA RID: 65258 RVA: 0x00609348 File Offset: 0x00607548
		public static EModClass GetModClass(Type modType)
		{
			if (typeof(FunctionalModItemClass).IsAssignableFrom(modType))
			{
				return EModClass.Functional;
			}
			if (typeof(GearModItemClass).IsAssignableFrom(modType))
			{
				return EModClass.Gear;
			}
			if (typeof(MasterModItemClass).IsAssignableFrom(modType))
			{
				return EModClass.Master;
			}
			if (typeof(AuxiliaryModItemClass).IsAssignableFrom(modType))
			{
				return EModClass.Auxiliary;
			}
			if (typeof(ArmorPlateItemClass).IsAssignableFrom(modType))
			{
				return EModClass.ArmorPlate;
			}
			return EModClass.None;
		}

		// Token: 0x0600FEEB RID: 65259 RVA: 0x006093BC File Offset: 0x006075BC
		public static EModClass GetSlotModClass(EWeaponModType modType)
		{
			if (modType <= EWeaponModType.mod_handguard)
			{
				if (modType <= EWeaponModType.mod_stock)
				{
					if (modType == EWeaponModType.mod_mount || modType == EWeaponModType.mod_stock)
					{
						return EModClass.Gear;
					}
				}
				else if (modType == EWeaponModType.mod_magazine || modType == EWeaponModType.mod_barrel || modType == EWeaponModType.mod_handguard)
				{
					return EModClass.Gear;
				}
			}
			else if (modType <= EWeaponModType.mod_charge)
			{
				if (modType == EWeaponModType.mod_reciever || modType == EWeaponModType.mod_charge)
				{
					return EModClass.Gear;
				}
			}
			else
			{
				if (modType == EWeaponModType.mod_pistol_grip || modType == EWeaponModType.mod_launcher)
				{
					return EModClass.Gear;
				}
				if (modType == EWeaponModType.mod_mag_shaft)
				{
					return EModClass.Gear;
				}
			}
			return EModClass.Functional;
		}

		// Token: 0x0600FEEC RID: 65260 RVA: 0x00609424 File Offset: 0x00607624
		public static string GetModSlotName(EWeaponModType modType)
		{
			if (modType <= EWeaponModType.mod_foregrip)
			{
				if (modType <= EWeaponModType.mod_magazine)
				{
					if (modType == EWeaponModType.mod_stock)
					{
						return "Stock";
					}
					if (modType == EWeaponModType.mod_magazine)
					{
						return "Magazine";
					}
				}
				else
				{
					if (modType == EWeaponModType.mod_barrel)
					{
						return "Barrel";
					}
					if (modType == EWeaponModType.mod_foregrip)
					{
						return "Foregrip";
					}
				}
			}
			else if (modType <= EWeaponModType.mod_charge)
			{
				if (modType == EWeaponModType.mod_reciever)
				{
					return "Receiver";
				}
				if (modType == EWeaponModType.mod_charge)
				{
					return "Charge";
				}
			}
			else
			{
				if (modType == EWeaponModType.mod_pistol_grip)
				{
					return "PGrip";
				}
				if (modType == EWeaponModType.mod_mag_shaft)
				{
					return "Shaft";
				}
			}
			return modType.ToString();
		}

		// Token: 0x0600FEED RID: 65261 RVA: 0x00224911 File Offset: 0x00222B11
		public static bool IsSecureContainer(Item item)
		{
			return item is MobContainerItemClass && ((MobContainerItemClass)item).isSecured;
		}

		// Token: 0x0600FEEE RID: 65262 RVA: 0x00224928 File Offset: 0x00222B28
		public static string GetSpecialIcon(Item item)
		{
			if (item is MobContainerItemClass)
			{
				return "container";
			}
			if (item is SpecItemItemClass)
			{
				return "special_item";
			}
			if (item is RepairKitsItemClass)
			{
				return "special_item";
			}
			return "";
		}

		// Token: 0x0600FEEF RID: 65263 RVA: 0x00224959 File Offset: 0x00222B59
		[CanBeNull]
		public static Sprite LoadItemTypeSprite(Type type)
		{
			Sprite itemTypeIcon = EFTHardSettings.Instance.StaticIcons.GetItemTypeIcon(ItemViewFactory.GetItemType(type));
			if (itemTypeIcon == null)
			{
				Debug.LogWarning("No icon for type: " + ((type != null) ? type.ToString() : null));
			}
			return itemTypeIcon;
		}

		// Token: 0x0600FEF0 RID: 65264 RVA: 0x006094C0 File Offset: 0x006076C0
		public static EItemType GetItemType(Type itemType)
		{
			if (typeof(AmmoItemClass).IsAssignableFrom(itemType) || typeof(AmmoBox).IsAssignableFrom(itemType))
			{
				return EItemType.Ammo;
			}
			if (typeof(BarterItemItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Barter;
			}
			if (typeof(MobContainerItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Container;
			}
			if (typeof(FoodDrinkItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Food;
			}
			if (typeof(BackpackItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Backpack;
			}
			if (typeof(VisorsItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Goggles;
			}
			if (typeof(PocketsItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Rig;
			}
			if (typeof(VestItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Equipment;
			}
			if (typeof(ArmoredEquipmentItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Armor;
			}
			if (typeof(EquipmentItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Equipment;
			}
			if (typeof(ThrowWeapItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Grenade;
			}
			if (typeof(InfoItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Info;
			}
			if (typeof(MapItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Info;
			}
			if (typeof(KeyItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Keys;
			}
			if (typeof(KnifeItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Knife;
			}
			if (typeof(MagazineItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Magazine;
			}
			if (typeof(MedsItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Meds;
			}
			if (typeof(Mod).IsAssignableFrom(itemType))
			{
				return EItemType.Mod;
			}
			if (typeof(SpecItemItemClass).IsAssignableFrom(itemType))
			{
				return EItemType.Special;
			}
			if (typeof(Weapon).IsAssignableFrom(itemType))
			{
				return EItemType.Weapon;
			}
			return EItemType.None;
		}

		// Token: 0x0400C3B0 RID: 50096
		public static readonly Quaternion VerticalRotation = Quaternion.Euler(0f, 0f, 270f);

		// Token: 0x0400C3B1 RID: 50097
		public static readonly Quaternion HorizontalRotation = Quaternion.identity;

		// Token: 0x0400C3B2 RID: 50098
		public const int CellSize = 62;

		// Token: 0x0400C3B3 RID: 50099
		public const int BorderSize = 1;

		// Token: 0x0400C3B4 RID: 50100
		public const string PrefabLayoutsPath = "Prefabs/UGUI/Layouts/";
	}
}
