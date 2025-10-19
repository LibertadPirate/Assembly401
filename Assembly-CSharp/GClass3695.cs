using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02001CA3 RID: 7331
public abstract class GClass3695
{
	// Token: 0x0600DF13 RID: 57107 RVA: 0x0058E128 File Offset: 0x0058C328
	public static void WritePolymorph<T>(this EFTWriterClass writer, T target) where T : class
	{
		if (target == null)
		{
			writer.WriteByte((byte)GClass3695.List_0.Count);
			return;
		}
		int num = GClass3695.List_0.IndexOf(target.GetType());
		if (num == -1)
		{
			string str = "type for serialization not found: ";
			T t = target;
			Debug.LogError(str + ((t != null) ? t.ToString() : null));
			return;
		}
		byte value = (byte)num;
		writer.WriteByte(value);
		GClass788 gclass = target as GClass788;
		if (gclass != null)
		{
			writer.WriteAggressorStats(gclass);
			return;
		}
		ClassQuaternion classQuaternion = target as ClassQuaternion;
		if (classQuaternion != null)
		{
			writer.WriteClassQuaternion(classQuaternion);
			return;
		}
		ClassTransformSync classTransformSync = target as ClassTransformSync;
		if (classTransformSync != null)
		{
			writer.WriteClassTransformSync(classTransformSync);
			return;
		}
		ClassVector3 classVector = target as ClassVector3;
		if (classVector != null)
		{
			writer.WriteClassVector3(classVector);
			return;
		}
		AddNoteDescriptorClass addNoteDescriptorClass = target as AddNoteDescriptorClass;
		if (addNoteDescriptorClass != null)
		{
			writer.WriteEFTAddNoteOperationDescriptor(addNoteDescriptorClass);
			return;
		}
		ApplyKeyDescriptorClass applyKeyDescriptorClass = target as ApplyKeyDescriptorClass;
		if (applyKeyDescriptorClass != null)
		{
			writer.WriteEFTApplyKeyOperationDescriptor(applyKeyDescriptorClass);
			return;
		}
		GClass1959 gclass2 = target as GClass1959;
		if (gclass2 != null)
		{
			writer.WriteEFTBindItemOperationDescriptor(gclass2);
			return;
		}
		GClass2215 gclass3 = target as GClass2215;
		if (gclass3 != null)
		{
			writer.WriteEFTBodyPartDamageHistoryDescriptor(gclass3);
			return;
		}
		ProfileBonusesClass profileBonusesClass = target as ProfileBonusesClass;
		if (profileBonusesClass != null)
		{
			writer.WriteEFTBonusDescriptor(profileBonusesClass);
			return;
		}
		CheckMagazineDescriptorClass checkMagazineDescriptorClass = target as CheckMagazineDescriptorClass;
		if (checkMagazineDescriptorClass != null)
		{
			writer.WriteEFTCheckMagazineOperationDescriptor(checkMagazineDescriptorClass);
			return;
		}
		GClass1949 gclass4 = target as GClass1949;
		if (gclass4 != null)
		{
			writer.WriteEFTContainerDescriptor(gclass4);
			return;
		}
		GClass2219 gclass5 = target as GClass2219;
		if (gclass5 != null)
		{
			writer.WriteEFTCounterCollectionDescriptor(gclass5);
			return;
		}
		GClass2218 gclass6 = target as GClass2218;
		if (gclass6 != null)
		{
			writer.WriteEFTCounterCollectionItemDescriptor(gclass6);
			return;
		}
		CreateMapMarkerDescriptorClass createMapMarkerDescriptorClass = target as CreateMapMarkerDescriptorClass;
		if (createMapMarkerDescriptorClass != null)
		{
			writer.WriteEFTCreateMapMarkerOperationDescriptor(createMapMarkerDescriptorClass);
			return;
		}
		GClass1944 gclass7 = target as GClass1944;
		if (gclass7 != null)
		{
			writer.WriteEFTCultistAmuletComponentDescriptor(gclass7);
			return;
		}
		GClass2216 gclass8 = target as GClass2216;
		if (gclass8 != null)
		{
			writer.WriteEFTDamageHistoryDescriptor(gclass8);
			return;
		}
		GClass2217 gclass9 = target as GClass2217;
		if (gclass9 != null)
		{
			writer.WriteEFTDamageStatsDescriptor(gclass9);
			return;
		}
		GClass2199 gclass10 = target as GClass2199;
		if (gclass10 != null)
		{
			writer.WriteEFTDeathCause(gclass10);
			return;
		}
		GClass1962 gclass11 = target as GClass1962;
		if (gclass11 != null)
		{
			writer.WriteEFTDeleteMapMarkerOperationDescriptor(gclass11);
			return;
		}
		GClass1963 gclass12 = target as GClass1963;
		if (gclass12 != null)
		{
			writer.WriteEFTDeleteNoteOperationDescriptor(gclass12);
			return;
		}
		GClass1955 gclass13 = target as GClass1955;
		if (gclass13 != null)
		{
			writer.WriteEFTDestroyedItem(gclass13);
			return;
		}
		GClass1938 gclass14 = target as GClass1938;
		if (gclass14 != null)
		{
			writer.WriteEFTDogTagComponentDescriptor(gclass14);
			return;
		}
		GClass2185 gclass15 = target as GClass2185;
		if (gclass15 != null)
		{
			writer.WriteEFTDroppedItem(gclass15);
			return;
		}
		GClass1964 gclass16 = target as GClass1964;
		if (gclass16 != null)
		{
			writer.WriteEFTEditMapMarkerOperationDescriptor(gclass16);
			return;
		}
		EditNoteDescriptorClass editNoteDescriptorClass = target as EditNoteDescriptorClass;
		if (editNoteDescriptorClass != null)
		{
			writer.WriteEFTEditNoteOperationDescriptor(editNoteDescriptorClass);
			return;
		}
		GClass1966 gclass17 = target as GClass1966;
		if (gclass17 != null)
		{
			writer.WriteEFTExamineMalfTypeOperationDescriptor(gclass17);
			return;
		}
		GClass1967 gclass18 = target as GClass1967;
		if (gclass18 != null)
		{
			writer.WriteEFTExamineMalfunctionOperationDescriptor(gclass18);
			return;
		}
		GClass1968 gclass19 = target as GClass1968;
		if (gclass19 != null)
		{
			writer.WriteEFTExamineOperationDescriptor(gclass19);
			return;
		}
		GClass1935 gclass20 = target as GClass1935;
		if (gclass20 != null)
		{
			writer.WriteEFTFaceShieldComponentDescriptor(gclass20);
			return;
		}
		GClass1969 gclass21 = target as GClass1969;
		if (gclass21 != null)
		{
			writer.WriteEFTFaceshieldMarkOperationDescriptor(gclass21);
			return;
		}
		GClass1937 gclass22 = target as GClass1937;
		if (gclass22 != null)
		{
			writer.WriteEFTFireModeComponentDescriptor(gclass22);
			return;
		}
		GClass1936 gclass23 = target as GClass1936;
		if (gclass23 != null)
		{
			writer.WriteEFTFoldableComponentDescriptor(gclass23);
			return;
		}
		GClass1970 gclass24 = target as GClass1970;
		if (gclass24 != null)
		{
			writer.WriteEFTFoldOperationDescriptor(gclass24);
			return;
		}
		GClass1925 gclass25 = target as GClass1925;
		if (gclass25 != null)
		{
			writer.WriteEFTFoodDrinkComponentDescriptor(gclass25);
			return;
		}
		GClass2186 gclass26 = target as GClass2186;
		if (gclass26 != null)
		{
			writer.WriteEFTFoundInRaidItem(gclass26);
			return;
		}
		GClass1919 gclass27 = target as GClass1919;
		if (gclass27 != null)
		{
			writer.WriteEFTGridDescriptor(gclass27);
			return;
		}
		GClass1954 gclass28 = target as GClass1954;
		if (gclass28 != null)
		{
			writer.WriteEFTGridItemAddressDescriptor(gclass28);
			return;
		}
		EFTInventoryClass eftinventoryClass = target as EFTInventoryClass;
		if (eftinventoryClass != null)
		{
			writer.WriteEFTInventoryDescriptor(eftinventoryClass);
			return;
		}
		GClass2211 gclass29 = target as GClass2211;
		if (gclass29 != null)
		{
			writer.WriteEFTInventoryEquipmentDescriptor(gclass29);
			return;
		}
		MapMarker mapMarker = target as MapMarker;
		if (mapMarker != null)
		{
			writer.WriteEFTInventoryLogicMapMarker(mapMarker);
			return;
		}
		GClass1994 gclass30 = target as GClass1994;
		if (gclass30 != null)
		{
			writer.WriteEFTInventoryLogicOperationsAddToWishlistOperationDescriptor(gclass30);
			return;
		}
		GClass1997 gclass31 = target as GClass1997;
		if (gclass31 != null)
		{
			writer.WriteEFTInventoryLogicOperationsChangeItemsOperationDescriptor(gclass31);
			return;
		}
		GClass1998 gclass32 = target as GClass1998;
		if (gclass32 != null)
		{
			writer.WriteEFTInventoryLogicOperationsChangeWishlistItemCategoryOperationDescriptor(gclass32);
			return;
		}
		GClass1999 gclass33 = target as GClass1999;
		if (gclass33 != null)
		{
			writer.WriteEFTInventoryLogicOperationsPurchaseTraderServiceOperationDescriptor(gclass33);
			return;
		}
		GClass2000 gclass34 = target as GClass2000;
		if (gclass34 != null)
		{
			writer.WriteEFTInventoryLogicOperationsRemoveFromWishlistOperationDescriptor(gclass34);
			return;
		}
		GClass2002 gclass35 = target as GClass2002;
		if (gclass35 != null)
		{
			writer.WriteEFTInventoryLogicOperationsSearchContentOperationDescriptor(gclass35);
			return;
		}
		GClass2001 gclass36 = target as GClass2001;
		if (gclass36 != null)
		{
			writer.WriteEFTInventoryLogicOperationsSearchSuboperationDescriptor(gclass36);
			return;
		}
		GClass1995 gclass37 = target as GClass1995;
		if (gclass37 != null)
		{
			writer.WriteEFTInventoryLogicOperationsSplitToNowhereDescriptor(gclass37);
			return;
		}
		GClass1996 gclass38 = target as GClass1996;
		if (gclass38 != null)
		{
			writer.WriteEFTInventoryLogicOperationsTransferFromNowhereDescriptor(gclass38);
			return;
		}
		InventoryDescriptorClass inventoryDescriptorClass = target as InventoryDescriptorClass;
		if (inventoryDescriptorClass != null)
		{
			writer.WriteEFTItemDescriptor(inventoryDescriptorClass);
			return;
		}
		GClass1924 gclass39 = target as GClass1924;
		if (gclass39 != null)
		{
			writer.WriteEFTItemInfoDescriptor(gclass39);
			return;
		}
		GClass1918 gclass40 = target as GClass1918;
		if (gclass40 != null)
		{
			writer.WriteEFTItemInGridDescriptor(gclass40);
			return;
		}
		GClass1946 gclass41 = target as GClass1946;
		if (gclass41 != null)
		{
			writer.WriteEFTJsonCorpseDescriptor(gclass41);
			return;
		}
		GClass1945 gclass42 = target as GClass1945;
		if (gclass42 != null)
		{
			writer.WriteEFTJsonLootItemDescriptor(gclass42);
			return;
		}
		GClass1940 gclass43 = target as GClass1940;
		if (gclass43 != null)
		{
			writer.WriteEFTKeyComponentDescriptor(gclass43);
			return;
		}
		GClass1928 gclass44 = target as GClass1928;
		if (gclass44 != null)
		{
			writer.WriteEFTLightComponentDescriptor(gclass44);
			return;
		}
		GClass1972 gclass45 = target as GClass1972;
		if (gclass45 != null)
		{
			writer.WriteEFTLoadMagOperationDescriptor(gclass45);
			return;
		}
		GClass1929 gclass46 = target as GClass1929;
		if (gclass46 != null)
		{
			writer.WriteEFTLockableComponentDescriptor(gclass46);
			return;
		}
		GClass1947 gclass47 = target as GClass1947;
		if (gclass47 != null)
		{
			writer.WriteEFTLootDataDescriptor(gclass47);
			return;
		}
		GClass1917 gclass48 = target as GClass1917;
		if (gclass48 != null)
		{
			writer.WriteEFTMalfunctionDescriptor(gclass48);
			return;
		}
		GClass1930 gclass49 = target as GClass1930;
		if (gclass49 != null)
		{
			writer.WriteEFTMapComponentDescriptor(gclass49);
			return;
		}
		GClass1931 gclass50 = target as GClass1931;
		if (gclass50 != null)
		{
			writer.WriteEFTMedKitComponentDescriptor(gclass50);
			return;
		}
		MergeDescriptorClass mergeDescriptorClass = target as MergeDescriptorClass;
		if (mergeDescriptorClass != null)
		{
			writer.WriteEFTMergeOperationDescriptor(mergeDescriptorClass);
			return;
		}
		MoveDescriptorClass moveDescriptorClass = target as MoveDescriptorClass;
		if (moveDescriptorClass != null)
		{
			writer.WriteEFTMoveOperationDescriptor(moveDescriptorClass);
			return;
		}
		GClass1921 gclass51 = target as GClass1921;
		if (gclass51 != null)
		{
			writer.WriteEFTNestedItemDescriptor(gclass51);
			return;
		}
		GClass3107 gclass52 = target as GClass3107;
		if (gclass52 != null)
		{
			writer.WriteEFTNotesNote(gclass52);
			return;
		}
		NotesManagerClass.GClass3109 gclass53 = target as NotesManagerClass.GClass3109;
		if (gclass53 != null)
		{
			writer.WriteEFTNotesNotesManagerNotesDescriptor(gclass53);
			return;
		}
		GClass1982 gclass54 = target as GClass1982;
		if (gclass54 != null)
		{
			writer.WriteEFTOperateStationaryWeaponOperationDescriptor(gclass54);
			return;
		}
		GClass1951 gclass55 = target as GClass1951;
		if (gclass55 != null)
		{
			writer.WriteEFTOwnerItselfDescriptor(gclass55);
			return;
		}
		GClass1976 gclass56 = target as GClass1976;
		if (gclass56 != null)
		{
			writer.WriteEFTPlantTripwireOperationDescriptor(gclass56);
			return;
		}
		GClass2214 gclass57 = target as GClass2214;
		if (gclass57 != null)
		{
			writer.WriteEFTPlayerVisualRepresentationDescriptor(gclass57);
			return;
		}
		GClass1926 gclass58 = target as GClass1926;
		if (gclass58 != null)
		{
			writer.WriteEFTPoisonComponentDescriptor(gclass58);
			return;
		}
		GClass2660 gclass59 = target as GClass2660;
		if (gclass59 != null)
		{
			writer.WriteEFTPrestigePrestigeStatusData(gclass59);
			return;
		}
		Profile.ProfileHealthClass profileHealthClass = target as Profile.ProfileHealthClass;
		if (profileHealthClass != null)
		{
			writer.WriteEFTProfileHealthInfo(profileHealthClass);
			return;
		}
		Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass = target as Profile.ProfileHealthClass.ProfileBodyPartHealthClass;
		if (profileBodyPartHealthClass != null)
		{
			writer.WriteEFTProfileHealthInfoBodyPartInfo(profileBodyPartHealthClass);
			return;
		}
		Profile.ProfileHealthClass.GClass2206 gclass60 = target as Profile.ProfileHealthClass.GClass2206;
		if (gclass60 != null)
		{
			writer.WriteEFTProfileHealthInfoEffectInfo(gclass60);
			return;
		}
		Profile.ProfileHealthClass.ValueInfo valueInfo = target as Profile.ProfileHealthClass.ValueInfo;
		if (valueInfo != null)
		{
			writer.WriteEFTProfileHealthInfoValueInfo(valueInfo);
			return;
		}
		Profile.GClass2209 gclass61 = target as Profile.GClass2209;
		if (gclass61 != null)
		{
			writer.WriteEFTProfileMoneyTransferLimitData(gclass61);
			return;
		}
		Profile.GClass2208 gclass62 = target as Profile.GClass2208;
		if (gclass62 != null)
		{
			writer.WriteEFTProfileUnlockedInfo(gclass62);
			return;
		}
		GClass2222 gclass63 = target as GClass2222;
		if (gclass63 != null)
		{
			writer.WriteEFTProfileBanDescriptor(gclass63);
			return;
		}
		CompleteProfileDescriptorClass completeProfileDescriptorClass = target as CompleteProfileDescriptorClass;
		if (completeProfileDescriptorClass != null)
		{
			writer.WriteEFTProfileDescriptor(completeProfileDescriptorClass);
			return;
		}
		ProfileInfoClass profileInfoClass = target as ProfileInfoClass;
		if (profileInfoClass != null)
		{
			writer.WriteEFTProfileInfoDescriptor(profileInfoClass);
			return;
		}
		ProfileInfoSettingsClass profileInfoSettingsClass = target as ProfileInfoSettingsClass;
		if (profileInfoSettingsClass != null)
		{
			writer.WriteEFTProfileSettings(profileInfoSettingsClass);
			return;
		}
		ProfileEftStatsClass profileEftStatsClass = target as ProfileEftStatsClass;
		if (profileEftStatsClass != null)
		{
			writer.WriteEFTProfileStatsDescriptor(profileEftStatsClass);
			return;
		}
		ProfileStatsClass profileStatsClass = target as ProfileStatsClass;
		if (profileStatsClass != null)
		{
			writer.WriteEFTProfileStatsSeparatorDescriptor(profileStatsClass);
			return;
		}
		GClass1991 gclass64 = target as GClass1991;
		if (gclass64 != null)
		{
			writer.WriteEFTQuestAcceptDescriptor(gclass64);
			return;
		}
		GClass1992 gclass65 = target as GClass1992;
		if (gclass65 != null)
		{
			writer.WriteEFTQuestFinishDescriptor(gclass65);
			return;
		}
		GClass1993 gclass66 = target as GClass1993;
		if (gclass66 != null)
		{
			writer.WriteEFTQuestHandoverDescriptor(gclass66);
			return;
		}
		QuestDataClass questDataClass = target as QuestDataClass;
		if (questDataClass != null)
		{
			writer.WriteEFTQuestsQuestStatusData(questDataClass);
			return;
		}
		GClass1943 gclass67 = target as GClass1943;
		if (gclass67 != null)
		{
			writer.WriteEFTRecodableComponentDescriptor(gclass67);
			return;
		}
		GClass1977 gclass68 = target as GClass1977;
		if (gclass68 != null)
		{
			writer.WriteEFTRemoveOperationDescriptor(gclass68);
			return;
		}
		GClass1932 gclass69 = target as GClass1932;
		if (gclass69 != null)
		{
			writer.WriteEFTRepairableComponentDescriptor(gclass69);
			return;
		}
		GClass1942 gclass70 = target as GClass1942;
		if (gclass70 != null)
		{
			writer.WriteEFTRepairEnhancementComponentDescriptor(gclass70);
			return;
		}
		GClass1941 gclass71 = target as GClass1941;
		if (gclass71 != null)
		{
			writer.WriteEFTRepairKitComponentDescriptor(gclass71);
			return;
		}
		GClass1927 gclass72 = target as GClass1927;
		if (gclass72 != null)
		{
			writer.WriteEFTResourceItemComponentDescriptor(gclass72);
			return;
		}
		SceneResourceKey sceneResourceKey = target as SceneResourceKey;
		if (sceneResourceKey != null)
		{
			writer.WriteEFTSceneResourceKey(sceneResourceKey);
			return;
		}
		ResourceKey resourceKey = target as ResourceKey;
		if (resourceKey != null)
		{
			writer.WriteEFTResourceKey(resourceKey);
			return;
		}
		GClass1978 gclass73 = target as GClass1978;
		if (gclass73 != null)
		{
			writer.WriteEFTSetDialogProgressOperationDescriptor(gclass73);
			return;
		}
		GClass1979 gclass74 = target as GClass1979;
		if (gclass74 != null)
		{
			writer.WriteEFTSetupItemOperationDescriptor(gclass74);
			return;
		}
		GClass1980 gclass75 = target as GClass1980;
		if (gclass75 != null)
		{
			writer.WriteEFTSetVariableOperationDescriptor(gclass75);
			return;
		}
		GClass1916 gclass76 = target as GClass1916;
		if (gclass76 != null)
		{
			writer.WriteEFTShellTemplateDescriptor(gclass76);
			return;
		}
		GClass1933 gclass77 = target as GClass1933;
		if (gclass77 != null)
		{
			writer.WriteEFTSightComponentDescriptor(gclass77);
			return;
		}
		SkillsDescriptorClass skillsDescriptorClass = target as SkillsDescriptorClass;
		if (skillsDescriptorClass != null)
		{
			writer.WriteEFTSkillsDescriptor(skillsDescriptorClass);
			return;
		}
		SkillsDescriptorClass.GClass2226 gclass78 = target as SkillsDescriptorClass.GClass2226;
		if (gclass78 != null)
		{
			writer.WriteEFTSkillsDescriptorMasteringInfoDescriptor(gclass78);
			return;
		}
		SkillsDescriptorClass.GClass2225 gclass79 = target as SkillsDescriptorClass.GClass2225;
		if (gclass79 != null)
		{
			writer.WriteEFTSkillsDescriptorSkillInfoDescriptor(gclass79);
			return;
		}
		GClass1915 gclass80 = target as GClass1915;
		if (gclass80 != null)
		{
			writer.WriteEFTSlotDescriptor(gclass80);
			return;
		}
		GClass1952 gclass81 = target as GClass1952;
		if (gclass81 != null)
		{
			writer.WriteEFTSlotItemAddressDescriptor(gclass81);
			return;
		}
		SplitDescriptorClass splitDescriptorClass = target as SplitDescriptorClass;
		if (splitDescriptorClass != null)
		{
			writer.WriteEFTSplitOperationDescriptor(splitDescriptorClass);
			return;
		}
		GClass1920 gclass82 = target as GClass1920;
		if (gclass82 != null)
		{
			writer.WriteEFTStackSlotDescriptor(gclass82);
			return;
		}
		GClass1953 gclass83 = target as GClass1953;
		if (gclass83 != null)
		{
			writer.WriteEFTStackSlotItemAddressDescriptor(gclass83);
			return;
		}
		GClass1983 gclass84 = target as GClass1983;
		if (gclass84 != null)
		{
			writer.WriteEFTSwapOperationDescriptor(gclass84);
			return;
		}
		GClass1939 gclass85 = target as GClass1939;
		if (gclass85 != null)
		{
			writer.WriteEFTTagComponentDescriptor(gclass85);
			return;
		}
		TagDescriptorClass tagDescriptorClass = target as TagDescriptorClass;
		if (tagDescriptorClass != null)
		{
			writer.WriteEFTTagOperationDescriptor(tagDescriptorClass);
			return;
		}
		GClass2227 gclass86 = target as GClass2227;
		if (gclass86 != null)
		{
			writer.WriteEFTTaskConditionCounterDescriptor(gclass86);
			return;
		}
		ThrowDescriptorClass throwDescriptorClass = target as ThrowDescriptorClass;
		if (throwDescriptorClass != null)
		{
			writer.WriteEFTThrowOperationDescriptor(throwDescriptorClass);
			return;
		}
		GClass1934 gclass87 = target as GClass1934;
		if (gclass87 != null)
		{
			writer.WriteEFTTogglableComponentDescriptor(gclass87);
			return;
		}
		GClass1986 gclass88 = target as GClass1986;
		if (gclass88 != null)
		{
			writer.WriteEFTToggleOperationDescriptor(gclass88);
			return;
		}
		TraderInfoClass traderInfoClass = target as TraderInfoClass;
		if (traderInfoClass != null)
		{
			writer.WriteEFTTraderInfoDescriptor(traderInfoClass);
			return;
		}
		TraderServicesClass traderServicesClass = target as TraderServicesClass;
		if (traderServicesClass != null)
		{
			writer.WriteEFTTraderServiceAvailabilityData(traderServicesClass);
			return;
		}
		GClass1987 gclass89 = target as GClass1987;
		if (gclass89 != null)
		{
			writer.WriteEFTTransferOperationDescriptor(gclass89);
			return;
		}
		GClass1988 gclass90 = target as GClass1988;
		if (gclass90 != null)
		{
			writer.WriteEFTUnbindItemOperationDescriptor(gclass90);
			return;
		}
		GClass1973 gclass91 = target as GClass1973;
		if (gclass91 != null)
		{
			writer.WriteEFTUnloadMagOperationDescriptor(gclass91);
			return;
		}
		GClass2201 gclass92 = target as GClass2201;
		if (gclass92 != null)
		{
			writer.WriteEFTVictimStats(gclass92);
			return;
		}
		GClass1989 gclass93 = target as GClass1989;
		if (gclass93 != null)
		{
			writer.WriteEFTWeaponRechamberOperationDescriptor(gclass93);
			return;
		}
		InsuredItemClass insuredItemClass = target as InsuredItemClass;
		if (insuredItemClass != null)
		{
			writer.WriteJsonTypeInsuredProfileItems(insuredItemClass);
			return;
		}
		GClass1410 gclass94 = target as GClass1410;
		if (gclass94 != null)
		{
			writer.WriteJsonTypePlayerInfo(gclass94);
			return;
		}
		WeightedLootPointSpawnPosition weightedLootPointSpawnPosition = target as WeightedLootPointSpawnPosition;
		if (weightedLootPointSpawnPosition == null)
		{
			return;
		}
		writer.WriteWeightedLootPointSpawnPosition(weightedLootPointSpawnPosition);
	}

