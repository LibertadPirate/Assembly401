using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019AC RID: 6572
public abstract class TemplateIdToObjectMappingsClass
{
	// Token: 0x17002162 RID: 8546
	// (get) Token: 0x0600CA22 RID: 51746 RVA: 0x00556174 File Offset: 0x00554374
	public static Dictionary<Type, string> BackwardTypeTable
	{
		get
		{
			if (TemplateIdToObjectMappingsClass.Dictionary_0 == null)
			{
				TemplateIdToObjectMappingsClass.Dictionary_0 = TemplateIdToObjectMappingsClass.TypeTable.ToDictionary(new Func<KeyValuePair<string, Type>, Type>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_0), new Func<KeyValuePair<string, Type>, string>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_1));
			}
			return TemplateIdToObjectMappingsClass.Dictionary_0;
		}
	}

	// Token: 0x04009E24 RID: 40484
	public static readonly Dictionary<string, Type> TypeTable = new Dictionary<string, Type>
	{
		{
			"54009119af1c881c07000029",
			typeof(Item)
		},
		{
			"5448eb774bdc2d0a728b4567",
			typeof(BarterItemItemClass)
		},
		{
			"5d650c3e815116009f6201d2",
			typeof(FuelItemClass)
		},
		{
			"57864ee62459775490116fc1",
			typeof(BatteryItemClass)
		},
		{
			"57864ada245977548638de91",
			typeof(BuildingMaterialItemClass)
		},
		{
			"57864a66245977548f04a81f",
			typeof(ElectronicsItemClass)
		},
		{
			"57864c322459775490116fbf",
			typeof(HouseholdGoodsItemClass)
		},
		{
			"57864a3d24597754843f8721",
			typeof(JewelryItemClass)
		},
		{
			"6759673c76e93d8eb20b2080",
			typeof(FlyerItemClass)
		},
		{
			"57864e4c24597754843f8723",
			typeof(LubricantItemClass)
		},
		{
			"57864c8c245977548867e7f1",
			typeof(MedicalSuppliesItemClass)
		},
		{
			"57864bb7245977548b3b66c2",
			typeof(ToolItemClass)
		},
		{
			"590c745b86f7743cc433c5f2",
			typeof(OtherItemClass)
		},
		{
			"566162e44bdc2d3f298b4573",
			typeof(CompoundItem)
		},
		{
			"55d720f24bdc2d88028b456d",
			typeof(InventoryEquipment)
		},
		{
			"5448bf274bdc2dfc2f8b456a",
			typeof(MobContainerItemClass)
		},
		{
			"5448fe124bdc2da5018b4567",
			typeof(Mod)
		},
		{
			"550aa4154bdc2dd8348b456b",
			typeof(FunctionalModItemClass)
		},
		{
			"55818afb4bdc2dde698b456d",
			typeof(BipodItemClass)
		},
		{
			"55818b084bdc2d5b648b4571",
			typeof(FlashlightItemClass)
		},
		{
			"55818af64bdc2d5b648b4570",
			typeof(ForegripItemClass)
		},
		{
			"56ea9461d2720b67698b456f",
			typeof(GasblockItemClass)
		},
		{
			"55818b0e4bdc2dde698b456e",
			typeof(LightLaserItemClass)
		},
		{
			"5448fe394bdc2d0d028b456c",
			typeof(MuzzleItemClass)
		},
		{
			"550aa4af4bdc2dd4348b456e",
			typeof(CompensatorItemClass)
		},
		{
			"550aa4bf4bdc2dd6348b456b",
			typeof(FlashHiderItemClass)
		},
		{
			"550aa4dd4bdc2dc9348b4569",
			typeof(MuzzleComboItemClass)
		},
		{
			"550ad14d4bdc2dd5348b456c",
			typeof(PmsItemClass)
		},
		{
			"550aa4cd4bdc2dd8348b456c",
			typeof(SilencerItemClass)
		},
		{
			"55818b1d4bdc2d5b648b4572",
			typeof(RailCoversItemClass)
		},
		{
			"5448fe7a4bdc2d6f028b456b",
			typeof(SightsItemClass)
		},
		{
			"55818add4bdc2d5b648b456f",
			typeof(AssaultScopeItemClass)
		},
		{
			"55818ad54bdc2ddc698b4569",
			typeof(CollimatorItemClass)
		},
		{
			"55818acf4bdc2dde698b456b",
			typeof(CompactCollimatorItemClass)
		},
		{
			"55818ac54bdc2d5b648b456e",
			typeof(IronSightItemClass)
		},
		{
			"55818ae44bdc2dde698b456c",
			typeof(OpticScopeItemClass)
		},
		{
			"55818aeb4bdc2ddc698b456a",
			typeof(SpecialScopeItemClass)
		},
		{
			"55818b164bdc2ddc698b456c",
			typeof(TacticalComboItemClass)
		},
		{
			"5a74651486f7744e73386dd1",
			typeof(AuxiliaryModItemClass)
		},
		{
			"55802f3e4bdc2de7118b4584",
			typeof(GearModItemClass)
		},
		{
			"55818a6f4bdc2db9688b456b",
			typeof(ChargeItemClass)
		},
		{
			"55818b014bdc2ddc698b456b",
			typeof(LauncherItemClass)
		},
		{
			"5448bc234bdc2d3c308b4569",
			typeof(MagazineItemClass)
		},
		{
			"610720f290b75a49ff2e5e25",
			typeof(CylinderMagazineItemClass)
		},
		{
			"627a137bf21bc425b06ab944",
			typeof(SpringDrivenCylinderItemClass)
		},
		{
			"55818b224bdc2dde698b456f",
			typeof(MountItemClass)
		},
		{
			"55818a604bdc2db5418b457e",
			typeof(ShaftItemClass)
		},
		{
			"55818a594bdc2db9688b456a",
			typeof(StockItemClass)
		},
		{
			"55802f4a4bdc2ddb688b4569",
			typeof(MasterModItemClass)
		},
		{
			"555ef6e44bdc2de9068b457e",
			typeof(BarrelItemClass)
		},
		{
			"55818a104bdc2db9688b4569",
			typeof(HandguardItemClass)
		},
		{
			"55818a684bdc2ddd698b456d",
			typeof(PistolGripItemClass)
		},
		{
			"55818a304bdc2db5418b457d",
			typeof(ReceiverItemClass)
		},
		{
			"566168634bdc2d144c8b456c",
			typeof(SearchableItemItemClass)
		},
		{
			"5795f317245977243854e041",
			typeof(SimpleContainerItemClass)
		},
		{
			"5448e53e4bdc2d60728b4567",
			typeof(BackpackItemClass)
		},
		{
			"5671435f4bdc2d96058b4569",
			typeof(LockableContainerItemClass)
		},
		{
			"566965d44bdc2d814c8b4571",
			typeof(LootContainerItemClass)
		},
		{
			"557596e64bdc2dc2118b4571",
			typeof(PocketsItemClass)
		},
		{
			"5448e5284bdc2dcb718b4567",
			typeof(VestItemClass)
		},
		{
			"566abbb64bdc2d144c8b457d",
			typeof(StashItemClass)
		},
		{
			"6050cac987d3f925bf016837",
			typeof(SortingTableItemClass)
		},
		{
			"567583764bdc2d98058b456e",
			typeof(StationaryContainerItemClass)
		},
		{
			"5422acb9af1c889c16000029",
			typeof(Weapon)
		},
		{
			"5447b5fc4bdc2d87278b4567",
			typeof(AssaultCarbineItemClass)
		},
		{
			"5447b5f14bdc2d61278b4567",
			typeof(AssaultRifleItemClass)
		},
		{
			"5447bedf4bdc2d87278b4568",
			typeof(GrenadeLauncherItemClass)
		},
		{
			"67446d4f04141c10630604e7",
			typeof(RocketLauncherItemClass)
		},
		{
			"5447bed64bdc2d97278b4568",
			typeof(MachineGunItemClass)
		},
		{
			"5447b6194bdc2d67278b4567",
			typeof(MarksmanRifleItemClass)
		},
		{
			"5447b5cf4bdc2d65278b4567",
			typeof(PistolItemClass)
		},
		{
			"5447b6094bdc2dc3278b4567",
			typeof(ShotgunItemClass)
		},
		{
			"617f1ef5e8b54b0998387733",
			typeof(RevolverItemClass)
		},
		{
			"5447b5e04bdc2d62278b4567",
			typeof(SmgItemClass)
		},
		{
			"5447b6254bdc2dc3278b4568",
			typeof(SniperRifleItemClass)
		},
		{
			"5447bee84bdc2dc3278b4569",
			typeof(SpecialWeaponItemClass)
		},
		{
			"543be5f84bdc2dd4348b456a",
			typeof(EquipmentItemClass)
		},
		{
			"5645bcb74bdc2ded0b8b4578",
			typeof(HeadphonesItemClass)
		},
		{
			"5448e5724bdc2ddf718b4568",
			typeof(VisorsItemClass)
		},
		{
			"5a2c3a9486f774688b05e574",
			typeof(NightVisionItemClass)
		},
		{
			"5d21f59b6dbe99052b54ef83",
			typeof(ThermalVisionItemClass)
		},
		{
			"57bef4c42459772e8d35a53b",
			typeof(ArmoredEquipmentItemClass)
		},
		{
			"5448e54d4bdc2dcc718b4568",
			typeof(ArmorItemClass)
		},
		{
			"5a341c4086f77401f2541505",
			typeof(HeadwearItemClass)
		},
		{
			"5a341c4686f77469e155819e",
			typeof(FaceCoverItemClass)
		},
		{
			"543be6674bdc2df1348b4569",
			typeof(FoodDrinkItemClass)
		},
		{
			"5448e8d64bdc2dce718b4568",
			typeof(DrinkItemClass)
		},
		{
			"5448e8d04bdc2ddf718b4569",
			typeof(FoodItemClass)
		},
		{
			"5448ecbe4bdc2d60728b4568",
			typeof(InfoItemClass)
		},
		{
			"684070bd2f743ae53b0b80ec",
			typeof(GClass3341)
		},
		{
			"543be5e94bdc2df1348b4568",
			typeof(KeyItemClass)
		},
		{
			"5c99f98d86f7745c314214b3",
			typeof(KeyMechanicalItemClass)
		},
		{
			"5c164d2286f774194c5e69fa",
			typeof(KeycardItemClass)
		},
		{
			"5447e1d04bdc2dff2f8b4567",
			typeof(KnifeItemClass)
		},
		{
			"61605ddea09d851a0a0c1bbc",
			typeof(PortableRangeFinderItemClass)
		},
		{
			"567849dd4bdc2d150f8b456e",
			typeof(MapItemClass)
		},
		{
			"543be5664bdc2dd4348b4569",
			typeof(MedsItemClass)
		},
		{
			"644120aa86ffbe10ee032b6f",
			typeof(ArmorPlateItemClass)
		},
		{
			"65649eb40bf0ed77b8044453",
			typeof(BuiltInInsertsItemClass)
		},
		{
			"5448f3a14bdc2d27728b4569",
			typeof(DrugsItemClass)
		},
		{
			"5448f39d4bdc2d0a728b4568",
			typeof(MedKitItemClass)
		},
		{
			"5448f3ac4bdc2dce718b4569",
			typeof(MedicalItemClass)
		},
		{
			"5448f3a64bdc2d60728b456a",
			typeof(StimulatorItemClass)
		},
		{
			"5447e0e74bdc2d3c308b4567",
			typeof(SpecItemItemClass)
		},
		{
			"5661632d4bdc2d903d8b456b",
			typeof(StackableItemItemClass)
		},
		{
			"543be5cb4bdc2deb348b4568",
			typeof(AmmoBox)
		},
		{
			"5485a8684bdc2da71d8b4567",
			typeof(AmmoItemClass)
		},
		{
			"677ae5df4be46b83620bf055",
			typeof(RocketItemClass)
		},
		{
			"543be5dd4bdc2deb348b4569",
			typeof(MoneyItemClass)
		},
		{
			"543be6564bdc2df4348b4568",
			typeof(ThrowWeapItemClass)
		},
		{
			"599614cb86f7744aaf479dc5",
			typeof(GClass3335)
		},
		{
			"5b3f15d486f77432d0509248",
			typeof(ArmBandItemClass)
		},
		{
			"5f4fbaaca5573a5ac31db429",
			typeof(CompassItemClass)
		},
		{
			"62e9103049c018f425059f38",
			typeof(RadioTransmitterItemClass)
		},
		{
			"616eb7aea207f41933308f46",
			typeof(RepairKitsItemClass)
		},
		{
			"62f109593b54472778797866",
			typeof(RandomLootContainerItemClass)
		},
		{
			"63da6da4784a55176c018dba",
			typeof(HideoutAreaContainerItemClass)
		},
		{
			"64b69b0c8f3be32ed22682f8",
			typeof(CultistAmuletItemClass)
		},
		{
			"65ddcc7aef36f6413d0829b9",
			typeof(MarkOfUnknownItemClass)
		},
		{
			"6672e40ebb23210ae87d39eb",
			typeof(PlantingKitsItemClass)
		},
		{
			"66abb0743f4d8b145b1612c1",
			typeof(MultitoolsItemClass)
		}
	};

	// Token: 0x04009E25 RID: 40485
	public static readonly Dictionary<string, Type> CustomizationTypeTable = new Dictionary<string, Type>
	{
		{
			"5cbdb4a2e2b501000d352ae2",
			typeof(GClass3673)
		},
		{
			"5cd943c31388ce000a659df5",
			typeof(GClass3677)
		},
		{
			"5cc0868e14c02e000c6bea68",
			typeof(GClass3677)
		},
		{
			"5cc0869814c02e000a4cad94",
			typeof(GClass3677)
		},
		{
			"5cc086a314c02e000c6bea69",
			typeof(GClass3677)
		},
		{
			"5cc085e214c02e000c6bea67",
			typeof(GClass3678)
		},
		{
			"5cd943b21388ce03a44dc2a2",
			typeof(GClass3682)
		},
		{
			"5cd944d01388ce000a659df9",
			typeof(GClass3684)
		},
		{
			"5cd944ca1388ce03a44dc2a4",
			typeof(GClass3683)
		},
		{
			"6746fafabafff8500804880e",
			typeof(GClass3674)
		},
		{
			"5fc100cf95572123ae738483",
			typeof(GClass3681)
		},
		{
			"6751848eba5968fd800a01d6",
			typeof(GClass3675)
		},
		{
			"67584ea0ff58ff0e7909e435",
			typeof(GClass3676)
		},
		{
			"67373f170eca6e03ab0d5391",
			typeof(GClass3679)
		},
		{
			"67373f520eca6e03ab0d5397",
			typeof(GClass3679)
		},
		{
			"67373f286cadad262309e862",
			typeof(GClass3679)
		},
		{
			"67373f4b5a5ee73f2a081bb3",
			typeof(GClass3679)
		},
		{
			"67373f330eca6e03ab0d5394",
			typeof(GClass3679)
		},
		{
			"67373f1e5a5ee73f2a081baf",
			typeof(GClass3679)
		},
		{
			"67373ef90eca6e03ab0d538c",
			typeof(GClass3679)
		},
		{
			"673b3f595bf6b605c90fcdc2",
			typeof(GClass3679)
		},
		{
			"675ff48ce8d2356707079617",
			typeof(GClass3680)
		}
	};

	// Token: 0x04009E26 RID: 40486
	public static readonly Dictionary<string, Type> TemplateTypeTable = new Dictionary<string, Type>
	{
		{
			"54009119af1c881c07000029",
			typeof(ItemTemplate)
		},
		{
			"5448eb774bdc2d0a728b4567",
			typeof(BarterItemTemplateClass)
		},
		{
			"5d650c3e815116009f6201d2",
			typeof(FuelTemplateClass)
		},
		{
			"57864ee62459775490116fc1",
			typeof(BatteryTemplateClass)
		},
		{
			"57864ada245977548638de91",
			typeof(BuildingMaterialTemplateClass)
		},
		{
			"57864a66245977548f04a81f",
			typeof(ElectronicsTemplateClass)
		},
		{
			"57864c322459775490116fbf",
			typeof(HouseholdGoodsTemplateClass)
		},
		{
			"57864a3d24597754843f8721",
			typeof(JewelryTemplateClass)
		},
		{
			"6759673c76e93d8eb20b2080",
			typeof(FlyerTemplateClass)
		},
		{
			"57864e4c24597754843f8723",
			typeof(LubricantTemplateClass)
		},
		{
			"57864c8c245977548867e7f1",
			typeof(MedicalSuppliesTemplateClass)
		},
		{
			"57864bb7245977548b3b66c2",
			typeof(ToolTemplateClass)
		},
		{
			"590c745b86f7743cc433c5f2",
			typeof(OtherTemplateClass)
		},
		{
			"566162e44bdc2d3f298b4573",
			typeof(CompoundItemTemplateClass)
		},
		{
			"55d720f24bdc2d88028b456d",
			typeof(InventoryTemplateClass)
		},
		{
			"5448bf274bdc2dfc2f8b456a",
			typeof(MobContainerTemplateClass)
		},
		{
			"5448fe124bdc2da5018b4567",
			typeof(ModTemplate)
		},
		{
			"550aa4154bdc2dd8348b456b",
			typeof(FunctionalModTemplateClass)
		},
		{
			"55818afb4bdc2dde698b456d",
			typeof(BipodTemplateClass)
		},
		{
			"55818b084bdc2d5b648b4571",
			typeof(FlashlightTemplateClass)
		},
		{
			"55818af64bdc2d5b648b4570",
			typeof(ForegripTemplateClass)
		},
		{
			"56ea9461d2720b67698b456f",
			typeof(GasblockTemplateClass)
		},
		{
			"55818b0e4bdc2dde698b456e",
			typeof(LightLaserTemplateClass)
		},
		{
			"5448fe394bdc2d0d028b456c",
			typeof(MuzzleTemplateClass)
		},
		{
			"550aa4af4bdc2dd4348b456e",
			typeof(CompensatorTemplateClass)
		},
		{
			"550aa4bf4bdc2dd6348b456b",
			typeof(FlashHiderTemplateClass)
		},
		{
			"550aa4dd4bdc2dc9348b4569",
			typeof(MuzzleComboTemplateClass)
		},
		{
			"550ad14d4bdc2dd5348b456c",
			typeof(PmsTemplateClass)
		},
		{
			"550aa4cd4bdc2dd8348b456c",
			typeof(SilencerTemplateClass)
		},
		{
			"55818b1d4bdc2d5b648b4572",
			typeof(RailCoversTemplateClass)
		},
		{
			"5448fe7a4bdc2d6f028b456b",
			typeof(SightsTemplateClass)
		},
		{
			"55818add4bdc2d5b648b456f",
			typeof(AssaultScopeTemplateClass)
		},
		{
			"55818ad54bdc2ddc698b4569",
			typeof(CollimatorTemplateClass)
		},
		{
			"55818acf4bdc2dde698b456b",
			typeof(CompactCollimatorTemplateClass)
		},
		{
			"55818ac54bdc2d5b648b456e",
			typeof(IronSightTemplateClass)
		},
		{
			"55818ae44bdc2dde698b456c",
			typeof(OpticScopeTemplateClass)
		},
		{
			"55818aeb4bdc2ddc698b456a",
			typeof(SpecialScopeTemplateClass)
		},
		{
			"55818b164bdc2ddc698b456c",
			typeof(TacticalComboTemplateClass)
		},
		{
			"5a74651486f7744e73386dd1",
			typeof(AuxiliaryModTemplateClass)
		},
		{
			"55802f3e4bdc2de7118b4584",
			typeof(GearModTemplateClass)
		},
		{
			"55818a6f4bdc2db9688b456b",
			typeof(ChargeTemplateClass)
		},
		{
			"55818b014bdc2ddc698b456b",
			typeof(LauncherTemplateClass)
		},
		{
			"5448bc234bdc2d3c308b4569",
			typeof(MagazineTemplateClass)
		},
		{
			"610720f290b75a49ff2e5e25",
			typeof(CylinderMagazineTemplateClass)
		},
		{
			"627a137bf21bc425b06ab944",
			typeof(SpringDrivenCylinderTemplateClass)
		},
		{
			"55818b224bdc2dde698b456f",
			typeof(MountTemplateClass)
		},
		{
			"55818a604bdc2db5418b457e",
			typeof(ShaftTemplateClass)
		},
		{
			"55818a594bdc2db9688b456a",
			typeof(StockTemplateClass)
		},
		{
			"55802f4a4bdc2ddb688b4569",
			typeof(MasterModTemplateClass)
		},
		{
			"555ef6e44bdc2de9068b457e",
			typeof(BarrelTemplateClass)
		},
		{
			"55818a104bdc2db9688b4569",
			typeof(HandguardTemplateClass)
		},
		{
			"55818a684bdc2ddd698b456d",
			typeof(PistolGripTemplateClass)
		},
		{
			"55818a304bdc2db5418b457d",
			typeof(ReceiverTemplateClass)
		},
		{
			"566168634bdc2d144c8b456c",
			typeof(SearchableItemTemplateClass)
		},
		{
			"5795f317245977243854e041",
			typeof(SimpleContainerTemplateClass)
		},
		{
			"5448e53e4bdc2d60728b4567",
			typeof(BackpackTemplateClass)
		},
		{
			"5671435f4bdc2d96058b4569",
			typeof(LockableContainerTemplateClass)
		},
		{
			"566965d44bdc2d814c8b4571",
			typeof(LootContainerTemplateClass)
		},
		{
			"557596e64bdc2dc2118b4571",
			typeof(PocketsTemplateClass)
		},
		{
			"5448e5284bdc2dcb718b4567",
			typeof(VestTemplateClass)
		},
		{
			"566abbb64bdc2d144c8b457d",
			typeof(StashTemplateClass)
		},
		{
			"6050cac987d3f925bf016837",
			typeof(SortingTableTemplateClass)
		},
		{
			"567583764bdc2d98058b456e",
			typeof(StationaryContainerTemplateClass)
		},
		{
			"5422acb9af1c889c16000029",
			typeof(WeaponTemplate)
		},
		{
			"5447b5fc4bdc2d87278b4567",
			typeof(AssaultCarbineTemplateClass)
		},
		{
			"5447b5f14bdc2d61278b4567",
			typeof(AssaultRifleTemplateClass)
		},
		{
			"5447bedf4bdc2d87278b4568",
			typeof(GrenadeLauncherTemplateClass)
		},
		{
			"67446d4f04141c10630604e7",
			typeof(RocketLauncherTemplateClass)
		},
		{
			"5447bed64bdc2d97278b4568",
			typeof(MachineGunTemplateClass)
		},
		{
			"5447b6194bdc2d67278b4567",
			typeof(MarksmanRifleTemplateClass)
		},
		{
			"5447b5cf4bdc2d65278b4567",
			typeof(PistolTemplateClass)
		},
		{
			"5447b6094bdc2dc3278b4567",
			typeof(ShotgunTemplateClass)
		},
		{
			"5447b5e04bdc2d62278b4567",
			typeof(SmgTemplateClass)
		},
		{
			"5447b6254bdc2dc3278b4568",
			typeof(SniperRifleTemplateClass)
		},
		{
			"617f1ef5e8b54b0998387733",
			typeof(RevolverTemplateClass)
		},
		{
			"5447bee84bdc2dc3278b4569",
			typeof(SpecialWeaponTemplateClass)
		},
		{
			"543be5f84bdc2dd4348b456a",
			typeof(EquipmentTemplateClass)
		},
		{
			"5645bcb74bdc2ded0b8b4578",
			typeof(HeadphonesTemplateClass)
		},
		{
			"5448e5724bdc2ddf718b4568",
			typeof(VisorsTemplateClass)
		},
		{
			"5a2c3a9486f774688b05e574",
			typeof(NightVisionTemplateClass)
		},
		{
			"5d21f59b6dbe99052b54ef83",
			typeof(ThermalVisionTemplateClass)
		},
		{
			"57bef4c42459772e8d35a53b",
			typeof(ArmoredEquipmentTemplateClass)
		},
		{
			"5448e54d4bdc2dcc718b4568",
			typeof(ArmorTemplateClass)
		},
		{
			"5a341c4086f77401f2541505",
			typeof(HeadwearTemplateClass)
		},
		{
			"5a341c4686f77469e155819e",
			typeof(FaceCoverTemplateClass)
		},
		{
			"543be6674bdc2df1348b4569",
			typeof(FoodDrinkTemplateClass)
		},
		{
			"5448e8d64bdc2dce718b4568",
			typeof(DrinkTemplateClass)
		},
		{
			"5448e8d04bdc2ddf718b4569",
			typeof(FoodTemplateClass)
		},
		{
			"5448ecbe4bdc2d60728b4568",
			typeof(InfoTemplateClass)
		},
		{
			"684070bd2f743ae53b0b80ec",
			typeof(GClass3224)
		},
		{
			"5c99f98d86f7745c314214b3",
			typeof(KeyTemplateClass)
		},
		{
			"543be5e94bdc2df1348b4568",
			typeof(KeyTemplateClass)
		},
		{
			"5c164d2286f774194c5e69fa",
			typeof(KeycardTemplateClass)
		},
		{
			"5447e1d04bdc2dff2f8b4567",
			typeof(KnifeTemplateClass)
		},
		{
			"61605ddea09d851a0a0c1bbc",
			typeof(PortableRangeFinderTemplateClass)
		},
		{
			"567849dd4bdc2d150f8b456e",
			typeof(MapTemplateClass)
		},
		{
			"543be5664bdc2dd4348b4569",
			typeof(MedsTemplateClass)
		},
		{
			"644120aa86ffbe10ee032b6f",
			typeof(ArmorPlateTemplateClass)
		},
		{
			"65649eb40bf0ed77b8044453",
			typeof(ArmorPlateTemplateClass)
		},
		{
			"5448f3a14bdc2d27728b4569",
			typeof(DrugsTemplateClass)
		},
		{
			"5448f39d4bdc2d0a728b4568",
			typeof(MedKitTemplateClass)
		},
		{
			"5448f3ac4bdc2dce718b4569",
			typeof(MedicalTemplateClass)
		},
		{
			"5448f3a64bdc2d60728b456a",
			typeof(StimulatorTemplateClass)
		},
		{
			"5447e0e74bdc2d3c308b4567",
			typeof(SpecItemTemplateClass)
		},
		{
			"5661632d4bdc2d903d8b456b",
			typeof(StackableItemTemplateClass)
		},
		{
			"543be5cb4bdc2deb348b4568",
			typeof(AmmoBoxTemplate)
		},
		{
			"5485a8684bdc2da71d8b4567",
			typeof(AmmoTemplate)
		},
		{
			"677ae5df4be46b83620bf055",
			typeof(RocketTemplateClass)
		},
		{
			"543be5dd4bdc2deb348b4569",
			typeof(MoneyTemplateClass)
		},
		{
			"543be6564bdc2df4348b4568",
			typeof(ThrowWeapTemplateClass)
		},
		{
			"599614cb86f7744aaf479dc5",
			typeof(GClass3145)
		},
		{
			"5b3f15d486f77432d0509248",
			typeof(ArmBandTemplateClass)
		},
		{
			"5f4fbaaca5573a5ac31db429",
			typeof(CompassTemplateClass)
		},
		{
			"62e9103049c018f425059f38",
			typeof(RadioTransmitterTemplateClass)
		},
		{
			"616eb7aea207f41933308f46",
			typeof(RepairKitsTemplateClass)
		},
		{
			"62f109593b54472778797866",
			typeof(RandomLootContainerTemplateClass)
		},
		{
			"63da6da4784a55176c018dba",
			typeof(HideoutAreaContainerTemplateClass)
		},
		{
			"64b69b0c8f3be32ed22682f8",
			typeof(CultistAmuletTemplateClass)
		},
		{
			"65ddcc7aef36f6413d0829b9",
			typeof(MarkOfUnknownTemplateClass)
		},
		{
			"6672e40ebb23210ae87d39eb",
			typeof(PlantingKitsTemplateClass)
		},
		{
			"66abb0743f4d8b145b1612c1",
			typeof(MultitoolsTemplateClass)
		}
	};

	// Token: 0x04009E27 RID: 40487
	public static Dictionary<string, Func<string, object, Item>> ItemConstructors = new Dictionary<string, Func<string, object, Item>>
	{
		{
			"54009119af1c881c07000029",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_2)
		},
		{
			"5448eb774bdc2d0a728b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_3)
		},
		{
			"5d650c3e815116009f6201d2",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_4)
		},
		{
			"57864ee62459775490116fc1",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_5)
		},
		{
			"57864ada245977548638de91",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_6)
		},
		{
			"57864a66245977548f04a81f",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_7)
		},
		{
			"57864c322459775490116fbf",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_8)
		},
		{
			"57864a3d24597754843f8721",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_9)
		},
		{
			"6759673c76e93d8eb20b2080",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_10)
		},
		{
			"57864e4c24597754843f8723",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_11)
		},
		{
			"57864c8c245977548867e7f1",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_12)
		},
		{
			"57864bb7245977548b3b66c2",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_13)
		},
		{
			"590c745b86f7743cc433c5f2",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_14)
		},
		{
			"566162e44bdc2d3f298b4573",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_15)
		},
		{
			"55d720f24bdc2d88028b456d",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_16)
		},
		{
			"5448bf274bdc2dfc2f8b456a",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_17)
		},
		{
			"5448fe124bdc2da5018b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_18)
		},
		{
			"550aa4154bdc2dd8348b456b",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_19)
		},
		{
			"55818afb4bdc2dde698b456d",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_20)
		},
		{
			"55818b084bdc2d5b648b4571",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_21)
		},
		{
			"55818af64bdc2d5b648b4570",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_22)
		},
		{
			"56ea9461d2720b67698b456f",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_23)
		},
		{
			"55818b0e4bdc2dde698b456e",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_24)
		},
		{
			"5448fe394bdc2d0d028b456c",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_25)
		},
		{
			"550aa4af4bdc2dd4348b456e",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_26)
		},
		{
			"550aa4bf4bdc2dd6348b456b",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_27)
		},
		{
			"550aa4dd4bdc2dc9348b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_28)
		},
		{
			"550ad14d4bdc2dd5348b456c",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_29)
		},
		{
			"550aa4cd4bdc2dd8348b456c",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_30)
		},
		{
			"55818b1d4bdc2d5b648b4572",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_31)
		},
		{
			"5448fe7a4bdc2d6f028b456b",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_32)
		},
		{
			"55818add4bdc2d5b648b456f",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_33)
		},
		{
			"55818ad54bdc2ddc698b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_34)
		},
		{
			"55818acf4bdc2dde698b456b",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_35)
		},
		{
			"55818ac54bdc2d5b648b456e",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_36)
		},
		{
			"55818ae44bdc2dde698b456c",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_37)
		},
		{
			"55818aeb4bdc2ddc698b456a",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_38)
		},
		{
			"55818b164bdc2ddc698b456c",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_39)
		},
		{
			"5a74651486f7744e73386dd1",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_40)
		},
		{
			"55802f3e4bdc2de7118b4584",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_41)
		},
		{
			"55818a6f4bdc2db9688b456b",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_42)
		},
		{
			"55818b014bdc2ddc698b456b",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_43)
		},
		{
			"5448bc234bdc2d3c308b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_44)
		},
		{
			"610720f290b75a49ff2e5e25",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_45)
		},
		{
			"627a137bf21bc425b06ab944",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_46)
		},
		{
			"55818b224bdc2dde698b456f",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_47)
		},
		{
			"55818a604bdc2db5418b457e",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_48)
		},
		{
			"55818a594bdc2db9688b456a",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_49)
		},
		{
			"55802f4a4bdc2ddb688b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_50)
		},
		{
			"555ef6e44bdc2de9068b457e",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_51)
		},
		{
			"55818a104bdc2db9688b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_52)
		},
		{
			"55818a684bdc2ddd698b456d",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_53)
		},
		{
			"55818a304bdc2db5418b457d",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_54)
		},
		{
			"566168634bdc2d144c8b456c",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_55)
		},
		{
			"5795f317245977243854e041",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_56)
		},
		{
			"5448e53e4bdc2d60728b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_57)
		},
		{
			"5671435f4bdc2d96058b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_58)
		},
		{
			"566965d44bdc2d814c8b4571",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_59)
		},
		{
			"557596e64bdc2dc2118b4571",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_60)
		},
		{
			"5448e5284bdc2dcb718b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_61)
		},
		{
			"566abbb64bdc2d144c8b457d",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_62)
		},
		{
			"6050cac987d3f925bf016837",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_63)
		},
		{
			"567583764bdc2d98058b456e",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_64)
		},
		{
			"5422acb9af1c889c16000029",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_65)
		},
		{
			"5447b5fc4bdc2d87278b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_66)
		},
		{
			"5447b5f14bdc2d61278b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_67)
		},
		{
			"5447bedf4bdc2d87278b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_68)
		},
		{
			"67446d4f04141c10630604e7",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_69)
		},
		{
			"5447bed64bdc2d97278b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_70)
		},
		{
			"5447b6194bdc2d67278b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_71)
		},
		{
			"5447b5cf4bdc2d65278b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_72)
		},
		{
			"5447b6094bdc2dc3278b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_73)
		},
		{
			"617f1ef5e8b54b0998387733",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_74)
		},
		{
			"5447b5e04bdc2d62278b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_75)
		},
		{
			"5447b6254bdc2dc3278b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_76)
		},
		{
			"5447bee84bdc2dc3278b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_77)
		},
		{
			"543be5f84bdc2dd4348b456a",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_78)
		},
		{
			"5645bcb74bdc2ded0b8b4578",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_79)
		},
		{
			"5448e5724bdc2ddf718b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_80)
		},
		{
			"5a2c3a9486f774688b05e574",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_81)
		},
		{
			"5d21f59b6dbe99052b54ef83",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_82)
		},
		{
			"57bef4c42459772e8d35a53b",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_83)
		},
		{
			"5448e54d4bdc2dcc718b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_84)
		},
		{
			"5a341c4086f77401f2541505",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_85)
		},
		{
			"5a341c4686f77469e155819e",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_86)
		},
		{
			"543be6674bdc2df1348b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_87)
		},
		{
			"5448e8d64bdc2dce718b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_88)
		},
		{
			"5448e8d04bdc2ddf718b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_89)
		},
		{
			"5448ecbe4bdc2d60728b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_90)
		},
		{
			"684070bd2f743ae53b0b80ec",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_91)
		},
		{
			"543be5e94bdc2df1348b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_92)
		},
		{
			"5c99f98d86f7745c314214b3",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_93)
		},
		{
			"5c164d2286f774194c5e69fa",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_94)
		},
		{
			"5447e1d04bdc2dff2f8b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_95)
		},
		{
			"61605ddea09d851a0a0c1bbc",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_96)
		},
		{
			"567849dd4bdc2d150f8b456e",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_97)
		},
		{
			"543be5664bdc2dd4348b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_98)
		},
		{
			"644120aa86ffbe10ee032b6f",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_99)
		},
		{
			"65649eb40bf0ed77b8044453",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_100)
		},
		{
			"5448f3a14bdc2d27728b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_101)
		},
		{
			"5448f39d4bdc2d0a728b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_102)
		},
		{
			"5448f3ac4bdc2dce718b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_103)
		},
		{
			"5448f3a64bdc2d60728b456a",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_104)
		},
		{
			"5447e0e74bdc2d3c308b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_105)
		},
		{
			"6672e40ebb23210ae87d39eb",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_106)
		},
		{
			"66abb0743f4d8b145b1612c1",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_107)
		},
		{
			"5661632d4bdc2d903d8b456b",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_108)
		},
		{
			"543be5cb4bdc2deb348b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_109)
		},
		{
			"5485a8684bdc2da71d8b4567",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_110)
		},
		{
			"677ae5df4be46b83620bf055",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_111)
		},
		{
			"543be5dd4bdc2deb348b4569",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_112)
		},
		{
			"543be6564bdc2df4348b4568",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_113)
		},
		{
			"599614cb86f7744aaf479dc5",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_114)
		},
		{
			"5b3f15d486f77432d0509248",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_115)
		},
		{
			"5f4fbaaca5573a5ac31db429",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_116)
		},
		{
			"62e9103049c018f425059f38",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_117)
		},
		{
			"616eb7aea207f41933308f46",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_118)
		},
		{
			"62f109593b54472778797866",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_119)
		},
		{
			"63da6da4784a55176c018dba",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_120)
		},
		{
			"64b69b0c8f3be32ed22682f8",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_121)
		},
		{
			"65ddcc7aef36f6413d0829b9",
			new Func<string, object, Item>(TemplateIdToObjectMappingsClass.Class2361.class2361_0.method_122)
		}
	};

	// Token: 0x04009E28 RID: 40488
	[NonSerialized]
	public static Dictionary<Type, string> Dictionary_0;

	// Token: 0x02003141 RID: 12609
	[CompilerGenerated]
	[Serializable]
	public class Class2361
	{
		// Token: 0x06013F8E RID: 81806 RVA: 0x00250FE0 File Offset: 0x0024F1E0
		public Type method_0(KeyValuePair<string, Type> x)
		{
			return x.Value;
		}

		// Token: 0x06013F8F RID: 81807 RVA: 0x00250FE9 File Offset: 0x0024F1E9
		public string method_1(KeyValuePair<string, Type> x)
		{
			return x.Key;
		}

		// Token: 0x06013F90 RID: 81808 RVA: 0x00250FF2 File Offset: 0x0024F1F2
		public Item method_2(string id, object template)
		{
			return new Item(id, (ItemTemplate)template);
		}

		// Token: 0x06013F91 RID: 81809 RVA: 0x00251000 File Offset: 0x0024F200
		public Item method_3(string id, object template)
		{
			return new BarterItemItemClass(id, (BarterItemTemplateClass)template);
		}

		// Token: 0x06013F92 RID: 81810 RVA: 0x0025100E File Offset: 0x0024F20E
		public Item method_4(string id, object template)
		{
			return new FuelItemClass(id, (FuelTemplateClass)template);
		}

		// Token: 0x06013F93 RID: 81811 RVA: 0x0025101C File Offset: 0x0024F21C
		public Item method_5(string id, object template)
		{
			return new BatteryItemClass(id, (BatteryTemplateClass)template);
		}

		// Token: 0x06013F94 RID: 81812 RVA: 0x0025102A File Offset: 0x0024F22A
		public Item method_6(string id, object template)
		{
			return new BuildingMaterialItemClass(id, (BuildingMaterialTemplateClass)template);
		}

		// Token: 0x06013F95 RID: 81813 RVA: 0x00251038 File Offset: 0x0024F238
		public Item method_7(string id, object template)
		{
			return new ElectronicsItemClass(id, (ElectronicsTemplateClass)template);
		}

		// Token: 0x06013F96 RID: 81814 RVA: 0x00251046 File Offset: 0x0024F246
		public Item method_8(string id, object template)
		{
			return new HouseholdGoodsItemClass(id, (HouseholdGoodsTemplateClass)template);
		}

		// Token: 0x06013F97 RID: 81815 RVA: 0x00251054 File Offset: 0x0024F254
		public Item method_9(string id, object template)
		{
			return new JewelryItemClass(id, (JewelryTemplateClass)template);
		}

		// Token: 0x06013F98 RID: 81816 RVA: 0x00251062 File Offset: 0x0024F262
		public Item method_10(string id, object template)
		{
			return new FlyerItemClass(id, (FlyerTemplateClass)template);
		}

		// Token: 0x06013F99 RID: 81817 RVA: 0x00251070 File Offset: 0x0024F270
		public Item method_11(string id, object template)
		{
			return new LubricantItemClass(id, (LubricantTemplateClass)template);
		}

		// Token: 0x06013F9A RID: 81818 RVA: 0x0025107E File Offset: 0x0024F27E
		public Item method_12(string id, object template)
		{
			return new MedicalSuppliesItemClass(id, (MedicalSuppliesTemplateClass)template);
		}

		// Token: 0x06013F9B RID: 81819 RVA: 0x0025108C File Offset: 0x0024F28C
		public Item method_13(string id, object template)
		{
			return new ToolItemClass(id, (ToolTemplateClass)template);
		}

		// Token: 0x06013F9C RID: 81820 RVA: 0x0025109A File Offset: 0x0024F29A
		public Item method_14(string id, object template)
		{
			return new OtherItemClass(id, (OtherTemplateClass)template);
		}

		// Token: 0x06013F9D RID: 81821 RVA: 0x002510A8 File Offset: 0x0024F2A8
		public Item method_15(string id, object template)
		{
			return new CompoundItem(id, (CompoundItemTemplateClass)template);
		}

		// Token: 0x06013F9E RID: 81822 RVA: 0x002510B6 File Offset: 0x0024F2B6
		public Item method_16(string id, object template)
		{
			return new InventoryEquipment(id, (InventoryTemplateClass)template);
		}

		// Token: 0x06013F9F RID: 81823 RVA: 0x002510C4 File Offset: 0x0024F2C4
		public Item method_17(string id, object template)
		{
			return new MobContainerItemClass(id, (MobContainerTemplateClass)template);
		}

		// Token: 0x06013FA0 RID: 81824 RVA: 0x002510D2 File Offset: 0x0024F2D2
		public Item method_18(string id, object template)
		{
			return new Mod(id, (ModTemplate)template);
		}

		// Token: 0x06013FA1 RID: 81825 RVA: 0x002510E0 File Offset: 0x0024F2E0
		public Item method_19(string id, object template)
		{
			return new FunctionalModItemClass(id, (FunctionalModTemplateClass)template);
		}

		// Token: 0x06013FA2 RID: 81826 RVA: 0x002510EE File Offset: 0x0024F2EE
		public Item method_20(string id, object template)
		{
			return new BipodItemClass(id, (BipodTemplateClass)template);
		}

		// Token: 0x06013FA3 RID: 81827 RVA: 0x002510FC File Offset: 0x0024F2FC
		public Item method_21(string id, object template)
		{
			return new FlashlightItemClass(id, (FlashlightTemplateClass)template);
		}

		// Token: 0x06013FA4 RID: 81828 RVA: 0x0025110A File Offset: 0x0024F30A
		public Item method_22(string id, object template)
		{
			return new ForegripItemClass(id, (ForegripTemplateClass)template);
		}

		// Token: 0x06013FA5 RID: 81829 RVA: 0x00251118 File Offset: 0x0024F318
		public Item method_23(string id, object template)
		{
			return new GasblockItemClass(id, (GasblockTemplateClass)template);
		}

		// Token: 0x06013FA6 RID: 81830 RVA: 0x00251126 File Offset: 0x0024F326
		public Item method_24(string id, object template)
		{
			return new LightLaserItemClass(id, (LightLaserTemplateClass)template);
		}

		// Token: 0x06013FA7 RID: 81831 RVA: 0x00251134 File Offset: 0x0024F334
		public Item method_25(string id, object template)
		{
			return new MuzzleItemClass(id, (MuzzleTemplateClass)template);
		}

		// Token: 0x06013FA8 RID: 81832 RVA: 0x00251142 File Offset: 0x0024F342
		public Item method_26(string id, object template)
		{
			return new CompensatorItemClass(id, (CompensatorTemplateClass)template);
		}

		// Token: 0x06013FA9 RID: 81833 RVA: 0x00251150 File Offset: 0x0024F350
		public Item method_27(string id, object template)
		{
			return new FlashHiderItemClass(id, (FlashHiderTemplateClass)template);
		}

		// Token: 0x06013FAA RID: 81834 RVA: 0x0025115E File Offset: 0x0024F35E
		public Item method_28(string id, object template)
		{
			return new MuzzleComboItemClass(id, (MuzzleComboTemplateClass)template);
		}

		// Token: 0x06013FAB RID: 81835 RVA: 0x0025116C File Offset: 0x0024F36C
		public Item method_29(string id, object template)
		{
			return new PmsItemClass(id, (PmsTemplateClass)template);
		}

		// Token: 0x06013FAC RID: 81836 RVA: 0x0025117A File Offset: 0x0024F37A
		public Item method_30(string id, object template)
		{
			return new SilencerItemClass(id, (SilencerTemplateClass)template);
		}

		// Token: 0x06013FAD RID: 81837 RVA: 0x00251188 File Offset: 0x0024F388
		public Item method_31(string id, object template)
		{
			return new RailCoversItemClass(id, (RailCoversTemplateClass)template);
		}

		// Token: 0x06013FAE RID: 81838 RVA: 0x00251196 File Offset: 0x0024F396
		public Item method_32(string id, object template)
		{
			return new SightsItemClass(id, (SightsTemplateClass)template);
		}

		// Token: 0x06013FAF RID: 81839 RVA: 0x002511A4 File Offset: 0x0024F3A4
		public Item method_33(string id, object template)
		{
			return new AssaultScopeItemClass(id, (AssaultScopeTemplateClass)template);
		}

		// Token: 0x06013FB0 RID: 81840 RVA: 0x002511B2 File Offset: 0x0024F3B2
		public Item method_34(string id, object template)
		{
			return new CollimatorItemClass(id, (CollimatorTemplateClass)template);
		}

		// Token: 0x06013FB1 RID: 81841 RVA: 0x002511C0 File Offset: 0x0024F3C0
		public Item method_35(string id, object template)
		{
			return new CompactCollimatorItemClass(id, (CompactCollimatorTemplateClass)template);
		}

		// Token: 0x06013FB2 RID: 81842 RVA: 0x002511CE File Offset: 0x0024F3CE
		public Item method_36(string id, object template)
		{
			return new IronSightItemClass(id, (IronSightTemplateClass)template);
		}

		// Token: 0x06013FB3 RID: 81843 RVA: 0x002511DC File Offset: 0x0024F3DC
		public Item method_37(string id, object template)
		{
			return new OpticScopeItemClass(id, (OpticScopeTemplateClass)template);
		}

		// Token: 0x06013FB4 RID: 81844 RVA: 0x002511EA File Offset: 0x0024F3EA
		public Item method_38(string id, object template)
		{
			return new SpecialScopeItemClass(id, (SpecialScopeTemplateClass)template);
		}

		// Token: 0x06013FB5 RID: 81845 RVA: 0x002511F8 File Offset: 0x0024F3F8
		public Item method_39(string id, object template)
		{
			return new TacticalComboItemClass(id, (TacticalComboTemplateClass)template);
		}

		// Token: 0x06013FB6 RID: 81846 RVA: 0x00251206 File Offset: 0x0024F406
		public Item method_40(string id, object template)
		{
			return new AuxiliaryModItemClass(id, (AuxiliaryModTemplateClass)template);
		}

		// Token: 0x06013FB7 RID: 81847 RVA: 0x00251214 File Offset: 0x0024F414
		public Item method_41(string id, object template)
		{
			return new GearModItemClass(id, (GearModTemplateClass)template);
		}

		// Token: 0x06013FB8 RID: 81848 RVA: 0x00251222 File Offset: 0x0024F422
		public Item method_42(string id, object template)
		{
			return new ChargeItemClass(id, (ChargeTemplateClass)template);
		}

		// Token: 0x06013FB9 RID: 81849 RVA: 0x00251230 File Offset: 0x0024F430
		public Item method_43(string id, object template)
		{
			return new LauncherItemClass(id, (LauncherTemplateClass)template);
		}

		// Token: 0x06013FBA RID: 81850 RVA: 0x0025123E File Offset: 0x0024F43E
		public Item method_44(string id, object template)
		{
			return new MagazineItemClass(id, (MagazineTemplateClass)template);
		}

		// Token: 0x06013FBB RID: 81851 RVA: 0x0025124C File Offset: 0x0024F44C
		public Item method_45(string id, object template)
		{
			return new CylinderMagazineItemClass(id, (CylinderMagazineTemplateClass)template);
		}

		// Token: 0x06013FBC RID: 81852 RVA: 0x0025125A File Offset: 0x0024F45A
		public Item method_46(string id, object template)
		{
			return new SpringDrivenCylinderItemClass(id, (SpringDrivenCylinderTemplateClass)template);
		}

		// Token: 0x06013FBD RID: 81853 RVA: 0x00251268 File Offset: 0x0024F468
		public Item method_47(string id, object template)
		{
			return new MountItemClass(id, (MountTemplateClass)template);
		}

		// Token: 0x06013FBE RID: 81854 RVA: 0x00251276 File Offset: 0x0024F476
		public Item method_48(string id, object template)
		{
			return new ShaftItemClass(id, (ShaftTemplateClass)template);
		}

		// Token: 0x06013FBF RID: 81855 RVA: 0x00251284 File Offset: 0x0024F484
		public Item method_49(string id, object template)
		{
			return new StockItemClass(id, (StockTemplateClass)template);
		}

		// Token: 0x06013FC0 RID: 81856 RVA: 0x00251292 File Offset: 0x0024F492
		public Item method_50(string id, object template)
		{
			return new MasterModItemClass(id, (MasterModTemplateClass)template);
		}

		// Token: 0x06013FC1 RID: 81857 RVA: 0x002512A0 File Offset: 0x0024F4A0
		public Item method_51(string id, object template)
		{
			return new BarrelItemClass(id, (BarrelTemplateClass)template);
		}

		// Token: 0x06013FC2 RID: 81858 RVA: 0x002512AE File Offset: 0x0024F4AE
		public Item method_52(string id, object template)
		{
			return new HandguardItemClass(id, (HandguardTemplateClass)template);
		}

		// Token: 0x06013FC3 RID: 81859 RVA: 0x002512BC File Offset: 0x0024F4BC
		public Item method_53(string id, object template)
		{
			return new PistolGripItemClass(id, (PistolGripTemplateClass)template);
		}

		// Token: 0x06013FC4 RID: 81860 RVA: 0x002512CA File Offset: 0x0024F4CA
		public Item method_54(string id, object template)
		{
			return new ReceiverItemClass(id, (ReceiverTemplateClass)template);
		}

		// Token: 0x06013FC5 RID: 81861 RVA: 0x002512D8 File Offset: 0x0024F4D8
		public Item method_55(string id, object template)
		{
			return new SearchableItemItemClass(id, (SearchableItemTemplateClass)template);
		}

		// Token: 0x06013FC6 RID: 81862 RVA: 0x002512E6 File Offset: 0x0024F4E6
		public Item method_56(string id, object template)
		{
			return new SimpleContainerItemClass(id, (SimpleContainerTemplateClass)template);
		}

		// Token: 0x06013FC7 RID: 81863 RVA: 0x002512F4 File Offset: 0x0024F4F4
		public Item method_57(string id, object template)
		{
			return new BackpackItemClass(id, (BackpackTemplateClass)template);
		}

		// Token: 0x06013FC8 RID: 81864 RVA: 0x00251302 File Offset: 0x0024F502
		public Item method_58(string id, object template)
		{
			return new LockableContainerItemClass(id, (LockableContainerTemplateClass)template);
		}

		// Token: 0x06013FC9 RID: 81865 RVA: 0x00251310 File Offset: 0x0024F510
		public Item method_59(string id, object template)
		{
			return new LootContainerItemClass(id, (LootContainerTemplateClass)template);
		}

		// Token: 0x06013FCA RID: 81866 RVA: 0x0025131E File Offset: 0x0024F51E
		public Item method_60(string id, object template)
		{
			return new PocketsItemClass(id, (PocketsTemplateClass)template);
		}

		// Token: 0x06013FCB RID: 81867 RVA: 0x0025132C File Offset: 0x0024F52C
		public Item method_61(string id, object template)
		{
			return new VestItemClass(id, (VestTemplateClass)template);
		}

		// Token: 0x06013FCC RID: 81868 RVA: 0x0025133A File Offset: 0x0024F53A
		public Item method_62(string id, object template)
		{
			return new StashItemClass(id, (StashTemplateClass)template);
		}

		// Token: 0x06013FCD RID: 81869 RVA: 0x00251348 File Offset: 0x0024F548
		public Item method_63(string id, object template)
		{
			return new SortingTableItemClass(id, (SortingTableTemplateClass)template);
		}

		// Token: 0x06013FCE RID: 81870 RVA: 0x00251356 File Offset: 0x0024F556
		public Item method_64(string id, object template)
		{
			return new StationaryContainerItemClass(id, (StationaryContainerTemplateClass)template);
		}

		// Token: 0x06013FCF RID: 81871 RVA: 0x00251364 File Offset: 0x0024F564
		public Item method_65(string id, object template)
		{
			return new Weapon(id, (WeaponTemplate)template);
		}

		// Token: 0x06013FD0 RID: 81872 RVA: 0x00251372 File Offset: 0x0024F572
		public Item method_66(string id, object template)
		{
			return new AssaultCarbineItemClass(id, (AssaultCarbineTemplateClass)template);
		}

		// Token: 0x06013FD1 RID: 81873 RVA: 0x00251380 File Offset: 0x0024F580
		public Item method_67(string id, object template)
		{
			return new AssaultRifleItemClass(id, (AssaultRifleTemplateClass)template);
		}

		// Token: 0x06013FD2 RID: 81874 RVA: 0x0025138E File Offset: 0x0024F58E
		public Item method_68(string id, object template)
		{
			return new GrenadeLauncherItemClass(id, (GrenadeLauncherTemplateClass)template);
		}

		// Token: 0x06013FD3 RID: 81875 RVA: 0x0025139C File Offset: 0x0024F59C
		public Item method_69(string id, object template)
		{
			return new RocketLauncherItemClass(id, (RocketLauncherTemplateClass)template);
		}

		// Token: 0x06013FD4 RID: 81876 RVA: 0x002513AA File Offset: 0x0024F5AA
		public Item method_70(string id, object template)
		{
			return new MachineGunItemClass(id, (MachineGunTemplateClass)template);
		}

		// Token: 0x06013FD5 RID: 81877 RVA: 0x002513B8 File Offset: 0x0024F5B8
		public Item method_71(string id, object template)
		{
			return new MarksmanRifleItemClass(id, (MarksmanRifleTemplateClass)template);
		}

		// Token: 0x06013FD6 RID: 81878 RVA: 0x002513C6 File Offset: 0x0024F5C6
		public Item method_72(string id, object template)
		{
			return new PistolItemClass(id, (PistolTemplateClass)template);
		}

		// Token: 0x06013FD7 RID: 81879 RVA: 0x002513D4 File Offset: 0x0024F5D4
		public Item method_73(string id, object template)
		{
			return new ShotgunItemClass(id, (ShotgunTemplateClass)template);
		}

		// Token: 0x06013FD8 RID: 81880 RVA: 0x002513E2 File Offset: 0x0024F5E2
		public Item method_74(string id, object template)
		{
			return new RevolverItemClass(id, (RevolverTemplateClass)template);
		}

		// Token: 0x06013FD9 RID: 81881 RVA: 0x002513F0 File Offset: 0x0024F5F0
		public Item method_75(string id, object template)
		{
			return new SmgItemClass(id, (SmgTemplateClass)template);
		}

		// Token: 0x06013FDA RID: 81882 RVA: 0x002513FE File Offset: 0x0024F5FE
		public Item method_76(string id, object template)
		{
			return new SniperRifleItemClass(id, (SniperRifleTemplateClass)template);
		}

		// Token: 0x06013FDB RID: 81883 RVA: 0x0025140C File Offset: 0x0024F60C
		public Item method_77(string id, object template)
		{
			return new SpecialWeaponItemClass(id, (SpecialWeaponTemplateClass)template);
		}

		// Token: 0x06013FDC RID: 81884 RVA: 0x0025141A File Offset: 0x0024F61A
		public Item method_78(string id, object template)
		{
			return new EquipmentItemClass(id, (EquipmentTemplateClass)template);
		}

		// Token: 0x06013FDD RID: 81885 RVA: 0x00251428 File Offset: 0x0024F628
		public Item method_79(string id, object template)
		{
			return new HeadphonesItemClass(id, (HeadphonesTemplateClass)template);
		}

		// Token: 0x06013FDE RID: 81886 RVA: 0x00251436 File Offset: 0x0024F636
		public Item method_80(string id, object template)
		{
			return new VisorsItemClass(id, (VisorsTemplateClass)template);
		}

		// Token: 0x06013FDF RID: 81887 RVA: 0x00251444 File Offset: 0x0024F644
		public Item method_81(string id, object template)
		{
			return new NightVisionItemClass(id, (NightVisionTemplateClass)template);
		}

		// Token: 0x06013FE0 RID: 81888 RVA: 0x00251452 File Offset: 0x0024F652
		public Item method_82(string id, object template)
		{
			return new ThermalVisionItemClass(id, (ThermalVisionTemplateClass)template);
		}

		// Token: 0x06013FE1 RID: 81889 RVA: 0x00251460 File Offset: 0x0024F660
		public Item method_83(string id, object template)
		{
			return new ArmoredEquipmentItemClass(id, (ArmoredEquipmentTemplateClass)template);
		}

		// Token: 0x06013FE2 RID: 81890 RVA: 0x0025146E File Offset: 0x0024F66E
		public Item method_84(string id, object template)
		{
			return new ArmorItemClass(id, (ArmorTemplateClass)template);
		}

		// Token: 0x06013FE3 RID: 81891 RVA: 0x0025147C File Offset: 0x0024F67C
		public Item method_85(string id, object template)
		{
			return new HeadwearItemClass(id, (HeadwearTemplateClass)template);
		}

		// Token: 0x06013FE4 RID: 81892 RVA: 0x0025148A File Offset: 0x0024F68A
		public Item method_86(string id, object template)
		{
			return new FaceCoverItemClass(id, (FaceCoverTemplateClass)template);
		}

		// Token: 0x06013FE5 RID: 81893 RVA: 0x00251498 File Offset: 0x0024F698
		public Item method_87(string id, object template)
		{
			return new FoodDrinkItemClass(id, (FoodDrinkTemplateClass)template);
		}

		// Token: 0x06013FE6 RID: 81894 RVA: 0x002514A6 File Offset: 0x0024F6A6
		public Item method_88(string id, object template)
		{
			return new DrinkItemClass(id, (DrinkTemplateClass)template);
		}

		// Token: 0x06013FE7 RID: 81895 RVA: 0x002514B4 File Offset: 0x0024F6B4
		public Item method_89(string id, object template)
		{
			return new FoodItemClass(id, (FoodTemplateClass)template);
		}

		// Token: 0x06013FE8 RID: 81896 RVA: 0x002514C2 File Offset: 0x0024F6C2
		public Item method_90(string id, object template)
		{
			return new InfoItemClass(id, (InfoTemplateClass)template);
		}

		// Token: 0x06013FE9 RID: 81897 RVA: 0x002514D0 File Offset: 0x0024F6D0
		public Item method_91(string id, object template)
		{
			return new GClass3341(id, (GClass3224)template);
		}

		// Token: 0x06013FEA RID: 81898 RVA: 0x002514DE File Offset: 0x0024F6DE
		public Item method_92(string id, object template)
		{
			return new KeyItemClass(id, (KeyTemplateClass)template);
		}

		// Token: 0x06013FEB RID: 81899 RVA: 0x002514EC File Offset: 0x0024F6EC
		public Item method_93(string id, object template)
		{
			return new KeyMechanicalItemClass(id, (KeyTemplateClass)template);
		}

		// Token: 0x06013FEC RID: 81900 RVA: 0x006DFF7C File Offset: 0x006DE17C
		public Item method_94(string id, object template)
		{
			KeycardItemClass keycardItemClass = new KeycardItemClass(id, (KeycardTemplateClass)template);
			keycardItemClass.Components.Add(new KeycardComponent(keycardItemClass, (KeycardTemplateClass)template));
			return keycardItemClass;
		}

		// Token: 0x06013FED RID: 81901 RVA: 0x002514FA File Offset: 0x0024F6FA
		public Item method_95(string id, object template)
		{
			return new KnifeItemClass(id, (KnifeTemplateClass)template);
		}

		// Token: 0x06013FEE RID: 81902 RVA: 0x00251508 File Offset: 0x0024F708
		public Item method_96(string id, object template)
		{
			return new PortableRangeFinderItemClass(id, (PortableRangeFinderTemplateClass)template);
		}

		// Token: 0x06013FEF RID: 81903 RVA: 0x00251516 File Offset: 0x0024F716
		public Item method_97(string id, object template)
		{
			return new MapItemClass(id, (MapTemplateClass)template);
		}

		// Token: 0x06013FF0 RID: 81904 RVA: 0x00251524 File Offset: 0x0024F724
		public Item method_98(string id, object template)
		{
			return new MedsItemClass(id, (MedsTemplateClass)template);
		}

		// Token: 0x06013FF1 RID: 81905 RVA: 0x00251532 File Offset: 0x0024F732
		public Item method_99(string id, object template)
		{
			return new ArmorPlateItemClass(id, (ArmorPlateTemplateClass)template);
		}

		// Token: 0x06013FF2 RID: 81906 RVA: 0x00251540 File Offset: 0x0024F740
		public Item method_100(string id, object template)
		{
			return new BuiltInInsertsItemClass(id, (ArmorPlateTemplateClass)template);
		}

		// Token: 0x06013FF3 RID: 81907 RVA: 0x0025154E File Offset: 0x0024F74E
		public Item method_101(string id, object template)
		{
			return new DrugsItemClass(id, (DrugsTemplateClass)template);
		}

		// Token: 0x06013FF4 RID: 81908 RVA: 0x0025155C File Offset: 0x0024F75C
		public Item method_102(string id, object template)
		{
			return new MedKitItemClass(id, (MedKitTemplateClass)template);
		}

		// Token: 0x06013FF5 RID: 81909 RVA: 0x0025156A File Offset: 0x0024F76A
		public Item method_103(string id, object template)
		{
			return new MedicalItemClass(id, (MedicalTemplateClass)template);
		}

		// Token: 0x06013FF6 RID: 81910 RVA: 0x00251578 File Offset: 0x0024F778
		public Item method_104(string id, object template)
		{
			return new StimulatorItemClass(id, (StimulatorTemplateClass)template);
		}

		// Token: 0x06013FF7 RID: 81911 RVA: 0x00251586 File Offset: 0x0024F786
		public Item method_105(string id, object template)
		{
			return new SpecItemItemClass(id, (SpecItemTemplateClass)template);
		}

		// Token: 0x06013FF8 RID: 81912 RVA: 0x00251594 File Offset: 0x0024F794
		public Item method_106(string id, object template)
		{
			return new PlantingKitsItemClass(id, (PlantingKitsTemplateClass)template);
		}

		// Token: 0x06013FF9 RID: 81913 RVA: 0x002515A2 File Offset: 0x0024F7A2
		public Item method_107(string id, object template)
		{
			return new MultitoolsItemClass(id, (MultitoolsTemplateClass)template);
		}

		// Token: 0x06013FFA RID: 81914 RVA: 0x002515B0 File Offset: 0x0024F7B0
		public Item method_108(string id, object template)
		{
			return new StackableItemItemClass(id, (StackableItemTemplateClass)template);
		}

		// Token: 0x06013FFB RID: 81915 RVA: 0x002515BE File Offset: 0x0024F7BE
		public Item method_109(string id, object template)
		{
			return new AmmoBox(id, (AmmoBoxTemplate)template);
		}

		// Token: 0x06013FFC RID: 81916 RVA: 0x002515CC File Offset: 0x0024F7CC
		public Item method_110(string id, object template)
		{
			return new AmmoItemClass(id, (AmmoTemplate)template);
		}

		// Token: 0x06013FFD RID: 81917 RVA: 0x002515DA File Offset: 0x0024F7DA
		public Item method_111(string id, object template)
		{
			return new RocketItemClass(id, (RocketTemplateClass)template);
		}

		// Token: 0x06013FFE RID: 81918 RVA: 0x002515E8 File Offset: 0x0024F7E8
		public Item method_112(string id, object template)
		{
			return new MoneyItemClass(id, (MoneyTemplateClass)template);
		}

		// Token: 0x06013FFF RID: 81919 RVA: 0x002515F6 File Offset: 0x0024F7F6
		public Item method_113(string id, object template)
		{
			return new ThrowWeapItemClass(id, (ThrowWeapTemplateClass)template);
		}

		// Token: 0x06014000 RID: 81920 RVA: 0x00251604 File Offset: 0x0024F804
		public Item method_114(string id, object template)
		{
			return new GClass3335(id, (GClass3145)template);
		}

		// Token: 0x06014001 RID: 81921 RVA: 0x00251612 File Offset: 0x0024F812
		public Item method_115(string id, object template)
		{
			return new ArmBandItemClass(id, (ArmBandTemplateClass)template);
		}

		// Token: 0x06014002 RID: 81922 RVA: 0x00251620 File Offset: 0x0024F820
		public Item method_116(string id, object template)
		{
			return new CompassItemClass(id, (CompassTemplateClass)template);
		}

		// Token: 0x06014003 RID: 81923 RVA: 0x0025162E File Offset: 0x0024F82E
		public Item method_117(string id, object template)
		{
			return new RadioTransmitterItemClass(id, (RadioTransmitterTemplateClass)template);
		}

		// Token: 0x06014004 RID: 81924 RVA: 0x0025163C File Offset: 0x0024F83C
		public Item method_118(string id, object template)
		{
			return new RepairKitsItemClass(id, (RepairKitsTemplateClass)template);
		}

		// Token: 0x06014005 RID: 81925 RVA: 0x0025164A File Offset: 0x0024F84A
		public Item method_119(string id, object template)
		{
			return new RandomLootContainerItemClass(id, (RandomLootContainerTemplateClass)template);
		}

		// Token: 0x06014006 RID: 81926 RVA: 0x00251658 File Offset: 0x0024F858
		public Item method_120(string id, object template)
		{
			return new HideoutAreaContainerItemClass(id, (HideoutAreaContainerTemplateClass)template);
		}

		// Token: 0x06014007 RID: 81927 RVA: 0x00251666 File Offset: 0x0024F866
		public Item method_121(string id, object template)
		{
			return new CultistAmuletItemClass(id, (CultistAmuletTemplateClass)template);
		}

		// Token: 0x06014008 RID: 81928 RVA: 0x00251674 File Offset: 0x0024F874
		public Item method_122(string id, object template)
		{
			return new MarkOfUnknownItemClass(id, (MarkOfUnknownTemplateClass)template);
		}

		// Token: 0x04010A83 RID: 68227
		public static readonly TemplateIdToObjectMappingsClass.Class2361 class2361_0 = new TemplateIdToObjectMappingsClass.Class2361();

		// Token: 0x04010A84 RID: 68228
		public static Func<KeyValuePair<string, Type>, Type> func_0;

		// Token: 0x04010A85 RID: 68229
		public static Func<KeyValuePair<string, Type>, string> func_1;
	}
}