	// Token: 0x0600DF14 RID: 57108 RVA: 0x0058EFE4 File Offset: 0x0058D1E4
	public static T ReadPolymorph<T>(this EFTReaderClass reader) where T : class
	{
		byte b = reader.ReadByte();
		if ((int)b == GClass3695.List_0.Count)
		{
			return default(T);
		}
		switch (b)
		{
		case 0:
			return reader.ReadAggressorStats() as T;
		case 1:
			return reader.ReadClassQuaternion() as T;
		case 2:
			return reader.ReadClassTransformSync() as T;
		case 3:
			return reader.ReadClassVector3() as T;
		case 4:
			return reader.ReadEFTAddNoteOperationDescriptor() as T;
		case 5:
			return reader.ReadEFTApplyKeyOperationDescriptor() as T;
		case 6:
			return reader.ReadEFTBindItemOperationDescriptor() as T;
		case 7:
			return reader.ReadEFTBodyPartDamageHistoryDescriptor() as T;
		case 8:
			return reader.ReadEFTBonusDescriptor() as T;
		case 9:
			return reader.ReadEFTCheckMagazineOperationDescriptor() as T;
		case 10:
			return reader.ReadEFTContainerDescriptor() as T;
		case 11:
			return reader.ReadEFTCounterCollectionDescriptor() as T;
		case 12:
			return reader.ReadEFTCounterCollectionItemDescriptor() as T;
		case 13:
			return reader.ReadEFTCreateMapMarkerOperationDescriptor() as T;
		case 14:
			return reader.ReadEFTCultistAmuletComponentDescriptor() as T;
		case 15:
			return reader.ReadEFTDamageHistoryDescriptor() as T;
		case 16:
			return reader.ReadEFTDamageStatsDescriptor() as T;
		case 17:
			return reader.ReadEFTDeathCause() as T;
		case 18:
			return reader.ReadEFTDeleteMapMarkerOperationDescriptor() as T;
		case 19:
			return reader.ReadEFTDeleteNoteOperationDescriptor() as T;
		case 20:
			return reader.ReadEFTDestroyedItem() as T;
		case 21:
			return reader.ReadEFTDogTagComponentDescriptor() as T;
		case 22:
			return reader.ReadEFTDroppedItem() as T;
		case 23:
			return reader.ReadEFTEditMapMarkerOperationDescriptor() as T;
		case 24:
			return reader.ReadEFTEditNoteOperationDescriptor() as T;
		case 25:
			return reader.ReadEFTExamineMalfTypeOperationDescriptor() as T;
		case 26:
			return reader.ReadEFTExamineMalfunctionOperationDescriptor() as T;
		case 27:
			return reader.ReadEFTExamineOperationDescriptor() as T;
		case 28:
			return reader.ReadEFTFaceShieldComponentDescriptor() as T;
		case 29:
			return reader.ReadEFTFaceshieldMarkOperationDescriptor() as T;
		case 30:
			return reader.ReadEFTFireModeComponentDescriptor() as T;
		case 31:
			return reader.ReadEFTFoldableComponentDescriptor() as T;
		case 32:
			return reader.ReadEFTFoldOperationDescriptor() as T;
		case 33:
			return reader.ReadEFTFoodDrinkComponentDescriptor() as T;
		case 34:
			return reader.ReadEFTFoundInRaidItem() as T;
		case 35:
			return reader.ReadEFTGridDescriptor() as T;
		case 36:
			return reader.ReadEFTGridItemAddressDescriptor() as T;
		case 37:
			return reader.ReadEFTInventoryDescriptor() as T;
		case 38:
			return reader.ReadEFTInventoryEquipmentDescriptor() as T;
		case 39:
			return reader.ReadEFTInventoryLogicMapMarker() as T;
		case 40:
			return reader.ReadEFTInventoryLogicOperationsAddToWishlistOperationDescriptor() as T;
		case 41:
			return reader.ReadEFTInventoryLogicOperationsChangeItemsOperationDescriptor() as T;
		case 42:
			return reader.ReadEFTInventoryLogicOperationsChangeWishlistItemCategoryOperationDescriptor() as T;
		case 43:
			return reader.ReadEFTInventoryLogicOperationsPurchaseTraderServiceOperationDescriptor() as T;
		case 44:
			return reader.ReadEFTInventoryLogicOperationsRemoveFromWishlistOperationDescriptor() as T;
		case 45:
			return reader.ReadEFTInventoryLogicOperationsSearchContentOperationDescriptor() as T;
		case 46:
			return reader.ReadEFTInventoryLogicOperationsSearchSuboperationDescriptor() as T;
		case 47:
			return reader.ReadEFTInventoryLogicOperationsSplitToNowhereDescriptor() as T;
		case 48:
			return reader.ReadEFTInventoryLogicOperationsTransferFromNowhereDescriptor() as T;
		case 50:
			return reader.ReadEFTItemDescriptor() as T;
		case 51:
			return reader.ReadEFTItemInfoDescriptor() as T;
		case 53:
			return reader.ReadEFTItemInGridDescriptor() as T;
		case 54:
			return reader.ReadEFTJsonCorpseDescriptor() as T;
		case 55:
			return reader.ReadEFTJsonLootItemDescriptor() as T;
		case 56:
			return reader.ReadEFTKeyComponentDescriptor() as T;
		case 57:
			return reader.ReadEFTLightComponentDescriptor() as T;
		case 58:
			return reader.ReadEFTLoadMagOperationDescriptor() as T;
		case 60:
			return reader.ReadEFTLockableComponentDescriptor() as T;
		case 61:
			return reader.ReadEFTLootDataDescriptor() as T;
		case 63:
			return reader.ReadEFTMalfunctionDescriptor() as T;
		case 64:
			return reader.ReadEFTMapComponentDescriptor() as T;
		case 65:
			return reader.ReadEFTMedKitComponentDescriptor() as T;
		case 66:
			return reader.ReadEFTMergeOperationDescriptor() as T;
		case 67:
			return reader.ReadEFTMoveOperationDescriptor() as T;
		case 68:
			return reader.ReadEFTNestedItemDescriptor() as T;
		case 69:
			return reader.ReadEFTNotesNote() as T;
		case 70:
			return reader.ReadEFTNotesNotesManagerNotesDescriptor() as T;
		case 71:
			return reader.ReadEFTOperateStationaryWeaponOperationDescriptor() as T;
		case 72:
			return reader.ReadEFTOwnerItselfDescriptor() as T;
		case 73:
			return reader.ReadEFTPlantTripwireOperationDescriptor() as T;
		case 74:
			return reader.ReadEFTPlayerVisualRepresentationDescriptor() as T;
		case 75:
			return reader.ReadEFTPoisonComponentDescriptor() as T;
		case 76:
			return reader.ReadEFTPrestigePrestigeStatusData() as T;
		case 77:
			return reader.ReadEFTProfileHealthInfo() as T;
		case 78:
			return reader.ReadEFTProfileHealthInfoBodyPartInfo() as T;
		case 79:
			return reader.ReadEFTProfileHealthInfoEffectInfo() as T;
		case 80:
			return reader.ReadEFTProfileHealthInfoValueInfo() as T;
		case 81:
			return reader.ReadEFTProfileMoneyTransferLimitData() as T;
		case 82:
			return reader.ReadEFTProfileUnlockedInfo() as T;
		case 83:
			return reader.ReadEFTProfileBanDescriptor() as T;
		case 84:
			return reader.ReadEFTProfileDescriptor() as T;
		case 85:
			return reader.ReadEFTProfileInfoDescriptor() as T;
		case 86:
			return reader.ReadEFTProfileSettings() as T;
		case 87:
			return reader.ReadEFTProfileStatsDescriptor() as T;
		case 88:
			return reader.ReadEFTProfileStatsSeparatorDescriptor() as T;
		case 89:
			return reader.ReadEFTQuestAcceptDescriptor() as T;
		case 90:
			return reader.ReadEFTQuestFinishDescriptor() as T;
		case 91:
			return reader.ReadEFTQuestHandoverDescriptor() as T;
		case 93:
			return reader.ReadEFTQuestsQuestStatusData() as T;
		case 94:
			return reader.ReadEFTRecodableComponentDescriptor() as T;
		case 95:
			return reader.ReadEFTRemoveOperationDescriptor() as T;
		case 96:
			return reader.ReadEFTRepairableComponentDescriptor() as T;
		case 97:
			return reader.ReadEFTRepairEnhancementComponentDescriptor() as T;
		case 98:
			return reader.ReadEFTRepairKitComponentDescriptor() as T;
		case 99:
			return reader.ReadEFTResourceItemComponentDescriptor() as T;
		case 100:
			return reader.ReadEFTSceneResourceKey() as T;
		case 101:
			return reader.ReadEFTResourceKey() as T;
		case 102:
			return reader.ReadEFTSetDialogProgressOperationDescriptor() as T;
		case 103:
			return reader.ReadEFTSetupItemOperationDescriptor() as T;
		case 104:
			return reader.ReadEFTSetVariableOperationDescriptor() as T;
		case 105:
			return reader.ReadEFTShellTemplateDescriptor() as T;
		case 106:
			return reader.ReadEFTSightComponentDescriptor() as T;
		case 107:
			return reader.ReadEFTSkillsDescriptor() as T;
		case 108:
			return reader.ReadEFTSkillsDescriptorMasteringInfoDescriptor() as T;
		case 109:
			return reader.ReadEFTSkillsDescriptorSkillInfoDescriptor() as T;
		case 110:
			return reader.ReadEFTSlotDescriptor() as T;
		case 111:
			return reader.ReadEFTSlotItemAddressDescriptor() as T;
		case 112:
			return reader.ReadEFTSplitOperationDescriptor() as T;
		case 113:
			return reader.ReadEFTStackSlotDescriptor() as T;
		case 114:
			return reader.ReadEFTStackSlotItemAddressDescriptor() as T;
		case 115:
			return reader.ReadEFTSwapOperationDescriptor() as T;
		case 116:
			return reader.ReadEFTTagComponentDescriptor() as T;
		case 117:
			return reader.ReadEFTTagOperationDescriptor() as T;
		case 118:
			return reader.ReadEFTTaskConditionCounterDescriptor() as T;
		case 119:
			return reader.ReadEFTThrowOperationDescriptor() as T;
		case 120:
			return reader.ReadEFTTogglableComponentDescriptor() as T;
		case 121:
			return reader.ReadEFTToggleOperationDescriptor() as T;
		case 122:
			return reader.ReadEFTTraderInfoDescriptor() as T;
		case 123:
			return reader.ReadEFTTraderServiceAvailabilityData() as T;
		case 124:
			return reader.ReadEFTTransferOperationDescriptor() as T;
		case 125:
			return reader.ReadEFTUnbindItemOperationDescriptor() as T;
		case 126:
			return reader.ReadEFTUnloadMagOperationDescriptor() as T;
		case 127:
			return reader.ReadEFTVictimStats() as T;
		case 128:
			return reader.ReadEFTWeaponRechamberOperationDescriptor() as T;
		case 129:
			return reader.ReadJsonTypeInsuredProfileItems() as T;
		case 130:
			return reader.ReadJsonTypePlayerInfo() as T;
		case 131:
			return reader.ReadWeightedLootPointSpawnPosition() as T;
		}
		return default(T);
	}

	// Token: 0x0600DF15 RID: 57109 RVA: 0x0058FAA4 File Offset: 0x0058DCA4
	public unsafe static T ReadEnum<T>(this EFTReaderClass reader) where T : struct, Enum
	{
		if (!reader.ReadBool())
		{
			int num = reader.ReadInt();
			return *Unsafe.As<int, T>(ref num);
		}
		int byteLength = GClass866<T>.ByteLength;
		long num2 = 0L;
		for (int i = 0; i < byteLength; i++)
		{
			byte b = reader.ReadByte();
			num2 <<= 8;
			num2 |= (long)((ulong)b);
		}
		return GClass866<T>.FromSerializationValue(num2);
	}

	// Token: 0x0600DF16 RID: 57110 RVA: 0x0058FB04 File Offset: 0x0058DD04
	public static void WriteEnum<T>(this EFTWriterClass writer, T value) where T : struct, Enum
	{
		bool flag = GClass866<T>.IsDefined(value);
		writer.WriteBool(flag);
		if (!flag)
		{
			writer.WriteInt(GClass866<T>.GetIntFromValue(value));
			return;
		}
		int byteLength = GClass866<T>.ByteLength;
		long num = GClass866<T>.ToSerializationValue(value);
		int num2 = 56;
		num <<= (8 - byteLength) * 8;
		for (int i = 0; i < byteLength; i++)
		{
			byte value2 = (byte)(num >> num2);
			writer.WriteByte(value2);
			num <<= 8;
		}
	}

	// Token: 0x0600DF17 RID: 57111 RVA: 0x0058FB70 File Offset: 0x0058DD70
	public static void WriteAggressorStats(this EFTWriterClass writer, GClass788 target)
	{
		writer.WriteString(target.AccountId);
		writer.WriteString(target.ProfileId);
		writer.WriteString(target.MainProfileNickname);
		writer.WriteString(target.Name);
		writer.WriteEnum(target.Side);
		writer.WriteInt(target.PrestigeLevel);
		writer.WriteEnum(target.ColliderType);
		writer.WriteString(target.WeaponName);
		writer.WriteEnum(target.Category);
		writer.WriteEnum(target.Role);
	}

	// Token: 0x0600DF18 RID: 57112 RVA: 0x0058FBF8 File Offset: 0x0058DDF8
	public static GClass788 ReadAggressorStats(this EFTReaderClass reader)
	{
		return new GClass788
		{
			AccountId = reader.ReadString(),
			ProfileId = reader.ReadString(),
			MainProfileNickname = reader.ReadString(),
			Name = reader.ReadString(),
			Side = reader.ReadEnum<EPlayerSide>(),
			PrestigeLevel = reader.ReadInt(),
			ColliderType = reader.ReadEnum<EBodyPartColliderType>(),
			WeaponName = reader.ReadString(),
			Category = reader.ReadEnum<EMemberCategory>(),
			Role = reader.ReadEnum<WildSpawnType>()
		};
	}

	// Token: 0x0600DF19 RID: 57113 RVA: 0x0020BCDA File Offset: 0x00209EDA
	public static void WriteClassQuaternion(this EFTWriterClass writer, ClassQuaternion target)
	{
		writer.WriteFloat(target.x);
		writer.WriteFloat(target.y);
		writer.WriteFloat(target.z);
		writer.WriteFloat(target.w);
	}

	// Token: 0x0600DF1A RID: 57114 RVA: 0x0020BD0C File Offset: 0x00209F0C
	public static ClassQuaternion ReadClassQuaternion(this EFTReaderClass reader)
	{
		return new ClassQuaternion
		{
			x = reader.ReadFloat(),
			y = reader.ReadFloat(),
			z = reader.ReadFloat(),
			w = reader.ReadFloat()
		};
	}

	// Token: 0x0600DF1B RID: 57115 RVA: 0x0020BD43 File Offset: 0x00209F43
	public static void WriteClassTransformSync(this EFTWriterClass writer, ClassTransformSync target)
	{
		writer.WriteClassVector3(target.Position);
		writer.WriteClassQuaternion(target.Rotation);
	}

	// Token: 0x0600DF1C RID: 57116 RVA: 0x0020BD5D File Offset: 0x00209F5D
	public static ClassTransformSync ReadClassTransformSync(this EFTReaderClass reader)
	{
		return new ClassTransformSync
		{
			Position = reader.ReadClassVector3(),
			Rotation = reader.ReadClassQuaternion()
		};
	}

	// Token: 0x0600DF1D RID: 57117 RVA: 0x0020BD7C File Offset: 0x00209F7C
	public static void WriteClassVector3(this EFTWriterClass writer, ClassVector3 target)
	{
		writer.WriteFloat(target.x);
		writer.WriteFloat(target.y);
		writer.WriteFloat(target.z);
	}

	// Token: 0x0600DF1E RID: 57118 RVA: 0x0020BDA2 File Offset: 0x00209FA2
	public static ClassVector3 ReadClassVector3(this EFTReaderClass reader)
	{
		return new ClassVector3
		{
			x = reader.ReadFloat(),
			y = reader.ReadFloat(),
			z = reader.ReadFloat()
		};
	}

	// Token: 0x0600DF1F RID: 57119 RVA: 0x0020BDCD File Offset: 0x00209FCD
	public static void WriteEFTAddNoteOperationDescriptor(this EFTWriterClass writer, AddNoteDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteEFTNotesNote(target.Note);
	}

	// Token: 0x0600DF20 RID: 57120 RVA: 0x0020BDF3 File Offset: 0x00209FF3
	public static AddNoteDescriptorClass ReadEFTAddNoteOperationDescriptor(this EFTReaderClass reader)
	{
		return new AddNoteDescriptorClass
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			Note = reader.ReadEFTNotesNote()
		};
	}

	// Token: 0x0600DF21 RID: 57121 RVA: 0x0020BE1E File Offset: 0x0020A01E
	public static void WriteEFTApplyKeyOperationDescriptor(this EFTWriterClass writer, ApplyKeyDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteString(target.TargetItemId);
	}

	// Token: 0x0600DF22 RID: 57122 RVA: 0x0020BE50 File Offset: 0x0020A050
	public static ApplyKeyDescriptorClass ReadEFTApplyKeyOperationDescriptor(this EFTReaderClass reader)
	{
		return new ApplyKeyDescriptorClass
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			TargetItemId = reader.ReadString()
		};
	}

	// Token: 0x0600DF23 RID: 57123 RVA: 0x0020BE87 File Offset: 0x0020A087
	public static void WriteEFTBindItemOperationDescriptor(this EFTWriterClass writer, GClass1959 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteEnum(target.Index);
	}

	// Token: 0x0600DF24 RID: 57124 RVA: 0x0020BEB9 File Offset: 0x0020A0B9
	public static GClass1959 ReadEFTBindItemOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1959
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			Index = reader.ReadEnum<EBoundItem>()
		};
	}

	// Token: 0x0600DF25 RID: 57125 RVA: 0x0058FC84 File Offset: 0x0058DE84
	public static void WriteEFTBodyPartDamageHistoryDescriptor(this EFTWriterClass writer, GClass2215 target)
	{
		writer.WriteInt(target.DamageList.Count);
		for (int i = 0; i < target.DamageList.Count; i++)
		{
			writer.WriteEFTDamageStatsDescriptor(target.DamageList[i]);
		}
	}

	// Token: 0x0600DF26 RID: 57126 RVA: 0x0058FCCC File Offset: 0x0058DECC
	public static GClass2215 ReadEFTBodyPartDamageHistoryDescriptor(this EFTReaderClass reader)
	{
		GClass2215 gclass = new GClass2215();
		int num = reader.ReadInt();
		gclass.DamageList = new List<GClass2217>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.DamageList.Add(reader.ReadEFTDamageStatsDescriptor());
		}
		return gclass;
	}

	// Token: 0x0600DF27 RID: 57127 RVA: 0x0058FD10 File Offset: 0x0058DF10
	public static void WriteEFTBonusDescriptor(this EFTWriterClass writer, ProfileBonusesClass target)
	{
		writer.WriteEnum(target.BonusType);
		writer.WriteMongoId(target.Id);
		writer.WriteDouble(target.Value);
		writer.WriteBool(target.IsVisible);
		writer.WriteBool(target.Passive);
		writer.WriteBool(target.Production);
		writer.WriteString(target.Icon);
		if (target.Filters != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.Filters.Count);
			for (int i = 0; i < target.Filters.Count; i++)
			{
				writer.WriteMongoId(target.Filters[i]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.SkillType != null)
		{
			writer.WriteBool(true);
			writer.WriteEnum(target.SkillType.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.SkillName != null)
		{
			writer.WriteBool(true);
			writer.WriteEnum(target.SkillName.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.TemplateId != null)
		{
			writer.WriteBool(true);
			writer.WriteMongoId(target.TemplateId.Value);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DF28 RID: 57128 RVA: 0x0058FE4C File Offset: 0x0058E04C
	public static ProfileBonusesClass ReadEFTBonusDescriptor(this EFTReaderClass reader)
	{
		ProfileBonusesClass profileBonusesClass = new ProfileBonusesClass();
		profileBonusesClass.BonusType = reader.ReadEnum<EBonusType>();
		profileBonusesClass.Id = reader.ReadMongoId();
		profileBonusesClass.Value = reader.ReadDouble();
		profileBonusesClass.IsVisible = reader.ReadBool();
		profileBonusesClass.Passive = reader.ReadBool();
		profileBonusesClass.Production = reader.ReadBool();
		profileBonusesClass.Icon = reader.ReadString();
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			profileBonusesClass.Filters = new List<MongoID>(num);
			for (int i = 0; i < num; i++)
			{
				profileBonusesClass.Filters.Add(reader.ReadMongoId());
			}
		}
		if (reader.ReadBool())
		{
			profileBonusesClass.SkillType = new ESkillClass?(reader.ReadEnum<ESkillClass>());
		}
		if (reader.ReadBool())
		{
			profileBonusesClass.SkillName = new ESkillId?(reader.ReadEnum<ESkillId>());
		}
		if (reader.ReadBool())
		{
			profileBonusesClass.TemplateId = new MongoID?(reader.ReadMongoId());
		}
		return profileBonusesClass;
	}

	// Token: 0x0600DF29 RID: 57129 RVA: 0x0020BEF0 File Offset: 0x0020A0F0
	public static void WriteEFTCheckMagazineOperationDescriptor(this EFTWriterClass writer, CheckMagazineDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.ItemId);
		writer.WriteBool(target.CheckStatus);
		writer.WriteByte(target.SkillLevel);
	}

	// Token: 0x0600DF2A RID: 57130 RVA: 0x0058FF38 File Offset: 0x0058E138
	public static CheckMagazineDescriptorClass ReadEFTCheckMagazineOperationDescriptor(this EFTReaderClass reader)
	{
		return new CheckMagazineDescriptorClass
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId(),
			CheckStatus = reader.ReadBool(),
			SkillLevel = reader.ReadByte()
		};
	}

	// Token: 0x0600DF2B RID: 57131 RVA: 0x0020BF2E File Offset: 0x0020A12E
	public static void WriteEFTContainerDescriptor(this EFTWriterClass writer, GClass1949 target)
	{
		if (target.ParentId != null)
		{
			writer.WriteBool(true);
			writer.WriteMongoId(target.ParentId.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteString(target.ContainerId);
	}

	// Token: 0x0600DF2C RID: 57132 RVA: 0x0058FF88 File Offset: 0x0058E188
	public static GClass1949 ReadEFTContainerDescriptor(this EFTReaderClass reader)
	{
		GClass1949 gclass = new GClass1949();
		if (reader.ReadBool())
		{
			gclass.ParentId = new MongoID?(reader.ReadMongoId());
		}
		gclass.ContainerId = reader.ReadString();
		return gclass;
	}

	// Token: 0x0600DF2D RID: 57133 RVA: 0x0058FFC4 File Offset: 0x0058E1C4
	public static void WriteEFTCounterCollectionDescriptor(this EFTWriterClass writer, GClass2219 target)
	{
		writer.WriteInt(target.Items.Count);
		for (int i = 0; i < target.Items.Count; i++)
		{
			writer.WriteEFTCounterCollectionItemDescriptor(target.Items[i]);
		}
	}

	// Token: 0x0600DF2E RID: 57134 RVA: 0x0059000C File Offset: 0x0058E20C
	public static GClass2219 ReadEFTCounterCollectionDescriptor(this EFTReaderClass reader)
	{
		GClass2219 gclass = new GClass2219();
		int num = reader.ReadInt();
		gclass.Items = new List<GClass2218>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.Items.Add(reader.ReadEFTCounterCollectionItemDescriptor());
		}
		return gclass;
	}

	// Token: 0x0600DF2F RID: 57135 RVA: 0x00590050 File Offset: 0x0058E250
	public static void WriteEFTCounterCollectionItemDescriptor(this EFTWriterClass writer, GClass2218 target)
	{
		writer.WriteInt(target.Key.Count);
		for (int i = 0; i < target.Key.Count; i++)
		{
			writer.WriteString(target.Key[i]);
		}
		writer.WriteLong(target.Value);
	}

	// Token: 0x0600DF30 RID: 57136 RVA: 0x005900A4 File Offset: 0x0058E2A4
	public static GClass2218 ReadEFTCounterCollectionItemDescriptor(this EFTReaderClass reader)
	{
		GClass2218 gclass = new GClass2218();
		int num = reader.ReadInt();
		gclass.Key = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.Key.Add(reader.ReadString());
		}
		gclass.Value = reader.ReadLong();
		return gclass;
	}

	// Token: 0x0600DF31 RID: 57137 RVA: 0x0020BF6A File Offset: 0x0020A16A
	public static void WriteEFTCreateMapMarkerOperationDescriptor(this EFTWriterClass writer, CreateMapMarkerDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.MapItemId);
		writer.WriteEFTInventoryLogicMapMarker(target.MapMarker);
	}

	// Token: 0x0600DF32 RID: 57138 RVA: 0x0020BF9C File Offset: 0x0020A19C
	public static CreateMapMarkerDescriptorClass ReadEFTCreateMapMarkerOperationDescriptor(this EFTReaderClass reader)
	{
		return new CreateMapMarkerDescriptorClass
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			MapItemId = reader.ReadString(),
			MapMarker = reader.ReadEFTInventoryLogicMapMarker()
		};
	}

	// Token: 0x0600DF33 RID: 57139 RVA: 0x0020BFD3 File Offset: 0x0020A1D3
	public static void WriteEFTCultistAmuletComponentDescriptor(this EFTWriterClass writer, GClass1944 target)
	{
		writer.WriteInt(target.NumberOfUsages);
	}

	// Token: 0x0600DF34 RID: 57140 RVA: 0x0020BFE1 File Offset: 0x0020A1E1
	public static GClass1944 ReadEFTCultistAmuletComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1944
		{
			NumberOfUsages = reader.ReadInt()
		};
	}

	// Token: 0x0600DF35 RID: 57141 RVA: 0x005900F4 File Offset: 0x0058E2F4
	public static void WriteEFTDamageHistoryDescriptor(this EFTWriterClass writer, GClass2216 target)
	{
		writer.WriteEnum(target.LethalDamagePart);
		if (target.LethalDamage != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTDamageStatsDescriptor(target.LethalDamage);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteInt(target.BodyParts.Count);
		foreach (KeyValuePair<EBodyPart, GClass2215> keyValuePair in target.BodyParts)
		{
			writer.WriteEnum(keyValuePair.Key);
			writer.WriteEFTBodyPartDamageHistoryDescriptor(keyValuePair.Value);
		}
	}

	// Token: 0x0600DF36 RID: 57142 RVA: 0x0059019C File Offset: 0x0058E39C
	public static GClass2216 ReadEFTDamageHistoryDescriptor(this EFTReaderClass reader)
	{
		GClass2216 gclass = new GClass2216();
		gclass.LethalDamagePart = reader.ReadEnum<EBodyPart>();
		if (reader.ReadBool())
		{
			gclass.LethalDamage = reader.ReadEFTDamageStatsDescriptor();
		}
		int num = reader.ReadInt();
		gclass.BodyParts = new Dictionary<EBodyPart, GClass2215>();
		for (int i = 0; i < num; i++)
		{
			gclass.BodyParts[reader.ReadEnum<EBodyPart>()] = reader.ReadEFTBodyPartDamageHistoryDescriptor();
		}
		return gclass;
	}

	// Token: 0x0600DF37 RID: 57143 RVA: 0x00590208 File Offset: 0x0058E408
	public static void WriteEFTDamageStatsDescriptor(this EFTWriterClass writer, GClass2217 target)
	{
		writer.WriteFloat(target.Amount);
		writer.WriteEnum(target.Type);
		writer.WriteString(target.SourceId);
		if (target.OverDamageFrom != null)
		{
			writer.WriteBool(true);
			writer.WriteEnum(target.OverDamageFrom.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteBool(target.Blunt);
		writer.WriteFloat(target.ImpactsCount);
	}

	// Token: 0x0600DF38 RID: 57144 RVA: 0x00590280 File Offset: 0x0058E480
	public static GClass2217 ReadEFTDamageStatsDescriptor(this EFTReaderClass reader)
	{
		GClass2217 gclass = new GClass2217();
		gclass.Amount = reader.ReadFloat();
		gclass.Type = reader.ReadEnum<EDamageType>();
		gclass.SourceId = reader.ReadString();
		if (reader.ReadBool())
		{
			gclass.OverDamageFrom = new EBodyPart?(reader.ReadEnum<EBodyPart>());
		}
		gclass.Blunt = reader.ReadBool();
		gclass.ImpactsCount = reader.ReadFloat();
		return gclass;
	}

	// Token: 0x0600DF39 RID: 57145 RVA: 0x0020BFF4 File Offset: 0x0020A1F4
	public static void WriteEFTDeathCause(this EFTWriterClass writer, GClass2199 target)
	{
		writer.WriteEnum(target.DamageType);
		writer.WriteEnum(target.Side);
		writer.WriteEnum(target.Role);
		writer.WriteString(target.WeaponId);
	}

	// Token: 0x0600DF3A RID: 57146 RVA: 0x0020C026 File Offset: 0x0020A226
	public static GClass2199 ReadEFTDeathCause(this EFTReaderClass reader)
	{
		return new GClass2199
		{
			DamageType = reader.ReadEnum<EDamageType>(),
			Side = reader.ReadEnum<EPlayerSide>(),
			Role = reader.ReadEnum<WildSpawnType>(),
			WeaponId = reader.ReadString()
		};
	}

	// Token: 0x0600DF3B RID: 57147 RVA: 0x0020C05D File Offset: 0x0020A25D
	public static void WriteEFTDeleteMapMarkerOperationDescriptor(this EFTWriterClass writer, GClass1962 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.MapItemId);
		writer.WriteInt(target.X);
		writer.WriteInt(target.Y);
	}

	// Token: 0x0600DF3C RID: 57148 RVA: 0x005902EC File Offset: 0x0058E4EC
	public static GClass1962 ReadEFTDeleteMapMarkerOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1962
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			MapItemId = reader.ReadString(),
			X = reader.ReadInt(),
			Y = reader.ReadInt()
		};
	}

	// Token: 0x0600DF3D RID: 57149 RVA: 0x0020C09B File Offset: 0x0020A29B
	public static void WriteEFTDeleteNoteOperationDescriptor(this EFTWriterClass writer, GClass1963 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteInt(target.Index);
	}

	// Token: 0x0600DF3E RID: 57150 RVA: 0x0020C0C1 File Offset: 0x0020A2C1
	public static GClass1963 ReadEFTDeleteNoteOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1963
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			Index = reader.ReadInt()
		};
	}

	// Token: 0x0600DF3F RID: 57151 RVA: 0x0020C0EC File Offset: 0x0020A2EC
	public static void WriteEFTDestroyedItem(this EFTWriterClass writer, GClass1955 target)
	{
		writer.WriteMongoId(target.ItemId);
		writer.WriteInt(target.NumberToDestroy);
		writer.WriteInt(target.NumberToPreserve);
	}

	// Token: 0x0600DF40 RID: 57152 RVA: 0x0020C112 File Offset: 0x0020A312
	public static GClass1955 ReadEFTDestroyedItem(this EFTReaderClass reader)
	{
		return new GClass1955
		{
			ItemId = reader.ReadMongoId(),
			NumberToDestroy = reader.ReadInt(),
			NumberToPreserve = reader.ReadInt()
		};
	}

	// Token: 0x0600DF41 RID: 57153 RVA: 0x0059033C File Offset: 0x0058E53C
	public static void WriteEFTDogTagComponentDescriptor(this EFTWriterClass writer, GClass1938 target)
	{
		writer.WriteString(target.AccountId);
		writer.WriteString(target.ProfileId);
		writer.WriteString(target.Nickname);
		writer.WriteEnum(target.Side);
		writer.WriteInt(target.Level);
		writer.WriteDouble(target.Time);
		writer.WriteString(target.Status);
		writer.WriteString(target.KillerAccountId);
		writer.WriteString(target.KillerProfileId);
		writer.WriteString(target.KillerName);
		writer.WriteString(target.WeaponName);
		writer.WriteBool(target.CarriedByGroupMember);
	}

	// Token: 0x0600DF42 RID: 57154 RVA: 0x005903DC File Offset: 0x0058E5DC
	public static GClass1938 ReadEFTDogTagComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1938
		{
			AccountId = reader.ReadString(),
			ProfileId = reader.ReadString(),
			Nickname = reader.ReadString(),
			Side = reader.ReadEnum<EPlayerSide>(),
			Level = reader.ReadInt(),
			Time = reader.ReadDouble(),
			Status = reader.ReadString(),
			KillerAccountId = reader.ReadString(),
			KillerProfileId = reader.ReadString(),
			KillerName = reader.ReadString(),
			WeaponName = reader.ReadString(),
			CarriedByGroupMember = reader.ReadBool()
		};
	}

	// Token: 0x0600DF43 RID: 57155 RVA: 0x0020C13D File Offset: 0x0020A33D
	public static void WriteEFTDroppedItem(this EFTWriterClass writer, GClass2185 target)
	{
		writer.WriteMongoId(target.QuestId);
		writer.WriteMongoId(target.ItemId);
		writer.WriteString(target.ZoneId);
	}

	// Token: 0x0600DF44 RID: 57156 RVA: 0x0020C163 File Offset: 0x0020A363
	public static GClass2185 ReadEFTDroppedItem(this EFTReaderClass reader)
	{
		return new GClass2185
		{
			QuestId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId(),
			ZoneId = reader.ReadString()
		};
	}

	// Token: 0x0600DF45 RID: 57157 RVA: 0x00590480 File Offset: 0x0058E680
	public static void WriteEFTEditMapMarkerOperationDescriptor(this EFTWriterClass writer, GClass1964 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.MapItemId);
		writer.WriteInt(target.X);
		writer.WriteInt(target.Y);
		writer.WriteEFTInventoryLogicMapMarker(target.MapMarker);
	}

	// Token: 0x0600DF46 RID: 57158 RVA: 0x005904D8 File Offset: 0x0058E6D8
	public static GClass1964 ReadEFTEditMapMarkerOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1964
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			MapItemId = reader.ReadString(),
			X = reader.ReadInt(),
			Y = reader.ReadInt(),
			MapMarker = reader.ReadEFTInventoryLogicMapMarker()
		};
	}

	// Token: 0x0600DF47 RID: 57159 RVA: 0x0020C18E File Offset: 0x0020A38E
	public static void WriteEFTEditNoteOperationDescriptor(this EFTWriterClass writer, EditNoteDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteInt(target.Index);
		writer.WriteEFTNotesNote(target.Note);
	}

	// Token: 0x0600DF48 RID: 57160 RVA: 0x0020C1C0 File Offset: 0x0020A3C0
	public static EditNoteDescriptorClass ReadEFTEditNoteOperationDescriptor(this EFTReaderClass reader)
	{
		return new EditNoteDescriptorClass
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			Index = reader.ReadInt(),
			Note = reader.ReadEFTNotesNote()
		};
	}

	// Token: 0x0600DF49 RID: 57161 RVA: 0x0020C1F7 File Offset: 0x0020A3F7
	public static void WriteEFTExamineMalfTypeOperationDescriptor(this EFTWriterClass writer, GClass1966 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.ItemId);
	}

	// Token: 0x0600DF4A RID: 57162 RVA: 0x0020C21D File Offset: 0x0020A41D
	public static GClass1966 ReadEFTExamineMalfTypeOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1966
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DF4B RID: 57163 RVA: 0x0020C248 File Offset: 0x0020A448
	public static void WriteEFTExamineMalfunctionOperationDescriptor(this EFTWriterClass writer, GClass1967 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.ItemId);
	}

	// Token: 0x0600DF4C RID: 57164 RVA: 0x0020C26E File Offset: 0x0020A46E
	public static GClass1967 ReadEFTExamineMalfunctionOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1967
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DF4D RID: 57165 RVA: 0x0020C299 File Offset: 0x0020A499
	public static void WriteEFTExamineOperationDescriptor(this EFTWriterClass writer, GClass1968 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
	}

	// Token: 0x0600DF4E RID: 57166 RVA: 0x0020C2BF File Offset: 0x0020A4BF
	public static GClass1968 ReadEFTExamineOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1968
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString()
		};
	}

	// Token: 0x0600DF4F RID: 57167 RVA: 0x0020C2EA File Offset: 0x0020A4EA
	public static void WriteEFTFaceShieldComponentDescriptor(this EFTWriterClass writer, GClass1935 target)
	{
		writer.WriteByte(target.Hits);
		writer.WriteByte(target.HitSeed);
	}

	// Token: 0x0600DF50 RID: 57168 RVA: 0x0020C304 File Offset: 0x0020A504
	public static GClass1935 ReadEFTFaceShieldComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1935
		{
			Hits = reader.ReadByte(),
			HitSeed = reader.ReadByte()
		};
	}

	// Token: 0x0600DF51 RID: 57169 RVA: 0x0020C323 File Offset: 0x0020A523
	public static void WriteEFTFaceshieldMarkOperationDescriptor(this EFTWriterClass writer, GClass1969 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.ItemId);
	}

	// Token: 0x0600DF52 RID: 57170 RVA: 0x0020C349 File Offset: 0x0020A549
	public static GClass1969 ReadEFTFaceshieldMarkOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1969
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DF53 RID: 57171 RVA: 0x0020C374 File Offset: 0x0020A574
	public static void WriteEFTFireModeComponentDescriptor(this EFTWriterClass writer, GClass1937 target)
	{
		writer.WriteEnum(target.FireMode);
	}

	// Token: 0x0600DF54 RID: 57172 RVA: 0x0020C382 File Offset: 0x0020A582
	public static GClass1937 ReadEFTFireModeComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1937
		{
			FireMode = reader.ReadEnum<Weapon.EFireMode>()
		};
	}

	// Token: 0x0600DF55 RID: 57173 RVA: 0x0020C395 File Offset: 0x0020A595
	public static void WriteEFTFoldableComponentDescriptor(this EFTWriterClass writer, GClass1936 target)
	{
		writer.WriteBool(target.Folded);
	}

	// Token: 0x0600DF56 RID: 57174 RVA: 0x0020C3A3 File Offset: 0x0020A5A3
	public static GClass1936 ReadEFTFoldableComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1936
		{
			Folded = reader.ReadBool()
		};
	}

	// Token: 0x0600DF57 RID: 57175 RVA: 0x0020C3B6 File Offset: 0x0020A5B6
	public static void WriteEFTFoldOperationDescriptor(this EFTWriterClass writer, GClass1970 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteBool(target.Value);
	}

	// Token: 0x0600DF58 RID: 57176 RVA: 0x0020C3E8 File Offset: 0x0020A5E8
	public static GClass1970 ReadEFTFoldOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1970
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			Value = reader.ReadBool()
		};
	}

	// Token: 0x0600DF59 RID: 57177 RVA: 0x0020C41F File Offset: 0x0020A61F
	public static void WriteEFTFoodDrinkComponentDescriptor(this EFTWriterClass writer, GClass1925 target)
	{
		writer.WriteFloat(target.HpPercent);
	}

	// Token: 0x0600DF5A RID: 57178 RVA: 0x0020C42D File Offset: 0x0020A62D
	public static GClass1925 ReadEFTFoodDrinkComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1925
		{
			HpPercent = reader.ReadFloat()
		};
	}

	// Token: 0x0600DF5B RID: 57179 RVA: 0x0020C440 File Offset: 0x0020A640
	public static void WriteEFTFoundInRaidItem(this EFTWriterClass writer, GClass2186 target)
	{
		writer.WriteMongoId(target.QuestId);
		writer.WriteMongoId(target.ItemId);
	}

	// Token: 0x0600DF5C RID: 57180 RVA: 0x0020C45A File Offset: 0x0020A65A
	public static GClass2186 ReadEFTFoundInRaidItem(this EFTReaderClass reader)
	{
		return new GClass2186
		{
			QuestId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DF5D RID: 57181 RVA: 0x00590534 File Offset: 0x0058E734
	public static void WriteEFTGridDescriptor(this EFTWriterClass writer, GClass1919 target)
	{
		writer.WriteByte(target.GridNumber);
		writer.WriteInt(target.ContainedItems.Count);
		for (int i = 0; i < target.ContainedItems.Count; i++)
		{
			writer.WriteEFTItemInGridDescriptor(target.ContainedItems[i]);
		}
	}

	// Token: 0x0600DF5E RID: 57182 RVA: 0x00590588 File Offset: 0x0058E788
	public static GClass1919 ReadEFTGridDescriptor(this EFTReaderClass reader)
	{
		GClass1919 gclass = new GClass1919();
		gclass.GridNumber = reader.ReadByte();
		int num = reader.ReadInt();
		gclass.ContainedItems = new List<GClass1918>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.ContainedItems.Add(reader.ReadEFTItemInGridDescriptor());
		}
		return gclass;
	}

	// Token: 0x0600DF5F RID: 57183 RVA: 0x0020C479 File Offset: 0x0020A679
	public static void WriteEFTGridItemAddressDescriptor(this EFTWriterClass writer, GClass1954 target)
	{
		writer.WriteByte(target.X);
		writer.WriteByte(target.Y);
		writer.WriteBool(target.Horizontal);
		writer.WriteEFTContainerDescriptor(target.Container);
	}

	// Token: 0x0600DF60 RID: 57184 RVA: 0x0020C4AB File Offset: 0x0020A6AB
	public static GClass1954 ReadEFTGridItemAddressDescriptor(this EFTReaderClass reader)
	{
		return new GClass1954
		{
			X = reader.ReadByte(),
			Y = reader.ReadByte(),
			Horizontal = reader.ReadBool(),
			Container = reader.ReadEFTContainerDescriptor()
		};
	}

	// Token: 0x0600DF61 RID: 57185 RVA: 0x005905D8 File Offset: 0x0058E7D8
	public static void WriteEFTInventoryDescriptor(this EFTWriterClass writer, EFTInventoryClass target)
	{
		writer.WriteEFTItemDescriptor(target.Equipment);
		if (target.Stash != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTItemDescriptor(target.Stash);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.QuestRaidItems != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTItemDescriptor(target.QuestRaidItems);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.QuestStashItems != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTItemDescriptor(target.QuestStashItems);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.SortingTable != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTItemDescriptor(target.SortingTable);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.HideoutCustomizationStash != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTItemDescriptor(target.HideoutCustomizationStash);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.HideoutAreaStashes != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.HideoutAreaStashes.Count);
			using (Dictionary<EAreaType, InventoryDescriptorClass>.Enumerator enumerator = target.HideoutAreaStashes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<EAreaType, InventoryDescriptorClass> keyValuePair = enumerator.Current;
					writer.WriteEnum(keyValuePair.Key);
					writer.WriteEFTItemDescriptor(keyValuePair.Value);
				}
				goto IL_131;
			}
		}
		writer.WriteBool(false);
		IL_131:
		writer.WriteInt(target.FastAccess.Count);
		foreach (KeyValuePair<EBoundItem, MongoID> keyValuePair2 in target.FastAccess)
		{
			writer.WriteEnum(keyValuePair2.Key);
			writer.WriteMongoId(keyValuePair2.Value);
		}
		writer.WriteInt(target.FavoriteItemsStorage.Count);
		for (int i = 0; i < target.FavoriteItemsStorage.Count; i++)
		{
			writer.WriteMongoId(target.FavoriteItemsStorage[i]);
		}
		writer.WriteBool(target.CheckInventoryHash);
		writer.WriteInt(target.DiscardLimits.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair3 in target.DiscardLimits)
		{
			writer.WriteMongoId(keyValuePair3.Key);
			writer.WriteInt(keyValuePair3.Value);
		}
	}

	// Token: 0x0600DF62 RID: 57186 RVA: 0x00590840 File Offset: 0x0058EA40
	public static EFTInventoryClass ReadEFTInventoryDescriptor(this EFTReaderClass reader)
	{
		EFTInventoryClass eftinventoryClass = new EFTInventoryClass();
		eftinventoryClass.Equipment = reader.ReadEFTItemDescriptor();
		if (reader.ReadBool())
		{
			eftinventoryClass.Stash = reader.ReadEFTItemDescriptor();
		}
		if (reader.ReadBool())
		{
			eftinventoryClass.QuestRaidItems = reader.ReadEFTItemDescriptor();
		}
		if (reader.ReadBool())
		{
			eftinventoryClass.QuestStashItems = reader.ReadEFTItemDescriptor();
		}
		if (reader.ReadBool())
		{
			eftinventoryClass.SortingTable = reader.ReadEFTItemDescriptor();
		}
		if (reader.ReadBool())
		{
			eftinventoryClass.HideoutCustomizationStash = reader.ReadEFTItemDescriptor();
		}
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			eftinventoryClass.HideoutAreaStashes = new Dictionary<EAreaType, InventoryDescriptorClass>();
			for (int i = 0; i < num; i++)
			{
				eftinventoryClass.HideoutAreaStashes[reader.ReadEnum<EAreaType>()] = reader.ReadEFTItemDescriptor();
			}
		}
		int num2 = reader.ReadInt();
		eftinventoryClass.FastAccess = new Dictionary<EBoundItem, MongoID>();
		for (int j = 0; j < num2; j++)
		{
			eftinventoryClass.FastAccess[reader.ReadEnum<EBoundItem>()] = reader.ReadMongoId();
		}
		int num3 = reader.ReadInt();
		eftinventoryClass.FavoriteItemsStorage = new List<MongoID>(num3);
		for (int k = 0; k < num3; k++)
		{
			eftinventoryClass.FavoriteItemsStorage.Add(reader.ReadMongoId());
		}
		eftinventoryClass.CheckInventoryHash = reader.ReadBool();
		int num4 = reader.ReadInt();
		eftinventoryClass.DiscardLimits = new Dictionary<MongoID, int>();
		for (int l = 0; l < num4; l++)
		{
			eftinventoryClass.DiscardLimits[reader.ReadMongoId()] = reader.ReadInt();
		}
		return eftinventoryClass;
	}

	// Token: 0x0600DF63 RID: 57187 RVA: 0x0020C4E2 File Offset: 0x0020A6E2
	public static void WriteEFTInventoryEquipmentDescriptor(this EFTWriterClass writer, GClass2211 target)
	{
		writer.WriteEFTItemDescriptor(target.Items);
	}

	// Token: 0x0600DF64 RID: 57188 RVA: 0x0020C4F0 File Offset: 0x0020A6F0
	public static GClass2211 ReadEFTInventoryEquipmentDescriptor(this EFTReaderClass reader)
	{
		return new GClass2211
		{
			Items = reader.ReadEFTItemDescriptor()
		};
	}

	// Token: 0x0600DF65 RID: 57189 RVA: 0x0020C503 File Offset: 0x0020A703
	public static void WriteEFTInventoryLogicMapMarker(this EFTWriterClass writer, MapMarker target)
	{
		writer.WriteEnum(target.Type);
		writer.WriteInt(target.X);
		writer.WriteInt(target.Y);
		writer.WriteString(target.Note);
	}

	// Token: 0x0600DF66 RID: 57190 RVA: 0x0020C535 File Offset: 0x0020A735
	public static MapMarker ReadEFTInventoryLogicMapMarker(this EFTReaderClass reader)
	{
		return new MapMarker
		{
			Type = reader.ReadEnum<MapMarkerType>(),
			X = reader.ReadInt(),
			Y = reader.ReadInt(),
			Note = reader.ReadString()
		};
	}

	// Token: 0x0600DF67 RID: 57191 RVA: 0x0020C56C File Offset: 0x0020A76C
	public static void WriteEFTInventoryLogicOperationsAddToWishlistOperationDescriptor(this EFTWriterClass writer, GClass1994 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.TemplateId);
		writer.WriteEnum(target.GroupType);
	}

	// Token: 0x0600DF68 RID: 57192 RVA: 0x0020C59E File Offset: 0x0020A79E
	public static GClass1994 ReadEFTInventoryLogicOperationsAddToWishlistOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1994
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			TemplateId = reader.ReadMongoId(),
			GroupType = reader.ReadEnum<EWishlistGroup>()
		};
	}

	// Token: 0x0600DF69 RID: 57193 RVA: 0x005909B8 File Offset: 0x0058EBB8
	public static void WriteEFTInventoryLogicOperationsChangeItemsOperationDescriptor(this EFTWriterClass writer, GClass1997 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		if (target.ChangedItems != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.ChangedItems.Count);
			for (int i = 0; i < target.ChangedItems.Count; i++)
			{
				writer.WriteEFTItemInfoDescriptor(target.ChangedItems[i]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.RemovedItems != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.RemovedItems.Count);
			for (int j = 0; j < target.RemovedItems.Count; j++)
			{
				writer.WriteMongoId(target.RemovedItems[j]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.MovedItems != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.MovedItems.Count);
			using (Dictionary<MongoID, GClass1950>.Enumerator enumerator = target.MovedItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<MongoID, GClass1950> keyValuePair = enumerator.Current;
					writer.WriteMongoId(keyValuePair.Key);
					writer.WritePolymorph(keyValuePair.Value);
				}
				goto IL_12B;
			}
		}
		writer.WriteBool(false);
		IL_12B:
		if (target.NewItems != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.NewItems.Count);
			for (int k = 0; k < target.NewItems.Count; k++)
			{
				writer.WriteEFTNestedItemDescriptor(target.NewItems[k]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.InternalOperationDescriptor != null)
		{
			writer.WriteBool(true);
			writer.WritePolymorph(target.InternalOperationDescriptor);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DF6A RID: 57194 RVA: 0x00590B7C File Offset: 0x0058ED7C
	public static GClass1997 ReadEFTInventoryLogicOperationsChangeItemsOperationDescriptor(this EFTReaderClass reader)
	{
		GClass1997 gclass = new GClass1997();
		gclass.OperationId = reader.ReadUShort();
		gclass.OwnerId = reader.ReadMongoId();
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			gclass.ChangedItems = new List<GClass1924>(num);
			for (int i = 0; i < num; i++)
			{
				gclass.ChangedItems.Add(reader.ReadEFTItemInfoDescriptor());
			}
		}
		if (reader.ReadBool())
		{
			int num2 = reader.ReadInt();
			gclass.RemovedItems = new List<MongoID>(num2);
			for (int j = 0; j < num2; j++)
			{
				gclass.RemovedItems.Add(reader.ReadMongoId());
			}
		}
		if (reader.ReadBool())
		{
			int num3 = reader.ReadInt();
			gclass.MovedItems = new Dictionary<MongoID, GClass1950>();
			for (int k = 0; k < num3; k++)
			{
				gclass.MovedItems[reader.ReadMongoId()] = reader.ReadPolymorph<GClass1950>();
			}
		}
		if (reader.ReadBool())
		{
			int num4 = reader.ReadInt();
			gclass.NewItems = new List<GClass1921>(num4);
			for (int l = 0; l < num4; l++)
			{
				gclass.NewItems.Add(reader.ReadEFTNestedItemDescriptor());
			}
		}
		if (reader.ReadBool())
		{
			gclass.InternalOperationDescriptor = reader.ReadPolymorph<BaseDescriptorClass>();
		}
		return gclass;
	}

	// Token: 0x0600DF6B RID: 57195 RVA: 0x0020C5D5 File Offset: 0x0020A7D5
	public static void WriteEFTInventoryLogicOperationsChangeWishlistItemCategoryOperationDescriptor(this EFTWriterClass writer, GClass1998 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.TemplateId);
		writer.WriteEnum(target.GroupType);
	}

	// Token: 0x0600DF6C RID: 57196 RVA: 0x0020C607 File Offset: 0x0020A807
	public static GClass1998 ReadEFTInventoryLogicOperationsChangeWishlistItemCategoryOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1998
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			TemplateId = reader.ReadMongoId(),
			GroupType = reader.ReadEnum<EWishlistGroup>()
		};
	}

	// Token: 0x0600DF6D RID: 57197 RVA: 0x00590CB4 File Offset: 0x0058EEB4
	public static void WriteEFTInventoryLogicOperationsPurchaseTraderServiceOperationDescriptor(this EFTWriterClass writer, GClass1999 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteEnum(target.ServiceType);
		if (target.SubServiceId != null)
		{
			writer.WriteBool(true);
			writer.WriteString(target.SubServiceId);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DF6E RID: 57198 RVA: 0x00590D08 File Offset: 0x0058EF08
	public static GClass1999 ReadEFTInventoryLogicOperationsPurchaseTraderServiceOperationDescriptor(this EFTReaderClass reader)
	{
		GClass1999 gclass = new GClass1999();
		gclass.OperationId = reader.ReadUShort();
		gclass.OwnerId = reader.ReadMongoId();
		gclass.ServiceType = reader.ReadEnum<ETraderServiceType>();
		if (reader.ReadBool())
		{
			gclass.SubServiceId = reader.ReadString();
		}
		return gclass;
	}

	// Token: 0x0600DF6F RID: 57199 RVA: 0x0020C63E File Offset: 0x0020A83E
	public static void WriteEFTInventoryLogicOperationsRemoveFromWishlistOperationDescriptor(this EFTWriterClass writer, GClass2000 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.TemplateId);
		writer.WriteEnum(target.GroupType);
	}

	// Token: 0x0600DF70 RID: 57200 RVA: 0x0020C670 File Offset: 0x0020A870
	public static GClass2000 ReadEFTInventoryLogicOperationsRemoveFromWishlistOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass2000
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			TemplateId = reader.ReadMongoId(),
			GroupType = reader.ReadEnum<EWishlistGroup>()
		};
	}

	// Token: 0x0600DF71 RID: 57201 RVA: 0x0020C6A7 File Offset: 0x0020A8A7
	public static void WriteEFTInventoryLogicOperationsSearchContentOperationDescriptor(this EFTWriterClass writer, GClass2002 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.ItemId);
	}

	// Token: 0x0600DF72 RID: 57202 RVA: 0x0020C6CD File Offset: 0x0020A8CD
	public static GClass2002 ReadEFTInventoryLogicOperationsSearchContentOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass2002
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DF73 RID: 57203 RVA: 0x00590D54 File Offset: 0x0058EF54
	public static void WriteEFTInventoryLogicOperationsSearchSuboperationDescriptor(this EFTWriterClass writer, GClass2001 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.SearchedItem);
		if (target.Content != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.Content.Count);
			for (int i = 0; i < target.Content.Count; i++)
			{
				writer.WriteEFTNestedItemDescriptor(target.Content[i]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteBool(target.Instant);
	}

	// Token: 0x0600DF74 RID: 57204 RVA: 0x00590DE4 File Offset: 0x0058EFE4
	public static GClass2001 ReadEFTInventoryLogicOperationsSearchSuboperationDescriptor(this EFTReaderClass reader)
	{
		GClass2001 gclass = new GClass2001();
		gclass.OperationId = reader.ReadUShort();
		gclass.OwnerId = reader.ReadMongoId();
		gclass.SearchedItem = reader.ReadMongoId();
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			gclass.Content = new List<GClass1921>(num);
			for (int i = 0; i < num; i++)
			{
				gclass.Content.Add(reader.ReadEFTNestedItemDescriptor());
			}
		}
		gclass.Instant = reader.ReadBool();
		return gclass;
	}

	// Token: 0x0600DF75 RID: 57205 RVA: 0x0020C6F8 File Offset: 0x0020A8F8
	public static void WriteEFTInventoryLogicOperationsSplitToNowhereDescriptor(this EFTWriterClass writer, GClass1995 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.ItemId);
		writer.WriteUInt(target.Count);
	}

	// Token: 0x0600DF76 RID: 57206 RVA: 0x0020C72A File Offset: 0x0020A92A
	public static GClass1995 ReadEFTInventoryLogicOperationsSplitToNowhereDescriptor(this EFTReaderClass reader)
	{
		return new GClass1995
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId(),
			Count = reader.ReadUInt()
		};
	}

	// Token: 0x0600DF77 RID: 57207 RVA: 0x0020C761 File Offset: 0x0020A961
	public static void WriteEFTInventoryLogicOperationsTransferFromNowhereDescriptor(this EFTWriterClass writer, GClass1996 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.ItemId);
		writer.WriteUInt(target.Count);
		writer.WriteBool(target.SpawnedInSession);
	}

	// Token: 0x0600DF78 RID: 57208 RVA: 0x00590E60 File Offset: 0x0058F060
	public static GClass1996 ReadEFTInventoryLogicOperationsTransferFromNowhereDescriptor(this EFTReaderClass reader)
	{
		return new GClass1996
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId(),
			Count = reader.ReadUInt(),
			SpawnedInSession = reader.ReadBool()
		};
	}

	// Token: 0x0600DF79 RID: 57209 RVA: 0x00590EB0 File Offset: 0x0058F0B0
	public static void WriteEFTItemDescriptor(this EFTWriterClass writer, InventoryDescriptorClass target)
	{
		writer.WriteMongoId(target.Id);
		writer.WriteMongoId(target.TemplateId);
		writer.WriteInt(target.StackCount);
		writer.WriteBool(target.SpawnedInSession);
		writer.WriteByte(target.ActiveCamora);
		writer.WriteBool(target.IsUnderBarrelDeviceActive);
		if (target.Malfunction != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTMalfunctionDescriptor(target.Malfunction);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.UnsearchedInfo != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTItemInfoDescriptor(target.UnsearchedInfo);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.Components != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.Components.Count);
			for (int i = 0; i < target.Components.Count; i++)
			{
				writer.WritePolymorph(target.Components[i]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.Slots != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.Slots.Count);
			for (int j = 0; j < target.Slots.Count; j++)
			{
				writer.WriteEFTSlotDescriptor(target.Slots[j]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.ShellsInWeapon != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.ShellsInWeapon.Count);
			for (int k = 0; k < target.ShellsInWeapon.Count; k++)
			{
				writer.WriteEFTShellTemplateDescriptor(target.ShellsInWeapon[k]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.Grids != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.Grids.Count);
			for (int l = 0; l < target.Grids.Count; l++)
			{
				writer.WriteEFTGridDescriptor(target.Grids[l]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.StackSlots != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.StackSlots.Count);
			for (int m = 0; m < target.StackSlots.Count; m++)
			{
				writer.WriteEFTStackSlotDescriptor(target.StackSlots[m]);
			}
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DF7A RID: 57210 RVA: 0x005910E8 File Offset: 0x0058F2E8
	public static InventoryDescriptorClass ReadEFTItemDescriptor(this EFTReaderClass reader)
	{
		InventoryDescriptorClass inventoryDescriptorClass = new InventoryDescriptorClass();
		inventoryDescriptorClass.Id = reader.ReadMongoId();
		inventoryDescriptorClass.TemplateId = reader.ReadMongoId();
		inventoryDescriptorClass.StackCount = reader.ReadInt();
		inventoryDescriptorClass.SpawnedInSession = reader.ReadBool();
		inventoryDescriptorClass.ActiveCamora = reader.ReadByte();
		inventoryDescriptorClass.IsUnderBarrelDeviceActive = reader.ReadBool();
		if (reader.ReadBool())
		{
			inventoryDescriptorClass.Malfunction = reader.ReadEFTMalfunctionDescriptor();
		}
		if (reader.ReadBool())
		{
			inventoryDescriptorClass.UnsearchedInfo = reader.ReadEFTItemInfoDescriptor();
		}
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			inventoryDescriptorClass.Components = new List<GClass1923>(num);
			for (int i = 0; i < num; i++)
			{
				inventoryDescriptorClass.Components.Add(reader.ReadPolymorph<GClass1923>());
			}
		}
		if (reader.ReadBool())
		{
			int num2 = reader.ReadInt();
			inventoryDescriptorClass.Slots = new List<GClass1915>(num2);
			for (int j = 0; j < num2; j++)
			{
				inventoryDescriptorClass.Slots.Add(reader.ReadEFTSlotDescriptor());
			}
		}
		if (reader.ReadBool())
		{
			int num3 = reader.ReadInt();
			inventoryDescriptorClass.ShellsInWeapon = new List<GClass1916>(num3);
			for (int k = 0; k < num3; k++)
			{
				inventoryDescriptorClass.ShellsInWeapon.Add(reader.ReadEFTShellTemplateDescriptor());
			}
		}
		if (reader.ReadBool())
		{
			int num4 = reader.ReadInt();
			inventoryDescriptorClass.Grids = new List<GClass1919>(num4);
			for (int l = 0; l < num4; l++)
			{
				inventoryDescriptorClass.Grids.Add(reader.ReadEFTGridDescriptor());
			}
		}
		if (reader.ReadBool())
		{
			int num5 = reader.ReadInt();
			inventoryDescriptorClass.StackSlots = new List<GClass1920>(num5);
			for (int m = 0; m < num5; m++)
			{
				inventoryDescriptorClass.StackSlots.Add(reader.ReadEFTStackSlotDescriptor());
			}
		}
		return inventoryDescriptorClass;
	}

	// Token: 0x0600DF7B RID: 57211 RVA: 0x0020C79F File Offset: 0x0020A99F
	public static void WriteEFTItemInfoDescriptor(this EFTWriterClass writer, GClass1924 target)
	{
		writer.WriteMongoId(target.Id);
		writer.WriteInt(target.Hash);
		writer.WriteShort(target.Width);
		writer.WriteShort(target.Height);
		writer.WriteFloat(target.TotalWeight);
	}

	// Token: 0x0600DF7C RID: 57212 RVA: 0x005912A0 File Offset: 0x0058F4A0
	public static GClass1924 ReadEFTItemInfoDescriptor(this EFTReaderClass reader)
	{
		return new GClass1924
		{
			Id = reader.ReadMongoId(),
			Hash = reader.ReadInt(),
			Width = reader.ReadShort(),
			Height = reader.ReadShort(),
			TotalWeight = reader.ReadFloat()
		};
	}

	// Token: 0x0600DF7D RID: 57213 RVA: 0x0020C7DD File Offset: 0x0020A9DD
	public static void WriteEFTItemInGridDescriptor(this EFTWriterClass writer, GClass1918 target)
	{
		writer.WriteEFTItemDescriptor(target.Item);
		writer.WriteByte(target.X);
		writer.WriteByte(target.Y);
		writer.WriteBool(target.Horizontal);
	}

	// Token: 0x0600DF7E RID: 57214 RVA: 0x0020C80F File Offset: 0x0020AA0F
	public static GClass1918 ReadEFTItemInGridDescriptor(this EFTReaderClass reader)
	{
		return new GClass1918
		{
			Item = reader.ReadEFTItemDescriptor(),
			X = reader.ReadByte(),
			Y = reader.ReadByte(),
			Horizontal = reader.ReadBool()
		};
	}

	// Token: 0x0600DF7F RID: 57215 RVA: 0x005912F0 File Offset: 0x0058F4F0
	public static void WriteEFTJsonCorpseDescriptor(this EFTWriterClass writer, GClass1946 target)
	{
		writer.WriteInt(target.Customization.Count);
		foreach (KeyValuePair<int, MongoID> keyValuePair in target.Customization)
		{
			writer.WriteInt(keyValuePair.Key);
			writer.WriteMongoId(keyValuePair.Value);
		}
		writer.WriteEnum(target.Side);
		writer.WriteInt(target.Bones.Length);
		for (int i = 0; i < target.Bones.Length; i++)
		{
			writer.WriteClassTransformSync(target.Bones[i]);
		}
		writer.WriteString(target.PlayerProfileID);
		writer.WriteBool(target.IsZombieCorpse);
		writer.WriteString(target.Id);
		writer.WriteClassVector3(target.Position);
		writer.WriteClassVector3(target.Rotation);
		writer.WriteEFTItemDescriptor(target.Item);
		if (target.ValidProfiles != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.ValidProfiles.Length);
			for (int j = 0; j < target.ValidProfiles.Length; j++)
			{
				writer.WriteMongoId(target.ValidProfiles[j]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteBool(target.IsContainer);
		writer.WriteBool(target.UseGravity);
		writer.WriteBool(target.RandomRotation);
		writer.WriteClassVector3(target.Shift);
		writer.WriteShort(target.PlatformId);
	}

	// Token: 0x0600DF80 RID: 57216 RVA: 0x00591474 File Offset: 0x0058F674
	public static GClass1946 ReadEFTJsonCorpseDescriptor(this EFTReaderClass reader)
	{
		GClass1946 gclass = new GClass1946();
		int num = reader.ReadInt();
		gclass.Customization = new Dictionary<int, MongoID>();
		for (int i = 0; i < num; i++)
		{
			gclass.Customization[reader.ReadInt()] = reader.ReadMongoId();
		}
		gclass.Side = reader.ReadEnum<EPlayerSide>();
		int num2 = reader.ReadInt();
		gclass.Bones = new ClassTransformSync[num2];
		for (int j = 0; j < num2; j++)
		{
			gclass.Bones[j] = reader.ReadClassTransformSync();
		}
		gclass.PlayerProfileID = reader.ReadString();
		gclass.IsZombieCorpse = reader.ReadBool();
		gclass.Id = reader.ReadString();
		gclass.Position = reader.ReadClassVector3();
		gclass.Rotation = reader.ReadClassVector3();
		gclass.Item = reader.ReadEFTItemDescriptor();
		if (reader.ReadBool())
		{
			int num3 = reader.ReadInt();
			gclass.ValidProfiles = new MongoID[num3];
			for (int k = 0; k < num3; k++)
			{
				gclass.ValidProfiles[k] = reader.ReadMongoId();
			}
		}
		gclass.IsContainer = reader.ReadBool();
		gclass.UseGravity = reader.ReadBool();
		gclass.RandomRotation = reader.ReadBool();
		gclass.Shift = reader.ReadClassVector3();
		gclass.PlatformId = reader.ReadShort();
		return gclass;
	}

	// Token: 0x0600DF81 RID: 57217 RVA: 0x005915C0 File Offset: 0x0058F7C0
	public static void WriteEFTJsonLootItemDescriptor(this EFTWriterClass writer, GClass1945 target)
	{
		writer.WriteString(target.Id);
		writer.WriteClassVector3(target.Position);
		writer.WriteClassVector3(target.Rotation);
		writer.WriteEFTItemDescriptor(target.Item);
		if (target.ValidProfiles != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.ValidProfiles.Length);
			for (int i = 0; i < target.ValidProfiles.Length; i++)
			{
				writer.WriteMongoId(target.ValidProfiles[i]);
			}
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteBool(target.IsContainer);
		writer.WriteBool(target.UseGravity);
		writer.WriteBool(target.RandomRotation);
		writer.WriteClassVector3(target.Shift);
		writer.WriteShort(target.PlatformId);
	}

	// Token: 0x0600DF82 RID: 57218 RVA: 0x00591684 File Offset: 0x0058F884
	public static GClass1945 ReadEFTJsonLootItemDescriptor(this EFTReaderClass reader)
	{
		GClass1945 gclass = new GClass1945();
		gclass.Id = reader.ReadString();
		gclass.Position = reader.ReadClassVector3();
		gclass.Rotation = reader.ReadClassVector3();
		gclass.Item = reader.ReadEFTItemDescriptor();
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			gclass.ValidProfiles = new MongoID[num];
			for (int i = 0; i < num; i++)
			{
				gclass.ValidProfiles[i] = reader.ReadMongoId();
			}
		}
		gclass.IsContainer = reader.ReadBool();
		gclass.UseGravity = reader.ReadBool();
		gclass.RandomRotation = reader.ReadBool();
		gclass.Shift = reader.ReadClassVector3();
		gclass.PlatformId = reader.ReadShort();
		return gclass;
	}

	// Token: 0x0600DF83 RID: 57219 RVA: 0x0020C846 File Offset: 0x0020AA46
	public static void WriteEFTKeyComponentDescriptor(this EFTWriterClass writer, GClass1940 target)
	{
		writer.WriteInt(target.NumberOfUsages);
	}

	// Token: 0x0600DF84 RID: 57220 RVA: 0x0020C854 File Offset: 0x0020AA54
	public static GClass1940 ReadEFTKeyComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1940
		{
			NumberOfUsages = reader.ReadInt()
		};
	}

	// Token: 0x0600DF85 RID: 57221 RVA: 0x0020C867 File Offset: 0x0020AA67
	public static void WriteEFTLightComponentDescriptor(this EFTWriterClass writer, GClass1928 target)
	{
		writer.WriteBool(target.IsActive);
		writer.WriteInt(target.SelectedMode);
	}

	// Token: 0x0600DF86 RID: 57222 RVA: 0x0020C881 File Offset: 0x0020AA81
	public static GClass1928 ReadEFTLightComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1928
		{
			IsActive = reader.ReadBool(),
			SelectedMode = reader.ReadInt()
		};
	}

	// Token: 0x0600DF87 RID: 57223 RVA: 0x0020C8A0 File Offset: 0x0020AAA0
	public static void WriteEFTLoadMagOperationDescriptor(this EFTWriterClass writer, GClass1972 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WritePolymorph(target.InternalOperationDescriptor);
	}

	// Token: 0x0600DF88 RID: 57224 RVA: 0x0020C8C6 File Offset: 0x0020AAC6
	public static GClass1972 ReadEFTLoadMagOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1972
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			InternalOperationDescriptor = reader.ReadPolymorph<BaseDescriptorClass>()
		};
	}

	// Token: 0x0600DF89 RID: 57225 RVA: 0x0020C8F1 File Offset: 0x0020AAF1
	public static void WriteEFTLockableComponentDescriptor(this EFTWriterClass writer, GClass1929 target)
	{
		writer.WriteBool(target.Locked);
	}

	// Token: 0x0600DF8A RID: 57226 RVA: 0x0020C8FF File Offset: 0x0020AAFF
	public static GClass1929 ReadEFTLockableComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1929
		{
			Locked = reader.ReadBool()
		};
	}

	// Token: 0x0600DF8B RID: 57227 RVA: 0x00591740 File Offset: 0x0058F940
	public static void WriteEFTLootDataDescriptor(this EFTWriterClass writer, GClass1947 target)
	{
		writer.WriteInt(target.Items.Count);
		for (int i = 0; i < target.Items.Count; i++)
		{
			writer.WritePolymorph(target.Items[i]);
		}
	}

	// Token: 0x0600DF8C RID: 57228 RVA: 0x00591788 File Offset: 0x0058F988
	public static GClass1947 ReadEFTLootDataDescriptor(this EFTReaderClass reader)
	{
		GClass1947 gclass = new GClass1947();
		int num = reader.ReadInt();
		gclass.Items = new List<GClass1945>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.Items.Add(reader.ReadPolymorph<GClass1945>());
		}
		return gclass;
	}

	// Token: 0x0600DF8D RID: 57229 RVA: 0x005917CC File Offset: 0x0058F9CC
	public static void WriteEFTMalfunctionDescriptor(this EFTWriterClass writer, GClass1917 target)
	{
		writer.WriteByte(target.Malfunction);
		writer.WriteFloat(target.LastShotOverheat);
		writer.WriteFloat(target.LastShotTime);
		writer.WriteBool(target.SlideOnOverheatReached);
		writer.WriteInt(target.PlayersWhoKnowAboutMalfunction.Count);
		for (int i = 0; i < target.PlayersWhoKnowAboutMalfunction.Count; i++)
		{
			writer.WriteMongoId(target.PlayersWhoKnowAboutMalfunction[i]);
		}
		writer.WriteInt(target.PlayersWhoKnowMalfType.Count);
		for (int j = 0; j < target.PlayersWhoKnowMalfType.Count; j++)
		{
			writer.WriteMongoId(target.PlayersWhoKnowMalfType[j]);
		}
		writer.WriteInt(target.PlayersReducedMalfChances.Count);
		foreach (KeyValuePair<MongoID, byte> keyValuePair in target.PlayersReducedMalfChances)
		{
			writer.WriteMongoId(keyValuePair.Key);
			writer.WriteByte(keyValuePair.Value);
		}
		if (target.AmmoToFireTemplateId != null)
		{
			writer.WriteBool(true);
			writer.WriteMongoId(target.AmmoToFireTemplateId.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.AmmoWillBeLoadedToChamberTemplateId != null)
		{
			writer.WriteBool(true);
			writer.WriteMongoId(target.AmmoWillBeLoadedToChamberTemplateId.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.AmmoMalfunctionedTemplateId != null)
		{
			writer.WriteBool(true);
			writer.WriteMongoId(target.AmmoMalfunctionedTemplateId.Value);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DF8E RID: 57230 RVA: 0x00591970 File Offset: 0x0058FB70
	public static GClass1917 ReadEFTMalfunctionDescriptor(this EFTReaderClass reader)
	{
		GClass1917 gclass = new GClass1917();
		gclass.Malfunction = reader.ReadByte();
		gclass.LastShotOverheat = reader.ReadFloat();
		gclass.LastShotTime = reader.ReadFloat();
		gclass.SlideOnOverheatReached = reader.ReadBool();
		int num = reader.ReadInt();
		gclass.PlayersWhoKnowAboutMalfunction = new List<MongoID>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.PlayersWhoKnowAboutMalfunction.Add(reader.ReadMongoId());
		}
		int num2 = reader.ReadInt();
		gclass.PlayersWhoKnowMalfType = new List<MongoID>(num2);
		for (int j = 0; j < num2; j++)
		{
			gclass.PlayersWhoKnowMalfType.Add(reader.ReadMongoId());
		}
		int num3 = reader.ReadInt();
		gclass.PlayersReducedMalfChances = new Dictionary<MongoID, byte>();
		for (int k = 0; k < num3; k++)
		{
			gclass.PlayersReducedMalfChances[reader.ReadMongoId()] = reader.ReadByte();
		}
		if (reader.ReadBool())
		{
			gclass.AmmoToFireTemplateId = new MongoID?(reader.ReadMongoId());
		}
		if (reader.ReadBool())
		{
			gclass.AmmoWillBeLoadedToChamberTemplateId = new MongoID?(reader.ReadMongoId());
		}
		if (reader.ReadBool())
		{
			gclass.AmmoMalfunctionedTemplateId = new MongoID?(reader.ReadMongoId());
		}
		return gclass;
	}

	// Token: 0x0600DF8F RID: 57231 RVA: 0x00591AA0 File Offset: 0x0058FCA0
	public static void WriteEFTMapComponentDescriptor(this EFTWriterClass writer, GClass1930 target)
	{
		writer.WriteInt(target.Markers.Count);
		for (int i = 0; i < target.Markers.Count; i++)
		{
			writer.WriteEFTInventoryLogicMapMarker(target.Markers[i]);
		}
	}

	// Token: 0x0600DF90 RID: 57232 RVA: 0x00591AE8 File Offset: 0x0058FCE8
	public static GClass1930 ReadEFTMapComponentDescriptor(this EFTReaderClass reader)
	{
		GClass1930 gclass = new GClass1930();
		int num = reader.ReadInt();
		gclass.Markers = new List<MapMarker>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.Markers.Add(reader.ReadEFTInventoryLogicMapMarker());
		}
		return gclass;
	}

	// Token: 0x0600DF91 RID: 57233 RVA: 0x0020C912 File Offset: 0x0020AB12
	public static void WriteEFTMedKitComponentDescriptor(this EFTWriterClass writer, GClass1931 target)
	{
		writer.WriteFloat(target.HpResource);
	}

	// Token: 0x0600DF92 RID: 57234 RVA: 0x0020C920 File Offset: 0x0020AB20
	public static GClass1931 ReadEFTMedKitComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1931
		{
			HpResource = reader.ReadFloat()
		};
	}

	// Token: 0x0600DF93 RID: 57235 RVA: 0x0020C933 File Offset: 0x0020AB33
	public static void WriteEFTMergeOperationDescriptor(this EFTWriterClass writer, MergeDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteString(target.Item1Id);
	}

	// Token: 0x0600DF94 RID: 57236 RVA: 0x0020C965 File Offset: 0x0020AB65
	public static MergeDescriptorClass ReadEFTMergeOperationDescriptor(this EFTReaderClass reader)
	{
		return new MergeDescriptorClass
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			Item1Id = reader.ReadString()
		};
	}

	// Token: 0x0600DF95 RID: 57237 RVA: 0x00591B2C File Offset: 0x0058FD2C
	public static void WriteEFTMoveOperationDescriptor(this EFTWriterClass writer, MoveDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WritePolymorph(target.From);
		writer.WritePolymorph(target.To);
		if (target.DestroyedItems != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.DestroyedItems.Count);
			for (int i = 0; i < target.DestroyedItems.Count; i++)
			{
				writer.WriteEFTDestroyedItem(target.DestroyedItems[i]);
			}
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DF96 RID: 57238 RVA: 0x00591BC8 File Offset: 0x0058FDC8
	public static MoveDescriptorClass ReadEFTMoveOperationDescriptor(this EFTReaderClass reader)
	{
		MoveDescriptorClass moveDescriptorClass = new MoveDescriptorClass();
		moveDescriptorClass.OperationId = reader.ReadUShort();
		moveDescriptorClass.OwnerId = reader.ReadMongoId();
		moveDescriptorClass.ItemId = reader.ReadString();
		moveDescriptorClass.From = reader.ReadPolymorph<GClass1950>();
		moveDescriptorClass.To = reader.ReadPolymorph<GClass1950>();
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			moveDescriptorClass.DestroyedItems = new List<GClass1955>(num);
			for (int i = 0; i < num; i++)
			{
				moveDescriptorClass.DestroyedItems.Add(reader.ReadEFTDestroyedItem());
			}
		}
		return moveDescriptorClass;
	}

	// Token: 0x0600DF97 RID: 57239 RVA: 0x0020C99C File Offset: 0x0020AB9C
	public static void WriteEFTNestedItemDescriptor(this EFTWriterClass writer, GClass1921 target)
	{
		writer.WritePolymorph(target.Address);
		writer.WriteEFTItemDescriptor(target.Item);
	}

	// Token: 0x0600DF98 RID: 57240 RVA: 0x0020C9B6 File Offset: 0x0020ABB6
	public static GClass1921 ReadEFTNestedItemDescriptor(this EFTReaderClass reader)
	{
		return new GClass1921
		{
			Address = reader.ReadPolymorph<GClass1950>(),
			Item = reader.ReadEFTItemDescriptor()
		};
	}

	// Token: 0x0600DF99 RID: 57241 RVA: 0x0020C9D5 File Offset: 0x0020ABD5
	public static void WriteEFTNotesNote(this EFTWriterClass writer, GClass3107 target)
	{
		writer.WriteFloat(target.Time);
		writer.WriteString(target.Text);
	}

	// Token: 0x0600DF9A RID: 57242 RVA: 0x0020C9EF File Offset: 0x0020ABEF
	public static GClass3107 ReadEFTNotesNote(this EFTReaderClass reader)
	{
		return new GClass3107
		{
			Time = reader.ReadFloat(),
			Text = reader.ReadString()
		};
	}

	// Token: 0x0600DF9B RID: 57243 RVA: 0x00591C50 File Offset: 0x0058FE50
	public static void WriteEFTNotesNotesManagerNotesDescriptor(this EFTWriterClass writer, NotesManagerClass.GClass3109 target)
	{
		writer.WriteInt(target.Notes.Length);
		for (int i = 0; i < target.Notes.Length; i++)
		{
			writer.WriteEFTNotesNote(target.Notes[i]);
		}
	}

	// Token: 0x0600DF9C RID: 57244 RVA: 0x00591C8C File Offset: 0x0058FE8C
	public static NotesManagerClass.GClass3109 ReadEFTNotesNotesManagerNotesDescriptor(this EFTReaderClass reader)
	{
		NotesManagerClass.GClass3109 gclass = new NotesManagerClass.GClass3109();
		int num = reader.ReadInt();
		gclass.Notes = new GClass3107[num];
		for (int i = 0; i < num; i++)
		{
			gclass.Notes[i] = reader.ReadEFTNotesNote();
		}
		return gclass;
	}

	// Token: 0x0600DF9D RID: 57245 RVA: 0x0020CA0E File Offset: 0x0020AC0E
	public static void WriteEFTOperateStationaryWeaponOperationDescriptor(this EFTWriterClass writer, GClass1982 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.WeaponId);
	}

	// Token: 0x0600DF9E RID: 57246 RVA: 0x0020CA34 File Offset: 0x0020AC34
	public static GClass1982 ReadEFTOperateStationaryWeaponOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1982
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			WeaponId = reader.ReadString()
		};
	}

	// Token: 0x0600DF9F RID: 57247 RVA: 0x0020CA5F File Offset: 0x0020AC5F
	public static void WriteEFTOwnerItselfDescriptor(this EFTWriterClass writer, GClass1951 target)
	{
		writer.WriteEFTContainerDescriptor(target.Container);
	}

	// Token: 0x0600DFA0 RID: 57248 RVA: 0x0020CA6D File Offset: 0x0020AC6D
	public static GClass1951 ReadEFTOwnerItselfDescriptor(this EFTReaderClass reader)
	{
		return new GClass1951
		{
			Container = reader.ReadEFTContainerDescriptor()
		};
	}

	// Token: 0x0600DFA1 RID: 57249 RVA: 0x00591CD0 File Offset: 0x0058FED0
	public static void WriteEFTPlantTripwireOperationDescriptor(this EFTWriterClass writer, GClass1976 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.TripwireId);
		if (target.PlantingKitId != null)
		{
			writer.WriteBool(true);
			writer.WriteMongoId(target.PlantingKitId.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteClassVector3(target.FromPosition);
		writer.WriteClassVector3(target.ToPosition);
	}

	// Token: 0x0600DFA2 RID: 57250 RVA: 0x00591D48 File Offset: 0x0058FF48
	public static GClass1976 ReadEFTPlantTripwireOperationDescriptor(this EFTReaderClass reader)
	{
		GClass1976 gclass = new GClass1976();
		gclass.OperationId = reader.ReadUShort();
		gclass.OwnerId = reader.ReadMongoId();
		gclass.TripwireId = reader.ReadMongoId();
		if (reader.ReadBool())
		{
			gclass.PlantingKitId = new MongoID?(reader.ReadMongoId());
		}
		gclass.FromPosition = reader.ReadClassVector3();
		gclass.ToPosition = reader.ReadClassVector3();
		return gclass;
	}

	// Token: 0x0600DFA3 RID: 57251 RVA: 0x00591DB4 File Offset: 0x0058FFB4
	public static void WriteEFTPlayerVisualRepresentationDescriptor(this EFTWriterClass writer, GClass2214 target)
	{
		writer.WriteJsonTypePlayerInfo(target.Info);
		if (target.Customization != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.Customization.Count);
			using (Dictionary<EBodyModelPart, MongoID>.Enumerator enumerator = target.Customization.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<EBodyModelPart, MongoID> keyValuePair = enumerator.Current;
					writer.WriteEnum(keyValuePair.Key);
					writer.WriteMongoId(keyValuePair.Value);
				}
				goto IL_7D;
			}
		}
		writer.WriteBool(false);
		IL_7D:
		if (target.Equipment != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTInventoryEquipmentDescriptor(target.Equipment);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DFA4 RID: 57252 RVA: 0x00591E74 File Offset: 0x00590074
	public static GClass2214 ReadEFTPlayerVisualRepresentationDescriptor(this EFTReaderClass reader)
	{
		GClass2214 gclass = new GClass2214();
		gclass.Info = reader.ReadJsonTypePlayerInfo();
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			gclass.Customization = new Dictionary<EBodyModelPart, MongoID>();
			for (int i = 0; i < num; i++)
			{
				gclass.Customization[reader.ReadEnum<EBodyModelPart>()] = reader.ReadMongoId();
			}
		}
		if (reader.ReadBool())
		{
			gclass.Equipment = reader.ReadEFTInventoryEquipmentDescriptor();
		}
		return gclass;
	}

	// Token: 0x0600DFA5 RID: 57253 RVA: 0x0020CA80 File Offset: 0x0020AC80
	public static void WriteEFTPoisonComponentDescriptor(this EFTWriterClass writer, GClass1926 target)
	{
		writer.WriteFloat(target.Resource);
	}

	// Token: 0x0600DFA6 RID: 57254 RVA: 0x0020CA8E File Offset: 0x0020AC8E
	public static GClass1926 ReadEFTPoisonComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1926
		{
			Resource = reader.ReadFloat()
		};
	}

	// Token: 0x0600DFA7 RID: 57255 RVA: 0x0020CAA1 File Offset: 0x0020ACA1
	public static void WriteEFTPrestigePrestigeStatusData(this EFTWriterClass writer, GClass2660 target)
	{
		writer.WriteMongoId(target.TemplateId);
		writer.WriteInt(target.Timestamp);
	}

	// Token: 0x0600DFA8 RID: 57256 RVA: 0x0020CABB File Offset: 0x0020ACBB
	public static GClass2660 ReadEFTPrestigePrestigeStatusData(this EFTReaderClass reader)
	{
		return new GClass2660
		{
			TemplateId = reader.ReadMongoId(),
			Timestamp = reader.ReadInt()
		};
	}

	// Token: 0x0600DFA9 RID: 57257 RVA: 0x00591EE8 File Offset: 0x005900E8
	public static void WriteEFTProfileHealthInfo(this EFTWriterClass writer, Profile.ProfileHealthClass target)
	{
		writer.WriteInt(target.BodyParts.Count);
		foreach (KeyValuePair<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> keyValuePair in target.BodyParts)
		{
			writer.WriteEnum(keyValuePair.Key);
			writer.WriteEFTProfileHealthInfoBodyPartInfo(keyValuePair.Value);
		}
		writer.WriteEFTProfileHealthInfoValueInfo(target.Energy);
		writer.WriteEFTProfileHealthInfoValueInfo(target.Hydration);
		writer.WriteEFTProfileHealthInfoValueInfo(target.Temperature);
		writer.WriteEFTProfileHealthInfoValueInfo(target.Poison);
		if (target.UpdateTime != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.UpdateTime.Value);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DFAA RID: 57258 RVA: 0x00591FC0 File Offset: 0x005901C0
	public static Profile.ProfileHealthClass ReadEFTProfileHealthInfo(this EFTReaderClass reader)
	{
		Profile.ProfileHealthClass profileHealthClass = new Profile.ProfileHealthClass();
		int num = reader.ReadInt();
		profileHealthClass.BodyParts = new Dictionary<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass>();
		for (int i = 0; i < num; i++)
		{
			profileHealthClass.BodyParts[reader.ReadEnum<EBodyPart>()] = reader.ReadEFTProfileHealthInfoBodyPartInfo();
		}
		profileHealthClass.Energy = reader.ReadEFTProfileHealthInfoValueInfo();
		profileHealthClass.Hydration = reader.ReadEFTProfileHealthInfoValueInfo();
		profileHealthClass.Temperature = reader.ReadEFTProfileHealthInfoValueInfo();
		profileHealthClass.Poison = reader.ReadEFTProfileHealthInfoValueInfo();
		if (reader.ReadBool())
		{
			profileHealthClass.UpdateTime = new int?(reader.ReadInt());
		}
		return profileHealthClass;
	}

	// Token: 0x0600DFAB RID: 57259 RVA: 0x00592054 File Offset: 0x00590254
	public static void WriteEFTProfileHealthInfoBodyPartInfo(this EFTWriterClass writer, Profile.ProfileHealthClass.ProfileBodyPartHealthClass target)
	{
		writer.WriteEFTProfileHealthInfoValueInfo(target.Health);
		writer.WriteInt(target.Effects.Count);
		foreach (KeyValuePair<string, Profile.ProfileHealthClass.GClass2206> keyValuePair in target.Effects)
		{
			writer.WriteString(keyValuePair.Key);
			writer.WriteEFTProfileHealthInfoEffectInfo(keyValuePair.Value);
		}
	}

	// Token: 0x0600DFAC RID: 57260 RVA: 0x005920D8 File Offset: 0x005902D8
	public static Profile.ProfileHealthClass.ProfileBodyPartHealthClass ReadEFTProfileHealthInfoBodyPartInfo(this EFTReaderClass reader)
	{
		Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass = new Profile.ProfileHealthClass.ProfileBodyPartHealthClass();
		profileBodyPartHealthClass.Health = reader.ReadEFTProfileHealthInfoValueInfo();
		int num = reader.ReadInt();
		profileBodyPartHealthClass.Effects = new Dictionary<string, Profile.ProfileHealthClass.GClass2206>();
		for (int i = 0; i < num; i++)
		{
			profileBodyPartHealthClass.Effects[reader.ReadString()] = reader.ReadEFTProfileHealthInfoEffectInfo();
		}
		return profileBodyPartHealthClass;
	}

	// Token: 0x0600DFAD RID: 57261 RVA: 0x0020CADA File Offset: 0x0020ACDA
	public static void WriteEFTProfileHealthInfoEffectInfo(this EFTWriterClass writer, Profile.ProfileHealthClass.GClass2206 target)
	{
		writer.WriteFloat(target.Time);
	}

	// Token: 0x0600DFAE RID: 57262 RVA: 0x0020CAE8 File Offset: 0x0020ACE8
	public static Profile.ProfileHealthClass.GClass2206 ReadEFTProfileHealthInfoEffectInfo(this EFTReaderClass reader)
	{
		return new Profile.ProfileHealthClass.GClass2206
		{
			Time = reader.ReadFloat()
		};
	}

	// Token: 0x0600DFAF RID: 57263 RVA: 0x0020CAFB File Offset: 0x0020ACFB
	public static void WriteEFTProfileHealthInfoValueInfo(this EFTWriterClass writer, Profile.ProfileHealthClass.ValueInfo target)
	{
		writer.WriteFloat(target.Current);
		writer.WriteFloat(target.Minimum);
		writer.WriteFloat(target.Maximum);
		writer.WriteFloat(target.OverDamageReceivedMultiplier);
		writer.WriteFloat(target.EnvironmentDamageMultiplier);
	}

	// Token: 0x0600DFB0 RID: 57264 RVA: 0x00592130 File Offset: 0x00590330
	public static Profile.ProfileHealthClass.ValueInfo ReadEFTProfileHealthInfoValueInfo(this EFTReaderClass reader)
	{
		return new Profile.ProfileHealthClass.ValueInfo
		{
			Current = reader.ReadFloat(),
			Minimum = reader.ReadFloat(),
			Maximum = reader.ReadFloat(),
			OverDamageReceivedMultiplier = reader.ReadFloat(),
			EnvironmentDamageMultiplier = reader.ReadFloat()
		};
	}

	// Token: 0x0600DFB1 RID: 57265 RVA: 0x0020CB39 File Offset: 0x0020AD39
	public static void WriteEFTProfileMoneyTransferLimitData(this EFTWriterClass writer, Profile.GClass2209 target)
	{
		writer.WriteInt(target.nextResetTime);
		writer.WriteInt(target.remainingLimit);
		writer.WriteInt(target.totalLimit);
		writer.WriteInt(target.resetInterval);
	}

	// Token: 0x0600DFB2 RID: 57266 RVA: 0x0020CB6B File Offset: 0x0020AD6B
	public static Profile.GClass2209 ReadEFTProfileMoneyTransferLimitData(this EFTReaderClass reader)
	{
		return new Profile.GClass2209
		{
			nextResetTime = reader.ReadInt(),
			remainingLimit = reader.ReadInt(),
			totalLimit = reader.ReadInt(),
			resetInterval = reader.ReadInt()
		};
	}

	// Token: 0x0600DFB3 RID: 57267 RVA: 0x00592180 File Offset: 0x00590380
	public static void WriteEFTProfileUnlockedInfo(this EFTWriterClass writer, Profile.GClass2208 target)
	{
		writer.WriteInt(target.unlockedSchemeList.Count);
		for (int i = 0; i < target.unlockedSchemeList.Count; i++)
		{
			writer.WriteMongoId(target.unlockedSchemeList[i]);
		}
	}

	// Token: 0x0600DFB4 RID: 57268 RVA: 0x005921C8 File Offset: 0x005903C8
	public static Profile.GClass2208 ReadEFTProfileUnlockedInfo(this EFTReaderClass reader)
	{
		Profile.GClass2208 gclass = new Profile.GClass2208();
		int num = reader.ReadInt();
		gclass.unlockedSchemeList = new List<MongoID>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.unlockedSchemeList.Add(reader.ReadMongoId());
		}
		return gclass;
	}

	// Token: 0x0600DFB5 RID: 57269 RVA: 0x0020CBA2 File Offset: 0x0020ADA2
	public static void WriteEFTProfileBanDescriptor(this EFTWriterClass writer, GClass2222 target)
	{
		writer.WriteEnum(target.Type);
		writer.WriteLong(target.ExpirationTime);
	}

	// Token: 0x0600DFB6 RID: 57270 RVA: 0x0020CBBC File Offset: 0x0020ADBC
	public static GClass2222 ReadEFTProfileBanDescriptor(this EFTReaderClass reader)
	{
		return new GClass2222
		{
			Type = reader.ReadEnum<EBanType>(),
			ExpirationTime = reader.ReadLong()
		};
	}

	// Token: 0x0600DFB7 RID: 57271 RVA: 0x0059220C File Offset: 0x0059040C
	public static void WriteEFTProfileDescriptor(this EFTWriterClass writer, CompleteProfileDescriptorClass target)
	{
		writer.WriteMongoId(target.Id);
		writer.WriteString(target.AccountId);
		if (target.PetId != null)
		{
			writer.WriteBool(true);
			writer.WriteMongoId(target.PetId.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteFloat(target.KarmaValue);
		writer.WritePolymorph(target.Info);
		writer.WriteInt(target.Customization.Count);
		foreach (KeyValuePair<EBodyModelPart, MongoID> keyValuePair in target.Customization)
		{
			writer.WriteEnum(keyValuePair.Key);
			writer.WriteMongoId(keyValuePair.Value);
		}
		if (target.Encyclopedia != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.Encyclopedia.Count);
			using (Dictionary<MongoID, bool>.Enumerator enumerator2 = target.Encyclopedia.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<MongoID, bool> keyValuePair2 = enumerator2.Current;
					writer.WriteMongoId(keyValuePair2.Key);
					writer.WriteBool(keyValuePair2.Value);
				}
				goto IL_12A;
			}
		}
		writer.WriteBool(false);
		IL_12A:
		if (target.Health != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTProfileHealthInfo(target.Health);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteEFTInventoryDescriptor(target.Inventory);
		writer.WriteInt(target.InsuredItems.Length);
		for (int i = 0; i < target.InsuredItems.Length; i++)
		{
			writer.WriteJsonTypeInsuredProfileItems(target.InsuredItems[i]);
		}
		writer.WriteEFTSkillsDescriptor(target.Skills);
		writer.WriteEFTNotesNotesManagerNotesDescriptor(target.Notes);
		writer.WriteInt(target.TaskConditionCounters.Count);
		foreach (KeyValuePair<MongoID, GClass2227> keyValuePair3 in target.TaskConditionCounters)
		{
			writer.WriteMongoId(keyValuePair3.Key);
			writer.WriteEFTTaskConditionCounterDescriptor(keyValuePair3.Value);
		}
		writer.WriteInt(target.QuestsData.Count);
		for (int j = 0; j < target.QuestsData.Count; j++)
		{
			writer.WriteEFTQuestsQuestStatusData(target.QuestsData[j]);
		}
		writer.WriteInt(target.AchievementsData.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair4 in target.AchievementsData)
		{
			writer.WriteMongoId(keyValuePair4.Key);
			writer.WriteInt(keyValuePair4.Value);
		}
		writer.WriteInt(target.PrestigeData.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair5 in target.PrestigeData)
		{
			writer.WriteMongoId(keyValuePair5.Key);
			writer.WriteInt(keyValuePair5.Value);
		}
		writer.WriteInt(target.VariableData.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair6 in target.VariableData)
		{
			writer.WriteMongoId(keyValuePair6.Key);
			writer.WriteInt(keyValuePair6.Value);
		}
		writer.WriteEFTProfileUnlockedInfo(target.UnlockedRecipeInfo);
		writer.WriteEFTProfileMoneyTransferLimitData(target.TransferLimitData);
		writer.WriteInt(target.Bonuses.Length);
		for (int k = 0; k < target.Bonuses.Length; k++)
		{
			writer.WriteEFTBonusDescriptor(target.Bonuses[k]);
		}
		writer.WriteInt(target.WishList.Count);
		foreach (KeyValuePair<MongoID, byte> keyValuePair7 in target.WishList)
		{
			writer.WriteMongoId(keyValuePair7.Key);
			writer.WriteByte(keyValuePair7.Value);
		}
		writer.WriteEFTProfileStatsSeparatorDescriptor(target.Stats);
		writer.WriteInt(target.CheckedMagazines.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair8 in target.CheckedMagazines)
		{
			writer.WriteMongoId(keyValuePair8.Key);
			writer.WriteInt(keyValuePair8.Value);
		}
		writer.WriteInt(target.CheckedChambers.Count);
		for (int l = 0; l < target.CheckedChambers.Count; l++)
		{
			writer.WriteMongoId(target.CheckedChambers[l]);
		}
		writer.WriteInt(target.TradersInfo.Count);
		foreach (KeyValuePair<MongoID, TraderInfoClass> keyValuePair9 in target.TradersInfo)
		{
			writer.WriteMongoId(keyValuePair9.Key);
			writer.WriteEFTTraderInfoDescriptor(keyValuePair9.Value);
		}
	}

	// Token: 0x0600DFB8 RID: 57272 RVA: 0x00592790 File Offset: 0x00590990
	public static CompleteProfileDescriptorClass ReadEFTProfileDescriptor(this EFTReaderClass reader)
	{
		CompleteProfileDescriptorClass completeProfileDescriptorClass = new CompleteProfileDescriptorClass();
		completeProfileDescriptorClass.Id = reader.ReadMongoId();
		completeProfileDescriptorClass.AccountId = reader.ReadString();
		if (reader.ReadBool())
		{
			completeProfileDescriptorClass.PetId = new MongoID?(reader.ReadMongoId());
		}
		completeProfileDescriptorClass.KarmaValue = reader.ReadFloat();
		completeProfileDescriptorClass.Info = reader.ReadPolymorph<ProfileInfoClass>();
		int num = reader.ReadInt();
		completeProfileDescriptorClass.Customization = new Dictionary<EBodyModelPart, MongoID>();
		for (int i = 0; i < num; i++)
		{
			completeProfileDescriptorClass.Customization[reader.ReadEnum<EBodyModelPart>()] = reader.ReadMongoId();
		}
		if (reader.ReadBool())
		{
			int num2 = reader.ReadInt();
			completeProfileDescriptorClass.Encyclopedia = new Dictionary<MongoID, bool>();
			for (int j = 0; j < num2; j++)
			{
				completeProfileDescriptorClass.Encyclopedia[reader.ReadMongoId()] = reader.ReadBool();
			}
		}
		if (reader.ReadBool())
		{
			completeProfileDescriptorClass.Health = reader.ReadEFTProfileHealthInfo();
		}
		completeProfileDescriptorClass.Inventory = reader.ReadEFTInventoryDescriptor();
		int num3 = reader.ReadInt();
		completeProfileDescriptorClass.InsuredItems = new InsuredItemClass[num3];
		for (int k = 0; k < num3; k++)
		{
			completeProfileDescriptorClass.InsuredItems[k] = reader.ReadJsonTypeInsuredProfileItems();
		}
		completeProfileDescriptorClass.Skills = reader.ReadEFTSkillsDescriptor();
		completeProfileDescriptorClass.Notes = reader.ReadEFTNotesNotesManagerNotesDescriptor();
		int num4 = reader.ReadInt();
		completeProfileDescriptorClass.TaskConditionCounters = new Dictionary<MongoID, GClass2227>();
		for (int l = 0; l < num4; l++)
		{
			completeProfileDescriptorClass.TaskConditionCounters[reader.ReadMongoId()] = reader.ReadEFTTaskConditionCounterDescriptor();
		}
		int num5 = reader.ReadInt();
		completeProfileDescriptorClass.QuestsData = new List<QuestDataClass>(num5);
		for (int m = 0; m < num5; m++)
		{
			completeProfileDescriptorClass.QuestsData.Add(reader.ReadEFTQuestsQuestStatusData());
		}
		int num6 = reader.ReadInt();
		completeProfileDescriptorClass.AchievementsData = new Dictionary<MongoID, int>();
		for (int n = 0; n < num6; n++)
		{
			completeProfileDescriptorClass.AchievementsData[reader.ReadMongoId()] = reader.ReadInt();
		}
		int num7 = reader.ReadInt();
		completeProfileDescriptorClass.PrestigeData = new Dictionary<MongoID, int>();
		for (int num8 = 0; num8 < num7; num8++)
		{
			completeProfileDescriptorClass.PrestigeData[reader.ReadMongoId()] = reader.ReadInt();
		}
		int num9 = reader.ReadInt();
		completeProfileDescriptorClass.VariableData = new Dictionary<MongoID, int>();
		for (int num10 = 0; num10 < num9; num10++)
		{
			completeProfileDescriptorClass.VariableData[reader.ReadMongoId()] = reader.ReadInt();
		}
		completeProfileDescriptorClass.UnlockedRecipeInfo = reader.ReadEFTProfileUnlockedInfo();
		completeProfileDescriptorClass.TransferLimitData = reader.ReadEFTProfileMoneyTransferLimitData();
		int num11 = reader.ReadInt();
		completeProfileDescriptorClass.Bonuses = new ProfileBonusesClass[num11];
		for (int num12 = 0; num12 < num11; num12++)
		{
			completeProfileDescriptorClass.Bonuses[num12] = reader.ReadEFTBonusDescriptor();
		}
		int num13 = reader.ReadInt();
		completeProfileDescriptorClass.WishList = new Dictionary<MongoID, byte>();
		for (int num14 = 0; num14 < num13; num14++)
		{
			completeProfileDescriptorClass.WishList[reader.ReadMongoId()] = reader.ReadByte();
		}
		completeProfileDescriptorClass.Stats = reader.ReadEFTProfileStatsSeparatorDescriptor();
		int num15 = reader.ReadInt();
		completeProfileDescriptorClass.CheckedMagazines = new Dictionary<MongoID, int>();
		for (int num16 = 0; num16 < num15; num16++)
		{
			completeProfileDescriptorClass.CheckedMagazines[reader.ReadMongoId()] = reader.ReadInt();
		}
		int num17 = reader.ReadInt();
		completeProfileDescriptorClass.CheckedChambers = new List<MongoID>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			completeProfileDescriptorClass.CheckedChambers.Add(reader.ReadMongoId());
		}
		int num19 = reader.ReadInt();
		completeProfileDescriptorClass.TradersInfo = new Dictionary<MongoID, TraderInfoClass>();
		for (int num20 = 0; num20 < num19; num20++)
		{
			completeProfileDescriptorClass.TradersInfo[reader.ReadMongoId()] = reader.ReadEFTTraderInfoDescriptor();
		}
		return completeProfileDescriptorClass;
	}

	// Token: 0x0600DFB9 RID: 57273 RVA: 0x00592B34 File Offset: 0x00590D34
	public static void WriteEFTProfileInfoDescriptor(this EFTWriterClass writer, ProfileInfoClass target)
	{
		writer.WriteString(target.Nickname);
		writer.WriteString(target.MainProfileNickname);
		writer.WriteEnum(target.Side);
		writer.WriteInt(target.PrestigeLevel);
		writer.WriteInt(target.RegistrationDate);
		writer.WriteDouble(target.SavageLockTime);
		writer.WriteString(target.GroupId);
		writer.WriteString(target.TeamId);
		writer.WriteString(target.EntryPoint);
		writer.WriteLong(target.NicknameChangeDate);
		writer.WriteString(target.GameVersion);
		writer.WriteEnum(target.Type);
		writer.WriteBool(target.HasCoopExtension);
		writer.WriteBool(target.HasPveGame);
		writer.WriteBool(target.IsStreamerModeAvailable);
		writer.WriteBool(target.GroupInviteRestriction);
		writer.WriteInt(target.Bans.Count);
		for (int i = 0; i < target.Bans.Count; i++)
		{
			writer.WriteEFTProfileBanDescriptor(target.Bans[i]);
		}
		writer.WriteEFTProfileSettings(target.Settings);
		writer.WriteEnum(target.MemberCategory);
		writer.WriteEnum(target.SelectedMemberCategory);
		writer.WriteInt(target.Experience);
		writer.WriteInt(target.Level);
		writer.WriteBool(target.LockedMoveCommands);
	}

	// Token: 0x0600DFBA RID: 57274 RVA: 0x00592C84 File Offset: 0x00590E84
	public static ProfileInfoClass ReadEFTProfileInfoDescriptor(this EFTReaderClass reader)
	{
		ProfileInfoClass profileInfoClass = new ProfileInfoClass();
		profileInfoClass.Nickname = reader.ReadString();
		profileInfoClass.MainProfileNickname = reader.ReadString();
		profileInfoClass.Side = reader.ReadEnum<EPlayerSide>();
		profileInfoClass.PrestigeLevel = reader.ReadInt();
		profileInfoClass.RegistrationDate = reader.ReadInt();
		profileInfoClass.SavageLockTime = reader.ReadDouble();
		profileInfoClass.GroupId = reader.ReadString();
		profileInfoClass.TeamId = reader.ReadString();
		profileInfoClass.EntryPoint = reader.ReadString();
		profileInfoClass.NicknameChangeDate = reader.ReadLong();
		profileInfoClass.GameVersion = reader.ReadString();
		profileInfoClass.Type = reader.ReadEnum<EProfileType>();
		profileInfoClass.HasCoopExtension = reader.ReadBool();
		profileInfoClass.HasPveGame = reader.ReadBool();
		profileInfoClass.IsStreamerModeAvailable = reader.ReadBool();
		profileInfoClass.GroupInviteRestriction = reader.ReadBool();
		int num = reader.ReadInt();
		profileInfoClass.Bans = new List<GClass2222>(num);
		for (int i = 0; i < num; i++)
		{
			profileInfoClass.Bans.Add(reader.ReadEFTProfileBanDescriptor());
		}
		profileInfoClass.Settings = reader.ReadEFTProfileSettings();
		profileInfoClass.MemberCategory = reader.ReadEnum<EMemberCategory>();
		profileInfoClass.SelectedMemberCategory = reader.ReadEnum<EMemberCategory>();
		profileInfoClass.Experience = reader.ReadInt();
		profileInfoClass.Level = reader.ReadInt();
		profileInfoClass.LockedMoveCommands = reader.ReadBool();
		return profileInfoClass;
	}

	// Token: 0x0600DFBB RID: 57275 RVA: 0x00592DD0 File Offset: 0x00590FD0
	public static void WriteEFTProfileSettings(this EFTWriterClass writer, ProfileInfoSettingsClass target)
	{
		writer.WriteEnum(target.Role);
		writer.WriteEnum(target.BotDifficulty);
		writer.WriteInt(target.Experience);
		writer.WriteDouble(target.StandingForKill);
		writer.WriteDouble(target.AggressorBonus);
		writer.WriteBool(target.UseSimpleAnimator);
	}

	// Token: 0x0600DFBC RID: 57276 RVA: 0x00592E28 File Offset: 0x00591028
	public static ProfileInfoSettingsClass ReadEFTProfileSettings(this EFTReaderClass reader)
	{
		return new ProfileInfoSettingsClass
		{
			Role = reader.ReadEnum<WildSpawnType>(),
			BotDifficulty = reader.ReadEnum<BotDifficulty>(),
			Experience = reader.ReadInt(),
			StandingForKill = reader.ReadDouble(),
			AggressorBonus = reader.ReadDouble(),
			UseSimpleAnimator = reader.ReadBool()
		};
	}

	// Token: 0x0600DFBD RID: 57277 RVA: 0x00592E84 File Offset: 0x00591084
	public static void WriteEFTProfileStatsDescriptor(this EFTWriterClass writer, ProfileEftStatsClass target)
	{
		writer.WriteEFTCounterCollectionDescriptor(target.SessionCounters);
		writer.WriteEFTCounterCollectionDescriptor(target.OverallCounters);
		writer.WriteFloat(target.SessionExperienceMult);
		writer.WriteFloat(target.ExperienceBonusMult);
		writer.WriteInt(target.TotalSessionExperience);
		writer.WriteInt(target.LastSessionDate);
		if (target.Aggressor != null)
		{
			writer.WriteBool(true);
			writer.WriteAggressorStats(target.Aggressor);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteInt(target.DroppedItems.Count);
		for (int i = 0; i < target.DroppedItems.Count; i++)
		{
			writer.WriteEFTDroppedItem(target.DroppedItems[i]);
		}
		writer.WriteInt(target.FoundInRaidItems.Count);
		for (int j = 0; j < target.FoundInRaidItems.Count; j++)
		{
			writer.WriteEFTFoundInRaidItem(target.FoundInRaidItems[j]);
		}
		writer.WriteInt(target.Victims.Count);
		for (int k = 0; k < target.Victims.Count; k++)
		{
			writer.WriteEFTVictimStats(target.Victims[k]);
		}
		writer.WriteInt(target.CarriedQuestItems.Count);
		for (int l = 0; l < target.CarriedQuestItems.Count; l++)
		{
			writer.WriteMongoId(target.CarriedQuestItems[l]);
		}
		if (target.DamageHistory != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTDamageHistoryDescriptor(target.DamageHistory);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.DeathCause != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTDeathCause(target.DeathCause);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.LastPlayerState != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTPlayerVisualRepresentationDescriptor(target.LastPlayerState);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteLong(target.TotalInGameTime);
		writer.WriteEnum(target.SurvivorClass);
	}

	// Token: 0x0600DFBE RID: 57278 RVA: 0x00593068 File Offset: 0x00591268
	public static ProfileEftStatsClass ReadEFTProfileStatsDescriptor(this EFTReaderClass reader)
	{
		ProfileEftStatsClass profileEftStatsClass = new ProfileEftStatsClass();
		profileEftStatsClass.SessionCounters = reader.ReadEFTCounterCollectionDescriptor();
		profileEftStatsClass.OverallCounters = reader.ReadEFTCounterCollectionDescriptor();
		profileEftStatsClass.SessionExperienceMult = reader.ReadFloat();
		profileEftStatsClass.ExperienceBonusMult = reader.ReadFloat();
		profileEftStatsClass.TotalSessionExperience = reader.ReadInt();
		profileEftStatsClass.LastSessionDate = reader.ReadInt();
		if (reader.ReadBool())
		{
			profileEftStatsClass.Aggressor = reader.ReadAggressorStats();
		}
		int num = reader.ReadInt();
		profileEftStatsClass.DroppedItems = new List<GClass2185>(num);
		for (int i = 0; i < num; i++)
		{
			profileEftStatsClass.DroppedItems.Add(reader.ReadEFTDroppedItem());
		}
		int num2 = reader.ReadInt();
		profileEftStatsClass.FoundInRaidItems = new List<GClass2186>(num2);
		for (int j = 0; j < num2; j++)
		{
			profileEftStatsClass.FoundInRaidItems.Add(reader.ReadEFTFoundInRaidItem());
		}
		int num3 = reader.ReadInt();
		profileEftStatsClass.Victims = new List<GClass2201>(num3);
		for (int k = 0; k < num3; k++)
		{
			profileEftStatsClass.Victims.Add(reader.ReadEFTVictimStats());
		}
		int num4 = reader.ReadInt();
		profileEftStatsClass.CarriedQuestItems = new List<MongoID>(num4);
		for (int l = 0; l < num4; l++)
		{
			profileEftStatsClass.CarriedQuestItems.Add(reader.ReadMongoId());
		}
		if (reader.ReadBool())
		{
			profileEftStatsClass.DamageHistory = reader.ReadEFTDamageHistoryDescriptor();
		}
		if (reader.ReadBool())
		{
			profileEftStatsClass.DeathCause = reader.ReadEFTDeathCause();
		}
		if (reader.ReadBool())
		{
			profileEftStatsClass.LastPlayerState = reader.ReadEFTPlayerVisualRepresentationDescriptor();
		}
		profileEftStatsClass.TotalInGameTime = reader.ReadLong();
		profileEftStatsClass.SurvivorClass = reader.ReadEnum<ProfileStats.ESurvivorClass>();
		return profileEftStatsClass;
	}

	// Token: 0x0600DFBF RID: 57279 RVA: 0x00593200 File Offset: 0x00591400
	public static void WriteEFTProfileStatsSeparatorDescriptor(this EFTWriterClass writer, ProfileStatsClass target)
	{
		if (target.Eft != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTProfileStatsDescriptor(target.Eft);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.Arena != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTProfileStatsDescriptor(target.Arena);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DFC0 RID: 57280 RVA: 0x00593254 File Offset: 0x00591454
	public static ProfileStatsClass ReadEFTProfileStatsSeparatorDescriptor(this EFTReaderClass reader)
	{
		ProfileStatsClass profileStatsClass = new ProfileStatsClass();
		if (reader.ReadBool())
		{
			profileStatsClass.Eft = reader.ReadEFTProfileStatsDescriptor();
		}
		if (reader.ReadBool())
		{
			profileStatsClass.Arena = reader.ReadEFTProfileStatsDescriptor();
		}
		return profileStatsClass;
	}

	// Token: 0x0600DFC1 RID: 57281 RVA: 0x0020CBDB File Offset: 0x0020ADDB
	public static void WriteEFTQuestAcceptDescriptor(this EFTWriterClass writer, GClass1991 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.QuestId);
	}

	// Token: 0x0600DFC2 RID: 57282 RVA: 0x0020CC01 File Offset: 0x0020AE01
	public static GClass1991 ReadEFTQuestAcceptDescriptor(this EFTReaderClass reader)
	{
		return new GClass1991
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			QuestId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DFC3 RID: 57283 RVA: 0x0020CC2C File Offset: 0x0020AE2C
	public static void WriteEFTQuestFinishDescriptor(this EFTWriterClass writer, GClass1992 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.QuestId);
	}

	// Token: 0x0600DFC4 RID: 57284 RVA: 0x0020CC52 File Offset: 0x0020AE52
	public static GClass1992 ReadEFTQuestFinishDescriptor(this EFTReaderClass reader)
	{
		return new GClass1992
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			QuestId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DFC5 RID: 57285 RVA: 0x00593290 File Offset: 0x00591490
	public static void WriteEFTQuestHandoverDescriptor(this EFTWriterClass writer, GClass1993 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteInt(target.ItemIds.Length);
		for (int i = 0; i < target.ItemIds.Length; i++)
		{
			writer.WriteMongoId(target.ItemIds[i]);
		}
		writer.WriteMongoId(target.ConditionId);
		writer.WriteMongoId(target.QuestId);
	}

	// Token: 0x0600DFC6 RID: 57286 RVA: 0x00593300 File Offset: 0x00591500
	public static GClass1993 ReadEFTQuestHandoverDescriptor(this EFTReaderClass reader)
	{
		GClass1993 gclass = new GClass1993();
		gclass.OperationId = reader.ReadUShort();
		gclass.OwnerId = reader.ReadMongoId();
		int num = reader.ReadInt();
		gclass.ItemIds = new MongoID[num];
		for (int i = 0; i < num; i++)
		{
			gclass.ItemIds[i] = reader.ReadMongoId();
		}
		gclass.ConditionId = reader.ReadMongoId();
		gclass.QuestId = reader.ReadMongoId();
		return gclass;
	}

	// Token: 0x0600DFC7 RID: 57287 RVA: 0x00593378 File Offset: 0x00591578
	public static void WriteEFTQuestsQuestStatusData(this EFTWriterClass writer, QuestDataClass target)
	{
		writer.WriteString(target.Id);
		writer.WriteInt(target.StartTime);
		writer.WriteEnum(target.Status);
		writer.WriteInt(target.StatusStartTimestamps.Count);
		foreach (KeyValuePair<EQuestStatus, double> keyValuePair in target.StatusStartTimestamps)
		{
			writer.WriteEnum(keyValuePair.Key);
			writer.WriteDouble(keyValuePair.Value);
		}
		writer.WriteInt(target.CompletedConditions.Count);
		foreach (MongoID mongoId in target.CompletedConditions)
		{
			writer.WriteMongoId(mongoId);
		}
		writer.WriteInt(target.AvailableAfter);
	}

	// Token: 0x0600DFC8 RID: 57288 RVA: 0x00593474 File Offset: 0x00591674
	public static QuestDataClass ReadEFTQuestsQuestStatusData(this EFTReaderClass reader)
	{
		QuestDataClass questDataClass = new QuestDataClass();
		questDataClass.Id = reader.ReadString();
		questDataClass.StartTime = reader.ReadInt();
		questDataClass.Status = reader.ReadEnum<EQuestStatus>();
		int num = reader.ReadInt();
		questDataClass.StatusStartTimestamps = new Dictionary<EQuestStatus, double>();
		for (int i = 0; i < num; i++)
		{
			questDataClass.StatusStartTimestamps[reader.ReadEnum<EQuestStatus>()] = reader.ReadDouble();
		}
		int num2 = reader.ReadInt();
		questDataClass.CompletedConditions = new HashSet<MongoID>();
		for (int j = 0; j < num2; j++)
		{
			questDataClass.CompletedConditions.Add(reader.ReadMongoId());
		}
		questDataClass.AvailableAfter = reader.ReadInt();
		return questDataClass;
	}

	// Token: 0x0600DFC9 RID: 57289 RVA: 0x0020CC7D File Offset: 0x0020AE7D
	public static void WriteEFTRecodableComponentDescriptor(this EFTWriterClass writer, GClass1943 target)
	{
		writer.WriteBool(target.IsEncoded);
	}

	// Token: 0x0600DFCA RID: 57290 RVA: 0x0020CC8B File Offset: 0x0020AE8B
	public static GClass1943 ReadEFTRecodableComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1943
		{
			IsEncoded = reader.ReadBool()
		};
	}

	// Token: 0x0600DFCB RID: 57291 RVA: 0x0020CC9E File Offset: 0x0020AE9E
	public static void WriteEFTRemoveOperationDescriptor(this EFTWriterClass writer, GClass1977 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.ItemId);
	}

	// Token: 0x0600DFCC RID: 57292 RVA: 0x0020CCC4 File Offset: 0x0020AEC4
	public static GClass1977 ReadEFTRemoveOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1977
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DFCD RID: 57293 RVA: 0x0020CCEF File Offset: 0x0020AEEF
	public static void WriteEFTRepairableComponentDescriptor(this EFTWriterClass writer, GClass1932 target)
	{
		writer.WriteFloat(target.Durability);
		writer.WriteFloat(target.MaxDurability);
	}

	// Token: 0x0600DFCE RID: 57294 RVA: 0x0020CD09 File Offset: 0x0020AF09
	public static GClass1932 ReadEFTRepairableComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1932
		{
			Durability = reader.ReadFloat(),
			MaxDurability = reader.ReadFloat()
		};
	}

	// Token: 0x0600DFCF RID: 57295 RVA: 0x00593524 File Offset: 0x00591724
	public static void WriteEFTRepairEnhancementComponentDescriptor(this EFTWriterClass writer, GClass1942 target)
	{
		if (target.BuffType != null)
		{
			writer.WriteBool(true);
			writer.WriteEnum(target.BuffType.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.BuffRarity != null)
		{
			writer.WriteBool(true);
			writer.WriteEnum(target.BuffRarity.Value);
		}
		else
		{
			writer.WriteBool(false);
		}
		writer.WriteFloat(target.Value);
		writer.WriteFloat(target.ThresholdDurability);
	}

	// Token: 0x0600DFD0 RID: 57296 RVA: 0x005935A8 File Offset: 0x005917A8
	public static GClass1942 ReadEFTRepairEnhancementComponentDescriptor(this EFTReaderClass reader)
	{
		GClass1942 gclass = new GClass1942();
		if (reader.ReadBool())
		{
			gclass.BuffType = new ERepairBuffType?(reader.ReadEnum<ERepairBuffType>());
		}
		if (reader.ReadBool())
		{
			gclass.BuffRarity = new EBuffRarity?(reader.ReadEnum<EBuffRarity>());
		}
		gclass.Value = reader.ReadFloat();
		gclass.ThresholdDurability = reader.ReadFloat();
		return gclass;
	}

	// Token: 0x0600DFD1 RID: 57297 RVA: 0x0020CD28 File Offset: 0x0020AF28
	public static void WriteEFTRepairKitComponentDescriptor(this EFTWriterClass writer, GClass1941 target)
	{
		writer.WriteFloat(target.Resource);
	}

	// Token: 0x0600DFD2 RID: 57298 RVA: 0x0020CD36 File Offset: 0x0020AF36
	public static GClass1941 ReadEFTRepairKitComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1941
		{
			Resource = reader.ReadFloat()
		};
	}

	// Token: 0x0600DFD3 RID: 57299 RVA: 0x0020CD49 File Offset: 0x0020AF49
	public static void WriteEFTResourceItemComponentDescriptor(this EFTWriterClass writer, GClass1927 target)
	{
		writer.WriteFloat(target.Resource);
	}

	// Token: 0x0600DFD4 RID: 57300 RVA: 0x0020CD57 File Offset: 0x0020AF57
	public static GClass1927 ReadEFTResourceItemComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1927
		{
			Resource = reader.ReadFloat()
		};
	}

	// Token: 0x0600DFD5 RID: 57301 RVA: 0x00593608 File Offset: 0x00591808
	public static void WriteEFTSceneResourceKey(this EFTWriterClass writer, SceneResourceKey target)
	{
		if (target.path != null)
		{
			writer.WriteBool(true);
			writer.WriteString(target.path);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.rcid != null)
		{
			writer.WriteBool(true);
			writer.WriteString(target.rcid);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DFD6 RID: 57302 RVA: 0x0059365C File Offset: 0x0059185C
	public static SceneResourceKey ReadEFTSceneResourceKey(this EFTReaderClass reader)
	{
		SceneResourceKey sceneResourceKey = new SceneResourceKey();
		if (reader.ReadBool())
		{
			sceneResourceKey.path = reader.ReadString();
		}
		if (reader.ReadBool())
		{
			sceneResourceKey.rcid = reader.ReadString();
		}
		return sceneResourceKey;
	}

	// Token: 0x0600DFD7 RID: 57303 RVA: 0x00593698 File Offset: 0x00591898
	public static void WriteEFTResourceKey(this EFTWriterClass writer, ResourceKey target)
	{
		if (target.path != null)
		{
			writer.WriteBool(true);
			writer.WriteString(target.path);
		}
		else
		{
			writer.WriteBool(false);
		}
		if (target.rcid != null)
		{
			writer.WriteBool(true);
			writer.WriteString(target.rcid);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DFD8 RID: 57304 RVA: 0x005936EC File Offset: 0x005918EC
	public static ResourceKey ReadEFTResourceKey(this EFTReaderClass reader)
	{
		ResourceKey resourceKey = new ResourceKey();
		if (reader.ReadBool())
		{
			resourceKey.path = reader.ReadString();
		}
		if (reader.ReadBool())
		{
			resourceKey.rcid = reader.ReadString();
		}
		return resourceKey;
	}

	// Token: 0x0600DFD9 RID: 57305 RVA: 0x0020CD6A File Offset: 0x0020AF6A
	public static void WriteEFTSetDialogProgressOperationDescriptor(this EFTWriterClass writer, GClass1978 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.TraderId);
		writer.WriteMongoId(target.DialogId);
		writer.WriteMongoId(target.LineId);
	}

	// Token: 0x0600DFDA RID: 57306 RVA: 0x00593728 File Offset: 0x00591928
	public static GClass1978 ReadEFTSetDialogProgressOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1978
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			TraderId = reader.ReadMongoId(),
			DialogId = reader.ReadMongoId(),
			LineId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DFDB RID: 57307 RVA: 0x00593778 File Offset: 0x00591978
	public static void WriteEFTSetupItemOperationDescriptor(this EFTWriterClass writer, GClass1979 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteString(target.ZoneId);
		writer.WriteClassVector3(target.Position);
		writer.WriteClassQuaternion(target.Rotation);
		writer.WriteFloat(target.SetupTime);
	}

	// Token: 0x0600DFDC RID: 57308 RVA: 0x005937DC File Offset: 0x005919DC
	public static GClass1979 ReadEFTSetupItemOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1979
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			ZoneId = reader.ReadString(),
			Position = reader.ReadClassVector3(),
			Rotation = reader.ReadClassQuaternion(),
			SetupTime = reader.ReadFloat()
		};
	}

	// Token: 0x0600DFDD RID: 57309 RVA: 0x0020CDA8 File Offset: 0x0020AFA8
	public static void WriteEFTSetVariableOperationDescriptor(this EFTWriterClass writer, GClass1980 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteMongoId(target.VariableId);
		writer.WriteInt(target.Value);
	}

	// Token: 0x0600DFDE RID: 57310 RVA: 0x0020CDDA File Offset: 0x0020AFDA
	public static GClass1980 ReadEFTSetVariableOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1980
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			VariableId = reader.ReadMongoId(),
			Value = reader.ReadInt()
		};
	}

	// Token: 0x0600DFDF RID: 57311 RVA: 0x0020CE11 File Offset: 0x0020B011
	public static void WriteEFTShellTemplateDescriptor(this EFTWriterClass writer, GClass1916 target)
	{
		writer.WriteMongoId(target.AmmoTemplateId);
	}

	// Token: 0x0600DFE0 RID: 57312 RVA: 0x0020CE1F File Offset: 0x0020B01F
	public static GClass1916 ReadEFTShellTemplateDescriptor(this EFTReaderClass reader)
	{
		return new GClass1916
		{
			AmmoTemplateId = reader.ReadMongoId()
		};
	}

	// Token: 0x0600DFE1 RID: 57313 RVA: 0x00593844 File Offset: 0x00591A44
	public static void WriteEFTSightComponentDescriptor(this EFTWriterClass writer, GClass1933 target)
	{
		writer.WriteInt(target.SelectedSightScope);
		writer.WriteInt(target.ScopesSelectedModes.Length);
		for (int i = 0; i < target.ScopesSelectedModes.Length; i++)
		{
			writer.WriteInt(target.ScopesSelectedModes[i]);
		}
		writer.WriteInt(target.ScopesSelectedCalibPoints.Length);
		for (int j = 0; j < target.ScopesSelectedCalibPoints.Length; j++)
		{
			writer.WriteInt(target.ScopesSelectedCalibPoints[j]);
		}
		writer.WriteFloat(target.ScopeZoomValue);
	}

	// Token: 0x0600DFE2 RID: 57314 RVA: 0x005938C8 File Offset: 0x00591AC8
	public static GClass1933 ReadEFTSightComponentDescriptor(this EFTReaderClass reader)
	{
		GClass1933 gclass = new GClass1933();
		gclass.SelectedSightScope = reader.ReadInt();
		int num = reader.ReadInt();
		gclass.ScopesSelectedModes = new int[num];
		for (int i = 0; i < num; i++)
		{
			gclass.ScopesSelectedModes[i] = reader.ReadInt();
		}
		int num2 = reader.ReadInt();
		gclass.ScopesSelectedCalibPoints = new int[num2];
		for (int j = 0; j < num2; j++)
		{
			gclass.ScopesSelectedCalibPoints[j] = reader.ReadInt();
		}
		gclass.ScopeZoomValue = reader.ReadFloat();
		return gclass;
	}

	// Token: 0x0600DFE3 RID: 57315 RVA: 0x00593954 File Offset: 0x00591B54
	public static void WriteEFTSkillsDescriptor(this EFTWriterClass writer, SkillsDescriptorClass target)
	{
		writer.WriteInt(target.Common.Length);
		for (int i = 0; i < target.Common.Length; i++)
		{
			writer.WriteEFTSkillsDescriptorSkillInfoDescriptor(target.Common[i]);
		}
		writer.WriteInt(target.Mastering.Length);
		for (int j = 0; j < target.Mastering.Length; j++)
		{
			writer.WriteEFTSkillsDescriptorMasteringInfoDescriptor(target.Mastering[j]);
		}
	}

	// Token: 0x0600DFE4 RID: 57316 RVA: 0x005939C0 File Offset: 0x00591BC0
	public static SkillsDescriptorClass ReadEFTSkillsDescriptor(this EFTReaderClass reader)
	{
		SkillsDescriptorClass skillsDescriptorClass = new SkillsDescriptorClass();
		int num = reader.ReadInt();
		skillsDescriptorClass.Common = new SkillsDescriptorClass.GClass2225[num];
		for (int i = 0; i < num; i++)
		{
			skillsDescriptorClass.Common[i] = reader.ReadEFTSkillsDescriptorSkillInfoDescriptor();
		}
		int num2 = reader.ReadInt();
		skillsDescriptorClass.Mastering = new SkillsDescriptorClass.GClass2226[num2];
		for (int j = 0; j < num2; j++)
		{
			skillsDescriptorClass.Mastering[j] = reader.ReadEFTSkillsDescriptorMasteringInfoDescriptor();
		}
		return skillsDescriptorClass;
	}

	// Token: 0x0600DFE5 RID: 57317 RVA: 0x0020CE32 File Offset: 0x0020B032
	public static void WriteEFTSkillsDescriptorMasteringInfoDescriptor(this EFTWriterClass writer, SkillsDescriptorClass.GClass2226 target)
	{
		writer.WriteString(target.Id);
		writer.WriteFloat(target.Progress);
	}

	// Token: 0x0600DFE6 RID: 57318 RVA: 0x0020CE4C File Offset: 0x0020B04C
	public static SkillsDescriptorClass.GClass2226 ReadEFTSkillsDescriptorMasteringInfoDescriptor(this EFTReaderClass reader)
	{
		return new SkillsDescriptorClass.GClass2226
		{
			Id = reader.ReadString(),
			Progress = reader.ReadFloat()
		};
	}

	// Token: 0x0600DFE7 RID: 57319 RVA: 0x0020CE6B File Offset: 0x0020B06B
	public static void WriteEFTSkillsDescriptorSkillInfoDescriptor(this EFTWriterClass writer, SkillsDescriptorClass.GClass2225 target)
	{
		writer.WriteEnum(target.Id);
		writer.WriteFloat(target.Progress);
		writer.WriteFloat(target.PointsEarnedDuringSession);
		writer.WriteInt(target.LastAccess);
	}

	// Token: 0x0600DFE8 RID: 57320 RVA: 0x0020CE9D File Offset: 0x0020B09D
	public static SkillsDescriptorClass.GClass2225 ReadEFTSkillsDescriptorSkillInfoDescriptor(this EFTReaderClass reader)
	{
		return new SkillsDescriptorClass.GClass2225
		{
			Id = reader.ReadEnum<ESkillId>(),
			Progress = reader.ReadFloat(),
			PointsEarnedDuringSession = reader.ReadFloat(),
			LastAccess = reader.ReadInt()
		};
	}

	// Token: 0x0600DFE9 RID: 57321 RVA: 0x0020CED4 File Offset: 0x0020B0D4
	public static void WriteEFTSlotDescriptor(this EFTWriterClass writer, GClass1915 target)
	{
		writer.WriteByte(target.SlotNumber);
		writer.WriteEFTItemDescriptor(target.ContainedItem);
	}

	// Token: 0x0600DFEA RID: 57322 RVA: 0x0020CEEE File Offset: 0x0020B0EE
	public static GClass1915 ReadEFTSlotDescriptor(this EFTReaderClass reader)
	{
		return new GClass1915
		{
			SlotNumber = reader.ReadByte(),
			ContainedItem = reader.ReadEFTItemDescriptor()
		};
	}

	// Token: 0x0600DFEB RID: 57323 RVA: 0x0020CF0D File Offset: 0x0020B10D
	public static void WriteEFTSlotItemAddressDescriptor(this EFTWriterClass writer, GClass1952 target)
	{
		writer.WriteEFTContainerDescriptor(target.Container);
	}

	// Token: 0x0600DFEC RID: 57324 RVA: 0x0020CF1B File Offset: 0x0020B11B
	public static GClass1952 ReadEFTSlotItemAddressDescriptor(this EFTReaderClass reader)
	{
		return new GClass1952
		{
			Container = reader.ReadEFTContainerDescriptor()
		};
	}

	// Token: 0x0600DFED RID: 57325 RVA: 0x00593A34 File Offset: 0x00591C34
	public static void WriteEFTSplitOperationDescriptor(this EFTWriterClass writer, SplitDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteString(target.CloneId);
		writer.WritePolymorph(target.From);
		writer.WritePolymorph(target.To);
		writer.WriteInt(target.Count);
	}

	// Token: 0x0600DFEE RID: 57326 RVA: 0x00593A98 File Offset: 0x00591C98
	public static SplitDescriptorClass ReadEFTSplitOperationDescriptor(this EFTReaderClass reader)
	{
		return new SplitDescriptorClass
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			CloneId = reader.ReadString(),
			From = reader.ReadPolymorph<GClass1950>(),
			To = reader.ReadPolymorph<GClass1950>(),
			Count = reader.ReadInt()
		};
	}

	// Token: 0x0600DFEF RID: 57327 RVA: 0x00593B00 File Offset: 0x00591D00
	public static void WriteEFTStackSlotDescriptor(this EFTWriterClass writer, GClass1920 target)
	{
		writer.WriteByte(target.SlotNumber);
		writer.WriteInt(target.ContainedItems.Count);
		for (int i = 0; i < target.ContainedItems.Count; i++)
		{
			writer.WriteEFTItemDescriptor(target.ContainedItems[i]);
		}
	}

	// Token: 0x0600DFF0 RID: 57328 RVA: 0x00593B54 File Offset: 0x00591D54
	public static GClass1920 ReadEFTStackSlotDescriptor(this EFTReaderClass reader)
	{
		GClass1920 gclass = new GClass1920();
		gclass.SlotNumber = reader.ReadByte();
		int num = reader.ReadInt();
		gclass.ContainedItems = new List<InventoryDescriptorClass>(num);
		for (int i = 0; i < num; i++)
		{
			gclass.ContainedItems.Add(reader.ReadEFTItemDescriptor());
		}
		return gclass;
	}

	// Token: 0x0600DFF1 RID: 57329 RVA: 0x0020CF2E File Offset: 0x0020B12E
	public static void WriteEFTStackSlotItemAddressDescriptor(this EFTWriterClass writer, GClass1953 target)
	{
		writer.WriteEFTContainerDescriptor(target.Container);
	}

	// Token: 0x0600DFF2 RID: 57330 RVA: 0x0020CF3C File Offset: 0x0020B13C
	public static GClass1953 ReadEFTStackSlotItemAddressDescriptor(this EFTReaderClass reader)
	{
		return new GClass1953
		{
			Container = reader.ReadEFTContainerDescriptor()
		};
	}

	// Token: 0x0600DFF3 RID: 57331 RVA: 0x00593BA4 File Offset: 0x00591DA4
	public static void WriteEFTSwapOperationDescriptor(this EFTWriterClass writer, GClass1983 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WritePolymorph(target.To);
		writer.WriteString(target.Item1Id);
		writer.WritePolymorph(target.To1);
		if (target.DestroyedItems != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.DestroyedItems.Count);
			for (int i = 0; i < target.DestroyedItems.Count; i++)
			{
				writer.WriteEFTDestroyedItem(target.DestroyedItems[i]);
			}
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DFF4 RID: 57332 RVA: 0x00593C4C File Offset: 0x00591E4C
	public static GClass1983 ReadEFTSwapOperationDescriptor(this EFTReaderClass reader)
	{
		GClass1983 gclass = new GClass1983();
		gclass.OperationId = reader.ReadUShort();
		gclass.OwnerId = reader.ReadMongoId();
		gclass.ItemId = reader.ReadString();
		gclass.To = reader.ReadPolymorph<GClass1950>();
		gclass.Item1Id = reader.ReadString();
		gclass.To1 = reader.ReadPolymorph<GClass1950>();
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			gclass.DestroyedItems = new List<GClass1955>(num);
			for (int i = 0; i < num; i++)
			{
				gclass.DestroyedItems.Add(reader.ReadEFTDestroyedItem());
			}
		}
		return gclass;
	}

	// Token: 0x0600DFF5 RID: 57333 RVA: 0x0020CF4F File Offset: 0x0020B14F
	public static void WriteEFTTagComponentDescriptor(this EFTWriterClass writer, GClass1939 target)
	{
		writer.WriteString(target.Name);
		writer.WriteInt(target.Color);
	}

	// Token: 0x0600DFF6 RID: 57334 RVA: 0x0020CF69 File Offset: 0x0020B169
	public static GClass1939 ReadEFTTagComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1939
		{
			Name = reader.ReadString(),
			Color = reader.ReadInt()
		};
	}

	// Token: 0x0600DFF7 RID: 57335 RVA: 0x0020CF88 File Offset: 0x0020B188
	public static void WriteEFTTagOperationDescriptor(this EFTWriterClass writer, TagDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteString(target.TagName);
		writer.WriteInt(target.TagColor);
	}

	// Token: 0x0600DFF8 RID: 57336 RVA: 0x00593CE0 File Offset: 0x00591EE0
	public static TagDescriptorClass ReadEFTTagOperationDescriptor(this EFTReaderClass reader)
	{
		return new TagDescriptorClass
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			TagName = reader.ReadString(),
			TagColor = reader.ReadInt()
		};
	}

	// Token: 0x0600DFF9 RID: 57337 RVA: 0x0020CFC6 File Offset: 0x0020B1C6
	public static void WriteEFTTaskConditionCounterDescriptor(this EFTWriterClass writer, GClass2227 target)
	{
		writer.WriteMongoId(target.Id);
		writer.WriteInt(target.Value);
		writer.WriteString(target.SourceId);
		writer.WriteString(target.Type);
	}

	// Token: 0x0600DFFA RID: 57338 RVA: 0x0020CFF8 File Offset: 0x0020B1F8
	public static GClass2227 ReadEFTTaskConditionCounterDescriptor(this EFTReaderClass reader)
	{
		return new GClass2227
		{
			Id = reader.ReadMongoId(),
			Value = reader.ReadInt(),
			SourceId = reader.ReadString(),
			Type = reader.ReadString()
		};
	}

	// Token: 0x0600DFFB RID: 57339 RVA: 0x00593D30 File Offset: 0x00591F30
	public static void WriteEFTThrowOperationDescriptor(this EFTWriterClass writer, ThrowDescriptorClass target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteBool(target.DownDirection);
		if (target.DestroyedItems != null)
		{
			writer.WriteBool(true);
			writer.WriteInt(target.DestroyedItems.Count);
			for (int i = 0; i < target.DestroyedItems.Count; i++)
			{
				writer.WriteEFTDestroyedItem(target.DestroyedItems[i]);
			}
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DFFC RID: 57340 RVA: 0x00593DC0 File Offset: 0x00591FC0
	public static ThrowDescriptorClass ReadEFTThrowOperationDescriptor(this EFTReaderClass reader)
	{
		ThrowDescriptorClass throwDescriptorClass = new ThrowDescriptorClass();
		throwDescriptorClass.OperationId = reader.ReadUShort();
		throwDescriptorClass.OwnerId = reader.ReadMongoId();
		throwDescriptorClass.ItemId = reader.ReadString();
		throwDescriptorClass.DownDirection = reader.ReadBool();
		if (reader.ReadBool())
		{
			int num = reader.ReadInt();
			throwDescriptorClass.DestroyedItems = new List<GClass1955>(num);
			for (int i = 0; i < num; i++)
			{
				throwDescriptorClass.DestroyedItems.Add(reader.ReadEFTDestroyedItem());
			}
		}
		return throwDescriptorClass;
	}

	// Token: 0x0600DFFD RID: 57341 RVA: 0x0020D02F File Offset: 0x0020B22F
	public static void WriteEFTTogglableComponentDescriptor(this EFTWriterClass writer, GClass1934 target)
	{
		writer.WriteBool(target.IsOn);
	}

	// Token: 0x0600DFFE RID: 57342 RVA: 0x0020D03D File Offset: 0x0020B23D
	public static GClass1934 ReadEFTTogglableComponentDescriptor(this EFTReaderClass reader)
	{
		return new GClass1934
		{
			IsOn = reader.ReadBool()
		};
	}

	// Token: 0x0600DFFF RID: 57343 RVA: 0x0020D050 File Offset: 0x0020B250
	public static void WriteEFTToggleOperationDescriptor(this EFTWriterClass writer, GClass1986 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteBool(target.Value);
	}

	// Token: 0x0600E000 RID: 57344 RVA: 0x0020D082 File Offset: 0x0020B282
	public static GClass1986 ReadEFTToggleOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1986
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			Value = reader.ReadBool()
		};
	}

	// Token: 0x0600E001 RID: 57345 RVA: 0x00593E3C File Offset: 0x0059203C
	public static void WriteEFTTraderInfoDescriptor(this EFTWriterClass writer, TraderInfoClass target)
	{
		writer.WriteBool(target.Unlocked);
		writer.WriteInt(target.LoyaltyLevel);
		writer.WriteLong(target.SalesSum);
		writer.WriteDouble(target.Standing);
		writer.WriteInt(target.NextResupply);
		writer.WriteBool(target.Disabled);
	}

	// Token: 0x0600E002 RID: 57346 RVA: 0x00593E94 File Offset: 0x00592094
	public static TraderInfoClass ReadEFTTraderInfoDescriptor(this EFTReaderClass reader)
	{
		return new TraderInfoClass
		{
			Unlocked = reader.ReadBool(),
			LoyaltyLevel = reader.ReadInt(),
			SalesSum = reader.ReadLong(),
			Standing = reader.ReadDouble(),
			NextResupply = reader.ReadInt(),
			Disabled = reader.ReadBool()
		};
	}

	// Token: 0x0600E003 RID: 57347 RVA: 0x00593EF0 File Offset: 0x005920F0
	public static void WriteEFTTraderServiceAvailabilityData(this EFTWriterClass writer, TraderServicesClass target)
	{
		writer.WriteMongoId(target.TraderId);
		writer.WriteEnum(target.ServiceType);
		writer.WriteBool(target.CanAfford);
		writer.WriteBool(target.WasPurchasedInThisRaid);
		writer.WriteInt(target.ItemsToPay.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair in target.ItemsToPay)
		{
			writer.WriteMongoId(keyValuePair.Key);
			writer.WriteInt(keyValuePair.Value);
		}
		writer.WriteInt(target.UniqueItems.Length);
		for (int i = 0; i < target.UniqueItems.Length; i++)
		{
			writer.WriteMongoId(target.UniqueItems[i]);
		}
		writer.WriteInt(target.SubServices.Count);
		foreach (KeyValuePair<string, int> keyValuePair2 in target.SubServices)
		{
			writer.WriteString(keyValuePair2.Key);
			writer.WriteInt(keyValuePair2.Value);
		}
	}

	// Token: 0x0600E004 RID: 57348 RVA: 0x00594034 File Offset: 0x00592234
	public static TraderServicesClass ReadEFTTraderServiceAvailabilityData(this EFTReaderClass reader)
	{
		TraderServicesClass traderServicesClass = new TraderServicesClass();
		traderServicesClass.TraderId = reader.ReadMongoId();
		traderServicesClass.ServiceType = reader.ReadEnum<ETraderServiceType>();
		traderServicesClass.CanAfford = reader.ReadBool();
		traderServicesClass.WasPurchasedInThisRaid = reader.ReadBool();
		int num = reader.ReadInt();
		traderServicesClass.ItemsToPay = new Dictionary<MongoID, int>();
		for (int i = 0; i < num; i++)
		{
			traderServicesClass.ItemsToPay[reader.ReadMongoId()] = reader.ReadInt();
		}
		int num2 = reader.ReadInt();
		traderServicesClass.UniqueItems = new MongoID[num2];
		for (int j = 0; j < num2; j++)
		{
			traderServicesClass.UniqueItems[j] = reader.ReadMongoId();
		}
		int num3 = reader.ReadInt();
		traderServicesClass.SubServices = new Dictionary<string, int>();
		for (int k = 0; k < num3; k++)
		{
			traderServicesClass.SubServices[reader.ReadString()] = reader.ReadInt();
		}
		return traderServicesClass;
	}

	// Token: 0x0600E005 RID: 57349 RVA: 0x0020D0B9 File Offset: 0x0020B2B9
	public static void WriteEFTTransferOperationDescriptor(this EFTWriterClass writer, GClass1987 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteString(target.Item1Id);
		writer.WriteInt(target.Count);
	}

	// Token: 0x0600E006 RID: 57350 RVA: 0x00594120 File Offset: 0x00592320
	public static GClass1987 ReadEFTTransferOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1987
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			Item1Id = reader.ReadString(),
			Count = reader.ReadInt()
		};
	}

	// Token: 0x0600E007 RID: 57351 RVA: 0x0020D0F7 File Offset: 0x0020B2F7
	public static void WriteEFTUnbindItemOperationDescriptor(this EFTWriterClass writer, GClass1988 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.ItemId);
		writer.WriteEnum(target.Index);
	}

	// Token: 0x0600E008 RID: 57352 RVA: 0x0020D129 File Offset: 0x0020B329
	public static GClass1988 ReadEFTUnbindItemOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1988
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			ItemId = reader.ReadString(),
			Index = reader.ReadEnum<EBoundItem>()
		};
	}

	// Token: 0x0600E009 RID: 57353 RVA: 0x0020D160 File Offset: 0x0020B360
	public static void WriteEFTUnloadMagOperationDescriptor(this EFTWriterClass writer, GClass1973 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WritePolymorph(target.InternalOperationDescriptor);
	}

	// Token: 0x0600E00A RID: 57354 RVA: 0x0020D186 File Offset: 0x0020B386
	public static GClass1973 ReadEFTUnloadMagOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1973
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			InternalOperationDescriptor = reader.ReadPolymorph<BaseDescriptorClass>()
		};
	}

	// Token: 0x0600E00B RID: 57355 RVA: 0x00594170 File Offset: 0x00592370
	public static void WriteEFTVictimStats(this EFTWriterClass writer, GClass2201 target)
	{
		writer.WriteString(target.AccountId);
		writer.WriteString(target.ProfileId);
		writer.WriteString(target.Name);
		writer.WriteEnum(target.Side);
		writer.WriteTimeSpan(target.Time);
		writer.WriteInt(target.Level);
		writer.WriteInt(target.PrestigeLevel);
		writer.WriteEnum(target.BodyPart);
		writer.WriteString(target.Weapon);
		writer.WriteFloat(target.Distance);
		writer.WriteEnum(target.Role);
		writer.WriteString(target.Location);
	}

	// Token: 0x0600E00C RID: 57356 RVA: 0x00594210 File Offset: 0x00592410
	public static GClass2201 ReadEFTVictimStats(this EFTReaderClass reader)
	{
		return new GClass2201
		{
			AccountId = reader.ReadString(),
			ProfileId = reader.ReadString(),
			Name = reader.ReadString(),
			Side = reader.ReadEnum<EPlayerSide>(),
			Time = reader.ReadTimeSpan(),
			Level = reader.ReadInt(),
			PrestigeLevel = reader.ReadInt(),
			BodyPart = reader.ReadEnum<EBodyPart>(),
			Weapon = reader.ReadString(),
			Distance = reader.ReadFloat(),
			Role = reader.ReadEnum<WildSpawnType>(),
			Location = reader.ReadString()
		};
	}

	// Token: 0x0600E00D RID: 57357 RVA: 0x0020D1B1 File Offset: 0x0020B3B1
	public static void WriteEFTWeaponRechamberOperationDescriptor(this EFTWriterClass writer, GClass1989 target)
	{
		writer.WriteUShort(target.OperationId);
		writer.WriteMongoId(target.OwnerId);
		writer.WriteString(target.WeaponId);
	}

	// Token: 0x0600E00E RID: 57358 RVA: 0x0020D1D7 File Offset: 0x0020B3D7
	public static GClass1989 ReadEFTWeaponRechamberOperationDescriptor(this EFTReaderClass reader)
	{
		return new GClass1989
		{
			OperationId = reader.ReadUShort(),
			OwnerId = reader.ReadMongoId(),
			WeaponId = reader.ReadString()
		};
	}

	// Token: 0x0600E00F RID: 57359 RVA: 0x0020D202 File Offset: 0x0020B402
	public static void WriteJsonTypeInsuredProfileItems(this EFTWriterClass writer, InsuredItemClass target)
	{
		writer.WriteString(target.TraderId);
		writer.WriteString(target.ItemId);
	}

	// Token: 0x0600E010 RID: 57360 RVA: 0x0020D21C File Offset: 0x0020B41C
	public static InsuredItemClass ReadJsonTypeInsuredProfileItems(this EFTReaderClass reader)
	{
		return new InsuredItemClass
		{
			TraderId = reader.ReadString(),
			ItemId = reader.ReadString()
		};
	}

	// Token: 0x0600E011 RID: 57361 RVA: 0x005942B4 File Offset: 0x005924B4
	public static void WriteJsonTypePlayerInfo(this EFTWriterClass writer, GClass1410 target)
	{
		writer.WriteString(target.Nickname);
		writer.WriteEnum(target.Side);
		writer.WriteInt(target.Level);
		writer.WriteInt(target.PrestigeLevel);
		writer.WriteEnum(target.MemberCategory);
		writer.WriteEnum(target.SelectedMemberCategory);
		writer.WriteDouble(target.SavageLockTime);
		writer.WriteString(target.SavageNickname);
		writer.WriteString(target.GameVersion);
		writer.WriteBool(target.HasCoopExtension);
		writer.WriteEFTProfileHealthInfo(target.Health);
	}

	// Token: 0x0600E012 RID: 57362 RVA: 0x00594348 File Offset: 0x00592548
	public static GClass1410 ReadJsonTypePlayerInfo(this EFTReaderClass reader)
	{
		return new GClass1410
		{
			Nickname = reader.ReadString(),
			Side = reader.ReadEnum<EPlayerSide>(),
			Level = reader.ReadInt(),
			PrestigeLevel = reader.ReadInt(),
			MemberCategory = reader.ReadEnum<EMemberCategory>(),
			SelectedMemberCategory = reader.ReadEnum<EMemberCategory>(),
			SavageLockTime = reader.ReadDouble(),
			SavageNickname = reader.ReadString(),
			GameVersion = reader.ReadString(),
			HasCoopExtension = reader.ReadBool(),
			Health = reader.ReadEFTProfileHealthInfo()
		};
	}

	// Token: 0x0600E013 RID: 57363 RVA: 0x0020D23B File Offset: 0x0020B43B
	public static void WriteWeightedLootPointSpawnPosition(this EFTWriterClass writer, WeightedLootPointSpawnPosition target)
	{
		writer.WriteString(target.Name);
		writer.WriteFloat(target.Weight);
		writer.WriteClassVector3(target.Position);
		writer.WriteClassVector3(target.Rotation);
	}

	// Token: 0x0600E014 RID: 57364 RVA: 0x0020D26D File Offset: 0x0020B46D
	public static WeightedLootPointSpawnPosition ReadWeightedLootPointSpawnPosition(this EFTReaderClass reader)
	{
		return new WeightedLootPointSpawnPosition
		{
			Name = reader.ReadString(),
			Weight = reader.ReadFloat(),
			Position = reader.ReadClassVector3(),
			Rotation = reader.ReadClassVector3()
		};
	}

	// Token: 0x0400A940 RID: 43328
	[NonSerialized]
	public static List<Type> List_0 = new List<Type>
	{
		typeof(GClass788),
		typeof(ClassQuaternion),
		typeof(ClassTransformSync),
		typeof(ClassVector3),
		typeof(AddNoteDescriptorClass),
		typeof(ApplyKeyDescriptorClass),
		typeof(GClass1959),
		typeof(GClass2215),
		typeof(ProfileBonusesClass),
		typeof(CheckMagazineDescriptorClass),
		typeof(GClass1949),
		typeof(GClass2219),
		typeof(GClass2218),
		typeof(CreateMapMarkerDescriptorClass),
		typeof(GClass1944),
		typeof(GClass2216),
		typeof(GClass2217),
		typeof(GClass2199),
		typeof(GClass1962),
		typeof(GClass1963),
		typeof(GClass1955),
		typeof(GClass1938),
		typeof(GClass2185),
		typeof(GClass1964),
		typeof(EditNoteDescriptorClass),
		typeof(GClass1966),
		typeof(GClass1967),
		typeof(GClass1968),
		typeof(GClass1935),
		typeof(GClass1969),
		typeof(GClass1937),
		typeof(GClass1936),
		typeof(GClass1970),
		typeof(GClass1925),
		typeof(GClass2186),
		typeof(GClass1919),
		typeof(GClass1954),
		typeof(EFTInventoryClass),
		typeof(GClass2211),
		typeof(MapMarker),
		typeof(GClass1994),
		typeof(GClass1997),
		typeof(GClass1998),
		typeof(GClass1999),
		typeof(GClass2000),
		typeof(GClass2002),
		typeof(GClass2001),
		typeof(GClass1995),
		typeof(GClass1996),
		typeof(GClass1950),
		typeof(InventoryDescriptorClass),
		typeof(GClass1924),
		typeof(GClass1923),
		typeof(GClass1918),
		typeof(GClass1946),
		typeof(GClass1945),
		typeof(GClass1940),
		typeof(GClass1928),
		typeof(GClass1972),
		typeof(BaseDescriptorClass),
		typeof(GClass1929),
		typeof(GClass1947),
		typeof(GClass1971),
		typeof(GClass1917),
		typeof(GClass1930),
		typeof(GClass1931),
		typeof(MergeDescriptorClass),
		typeof(MoveDescriptorClass),
		typeof(GClass1921),
		typeof(GClass3107),
		typeof(NotesManagerClass.GClass3109),
		typeof(GClass1982),
		typeof(GClass1951),
		typeof(GClass1976),
		typeof(GClass2214),
		typeof(GClass1926),
		typeof(GClass2660),
		typeof(Profile.ProfileHealthClass),
		typeof(Profile.ProfileHealthClass.ProfileBodyPartHealthClass),
		typeof(Profile.ProfileHealthClass.GClass2206),
		typeof(Profile.ProfileHealthClass.ValueInfo),
		typeof(Profile.GClass2209),
		typeof(Profile.GClass2208),
		typeof(GClass2222),
		typeof(CompleteProfileDescriptorClass),
		typeof(ProfileInfoClass),
		typeof(ProfileInfoSettingsClass),
		typeof(ProfileEftStatsClass),
		typeof(ProfileStatsClass),
		typeof(GClass1991),
		typeof(GClass1992),
		typeof(GClass1993),
		typeof(GClass1990),
		typeof(QuestDataClass),
		typeof(GClass1943),
		typeof(GClass1977),
		typeof(GClass1932),
		typeof(GClass1942),
		typeof(GClass1941),
		typeof(GClass1927),
		typeof(SceneResourceKey),
		typeof(ResourceKey),
		typeof(GClass1978),
		typeof(GClass1979),
		typeof(GClass1980),
		typeof(GClass1916),
		typeof(GClass1933),
		typeof(SkillsDescriptorClass),
		typeof(SkillsDescriptorClass.GClass2226),
		typeof(SkillsDescriptorClass.GClass2225),
		typeof(GClass1915),
		typeof(GClass1952),
		typeof(SplitDescriptorClass),
		typeof(GClass1920),
		typeof(GClass1953),
		typeof(GClass1983),
		typeof(GClass1939),
		typeof(TagDescriptorClass),
		typeof(GClass2227),
		typeof(ThrowDescriptorClass),
		typeof(GClass1934),
		typeof(GClass1986),
		typeof(TraderInfoClass),
		typeof(TraderServicesClass),
		typeof(GClass1987),
		typeof(GClass1988),
		typeof(GClass1973),
		typeof(GClass2201),
		typeof(GClass1989),
		typeof(InsuredItemClass),
		typeof(GClass1410),
		typeof(WeightedLootPointSpawnPosition)
	};
}
