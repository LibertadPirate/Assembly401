using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02001C9E RID: 7326
public abstract class GClass3694
{
	// Token: 0x0600DE01 RID: 56833 RVA: 0x0058936C File Offset: 0x0058756C
	public static T ClonePolymorph<T>(T source) where T : class
	{
		GClass788 gclass = source as GClass788;
		if (gclass != null)
		{
			return GClass3694.smethod_0(gclass) as T;
		}
		ClassQuaternion classQuaternion = source as ClassQuaternion;
		if (classQuaternion != null)
		{
			return GClass3694.smethod_1(classQuaternion) as T;
		}
		ClassTransformSync classTransformSync = source as ClassTransformSync;
		if (classTransformSync != null)
		{
			return GClass3694.smethod_2(classTransformSync) as T;
		}
		ClassVector3 classVector = source as ClassVector3;
		if (classVector != null)
		{
			return GClass3694.smethod_3(classVector) as T;
		}
		AddNoteDescriptorClass addNoteDescriptorClass = source as AddNoteDescriptorClass;
		if (addNoteDescriptorClass != null)
		{
			return GClass3694.smethod_4(addNoteDescriptorClass) as T;
		}
		ApplyKeyDescriptorClass applyKeyDescriptorClass = source as ApplyKeyDescriptorClass;
		if (applyKeyDescriptorClass != null)
		{
			return GClass3694.smethod_5(applyKeyDescriptorClass) as T;
		}
		GClass1959 gclass2 = source as GClass1959;
		if (gclass2 != null)
		{
			return GClass3694.smethod_6(gclass2) as T;
		}
		GClass2215 gclass3 = source as GClass2215;
		if (gclass3 != null)
		{
			return GClass3694.smethod_7(gclass3) as T;
		}
		ProfileBonusesClass profileBonusesClass = source as ProfileBonusesClass;
		if (profileBonusesClass != null)
		{
			return GClass3694.smethod_8(profileBonusesClass) as T;
		}
		CheckMagazineDescriptorClass checkMagazineDescriptorClass = source as CheckMagazineDescriptorClass;
		if (checkMagazineDescriptorClass != null)
		{
			return GClass3694.smethod_9(checkMagazineDescriptorClass) as T;
		}
		GClass1949 gclass4 = source as GClass1949;
		if (gclass4 != null)
		{
			return GClass3694.smethod_10(gclass4) as T;
		}
		GClass2219 gclass5 = source as GClass2219;
		if (gclass5 != null)
		{
			return GClass3694.smethod_11(gclass5) as T;
		}
		GClass2218 gclass6 = source as GClass2218;
		if (gclass6 != null)
		{
			return GClass3694.smethod_12(gclass6) as T;
		}
		CreateMapMarkerDescriptorClass createMapMarkerDescriptorClass = source as CreateMapMarkerDescriptorClass;
		if (createMapMarkerDescriptorClass != null)
		{
			return GClass3694.smethod_13(createMapMarkerDescriptorClass) as T;
		}
		GClass1944 gclass7 = source as GClass1944;
		if (gclass7 != null)
		{
			return GClass3694.smethod_14(gclass7) as T;
		}
		GClass2216 gclass8 = source as GClass2216;
		if (gclass8 != null)
		{
			return GClass3694.smethod_15(gclass8) as T;
		}
		GClass2217 gclass9 = source as GClass2217;
		if (gclass9 != null)
		{
			return GClass3694.smethod_16(gclass9) as T;
		}
		GClass2199 gclass10 = source as GClass2199;
		if (gclass10 != null)
		{
			return GClass3694.smethod_17(gclass10) as T;
		}
		GClass1962 gclass11 = source as GClass1962;
		if (gclass11 != null)
		{
			return GClass3694.smethod_18(gclass11) as T;
		}
		GClass1963 gclass12 = source as GClass1963;
		if (gclass12 != null)
		{
			return GClass3694.smethod_19(gclass12) as T;
		}
		GClass1955 gclass13 = source as GClass1955;
		if (gclass13 != null)
		{
			return GClass3694.smethod_20(gclass13) as T;
		}
		GClass1938 gclass14 = source as GClass1938;
		if (gclass14 != null)
		{
			return GClass3694.smethod_21(gclass14) as T;
		}
		GClass2185 gclass15 = source as GClass2185;
		if (gclass15 != null)
		{
			return GClass3694.smethod_22(gclass15) as T;
		}
		GClass1964 gclass16 = source as GClass1964;
		if (gclass16 != null)
		{
			return GClass3694.smethod_23(gclass16) as T;
		}
		EditNoteDescriptorClass editNoteDescriptorClass = source as EditNoteDescriptorClass;
		if (editNoteDescriptorClass != null)
		{
			return GClass3694.smethod_24(editNoteDescriptorClass) as T;
		}
		GClass1966 gclass17 = source as GClass1966;
		if (gclass17 != null)
		{
			return GClass3694.smethod_25(gclass17) as T;
		}
		GClass1967 gclass18 = source as GClass1967;
		if (gclass18 != null)
		{
			return GClass3694.smethod_26(gclass18) as T;
		}
		GClass1968 gclass19 = source as GClass1968;
		if (gclass19 != null)
		{
			return GClass3694.smethod_27(gclass19) as T;
		}
		GClass1935 gclass20 = source as GClass1935;
		if (gclass20 != null)
		{
			return GClass3694.smethod_28(gclass20) as T;
		}
		GClass1969 gclass21 = source as GClass1969;
		if (gclass21 != null)
		{
			return GClass3694.smethod_29(gclass21) as T;
		}
		GClass1937 gclass22 = source as GClass1937;
		if (gclass22 != null)
		{
			return GClass3694.smethod_30(gclass22) as T;
		}
		GClass1936 gclass23 = source as GClass1936;
		if (gclass23 != null)
		{
			return GClass3694.smethod_31(gclass23) as T;
		}
		GClass1970 gclass24 = source as GClass1970;
		if (gclass24 != null)
		{
			return GClass3694.smethod_32(gclass24) as T;
		}
		GClass1925 gclass25 = source as GClass1925;
		if (gclass25 != null)
		{
			return GClass3694.smethod_33(gclass25) as T;
		}
		GClass2186 gclass26 = source as GClass2186;
		if (gclass26 != null)
		{
			return GClass3694.smethod_34(gclass26) as T;
		}
		GClass1919 gclass27 = source as GClass1919;
		if (gclass27 != null)
		{
			return GClass3694.smethod_35(gclass27) as T;
		}
		GClass1954 gclass28 = source as GClass1954;
		if (gclass28 != null)
		{
			return GClass3694.smethod_36(gclass28) as T;
		}
		EFTInventoryClass eftinventoryClass = source as EFTInventoryClass;
		if (eftinventoryClass != null)
		{
			return GClass3694.smethod_37(eftinventoryClass) as T;
		}
		GClass2211 gclass29 = source as GClass2211;
		if (gclass29 != null)
		{
			return GClass3694.smethod_38(gclass29) as T;
		}
		MapMarker mapMarker = source as MapMarker;
		if (mapMarker != null)
		{
			return GClass3694.smethod_39(mapMarker) as T;
		}
		GClass1994 gclass30 = source as GClass1994;
		if (gclass30 != null)
		{
			return GClass3694.smethod_40(gclass30) as T;
		}
		GClass1997 gclass31 = source as GClass1997;
		if (gclass31 != null)
		{
			return GClass3694.smethod_41(gclass31) as T;
		}
		GClass1998 gclass32 = source as GClass1998;
		if (gclass32 != null)
		{
			return GClass3694.smethod_42(gclass32) as T;
		}
		GClass1999 gclass33 = source as GClass1999;
		if (gclass33 != null)
		{
			return GClass3694.smethod_43(gclass33) as T;
		}
		GClass2000 gclass34 = source as GClass2000;
		if (gclass34 != null)
		{
			return GClass3694.smethod_44(gclass34) as T;
		}
		GClass2002 gclass35 = source as GClass2002;
		if (gclass35 != null)
		{
			return GClass3694.smethod_45(gclass35) as T;
		}
		GClass2001 gclass36 = source as GClass2001;
		if (gclass36 != null)
		{
			return GClass3694.smethod_46(gclass36) as T;
		}
		GClass1995 gclass37 = source as GClass1995;
		if (gclass37 != null)
		{
			return GClass3694.smethod_47(gclass37) as T;
		}
		GClass1996 gclass38 = source as GClass1996;
		if (gclass38 != null)
		{
			return GClass3694.smethod_48(gclass38) as T;
		}
		InventoryDescriptorClass inventoryDescriptorClass = source as InventoryDescriptorClass;
		if (inventoryDescriptorClass != null)
		{
			return GClass3694.smethod_50(inventoryDescriptorClass) as T;
		}
		GClass1924 gclass39 = source as GClass1924;
		if (gclass39 != null)
		{
			return GClass3694.smethod_51(gclass39) as T;
		}
		GClass1918 gclass40 = source as GClass1918;
		if (gclass40 != null)
		{
			return GClass3694.smethod_53(gclass40) as T;
		}
		GClass1946 gclass41 = source as GClass1946;
		if (gclass41 != null)
		{
			return GClass3694.smethod_54(gclass41) as T;
		}
		GClass1945 gclass42 = source as GClass1945;
		if (gclass42 != null)
		{
			return GClass3694.smethod_55(gclass42) as T;
		}
		GClass1940 gclass43 = source as GClass1940;
		if (gclass43 != null)
		{
			return GClass3694.smethod_56(gclass43) as T;
		}
		GClass1928 gclass44 = source as GClass1928;
		if (gclass44 != null)
		{
			return GClass3694.smethod_57(gclass44) as T;
		}
		GClass1972 gclass45 = source as GClass1972;
		if (gclass45 != null)
		{
			return GClass3694.smethod_58(gclass45) as T;
		}
		GClass1929 gclass46 = source as GClass1929;
		if (gclass46 != null)
		{
			return GClass3694.smethod_60(gclass46) as T;
		}
		GClass1947 gclass47 = source as GClass1947;
		if (gclass47 != null)
		{
			return GClass3694.smethod_61(gclass47) as T;
		}
		GClass1917 gclass48 = source as GClass1917;
		if (gclass48 != null)
		{
			return GClass3694.smethod_63(gclass48) as T;
		}
		GClass1930 gclass49 = source as GClass1930;
		if (gclass49 != null)
		{
			return GClass3694.smethod_64(gclass49) as T;
		}
		GClass1931 gclass50 = source as GClass1931;
		if (gclass50 != null)
		{
			return GClass3694.smethod_65(gclass50) as T;
		}
		MergeDescriptorClass mergeDescriptorClass = source as MergeDescriptorClass;
		if (mergeDescriptorClass != null)
		{
			return GClass3694.smethod_66(mergeDescriptorClass) as T;
		}
		MoveDescriptorClass moveDescriptorClass = source as MoveDescriptorClass;
		if (moveDescriptorClass != null)
		{
			return GClass3694.smethod_67(moveDescriptorClass) as T;
		}
		GClass1921 gclass51 = source as GClass1921;
		if (gclass51 != null)
		{
			return GClass3694.smethod_68(gclass51) as T;
		}
		GClass3107 gclass52 = source as GClass3107;
		if (gclass52 != null)
		{
			return GClass3694.smethod_69(gclass52) as T;
		}
		NotesManagerClass.GClass3109 gclass53 = source as NotesManagerClass.GClass3109;
		if (gclass53 != null)
		{
			return GClass3694.smethod_70(gclass53) as T;
		}
		GClass1982 gclass54 = source as GClass1982;
		if (gclass54 != null)
		{
			return GClass3694.smethod_71(gclass54) as T;
		}
		GClass1951 gclass55 = source as GClass1951;
		if (gclass55 != null)
		{
			return GClass3694.smethod_72(gclass55) as T;
		}
		GClass1976 gclass56 = source as GClass1976;
		if (gclass56 != null)
		{
			return GClass3694.smethod_73(gclass56) as T;
		}
		GClass2214 gclass57 = source as GClass2214;
		if (gclass57 != null)
		{
			return GClass3694.smethod_74(gclass57) as T;
		}
		GClass1926 gclass58 = source as GClass1926;
		if (gclass58 != null)
		{
			return GClass3694.smethod_75(gclass58) as T;
		}
		GClass2660 gclass59 = source as GClass2660;
		if (gclass59 != null)
		{
			return GClass3694.smethod_76(gclass59) as T;
		}
		Profile.ProfileHealthClass profileHealthClass = source as Profile.ProfileHealthClass;
		if (profileHealthClass != null)
		{
			return GClass3694.smethod_77(profileHealthClass) as T;
		}
		Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass = source as Profile.ProfileHealthClass.ProfileBodyPartHealthClass;
		if (profileBodyPartHealthClass != null)
		{
			return GClass3694.smethod_78(profileBodyPartHealthClass) as T;
		}
		Profile.ProfileHealthClass.GClass2206 gclass60 = source as Profile.ProfileHealthClass.GClass2206;
		if (gclass60 != null)
		{
			return GClass3694.smethod_79(gclass60) as T;
		}
		Profile.ProfileHealthClass.ValueInfo valueInfo = source as Profile.ProfileHealthClass.ValueInfo;
		if (valueInfo != null)
		{
			return GClass3694.smethod_80(valueInfo) as T;
		}
		Profile.GClass2209 gclass61 = source as Profile.GClass2209;
		if (gclass61 != null)
		{
			return GClass3694.smethod_81(gclass61) as T;
		}
		Profile.GClass2208 gclass62 = source as Profile.GClass2208;
		if (gclass62 != null)
		{
			return GClass3694.smethod_82(gclass62) as T;
		}
		GClass2222 gclass63 = source as GClass2222;
		if (gclass63 != null)
		{
			return GClass3694.smethod_83(gclass63) as T;
		}
		CompleteProfileDescriptorClass completeProfileDescriptorClass = source as CompleteProfileDescriptorClass;
		if (completeProfileDescriptorClass != null)
		{
			return GClass3694.smethod_84(completeProfileDescriptorClass) as T;
		}
		ProfileInfoClass profileInfoClass = source as ProfileInfoClass;
		if (profileInfoClass != null)
		{
			return GClass3694.smethod_85(profileInfoClass) as T;
		}
		ProfileInfoSettingsClass profileInfoSettingsClass = source as ProfileInfoSettingsClass;
		if (profileInfoSettingsClass != null)
		{
			return GClass3694.smethod_86(profileInfoSettingsClass) as T;
		}
		ProfileEftStatsClass profileEftStatsClass = source as ProfileEftStatsClass;
		if (profileEftStatsClass != null)
		{
			return GClass3694.smethod_87(profileEftStatsClass) as T;
		}
		ProfileStatsClass profileStatsClass = source as ProfileStatsClass;
		if (profileStatsClass != null)
		{
			return GClass3694.smethod_88(profileStatsClass) as T;
		}
		GClass1991 gclass64 = source as GClass1991;
		if (gclass64 != null)
		{
			return GClass3694.smethod_89(gclass64) as T;
		}
		GClass1992 gclass65 = source as GClass1992;
		if (gclass65 != null)
		{
			return GClass3694.smethod_90(gclass65) as T;
		}
		GClass1993 gclass66 = source as GClass1993;
		if (gclass66 != null)
		{
			return GClass3694.smethod_91(gclass66) as T;
		}
		QuestDataClass questDataClass = source as QuestDataClass;
		if (questDataClass != null)
		{
			return GClass3694.smethod_93(questDataClass) as T;
		}
		GClass1943 gclass67 = source as GClass1943;
		if (gclass67 != null)
		{
			return GClass3694.smethod_94(gclass67) as T;
		}
		GClass1977 gclass68 = source as GClass1977;
		if (gclass68 != null)
		{
			return GClass3694.smethod_95(gclass68) as T;
		}
		GClass1932 gclass69 = source as GClass1932;
		if (gclass69 != null)
		{
			return GClass3694.smethod_96(gclass69) as T;
		}
		GClass1942 gclass70 = source as GClass1942;
		if (gclass70 != null)
		{
			return GClass3694.smethod_97(gclass70) as T;
		}
		GClass1941 gclass71 = source as GClass1941;
		if (gclass71 != null)
		{
			return GClass3694.smethod_98(gclass71) as T;
		}
		GClass1927 gclass72 = source as GClass1927;
		if (gclass72 != null)
		{
			return GClass3694.smethod_99(gclass72) as T;
		}
		SceneResourceKey sceneResourceKey = source as SceneResourceKey;
		if (sceneResourceKey != null)
		{
			return GClass3694.smethod_100(sceneResourceKey) as T;
		}
		ResourceKey resourceKey = source as ResourceKey;
		if (resourceKey != null)
		{
			return GClass3694.smethod_101(resourceKey) as T;
		}
		GClass1978 gclass73 = source as GClass1978;
		if (gclass73 != null)
		{
			return GClass3694.smethod_102(gclass73) as T;
		}
		GClass1979 gclass74 = source as GClass1979;
		if (gclass74 != null)
		{
			return GClass3694.smethod_103(gclass74) as T;
		}
		GClass1980 gclass75 = source as GClass1980;
		if (gclass75 != null)
		{
			return GClass3694.smethod_104(gclass75) as T;
		}
		GClass1916 gclass76 = source as GClass1916;
		if (gclass76 != null)
		{
			return GClass3694.smethod_105(gclass76) as T;
		}
		GClass1933 gclass77 = source as GClass1933;
		if (gclass77 != null)
		{
			return GClass3694.smethod_106(gclass77) as T;
		}
		SkillsDescriptorClass skillsDescriptorClass = source as SkillsDescriptorClass;
		if (skillsDescriptorClass != null)
		{
			return GClass3694.smethod_107(skillsDescriptorClass) as T;
		}
		SkillsDescriptorClass.GClass2226 gclass78 = source as SkillsDescriptorClass.GClass2226;
		if (gclass78 != null)
		{
			return GClass3694.smethod_108(gclass78) as T;
		}
		SkillsDescriptorClass.GClass2225 gclass79 = source as SkillsDescriptorClass.GClass2225;
		if (gclass79 != null)
		{
			return GClass3694.smethod_109(gclass79) as T;
		}
		GClass1915 gclass80 = source as GClass1915;
		if (gclass80 != null)
		{
			return GClass3694.smethod_110(gclass80) as T;
		}
		GClass1952 gclass81 = source as GClass1952;
		if (gclass81 != null)
		{
			return GClass3694.smethod_111(gclass81) as T;
		}
		SplitDescriptorClass splitDescriptorClass = source as SplitDescriptorClass;
		if (splitDescriptorClass != null)
		{
			return GClass3694.smethod_112(splitDescriptorClass) as T;
		}
		GClass1920 gclass82 = source as GClass1920;
		if (gclass82 != null)
		{
			return GClass3694.smethod_113(gclass82) as T;
		}
		GClass1953 gclass83 = source as GClass1953;
		if (gclass83 != null)
		{
			return GClass3694.smethod_114(gclass83) as T;
		}
		GClass1983 gclass84 = source as GClass1983;
		if (gclass84 != null)
		{
			return GClass3694.smethod_115(gclass84) as T;
		}
		GClass1939 gclass85 = source as GClass1939;
		if (gclass85 != null)
		{
			return GClass3694.smethod_116(gclass85) as T;
		}
		TagDescriptorClass tagDescriptorClass = source as TagDescriptorClass;
		if (tagDescriptorClass != null)
		{
			return GClass3694.smethod_117(tagDescriptorClass) as T;
		}
		GClass2227 gclass86 = source as GClass2227;
		if (gclass86 != null)
		{
			return GClass3694.smethod_118(gclass86) as T;
		}
		ThrowDescriptorClass throwDescriptorClass = source as ThrowDescriptorClass;
		if (throwDescriptorClass != null)
		{
			return GClass3694.smethod_119(throwDescriptorClass) as T;
		}
		GClass1934 gclass87 = source as GClass1934;
		if (gclass87 != null)
		{
			return GClass3694.smethod_120(gclass87) as T;
		}
		GClass1986 gclass88 = source as GClass1986;
		if (gclass88 != null)
		{
			return GClass3694.smethod_121(gclass88) as T;
		}
		TraderInfoClass traderInfoClass = source as TraderInfoClass;
		if (traderInfoClass != null)
		{
			return GClass3694.smethod_122(traderInfoClass) as T;
		}
		TraderServicesClass traderServicesClass = source as TraderServicesClass;
		if (traderServicesClass != null)
		{
			return GClass3694.smethod_123(traderServicesClass) as T;
		}
		GClass1987 gclass89 = source as GClass1987;
		if (gclass89 != null)
		{
			return GClass3694.smethod_124(gclass89) as T;
		}
		GClass1988 gclass90 = source as GClass1988;
		if (gclass90 != null)
		{
			return GClass3694.smethod_125(gclass90) as T;
		}
		GClass1973 gclass91 = source as GClass1973;
		if (gclass91 != null)
		{
			return GClass3694.smethod_126(gclass91) as T;
		}
		GClass2201 gclass92 = source as GClass2201;
		if (gclass92 != null)
		{
			return GClass3694.smethod_127(gclass92) as T;
		}
		GClass1989 gclass93 = source as GClass1989;
		if (gclass93 != null)
		{
			return GClass3694.smethod_128(gclass93) as T;
		}
		InsuredItemClass insuredItemClass = source as InsuredItemClass;
		if (insuredItemClass != null)
		{
			return GClass3694.smethod_129(insuredItemClass) as T;
		}
		GClass1410 gclass94 = source as GClass1410;
		if (gclass94 != null)
		{
			return GClass3694.smethod_130(gclass94) as T;
		}
		WeightedLootPointSpawnPosition weightedLootPointSpawnPosition = source as WeightedLootPointSpawnPosition;
		if (weightedLootPointSpawnPosition == null)
		{
			string str = "Type for cloning not found: ";
			Type type = source.GetType();
			Debug.LogError(str + ((type != null) ? type.ToString() : null));
			return default(T);
		}
		return GClass3694.smethod_131(weightedLootPointSpawnPosition) as T;
	}

	// Token: 0x0600DE02 RID: 56834 RVA: 0x0020ADFD File Offset: 0x00208FFD
	public static GClass788 Clone(this GClass788 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_0(source);
	}

	// Token: 0x0600DE03 RID: 56835 RVA: 0x0058A670 File Offset: 0x00588870
	public static GClass788 smethod_0(GClass788 source)
	{
		return new GClass788
		{
			AccountId = GClass3694.smethod_134(source.AccountId),
			ProfileId = GClass3694.smethod_134(source.ProfileId),
			MainProfileNickname = GClass3694.smethod_134(source.MainProfileNickname),
			Name = GClass3694.smethod_134(source.Name),
			Side = source.Side,
			PrestigeLevel = GClass3694.smethod_132<int>(source.PrestigeLevel),
			ColliderType = source.ColliderType,
			WeaponName = GClass3694.smethod_134(source.WeaponName),
			Category = source.Category,
			Role = source.Role
		};
	}

	// Token: 0x0600DE04 RID: 56836 RVA: 0x0020AE0A File Offset: 0x0020900A
	public static ClassQuaternion Clone(this ClassQuaternion source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_1(source);
	}

	// Token: 0x0600DE05 RID: 56837 RVA: 0x0058A718 File Offset: 0x00588918
	public static ClassQuaternion smethod_1(ClassQuaternion source)
	{
		return new ClassQuaternion
		{
			x = GClass3694.smethod_132<float>(source.x),
			y = GClass3694.smethod_132<float>(source.y),
			z = GClass3694.smethod_132<float>(source.z),
			w = GClass3694.smethod_132<float>(source.w)
		};
	}

	// Token: 0x0600DE06 RID: 56838 RVA: 0x0020AE17 File Offset: 0x00209017
	public static ClassTransformSync Clone(this ClassTransformSync source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_2(source);
	}

	// Token: 0x0600DE07 RID: 56839 RVA: 0x0020AE24 File Offset: 0x00209024
	public static ClassTransformSync smethod_2(ClassTransformSync source)
	{
		return new ClassTransformSync
		{
			Position = GClass3694.smethod_3(source.Position),
			Rotation = GClass3694.smethod_1(source.Rotation)
		};
	}

	// Token: 0x0600DE08 RID: 56840 RVA: 0x0020AE4D File Offset: 0x0020904D
	public static ClassVector3 Clone(this ClassVector3 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_3(source);
	}

	// Token: 0x0600DE09 RID: 56841 RVA: 0x0020AE5A File Offset: 0x0020905A
	public static ClassVector3 smethod_3(ClassVector3 source)
	{
		return new ClassVector3
		{
			x = GClass3694.smethod_132<float>(source.x),
			y = GClass3694.smethod_132<float>(source.y),
			z = GClass3694.smethod_132<float>(source.z)
		};
	}

	// Token: 0x0600DE0A RID: 56842 RVA: 0x0020AE94 File Offset: 0x00209094
	public static AddNoteDescriptorClass Clone(this AddNoteDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_4(source);
	}

	// Token: 0x0600DE0B RID: 56843 RVA: 0x0020AEA1 File Offset: 0x002090A1
	public static AddNoteDescriptorClass smethod_4(AddNoteDescriptorClass source)
	{
		return new AddNoteDescriptorClass
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			Note = GClass3694.smethod_69(source.Note)
		};
	}

	// Token: 0x0600DE0C RID: 56844 RVA: 0x0020AEDB File Offset: 0x002090DB
	public static ApplyKeyDescriptorClass Clone(this ApplyKeyDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_5(source);
	}

	// Token: 0x0600DE0D RID: 56845 RVA: 0x0058A770 File Offset: 0x00588970
	public static ApplyKeyDescriptorClass smethod_5(ApplyKeyDescriptorClass source)
	{
		return new ApplyKeyDescriptorClass
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			TargetItemId = GClass3694.smethod_134(source.TargetItemId)
		};
	}

	// Token: 0x0600DE0E RID: 56846 RVA: 0x0020AEE8 File Offset: 0x002090E8
	public static GClass1959 Clone(this GClass1959 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_6(source);
	}

	// Token: 0x0600DE0F RID: 56847 RVA: 0x0058A7C8 File Offset: 0x005889C8
	public static GClass1959 smethod_6(GClass1959 source)
	{
		return new GClass1959
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			Index = source.Index
		};
	}

	// Token: 0x0600DE10 RID: 56848 RVA: 0x0020AEF5 File Offset: 0x002090F5
	public static GClass2215 Clone(this GClass2215 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_7(source);
	}

	// Token: 0x0600DE11 RID: 56849 RVA: 0x0058A81C File Offset: 0x00588A1C
	public static GClass2215 smethod_7(GClass2215 source)
	{
		GClass2215 gclass = new GClass2215();
		List<GClass2217> damageList = source.DamageList;
		gclass.DamageList = new List<GClass2217>(damageList.Count);
		foreach (GClass2217 source2 in damageList)
		{
			gclass.DamageList.Add(GClass3694.smethod_16(source2));
		}
		return gclass;
	}

	// Token: 0x0600DE12 RID: 56850 RVA: 0x0020AF02 File Offset: 0x00209102
	public static ProfileBonusesClass Clone(this ProfileBonusesClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_8(source);
	}

	// Token: 0x0600DE13 RID: 56851 RVA: 0x0058A894 File Offset: 0x00588A94
	public static ProfileBonusesClass smethod_8(ProfileBonusesClass source)
	{
		ProfileBonusesClass profileBonusesClass = new ProfileBonusesClass();
		profileBonusesClass.BonusType = source.BonusType;
		profileBonusesClass.Id = GClass3694.smethod_135(source.Id);
		profileBonusesClass.Value = GClass3694.smethod_132<double>(source.Value);
		profileBonusesClass.IsVisible = GClass3694.smethod_132<bool>(source.IsVisible);
		profileBonusesClass.Passive = GClass3694.smethod_132<bool>(source.Passive);
		profileBonusesClass.Production = GClass3694.smethod_132<bool>(source.Production);
		profileBonusesClass.Icon = GClass3694.smethod_134(source.Icon);
		if (source.Filters != null)
		{
			List<MongoID> filters = source.Filters;
			profileBonusesClass.Filters = new List<MongoID>(filters.Count);
			foreach (MongoID source2 in filters)
			{
				profileBonusesClass.Filters.Add(GClass3694.smethod_135(source2));
			}
		}
		if (source.SkillType != null)
		{
			profileBonusesClass.SkillType = source.SkillType;
		}
		if (source.SkillName != null)
		{
			profileBonusesClass.SkillName = source.SkillName;
		}
		if (source.TemplateId != null)
		{
			profileBonusesClass.TemplateId = GClass3694.smethod_136(source.TemplateId);
		}
		return profileBonusesClass;
	}

	// Token: 0x0600DE14 RID: 56852 RVA: 0x0020AF0F File Offset: 0x0020910F
	public static CheckMagazineDescriptorClass Clone(this CheckMagazineDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_9(source);
	}

	// Token: 0x0600DE15 RID: 56853 RVA: 0x0058A9D8 File Offset: 0x00588BD8
	public static CheckMagazineDescriptorClass smethod_9(CheckMagazineDescriptorClass source)
	{
		return new CheckMagazineDescriptorClass
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_135(source.ItemId),
			CheckStatus = GClass3694.smethod_132<bool>(source.CheckStatus),
			SkillLevel = GClass3694.smethod_132<byte>(source.SkillLevel)
		};
	}

	// Token: 0x0600DE16 RID: 56854 RVA: 0x0020AF1C File Offset: 0x0020911C
	public static GClass1949 Clone(this GClass1949 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_10(source);
	}

	// Token: 0x0600DE17 RID: 56855 RVA: 0x0058AA40 File Offset: 0x00588C40
	public static GClass1949 smethod_10(GClass1949 source)
	{
		GClass1949 gclass = new GClass1949();
		if (source.ParentId != null)
		{
			gclass.ParentId = GClass3694.smethod_136(source.ParentId);
		}
		gclass.ContainerId = GClass3694.smethod_134(source.ContainerId);
		return gclass;
	}

	// Token: 0x0600DE18 RID: 56856 RVA: 0x0020AF29 File Offset: 0x00209129
	public static GClass2219 Clone(this GClass2219 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_11(source);
	}

	// Token: 0x0600DE19 RID: 56857 RVA: 0x0058AA84 File Offset: 0x00588C84
	public static GClass2219 smethod_11(GClass2219 source)
	{
		GClass2219 gclass = new GClass2219();
		List<GClass2218> items = source.Items;
		gclass.Items = new List<GClass2218>(items.Count);
		foreach (GClass2218 source2 in items)
		{
			gclass.Items.Add(GClass3694.smethod_12(source2));
		}
		return gclass;
	}

	// Token: 0x0600DE1A RID: 56858 RVA: 0x0020AF36 File Offset: 0x00209136
	public static GClass2218 Clone(this GClass2218 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_12(source);
	}

	// Token: 0x0600DE1B RID: 56859 RVA: 0x0058AAFC File Offset: 0x00588CFC
	public static GClass2218 smethod_12(GClass2218 source)
	{
		GClass2218 gclass = new GClass2218();
		List<string> key = source.Key;
		gclass.Key = new List<string>(key.Count);
		foreach (string source2 in key)
		{
			gclass.Key.Add(GClass3694.smethod_134(source2));
		}
		gclass.Value = GClass3694.smethod_132<long>(source.Value);
		return gclass;
	}

	// Token: 0x0600DE1C RID: 56860 RVA: 0x0020AF43 File Offset: 0x00209143
	public static CreateMapMarkerDescriptorClass Clone(this CreateMapMarkerDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_13(source);
	}

	// Token: 0x0600DE1D RID: 56861 RVA: 0x0058AB88 File Offset: 0x00588D88
	public static CreateMapMarkerDescriptorClass smethod_13(CreateMapMarkerDescriptorClass source)
	{
		return new CreateMapMarkerDescriptorClass
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			MapItemId = GClass3694.smethod_134(source.MapItemId),
			MapMarker = GClass3694.smethod_39(source.MapMarker)
		};
	}

	// Token: 0x0600DE1E RID: 56862 RVA: 0x0020AF50 File Offset: 0x00209150
	public static GClass1944 Clone(this GClass1944 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_14(source);
	}

	// Token: 0x0600DE1F RID: 56863 RVA: 0x0020AF5D File Offset: 0x0020915D
	public static GClass1944 smethod_14(GClass1944 source)
	{
		return new GClass1944
		{
			NumberOfUsages = GClass3694.smethod_132<int>(source.NumberOfUsages)
		};
	}

	// Token: 0x0600DE20 RID: 56864 RVA: 0x0020AF75 File Offset: 0x00209175
	public static GClass2216 Clone(this GClass2216 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_15(source);
	}

	// Token: 0x0600DE21 RID: 56865 RVA: 0x0058ABE0 File Offset: 0x00588DE0
	public static GClass2216 smethod_15(GClass2216 source)
	{
		GClass2216 gclass = new GClass2216();
		gclass.LethalDamagePart = source.LethalDamagePart;
		if (source.LethalDamage != null)
		{
			gclass.LethalDamage = GClass3694.smethod_16(source.LethalDamage);
		}
		Dictionary<EBodyPart, GClass2215> bodyParts = source.BodyParts;
		gclass.BodyParts = new Dictionary<EBodyPart, GClass2215>(bodyParts.Count);
		foreach (KeyValuePair<EBodyPart, GClass2215> keyValuePair in bodyParts)
		{
			EBodyPart ebodyPart;
			GClass2215 gclass2;
			keyValuePair.Deconstruct(out ebodyPart, out gclass2);
			EBodyPart key = ebodyPart;
			GClass2215 source2 = gclass2;
			gclass.BodyParts[key] = GClass3694.smethod_7(source2);
		}
		return gclass;
	}

	// Token: 0x0600DE22 RID: 56866 RVA: 0x0020AF82 File Offset: 0x00209182
	public static GClass2217 Clone(this GClass2217 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_16(source);
	}

	// Token: 0x0600DE23 RID: 56867 RVA: 0x0058AC94 File Offset: 0x00588E94
	public static GClass2217 smethod_16(GClass2217 source)
	{
		GClass2217 gclass = new GClass2217();
		gclass.Amount = GClass3694.smethod_132<float>(source.Amount);
		gclass.Type = source.Type;
		gclass.SourceId = GClass3694.smethod_134(source.SourceId);
		if (source.OverDamageFrom != null)
		{
			gclass.OverDamageFrom = source.OverDamageFrom;
		}
		gclass.Blunt = GClass3694.smethod_132<bool>(source.Blunt);
		gclass.ImpactsCount = GClass3694.smethod_132<float>(source.ImpactsCount);
		return gclass;
	}

	// Token: 0x0600DE24 RID: 56868 RVA: 0x0020AF8F File Offset: 0x0020918F
	public static GClass2199 Clone(this GClass2199 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_17(source);
	}

	// Token: 0x0600DE25 RID: 56869 RVA: 0x0020AF9C File Offset: 0x0020919C
	public static GClass2199 smethod_17(GClass2199 source)
	{
		return new GClass2199
		{
			DamageType = source.DamageType,
			Side = source.Side,
			Role = source.Role,
			WeaponId = GClass3694.smethod_134(source.WeaponId)
		};
	}

	// Token: 0x0600DE26 RID: 56870 RVA: 0x0020AFD8 File Offset: 0x002091D8
	public static GClass1962 Clone(this GClass1962 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_18(source);
	}

	// Token: 0x0600DE27 RID: 56871 RVA: 0x0058AD14 File Offset: 0x00588F14
	public static GClass1962 smethod_18(GClass1962 source)
	{
		return new GClass1962
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			MapItemId = GClass3694.smethod_134(source.MapItemId),
			X = GClass3694.smethod_132<int>(source.X),
			Y = GClass3694.smethod_132<int>(source.Y)
		};
	}

	// Token: 0x0600DE28 RID: 56872 RVA: 0x0020AFE5 File Offset: 0x002091E5
	public static GClass1963 Clone(this GClass1963 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_19(source);
	}

	// Token: 0x0600DE29 RID: 56873 RVA: 0x0020AFF2 File Offset: 0x002091F2
	public static GClass1963 smethod_19(GClass1963 source)
	{
		return new GClass1963
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			Index = GClass3694.smethod_132<int>(source.Index)
		};
	}

	// Token: 0x0600DE2A RID: 56874 RVA: 0x0020B02C File Offset: 0x0020922C
	public static GClass1955 Clone(this GClass1955 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_20(source);
	}

	// Token: 0x0600DE2B RID: 56875 RVA: 0x0020B039 File Offset: 0x00209239
	public static GClass1955 smethod_20(GClass1955 source)
	{
		return new GClass1955
		{
			ItemId = GClass3694.smethod_135(source.ItemId),
			NumberToDestroy = GClass3694.smethod_132<int>(source.NumberToDestroy),
			NumberToPreserve = GClass3694.smethod_132<int>(source.NumberToPreserve)
		};
	}

	// Token: 0x0600DE2C RID: 56876 RVA: 0x0020B073 File Offset: 0x00209273
	public static GClass1938 Clone(this GClass1938 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_21(source);
	}

	// Token: 0x0600DE2D RID: 56877 RVA: 0x0058AD7C File Offset: 0x00588F7C
	public static GClass1938 smethod_21(GClass1938 source)
	{
		return new GClass1938
		{
			AccountId = GClass3694.smethod_134(source.AccountId),
			ProfileId = GClass3694.smethod_134(source.ProfileId),
			Nickname = GClass3694.smethod_134(source.Nickname),
			Side = source.Side,
			Level = GClass3694.smethod_132<int>(source.Level),
			Time = GClass3694.smethod_132<double>(source.Time),
			Status = GClass3694.smethod_134(source.Status),
			KillerAccountId = GClass3694.smethod_134(source.KillerAccountId),
			KillerProfileId = GClass3694.smethod_134(source.KillerProfileId),
			KillerName = GClass3694.smethod_134(source.KillerName),
			WeaponName = GClass3694.smethod_134(source.WeaponName),
			CarriedByGroupMember = GClass3694.smethod_132<bool>(source.CarriedByGroupMember)
		};
	}

	// Token: 0x0600DE2E RID: 56878 RVA: 0x0020B080 File Offset: 0x00209280
	public static GClass2185 Clone(this GClass2185 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_22(source);
	}

	// Token: 0x0600DE2F RID: 56879 RVA: 0x0020B08D File Offset: 0x0020928D
	public static GClass2185 smethod_22(GClass2185 source)
	{
		return new GClass2185
		{
			QuestId = GClass3694.smethod_135(source.QuestId),
			ItemId = GClass3694.smethod_135(source.ItemId),
			ZoneId = GClass3694.smethod_134(source.ZoneId)
		};
	}

	// Token: 0x0600DE30 RID: 56880 RVA: 0x0020B0C7 File Offset: 0x002092C7
	public static GClass1964 Clone(this GClass1964 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_23(source);
	}

	// Token: 0x0600DE31 RID: 56881 RVA: 0x0058AE58 File Offset: 0x00589058
	public static GClass1964 smethod_23(GClass1964 source)
	{
		return new GClass1964
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			MapItemId = GClass3694.smethod_134(source.MapItemId),
			X = GClass3694.smethod_132<int>(source.X),
			Y = GClass3694.smethod_132<int>(source.Y),
			MapMarker = GClass3694.smethod_39(source.MapMarker)
		};
	}

	// Token: 0x0600DE32 RID: 56882 RVA: 0x0020B0D4 File Offset: 0x002092D4
	public static EditNoteDescriptorClass Clone(this EditNoteDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_24(source);
	}

	// Token: 0x0600DE33 RID: 56883 RVA: 0x0058AED0 File Offset: 0x005890D0
	public static EditNoteDescriptorClass smethod_24(EditNoteDescriptorClass source)
	{
		return new EditNoteDescriptorClass
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			Index = GClass3694.smethod_132<int>(source.Index),
			Note = GClass3694.smethod_69(source.Note)
		};
	}

	// Token: 0x0600DE34 RID: 56884 RVA: 0x0020B0E1 File Offset: 0x002092E1
	public static GClass1966 Clone(this GClass1966 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_25(source);
	}

	// Token: 0x0600DE35 RID: 56885 RVA: 0x0020B0EE File Offset: 0x002092EE
	public static GClass1966 smethod_25(GClass1966 source)
	{
		return new GClass1966
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_135(source.ItemId)
		};
	}

	// Token: 0x0600DE36 RID: 56886 RVA: 0x0020B128 File Offset: 0x00209328
	public static GClass1967 Clone(this GClass1967 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_26(source);
	}

	// Token: 0x0600DE37 RID: 56887 RVA: 0x0020B135 File Offset: 0x00209335
	public static GClass1967 smethod_26(GClass1967 source)
	{
		return new GClass1967
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_135(source.ItemId)
		};
	}

	// Token: 0x0600DE38 RID: 56888 RVA: 0x0020B16F File Offset: 0x0020936F
	public static GClass1968 Clone(this GClass1968 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_27(source);
	}

	// Token: 0x0600DE39 RID: 56889 RVA: 0x0020B17C File Offset: 0x0020937C
	public static GClass1968 smethod_27(GClass1968 source)
	{
		return new GClass1968
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId)
		};
	}

	// Token: 0x0600DE3A RID: 56890 RVA: 0x0020B1B6 File Offset: 0x002093B6
	public static GClass1935 Clone(this GClass1935 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_28(source);
	}

	// Token: 0x0600DE3B RID: 56891 RVA: 0x0020B1C3 File Offset: 0x002093C3
	public static GClass1935 smethod_28(GClass1935 source)
	{
		return new GClass1935
		{
			Hits = GClass3694.smethod_132<byte>(source.Hits),
			HitSeed = GClass3694.smethod_132<byte>(source.HitSeed)
		};
	}

	// Token: 0x0600DE3C RID: 56892 RVA: 0x0020B1EC File Offset: 0x002093EC
	public static GClass1969 Clone(this GClass1969 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_29(source);
	}

	// Token: 0x0600DE3D RID: 56893 RVA: 0x0020B1F9 File Offset: 0x002093F9
	public static GClass1969 smethod_29(GClass1969 source)
	{
		return new GClass1969
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_135(source.ItemId)
		};
	}

	// Token: 0x0600DE3E RID: 56894 RVA: 0x0020B233 File Offset: 0x00209433
	public static GClass1937 Clone(this GClass1937 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_30(source);
	}

	// Token: 0x0600DE3F RID: 56895 RVA: 0x0020B240 File Offset: 0x00209440
	public static GClass1937 smethod_30(GClass1937 source)
	{
		return new GClass1937
		{
			FireMode = source.FireMode
		};
	}

	// Token: 0x0600DE40 RID: 56896 RVA: 0x0020B253 File Offset: 0x00209453
	public static GClass1936 Clone(this GClass1936 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_31(source);
	}

	// Token: 0x0600DE41 RID: 56897 RVA: 0x0020B260 File Offset: 0x00209460
	public static GClass1936 smethod_31(GClass1936 source)
	{
		return new GClass1936
		{
			Folded = GClass3694.smethod_132<bool>(source.Folded)
		};
	}

	// Token: 0x0600DE42 RID: 56898 RVA: 0x0020B278 File Offset: 0x00209478
	public static GClass1970 Clone(this GClass1970 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_32(source);
	}

	// Token: 0x0600DE43 RID: 56899 RVA: 0x0058AF28 File Offset: 0x00589128
	public static GClass1970 smethod_32(GClass1970 source)
	{
		return new GClass1970
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			Value = GClass3694.smethod_132<bool>(source.Value)
		};
	}

	// Token: 0x0600DE44 RID: 56900 RVA: 0x0020B285 File Offset: 0x00209485
	public static GClass1925 Clone(this GClass1925 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_33(source);
	}

	// Token: 0x0600DE45 RID: 56901 RVA: 0x0020B292 File Offset: 0x00209492
	public static GClass1925 smethod_33(GClass1925 source)
	{
		return new GClass1925
		{
			HpPercent = GClass3694.smethod_132<float>(source.HpPercent)
		};
	}

	// Token: 0x0600DE46 RID: 56902 RVA: 0x0020B2AA File Offset: 0x002094AA
	public static GClass2186 Clone(this GClass2186 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_34(source);
	}

	// Token: 0x0600DE47 RID: 56903 RVA: 0x0020B2B7 File Offset: 0x002094B7
	public static GClass2186 smethod_34(GClass2186 source)
	{
		return new GClass2186
		{
			QuestId = GClass3694.smethod_135(source.QuestId),
			ItemId = GClass3694.smethod_135(source.ItemId)
		};
	}

	// Token: 0x0600DE48 RID: 56904 RVA: 0x0020B2E0 File Offset: 0x002094E0
	public static GClass1919 Clone(this GClass1919 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_35(source);
	}

	// Token: 0x0600DE49 RID: 56905 RVA: 0x0058AF80 File Offset: 0x00589180
	public static GClass1919 smethod_35(GClass1919 source)
	{
		GClass1919 gclass = new GClass1919();
		gclass.GridNumber = GClass3694.smethod_132<byte>(source.GridNumber);
		List<GClass1918> containedItems = source.ContainedItems;
		gclass.ContainedItems = new List<GClass1918>(containedItems.Count);
		foreach (GClass1918 source2 in containedItems)
		{
			gclass.ContainedItems.Add(GClass3694.smethod_53(source2));
		}
		return gclass;
	}

	// Token: 0x0600DE4A RID: 56906 RVA: 0x0020B2ED File Offset: 0x002094ED
	public static GClass1954 Clone(this GClass1954 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_36(source);
	}

	// Token: 0x0600DE4B RID: 56907 RVA: 0x0058B00C File Offset: 0x0058920C
	public static GClass1954 smethod_36(GClass1954 source)
	{
		return new GClass1954
		{
			X = GClass3694.smethod_132<byte>(source.X),
			Y = GClass3694.smethod_132<byte>(source.Y),
			Horizontal = GClass3694.smethod_132<bool>(source.Horizontal),
			Container = GClass3694.smethod_10(source.Container)
		};
	}

	// Token: 0x0600DE4C RID: 56908 RVA: 0x0020B2FA File Offset: 0x002094FA
	public static EFTInventoryClass Clone(this EFTInventoryClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_37(source);
	}

	// Token: 0x0600DE4D RID: 56909 RVA: 0x0058B064 File Offset: 0x00589264
	public static EFTInventoryClass smethod_37(EFTInventoryClass source)
	{
		EFTInventoryClass eftinventoryClass = new EFTInventoryClass();
		eftinventoryClass.Equipment = GClass3694.smethod_50(source.Equipment);
		if (source.Stash != null)
		{
			eftinventoryClass.Stash = GClass3694.smethod_50(source.Stash);
		}
		if (source.QuestRaidItems != null)
		{
			eftinventoryClass.QuestRaidItems = GClass3694.smethod_50(source.QuestRaidItems);
		}
		if (source.QuestStashItems != null)
		{
			eftinventoryClass.QuestStashItems = GClass3694.smethod_50(source.QuestStashItems);
		}
		if (source.SortingTable != null)
		{
			eftinventoryClass.SortingTable = GClass3694.smethod_50(source.SortingTable);
		}
		if (source.HideoutCustomizationStash != null)
		{
			eftinventoryClass.HideoutCustomizationStash = GClass3694.smethod_50(source.HideoutCustomizationStash);
		}
		if (source.HideoutAreaStashes != null)
		{
			Dictionary<EAreaType, InventoryDescriptorClass> hideoutAreaStashes = source.HideoutAreaStashes;
			eftinventoryClass.HideoutAreaStashes = new Dictionary<EAreaType, InventoryDescriptorClass>(hideoutAreaStashes.Count);
			foreach (KeyValuePair<EAreaType, InventoryDescriptorClass> keyValuePair in hideoutAreaStashes)
			{
				EAreaType eareaType;
				InventoryDescriptorClass inventoryDescriptorClass;
				keyValuePair.Deconstruct(out eareaType, out inventoryDescriptorClass);
				EAreaType key = eareaType;
				InventoryDescriptorClass source2 = inventoryDescriptorClass;
				eftinventoryClass.HideoutAreaStashes[key] = GClass3694.smethod_50(source2);
			}
		}
		Dictionary<EBoundItem, MongoID> fastAccess = source.FastAccess;
		eftinventoryClass.FastAccess = new Dictionary<EBoundItem, MongoID>(fastAccess.Count);
		foreach (KeyValuePair<EBoundItem, MongoID> keyValuePair2 in fastAccess)
		{
			EBoundItem eboundItem;
			MongoID mongoID;
			keyValuePair2.Deconstruct(out eboundItem, out mongoID);
			EBoundItem key2 = eboundItem;
			MongoID source3 = mongoID;
			eftinventoryClass.FastAccess[key2] = GClass3694.smethod_135(source3);
		}
		List<MongoID> favoriteItemsStorage = source.FavoriteItemsStorage;
		eftinventoryClass.FavoriteItemsStorage = new List<MongoID>(favoriteItemsStorage.Count);
		foreach (MongoID source4 in favoriteItemsStorage)
		{
			eftinventoryClass.FavoriteItemsStorage.Add(GClass3694.smethod_135(source4));
		}
		eftinventoryClass.CheckInventoryHash = GClass3694.smethod_132<bool>(source.CheckInventoryHash);
		Dictionary<MongoID, int> discardLimits = source.DiscardLimits;
		eftinventoryClass.DiscardLimits = new Dictionary<MongoID, int>(discardLimits.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair3 in discardLimits)
		{
			MongoID mongoID;
			int num;
			keyValuePair3.Deconstruct(out mongoID, out num);
			MongoID source5 = mongoID;
			int source6 = num;
			eftinventoryClass.DiscardLimits[GClass3694.smethod_135(source5)] = GClass3694.smethod_132<int>(source6);
		}
		return eftinventoryClass;
	}

	// Token: 0x0600DE4E RID: 56910 RVA: 0x0020B307 File Offset: 0x00209507
	public static GClass2211 Clone(this GClass2211 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_38(source);
	}

	// Token: 0x0600DE4F RID: 56911 RVA: 0x0020B314 File Offset: 0x00209514
	public static GClass2211 smethod_38(GClass2211 source)
	{
		return new GClass2211
		{
			Items = GClass3694.smethod_50(source.Items)
		};
	}

	// Token: 0x0600DE50 RID: 56912 RVA: 0x0020B32C File Offset: 0x0020952C
	public static MapMarker Clone(this MapMarker source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_39(source);
	}

	// Token: 0x0600DE51 RID: 56913 RVA: 0x0058B2FC File Offset: 0x005894FC
	public static MapMarker smethod_39(MapMarker source)
	{
		return new MapMarker
		{
			Type = source.Type,
			X = GClass3694.smethod_132<int>(source.X),
			Y = GClass3694.smethod_132<int>(source.Y),
			Note = GClass3694.smethod_134(source.Note)
		};
	}

	// Token: 0x0600DE52 RID: 56914 RVA: 0x0020B339 File Offset: 0x00209539
	public static GClass1994 Clone(this GClass1994 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_40(source);
	}

	// Token: 0x0600DE53 RID: 56915 RVA: 0x0058B350 File Offset: 0x00589550
	public static GClass1994 smethod_40(GClass1994 source)
	{
		return new GClass1994
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			TemplateId = GClass3694.smethod_135(source.TemplateId),
			GroupType = source.GroupType
		};
	}

	// Token: 0x0600DE54 RID: 56916 RVA: 0x0020B346 File Offset: 0x00209546
	public static GClass1997 Clone(this GClass1997 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_41(source);
	}

	// Token: 0x0600DE55 RID: 56917 RVA: 0x0058B3A4 File Offset: 0x005895A4
	public static GClass1997 smethod_41(GClass1997 source)
	{
		GClass1997 gclass = new GClass1997();
		gclass.OperationId = GClass3694.smethod_132<ushort>(source.OperationId);
		gclass.OwnerId = GClass3694.smethod_135(source.OwnerId);
		if (source.ChangedItems != null)
		{
			List<GClass1924> changedItems = source.ChangedItems;
			gclass.ChangedItems = new List<GClass1924>(changedItems.Count);
			foreach (GClass1924 source2 in changedItems)
			{
				gclass.ChangedItems.Add(GClass3694.smethod_51(source2));
			}
		}
		if (source.RemovedItems != null)
		{
			List<MongoID> removedItems = source.RemovedItems;
			gclass.RemovedItems = new List<MongoID>(removedItems.Count);
			foreach (MongoID source3 in removedItems)
			{
				gclass.RemovedItems.Add(GClass3694.smethod_135(source3));
			}
		}
		if (source.MovedItems != null)
		{
			Dictionary<MongoID, GClass1950> movedItems = source.MovedItems;
			gclass.MovedItems = new Dictionary<MongoID, GClass1950>(movedItems.Count);
			foreach (KeyValuePair<MongoID, GClass1950> keyValuePair in movedItems)
			{
				MongoID mongoID;
				GClass1950 gclass2;
				keyValuePair.Deconstruct(out mongoID, out gclass2);
				MongoID source4 = mongoID;
				GClass1950 source5 = gclass2;
				gclass.MovedItems[GClass3694.smethod_135(source4)] = GClass3694.ClonePolymorph<GClass1950>(source5);
			}
		}
		if (source.NewItems != null)
		{
			List<GClass1921> newItems = source.NewItems;
			gclass.NewItems = new List<GClass1921>(newItems.Count);
			foreach (GClass1921 source6 in newItems)
			{
				gclass.NewItems.Add(GClass3694.smethod_68(source6));
			}
		}
		if (source.InternalOperationDescriptor != null)
		{
			gclass.InternalOperationDescriptor = GClass3694.ClonePolymorph<BaseDescriptorClass>(source.InternalOperationDescriptor);
		}
		return gclass;
	}

	// Token: 0x0600DE56 RID: 56918 RVA: 0x0020B353 File Offset: 0x00209553
	public static GClass1998 Clone(this GClass1998 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_42(source);
	}

	// Token: 0x0600DE57 RID: 56919 RVA: 0x0058B5C4 File Offset: 0x005897C4
	public static GClass1998 smethod_42(GClass1998 source)
	{
		return new GClass1998
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			TemplateId = GClass3694.smethod_135(source.TemplateId),
			GroupType = source.GroupType
		};
	}

	// Token: 0x0600DE58 RID: 56920 RVA: 0x0020B360 File Offset: 0x00209560
	public static GClass1999 Clone(this GClass1999 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_43(source);
	}

	// Token: 0x0600DE59 RID: 56921 RVA: 0x0058B618 File Offset: 0x00589818
	public static GClass1999 smethod_43(GClass1999 source)
	{
		GClass1999 gclass = new GClass1999();
		gclass.OperationId = GClass3694.smethod_132<ushort>(source.OperationId);
		gclass.OwnerId = GClass3694.smethod_135(source.OwnerId);
		gclass.ServiceType = source.ServiceType;
		if (source.SubServiceId != null)
		{
			gclass.SubServiceId = GClass3694.smethod_134(source.SubServiceId);
		}
		return gclass;
	}

	// Token: 0x0600DE5A RID: 56922 RVA: 0x0020B36D File Offset: 0x0020956D
	public static GClass2000 Clone(this GClass2000 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_44(source);
	}

	// Token: 0x0600DE5B RID: 56923 RVA: 0x0058B674 File Offset: 0x00589874
	public static GClass2000 smethod_44(GClass2000 source)
	{
		return new GClass2000
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			TemplateId = GClass3694.smethod_135(source.TemplateId),
			GroupType = source.GroupType
		};
	}

	// Token: 0x0600DE5C RID: 56924 RVA: 0x0020B37A File Offset: 0x0020957A
	public static GClass2002 Clone(this GClass2002 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_45(source);
	}

	// Token: 0x0600DE5D RID: 56925 RVA: 0x0020B387 File Offset: 0x00209587
	public static GClass2002 smethod_45(GClass2002 source)
	{
		return new GClass2002
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_135(source.ItemId)
		};
	}

	// Token: 0x0600DE5E RID: 56926 RVA: 0x0020B3C1 File Offset: 0x002095C1
	public static GClass2001 Clone(this GClass2001 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_46(source);
	}

	// Token: 0x0600DE5F RID: 56927 RVA: 0x0058B6C8 File Offset: 0x005898C8
	public static GClass2001 smethod_46(GClass2001 source)
	{
		GClass2001 gclass = new GClass2001();
		gclass.OperationId = GClass3694.smethod_132<ushort>(source.OperationId);
		gclass.OwnerId = GClass3694.smethod_135(source.OwnerId);
		gclass.SearchedItem = GClass3694.smethod_135(source.SearchedItem);
		if (source.Content != null)
		{
			List<GClass1921> content = source.Content;
			gclass.Content = new List<GClass1921>(content.Count);
			foreach (GClass1921 source2 in content)
			{
				gclass.Content.Add(GClass3694.smethod_68(source2));
			}
		}
		gclass.Instant = GClass3694.smethod_132<bool>(source.Instant);
		return gclass;
	}

	// Token: 0x0600DE60 RID: 56928 RVA: 0x0020B3CE File Offset: 0x002095CE
	public static GClass1995 Clone(this GClass1995 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_47(source);
	}

	// Token: 0x0600DE61 RID: 56929 RVA: 0x0058B78C File Offset: 0x0058998C
	public static GClass1995 smethod_47(GClass1995 source)
	{
		return new GClass1995
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_135(source.ItemId),
			Count = GClass3694.smethod_132<uint>(source.Count)
		};
	}

	// Token: 0x0600DE62 RID: 56930 RVA: 0x0020B3DB File Offset: 0x002095DB
	public static GClass1996 Clone(this GClass1996 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_48(source);
	}

	// Token: 0x0600DE63 RID: 56931 RVA: 0x0058B7E4 File Offset: 0x005899E4
	public static GClass1996 smethod_48(GClass1996 source)
	{
		return new GClass1996
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_135(source.ItemId),
			Count = GClass3694.smethod_132<uint>(source.Count),
			SpawnedInSession = GClass3694.smethod_132<bool>(source.SpawnedInSession)
		};
	}

	// Token: 0x0600DE64 RID: 56932 RVA: 0x0020B3E8 File Offset: 0x002095E8
	public static GClass1950 Clone(this GClass1950 source)
	{
		return GClass3694.smethod_49(source);
	}

	// Token: 0x0600DE65 RID: 56933 RVA: 0x0020B3F0 File Offset: 0x002095F0
	public static GClass1950 smethod_49(GClass1950 source)
	{
		return GClass3694.ClonePolymorph<GClass1950>(source);
	}

	// Token: 0x0600DE66 RID: 56934 RVA: 0x0020B3F8 File Offset: 0x002095F8
	public static InventoryDescriptorClass Clone(this InventoryDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_50(source);
	}

	// Token: 0x0600DE67 RID: 56935 RVA: 0x0058B84C File Offset: 0x00589A4C
	public static InventoryDescriptorClass smethod_50(InventoryDescriptorClass source)
	{
		InventoryDescriptorClass inventoryDescriptorClass = new InventoryDescriptorClass();
		inventoryDescriptorClass.Id = GClass3694.smethod_135(source.Id);
		inventoryDescriptorClass.TemplateId = GClass3694.smethod_135(source.TemplateId);
		inventoryDescriptorClass.StackCount = GClass3694.smethod_132<int>(source.StackCount);
		inventoryDescriptorClass.SpawnedInSession = GClass3694.smethod_132<bool>(source.SpawnedInSession);
		inventoryDescriptorClass.ActiveCamora = GClass3694.smethod_132<byte>(source.ActiveCamora);
		inventoryDescriptorClass.IsUnderBarrelDeviceActive = GClass3694.smethod_132<bool>(source.IsUnderBarrelDeviceActive);
		if (source.Malfunction != null)
		{
			inventoryDescriptorClass.Malfunction = GClass3694.smethod_63(source.Malfunction);
		}
		if (source.UnsearchedInfo != null)
		{
			inventoryDescriptorClass.UnsearchedInfo = GClass3694.smethod_51(source.UnsearchedInfo);
		}
		if (source.Components != null)
		{
			List<GClass1923> components = source.Components;
			inventoryDescriptorClass.Components = new List<GClass1923>(components.Count);
			foreach (GClass1923 source2 in components)
			{
				inventoryDescriptorClass.Components.Add(GClass3694.ClonePolymorph<GClass1923>(source2));
			}
		}
		if (source.Slots != null)
		{
			List<GClass1915> slots = source.Slots;
			inventoryDescriptorClass.Slots = new List<GClass1915>(slots.Count);
			foreach (GClass1915 source3 in slots)
			{
				inventoryDescriptorClass.Slots.Add(GClass3694.smethod_110(source3));
			}
		}
		if (source.ShellsInWeapon != null)
		{
			List<GClass1916> shellsInWeapon = source.ShellsInWeapon;
			inventoryDescriptorClass.ShellsInWeapon = new List<GClass1916>(shellsInWeapon.Count);
			foreach (GClass1916 source4 in shellsInWeapon)
			{
				inventoryDescriptorClass.ShellsInWeapon.Add(GClass3694.smethod_105(source4));
			}
		}
		if (source.Grids != null)
		{
			List<GClass1919> grids = source.Grids;
			inventoryDescriptorClass.Grids = new List<GClass1919>(grids.Count);
			foreach (GClass1919 source5 in grids)
			{
				inventoryDescriptorClass.Grids.Add(GClass3694.smethod_35(source5));
			}
		}
		if (source.StackSlots != null)
		{
			List<GClass1920> stackSlots = source.StackSlots;
			inventoryDescriptorClass.StackSlots = new List<GClass1920>(stackSlots.Count);
			foreach (GClass1920 source6 in stackSlots)
			{
				inventoryDescriptorClass.StackSlots.Add(GClass3694.smethod_113(source6));
			}
		}
		return inventoryDescriptorClass;
	}

	// Token: 0x0600DE68 RID: 56936 RVA: 0x0020B405 File Offset: 0x00209605
	public static GClass1924 Clone(this GClass1924 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_51(source);
	}

	// Token: 0x0600DE69 RID: 56937 RVA: 0x0058BB1C File Offset: 0x00589D1C
	public static GClass1924 smethod_51(GClass1924 source)
	{
		return new GClass1924
		{
			Id = GClass3694.smethod_135(source.Id),
			Hash = GClass3694.smethod_132<int>(source.Hash),
			Width = GClass3694.smethod_132<short>(source.Width),
			Height = GClass3694.smethod_132<short>(source.Height),
			TotalWeight = GClass3694.smethod_132<float>(source.TotalWeight)
		};
	}

	// Token: 0x0600DE6A RID: 56938 RVA: 0x0020B412 File Offset: 0x00209612
	public static GClass1923 Clone(this GClass1923 source)
	{
		return GClass3694.smethod_52(source);
	}

	// Token: 0x0600DE6B RID: 56939 RVA: 0x0020B41A File Offset: 0x0020961A
	public static GClass1923 smethod_52(GClass1923 source)
	{
		return GClass3694.ClonePolymorph<GClass1923>(source);
	}

	// Token: 0x0600DE6C RID: 56940 RVA: 0x0020B422 File Offset: 0x00209622
	public static GClass1918 Clone(this GClass1918 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_53(source);
	}

	// Token: 0x0600DE6D RID: 56941 RVA: 0x0058BB84 File Offset: 0x00589D84
	public static GClass1918 smethod_53(GClass1918 source)
	{
		return new GClass1918
		{
			Item = GClass3694.smethod_50(source.Item),
			X = GClass3694.smethod_132<byte>(source.X),
			Y = GClass3694.smethod_132<byte>(source.Y),
			Horizontal = GClass3694.smethod_132<bool>(source.Horizontal)
		};
	}

	// Token: 0x0600DE6E RID: 56942 RVA: 0x0020B42F File Offset: 0x0020962F
	public static GClass1946 Clone(this GClass1946 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_54(source);
	}

	// Token: 0x0600DE6F RID: 56943 RVA: 0x0058BBDC File Offset: 0x00589DDC
	public static GClass1946 smethod_54(GClass1946 source)
	{
		GClass1946 gclass = new GClass1946();
		Dictionary<int, MongoID> customization = source.Customization;
		gclass.Customization = new Dictionary<int, MongoID>(customization.Count);
		foreach (KeyValuePair<int, MongoID> keyValuePair in customization)
		{
			int num;
			MongoID mongoID;
			keyValuePair.Deconstruct(out num, out mongoID);
			int source2 = num;
			MongoID source3 = mongoID;
			gclass.Customization[GClass3694.smethod_132<int>(source2)] = GClass3694.smethod_135(source3);
		}
		gclass.Side = source.Side;
		ClassTransformSync[] bones = source.Bones;
		int num2 = bones.Length;
		gclass.Bones = new ClassTransformSync[num2];
		for (int i = 0; i < num2; i++)
		{
			gclass.Bones[i] = GClass3694.smethod_2(bones[i]);
		}
		gclass.PlayerProfileID = GClass3694.smethod_134(source.PlayerProfileID);
		gclass.IsZombieCorpse = GClass3694.smethod_132<bool>(source.IsZombieCorpse);
		gclass.Id = GClass3694.smethod_134(source.Id);
		gclass.Position = GClass3694.smethod_3(source.Position);
		gclass.Rotation = GClass3694.smethod_3(source.Rotation);
		gclass.Item = GClass3694.smethod_50(source.Item);
		if (source.ValidProfiles != null)
		{
			MongoID[] validProfiles = source.ValidProfiles;
			int num3 = validProfiles.Length;
			gclass.ValidProfiles = new MongoID[num3];
			for (int j = 0; j < num3; j++)
			{
				gclass.ValidProfiles[j] = GClass3694.smethod_135(validProfiles[j]);
			}
		}
		gclass.IsContainer = GClass3694.smethod_132<bool>(source.IsContainer);
		gclass.UseGravity = GClass3694.smethod_132<bool>(source.UseGravity);
		gclass.RandomRotation = GClass3694.smethod_132<bool>(source.RandomRotation);
		gclass.Shift = GClass3694.smethod_3(source.Shift);
		gclass.PlatformId = GClass3694.smethod_132<short>(source.PlatformId);
		return gclass;
	}

	// Token: 0x0600DE70 RID: 56944 RVA: 0x0020B43C File Offset: 0x0020963C
	public static GClass1945 Clone(this GClass1945 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_55(source);
	}

	// Token: 0x0600DE71 RID: 56945 RVA: 0x0058BDC4 File Offset: 0x00589FC4
	public static GClass1945 smethod_55(GClass1945 source)
	{
		GClass1945 gclass = new GClass1945();
		gclass.Id = GClass3694.smethod_134(source.Id);
		gclass.Position = GClass3694.smethod_3(source.Position);
		gclass.Rotation = GClass3694.smethod_3(source.Rotation);
		gclass.Item = GClass3694.smethod_50(source.Item);
		if (source.ValidProfiles != null)
		{
			MongoID[] validProfiles = source.ValidProfiles;
			int num = validProfiles.Length;
			gclass.ValidProfiles = new MongoID[num];
			for (int i = 0; i < num; i++)
			{
				gclass.ValidProfiles[i] = GClass3694.smethod_135(validProfiles[i]);
			}
		}
		gclass.IsContainer = GClass3694.smethod_132<bool>(source.IsContainer);
		gclass.UseGravity = GClass3694.smethod_132<bool>(source.UseGravity);
		gclass.RandomRotation = GClass3694.smethod_132<bool>(source.RandomRotation);
		gclass.Shift = GClass3694.smethod_3(source.Shift);
		gclass.PlatformId = GClass3694.smethod_132<short>(source.PlatformId);
		return gclass;
	}

	// Token: 0x0600DE72 RID: 56946 RVA: 0x0020B449 File Offset: 0x00209649
	public static GClass1940 Clone(this GClass1940 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_56(source);
	}

	// Token: 0x0600DE73 RID: 56947 RVA: 0x0020B456 File Offset: 0x00209656
	public static GClass1940 smethod_56(GClass1940 source)
	{
		return new GClass1940
		{
			NumberOfUsages = GClass3694.smethod_132<int>(source.NumberOfUsages)
		};
	}

	// Token: 0x0600DE74 RID: 56948 RVA: 0x0020B46E File Offset: 0x0020966E
	public static GClass1928 Clone(this GClass1928 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_57(source);
	}

	// Token: 0x0600DE75 RID: 56949 RVA: 0x0020B47B File Offset: 0x0020967B
	public static GClass1928 smethod_57(GClass1928 source)
	{
		return new GClass1928
		{
			IsActive = GClass3694.smethod_132<bool>(source.IsActive),
			SelectedMode = GClass3694.smethod_132<int>(source.SelectedMode)
		};
	}

	// Token: 0x0600DE76 RID: 56950 RVA: 0x0020B4A4 File Offset: 0x002096A4
	public static GClass1972 Clone(this GClass1972 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_58(source);
	}

	// Token: 0x0600DE77 RID: 56951 RVA: 0x0020B4B1 File Offset: 0x002096B1
	public static GClass1972 smethod_58(GClass1972 source)
	{
		return new GClass1972
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			InternalOperationDescriptor = GClass3694.ClonePolymorph<BaseDescriptorClass>(source.InternalOperationDescriptor)
		};
	}

	// Token: 0x0600DE78 RID: 56952 RVA: 0x0020B4EB File Offset: 0x002096EB
	public static BaseDescriptorClass Clone(this BaseDescriptorClass source)
	{
		return GClass3694.smethod_59(source);
	}

	// Token: 0x0600DE79 RID: 56953 RVA: 0x0020B4F3 File Offset: 0x002096F3
	public static BaseDescriptorClass smethod_59(BaseDescriptorClass source)
	{
		return GClass3694.ClonePolymorph<BaseDescriptorClass>(source);
	}

	// Token: 0x0600DE7A RID: 56954 RVA: 0x0020B4FB File Offset: 0x002096FB
	public static GClass1929 Clone(this GClass1929 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_60(source);
	}

	// Token: 0x0600DE7B RID: 56955 RVA: 0x0020B508 File Offset: 0x00209708
	public static GClass1929 smethod_60(GClass1929 source)
	{
		return new GClass1929
		{
			Locked = GClass3694.smethod_132<bool>(source.Locked)
		};
	}

	// Token: 0x0600DE7C RID: 56956 RVA: 0x0020B520 File Offset: 0x00209720
	public static GClass1947 Clone(this GClass1947 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_61(source);
	}

	// Token: 0x0600DE7D RID: 56957 RVA: 0x0058BEB4 File Offset: 0x0058A0B4
	public static GClass1947 smethod_61(GClass1947 source)
	{
		GClass1947 gclass = new GClass1947();
		List<GClass1945> items = source.Items;
		gclass.Items = new List<GClass1945>(items.Count);
		foreach (GClass1945 source2 in items)
		{
			gclass.Items.Add(GClass3694.ClonePolymorph<GClass1945>(source2));
		}
		return gclass;
	}

	// Token: 0x0600DE7E RID: 56958 RVA: 0x0020B52D File Offset: 0x0020972D
	public static GClass1971 Clone(this GClass1971 source)
	{
		return GClass3694.smethod_62(source);
	}

	// Token: 0x0600DE7F RID: 56959 RVA: 0x0020B535 File Offset: 0x00209735
	public static GClass1971 smethod_62(GClass1971 source)
	{
		return GClass3694.ClonePolymorph<GClass1971>(source);
	}

	// Token: 0x0600DE80 RID: 56960 RVA: 0x0020B53D File Offset: 0x0020973D
	public static GClass1917 Clone(this GClass1917 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_63(source);
	}

	// Token: 0x0600DE81 RID: 56961 RVA: 0x0058BF2C File Offset: 0x0058A12C
	public static GClass1917 smethod_63(GClass1917 source)
	{
		GClass1917 gclass = new GClass1917();
		gclass.Malfunction = GClass3694.smethod_132<byte>(source.Malfunction);
		gclass.LastShotOverheat = GClass3694.smethod_132<float>(source.LastShotOverheat);
		gclass.LastShotTime = GClass3694.smethod_132<float>(source.LastShotTime);
		gclass.SlideOnOverheatReached = GClass3694.smethod_132<bool>(source.SlideOnOverheatReached);
		List<MongoID> playersWhoKnowAboutMalfunction = source.PlayersWhoKnowAboutMalfunction;
		gclass.PlayersWhoKnowAboutMalfunction = new List<MongoID>(playersWhoKnowAboutMalfunction.Count);
		foreach (MongoID source2 in playersWhoKnowAboutMalfunction)
		{
			gclass.PlayersWhoKnowAboutMalfunction.Add(GClass3694.smethod_135(source2));
		}
		List<MongoID> playersWhoKnowMalfType = source.PlayersWhoKnowMalfType;
		gclass.PlayersWhoKnowMalfType = new List<MongoID>(playersWhoKnowMalfType.Count);
		foreach (MongoID source3 in playersWhoKnowMalfType)
		{
			gclass.PlayersWhoKnowMalfType.Add(GClass3694.smethod_135(source3));
		}
		Dictionary<MongoID, byte> playersReducedMalfChances = source.PlayersReducedMalfChances;
		gclass.PlayersReducedMalfChances = new Dictionary<MongoID, byte>(playersReducedMalfChances.Count);
		foreach (KeyValuePair<MongoID, byte> keyValuePair in playersReducedMalfChances)
		{
			MongoID mongoID;
			byte b;
			keyValuePair.Deconstruct(out mongoID, out b);
			MongoID source4 = mongoID;
			byte source5 = b;
			gclass.PlayersReducedMalfChances[GClass3694.smethod_135(source4)] = GClass3694.smethod_132<byte>(source5);
		}
		if (source.AmmoToFireTemplateId != null)
		{
			gclass.AmmoToFireTemplateId = GClass3694.smethod_136(source.AmmoToFireTemplateId);
		}
		if (source.AmmoWillBeLoadedToChamberTemplateId != null)
		{
			gclass.AmmoWillBeLoadedToChamberTemplateId = GClass3694.smethod_136(source.AmmoWillBeLoadedToChamberTemplateId);
		}
		if (source.AmmoMalfunctionedTemplateId != null)
		{
			gclass.AmmoMalfunctionedTemplateId = GClass3694.smethod_136(source.AmmoMalfunctionedTemplateId);
		}
		return gclass;
	}

	// Token: 0x0600DE82 RID: 56962 RVA: 0x0020B54A File Offset: 0x0020974A
	public static GClass1930 Clone(this GClass1930 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_64(source);
	}

	// Token: 0x0600DE83 RID: 56963 RVA: 0x0058C128 File Offset: 0x0058A328
	public static GClass1930 smethod_64(GClass1930 source)
	{
		GClass1930 gclass = new GClass1930();
		List<MapMarker> markers = source.Markers;
		gclass.Markers = new List<MapMarker>(markers.Count);
		foreach (MapMarker source2 in markers)
		{
			gclass.Markers.Add(GClass3694.smethod_39(source2));
		}
		return gclass;
	}

	// Token: 0x0600DE84 RID: 56964 RVA: 0x0020B557 File Offset: 0x00209757
	public static GClass1931 Clone(this GClass1931 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_65(source);
	}

	// Token: 0x0600DE85 RID: 56965 RVA: 0x0020B564 File Offset: 0x00209764
	public static GClass1931 smethod_65(GClass1931 source)
	{
		return new GClass1931
		{
			HpResource = GClass3694.smethod_132<float>(source.HpResource)
		};
	}

	// Token: 0x0600DE86 RID: 56966 RVA: 0x0020B57C File Offset: 0x0020977C
	public static MergeDescriptorClass Clone(this MergeDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_66(source);
	}

	// Token: 0x0600DE87 RID: 56967 RVA: 0x0058C1A0 File Offset: 0x0058A3A0
	public static MergeDescriptorClass smethod_66(MergeDescriptorClass source)
	{
		return new MergeDescriptorClass
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			Item1Id = GClass3694.smethod_134(source.Item1Id)
		};
	}

	// Token: 0x0600DE88 RID: 56968 RVA: 0x0020B589 File Offset: 0x00209789
	public static MoveDescriptorClass Clone(this MoveDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_67(source);
	}

	// Token: 0x0600DE89 RID: 56969 RVA: 0x0058C1F8 File Offset: 0x0058A3F8
	public static MoveDescriptorClass smethod_67(MoveDescriptorClass source)
	{
		MoveDescriptorClass moveDescriptorClass = new MoveDescriptorClass();
		moveDescriptorClass.OperationId = GClass3694.smethod_132<ushort>(source.OperationId);
		moveDescriptorClass.OwnerId = GClass3694.smethod_135(source.OwnerId);
		moveDescriptorClass.ItemId = GClass3694.smethod_134(source.ItemId);
		moveDescriptorClass.From = GClass3694.ClonePolymorph<GClass1950>(source.From);
		moveDescriptorClass.To = GClass3694.ClonePolymorph<GClass1950>(source.To);
		if (source.DestroyedItems != null)
		{
			List<GClass1955> destroyedItems = source.DestroyedItems;
			moveDescriptorClass.DestroyedItems = new List<GClass1955>(destroyedItems.Count);
			foreach (GClass1955 source2 in destroyedItems)
			{
				moveDescriptorClass.DestroyedItems.Add(GClass3694.smethod_20(source2));
			}
		}
		return moveDescriptorClass;
	}

	// Token: 0x0600DE8A RID: 56970 RVA: 0x0020B596 File Offset: 0x00209796
	public static GClass1921 Clone(this GClass1921 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_68(source);
	}

	// Token: 0x0600DE8B RID: 56971 RVA: 0x0020B5A3 File Offset: 0x002097A3
	public static GClass1921 smethod_68(GClass1921 source)
	{
		return new GClass1921
		{
			Address = GClass3694.ClonePolymorph<GClass1950>(source.Address),
			Item = GClass3694.smethod_50(source.Item)
		};
	}

	// Token: 0x0600DE8C RID: 56972 RVA: 0x0020B5CC File Offset: 0x002097CC
	public static GClass3107 Clone(this GClass3107 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_69(source);
	}

	// Token: 0x0600DE8D RID: 56973 RVA: 0x0020B5D9 File Offset: 0x002097D9
	public static GClass3107 smethod_69(GClass3107 source)
	{
		return new GClass3107
		{
			Time = GClass3694.smethod_132<float>(source.Time),
			Text = GClass3694.smethod_134(source.Text)
		};
	}

	// Token: 0x0600DE8E RID: 56974 RVA: 0x0020B602 File Offset: 0x00209802
	public static NotesManagerClass.GClass3109 Clone(this NotesManagerClass.GClass3109 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_70(source);
	}

	// Token: 0x0600DE8F RID: 56975 RVA: 0x0058C2D0 File Offset: 0x0058A4D0
	public static NotesManagerClass.GClass3109 smethod_70(NotesManagerClass.GClass3109 source)
	{
		NotesManagerClass.GClass3109 gclass = new NotesManagerClass.GClass3109();
		GClass3107[] notes = source.Notes;
		int num = notes.Length;
		gclass.Notes = new GClass3107[num];
		for (int i = 0; i < num; i++)
		{
			gclass.Notes[i] = GClass3694.smethod_69(notes[i]);
		}
		return gclass;
	}

	// Token: 0x0600DE90 RID: 56976 RVA: 0x0020B60F File Offset: 0x0020980F
	public static GClass1982 Clone(this GClass1982 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_71(source);
	}

	// Token: 0x0600DE91 RID: 56977 RVA: 0x0020B61C File Offset: 0x0020981C
	public static GClass1982 smethod_71(GClass1982 source)
	{
		return new GClass1982
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			WeaponId = GClass3694.smethod_134(source.WeaponId)
		};
	}

	// Token: 0x0600DE92 RID: 56978 RVA: 0x0020B656 File Offset: 0x00209856
	public static GClass1951 Clone(this GClass1951 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_72(source);
	}

	// Token: 0x0600DE93 RID: 56979 RVA: 0x0020B663 File Offset: 0x00209863
	public static GClass1951 smethod_72(GClass1951 source)
	{
		return new GClass1951
		{
			Container = GClass3694.smethod_10(source.Container)
		};
	}

	// Token: 0x0600DE94 RID: 56980 RVA: 0x0020B67B File Offset: 0x0020987B
	public static GClass1976 Clone(this GClass1976 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_73(source);
	}

	// Token: 0x0600DE95 RID: 56981 RVA: 0x0058C318 File Offset: 0x0058A518
	public static GClass1976 smethod_73(GClass1976 source)
	{
		GClass1976 gclass = new GClass1976();
		gclass.OperationId = GClass3694.smethod_132<ushort>(source.OperationId);
		gclass.OwnerId = GClass3694.smethod_135(source.OwnerId);
		gclass.TripwireId = GClass3694.smethod_135(source.TripwireId);
		if (source.PlantingKitId != null)
		{
			gclass.PlantingKitId = GClass3694.smethod_136(source.PlantingKitId);
		}
		gclass.FromPosition = GClass3694.smethod_3(source.FromPosition);
		gclass.ToPosition = GClass3694.smethod_3(source.ToPosition);
		return gclass;
	}

	// Token: 0x0600DE96 RID: 56982 RVA: 0x0020B688 File Offset: 0x00209888
	public static GClass2214 Clone(this GClass2214 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_74(source);
	}

	// Token: 0x0600DE97 RID: 56983 RVA: 0x0058C3A0 File Offset: 0x0058A5A0
	public static GClass2214 smethod_74(GClass2214 source)
	{
		GClass2214 gclass = new GClass2214();
		gclass.Info = GClass3694.smethod_130(source.Info);
		if (source.Customization != null)
		{
			Dictionary<EBodyModelPart, MongoID> customization = source.Customization;
			gclass.Customization = new Dictionary<EBodyModelPart, MongoID>(customization.Count);
			foreach (KeyValuePair<EBodyModelPart, MongoID> keyValuePair in customization)
			{
				EBodyModelPart ebodyModelPart;
				MongoID mongoID;
				keyValuePair.Deconstruct(out ebodyModelPart, out mongoID);
				EBodyModelPart key = ebodyModelPart;
				MongoID source2 = mongoID;
				gclass.Customization[key] = GClass3694.smethod_135(source2);
			}
		}
		if (source.Equipment != null)
		{
			gclass.Equipment = GClass3694.smethod_38(source.Equipment);
		}
		return gclass;
	}

	// Token: 0x0600DE98 RID: 56984 RVA: 0x0020B695 File Offset: 0x00209895
	public static GClass1926 Clone(this GClass1926 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_75(source);
	}

	// Token: 0x0600DE99 RID: 56985 RVA: 0x0020B6A2 File Offset: 0x002098A2
	public static GClass1926 smethod_75(GClass1926 source)
	{
		return new GClass1926
		{
			Resource = GClass3694.smethod_132<float>(source.Resource)
		};
	}

	// Token: 0x0600DE9A RID: 56986 RVA: 0x0020B6BA File Offset: 0x002098BA
	public static GClass2660 Clone(this GClass2660 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_76(source);
	}

	// Token: 0x0600DE9B RID: 56987 RVA: 0x0020B6C7 File Offset: 0x002098C7
	public static GClass2660 smethod_76(GClass2660 source)
	{
		return new GClass2660
		{
			TemplateId = GClass3694.smethod_135(source.TemplateId),
			Timestamp = GClass3694.smethod_132<int>(source.Timestamp)
		};
	}

	// Token: 0x0600DE9C RID: 56988 RVA: 0x0020B6F0 File Offset: 0x002098F0
	public static Profile.ProfileHealthClass Clone(this Profile.ProfileHealthClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_77(source);
	}

	// Token: 0x0600DE9D RID: 56989 RVA: 0x0058C460 File Offset: 0x0058A660
	public static Profile.ProfileHealthClass smethod_77(Profile.ProfileHealthClass source)
	{
		Profile.ProfileHealthClass profileHealthClass = new Profile.ProfileHealthClass();
		Dictionary<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> bodyParts = source.BodyParts;
		profileHealthClass.BodyParts = new Dictionary<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass>(bodyParts.Count);
		foreach (KeyValuePair<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> keyValuePair in bodyParts)
		{
			EBodyPart ebodyPart;
			Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass;
			keyValuePair.Deconstruct(out ebodyPart, out profileBodyPartHealthClass);
			EBodyPart key = ebodyPart;
			Profile.ProfileHealthClass.ProfileBodyPartHealthClass source2 = profileBodyPartHealthClass;
			profileHealthClass.BodyParts[key] = GClass3694.smethod_78(source2);
		}
		profileHealthClass.Energy = GClass3694.smethod_80(source.Energy);
		profileHealthClass.Hydration = GClass3694.smethod_80(source.Hydration);
		profileHealthClass.Temperature = GClass3694.smethod_80(source.Temperature);
		profileHealthClass.Poison = GClass3694.smethod_80(source.Poison);
		if (source.UpdateTime != null)
		{
			profileHealthClass.UpdateTime = GClass3694.smethod_133<int>(source.UpdateTime);
		}
		return profileHealthClass;
	}

	// Token: 0x0600DE9E RID: 56990 RVA: 0x0020B6FD File Offset: 0x002098FD
	public static Profile.ProfileHealthClass.ProfileBodyPartHealthClass Clone(this Profile.ProfileHealthClass.ProfileBodyPartHealthClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_78(source);
	}

	// Token: 0x0600DE9F RID: 56991 RVA: 0x0058C550 File Offset: 0x0058A750
	public static Profile.ProfileHealthClass.ProfileBodyPartHealthClass smethod_78(Profile.ProfileHealthClass.ProfileBodyPartHealthClass source)
	{
		Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass = new Profile.ProfileHealthClass.ProfileBodyPartHealthClass();
		profileBodyPartHealthClass.Health = GClass3694.smethod_80(source.Health);
		Dictionary<string, Profile.ProfileHealthClass.GClass2206> effects = source.Effects;
		profileBodyPartHealthClass.Effects = new Dictionary<string, Profile.ProfileHealthClass.GClass2206>(effects.Count);
		foreach (KeyValuePair<string, Profile.ProfileHealthClass.GClass2206> keyValuePair in effects)
		{
			string text;
			Profile.ProfileHealthClass.GClass2206 gclass;
			keyValuePair.Deconstruct(out text, out gclass);
			string source2 = text;
			Profile.ProfileHealthClass.GClass2206 source3 = gclass;
			profileBodyPartHealthClass.Effects[GClass3694.smethod_134(source2)] = GClass3694.smethod_79(source3);
		}
		return profileBodyPartHealthClass;
	}

	// Token: 0x0600DEA0 RID: 56992 RVA: 0x0020B70A File Offset: 0x0020990A
	public static Profile.ProfileHealthClass.GClass2206 Clone(this Profile.ProfileHealthClass.GClass2206 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_79(source);
	}

	// Token: 0x0600DEA1 RID: 56993 RVA: 0x0020B717 File Offset: 0x00209917
	public static Profile.ProfileHealthClass.GClass2206 smethod_79(Profile.ProfileHealthClass.GClass2206 source)
	{
		return new Profile.ProfileHealthClass.GClass2206
		{
			Time = GClass3694.smethod_132<float>(source.Time)
		};
	}

	// Token: 0x0600DEA2 RID: 56994 RVA: 0x0020B72F File Offset: 0x0020992F
	public static Profile.ProfileHealthClass.ValueInfo Clone(this Profile.ProfileHealthClass.ValueInfo source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_80(source);
	}

	// Token: 0x0600DEA3 RID: 56995 RVA: 0x0058C5F4 File Offset: 0x0058A7F4
	public static Profile.ProfileHealthClass.ValueInfo smethod_80(Profile.ProfileHealthClass.ValueInfo source)
	{
		return new Profile.ProfileHealthClass.ValueInfo
		{
			Current = GClass3694.smethod_132<float>(source.Current),
			Minimum = GClass3694.smethod_132<float>(source.Minimum),
			Maximum = GClass3694.smethod_132<float>(source.Maximum),
			OverDamageReceivedMultiplier = GClass3694.smethod_132<float>(source.OverDamageReceivedMultiplier),
			EnvironmentDamageMultiplier = GClass3694.smethod_132<float>(source.EnvironmentDamageMultiplier)
		};
	}

	// Token: 0x0600DEA4 RID: 56996 RVA: 0x0020B73C File Offset: 0x0020993C
	public static Profile.GClass2209 Clone(this Profile.GClass2209 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_81(source);
	}

	// Token: 0x0600DEA5 RID: 56997 RVA: 0x0058C65C File Offset: 0x0058A85C
	public static Profile.GClass2209 smethod_81(Profile.GClass2209 source)
	{
		return new Profile.GClass2209
		{
			nextResetTime = GClass3694.smethod_132<int>(source.nextResetTime),
			remainingLimit = GClass3694.smethod_132<int>(source.remainingLimit),
			totalLimit = GClass3694.smethod_132<int>(source.totalLimit),
			resetInterval = GClass3694.smethod_132<int>(source.resetInterval)
		};
	}

	// Token: 0x0600DEA6 RID: 56998 RVA: 0x0020B749 File Offset: 0x00209949
	public static Profile.GClass2208 Clone(this Profile.GClass2208 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_82(source);
	}

	// Token: 0x0600DEA7 RID: 56999 RVA: 0x0058C6B4 File Offset: 0x0058A8B4
	public static Profile.GClass2208 smethod_82(Profile.GClass2208 source)
	{
		Profile.GClass2208 gclass = new Profile.GClass2208();
		List<MongoID> unlockedSchemeList = source.unlockedSchemeList;
		gclass.unlockedSchemeList = new List<MongoID>(unlockedSchemeList.Count);
		foreach (MongoID source2 in unlockedSchemeList)
		{
			gclass.unlockedSchemeList.Add(GClass3694.smethod_135(source2));
		}
		return gclass;
	}

	// Token: 0x0600DEA8 RID: 57000 RVA: 0x0020B756 File Offset: 0x00209956
	public static GClass2222 Clone(this GClass2222 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_83(source);
	}

	// Token: 0x0600DEA9 RID: 57001 RVA: 0x0020B763 File Offset: 0x00209963
	public static GClass2222 smethod_83(GClass2222 source)
	{
		return new GClass2222
		{
			Type = source.Type,
			ExpirationTime = GClass3694.smethod_132<long>(source.ExpirationTime)
		};
	}

	// Token: 0x0600DEAA RID: 57002 RVA: 0x0020B787 File Offset: 0x00209987
	public static CompleteProfileDescriptorClass Clone(this CompleteProfileDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_84(source);
	}

	// Token: 0x0600DEAB RID: 57003 RVA: 0x0058C72C File Offset: 0x0058A92C
	public static CompleteProfileDescriptorClass smethod_84(CompleteProfileDescriptorClass source)
	{
		CompleteProfileDescriptorClass completeProfileDescriptorClass = new CompleteProfileDescriptorClass();
		completeProfileDescriptorClass.Id = GClass3694.smethod_135(source.Id);
		completeProfileDescriptorClass.AccountId = GClass3694.smethod_134(source.AccountId);
		if (source.PetId != null)
		{
			completeProfileDescriptorClass.PetId = GClass3694.smethod_136(source.PetId);
		}
		completeProfileDescriptorClass.KarmaValue = GClass3694.smethod_132<float>(source.KarmaValue);
		completeProfileDescriptorClass.Info = GClass3694.ClonePolymorph<ProfileInfoClass>(source.Info);
		Dictionary<EBodyModelPart, MongoID> customization = source.Customization;
		completeProfileDescriptorClass.Customization = new Dictionary<EBodyModelPart, MongoID>(customization.Count);
		foreach (KeyValuePair<EBodyModelPart, MongoID> keyValuePair in customization)
		{
			EBodyModelPart ebodyModelPart;
			MongoID mongoID;
			keyValuePair.Deconstruct(out ebodyModelPart, out mongoID);
			EBodyModelPart key = ebodyModelPart;
			MongoID source2 = mongoID;
			completeProfileDescriptorClass.Customization[key] = GClass3694.smethod_135(source2);
		}
		if (source.Encyclopedia != null)
		{
			Dictionary<MongoID, bool> encyclopedia = source.Encyclopedia;
			completeProfileDescriptorClass.Encyclopedia = new Dictionary<MongoID, bool>(encyclopedia.Count);
			foreach (KeyValuePair<MongoID, bool> keyValuePair2 in encyclopedia)
			{
				MongoID mongoID;
				bool flag;
				keyValuePair2.Deconstruct(out mongoID, out flag);
				MongoID source3 = mongoID;
				bool source4 = flag;
				completeProfileDescriptorClass.Encyclopedia[GClass3694.smethod_135(source3)] = GClass3694.smethod_132<bool>(source4);
			}
		}
		if (source.Health != null)
		{
			completeProfileDescriptorClass.Health = GClass3694.smethod_77(source.Health);
		}
		completeProfileDescriptorClass.Inventory = GClass3694.smethod_37(source.Inventory);
		InsuredItemClass[] insuredItems = source.InsuredItems;
		int num = insuredItems.Length;
		completeProfileDescriptorClass.InsuredItems = new InsuredItemClass[num];
		for (int i = 0; i < num; i++)
		{
			completeProfileDescriptorClass.InsuredItems[i] = GClass3694.smethod_129(insuredItems[i]);
		}
		completeProfileDescriptorClass.Skills = GClass3694.smethod_107(source.Skills);
		completeProfileDescriptorClass.Notes = GClass3694.smethod_70(source.Notes);
		Dictionary<MongoID, GClass2227> taskConditionCounters = source.TaskConditionCounters;
		completeProfileDescriptorClass.TaskConditionCounters = new Dictionary<MongoID, GClass2227>(taskConditionCounters.Count);
		foreach (KeyValuePair<MongoID, GClass2227> keyValuePair3 in taskConditionCounters)
		{
			MongoID mongoID;
			GClass2227 gclass;
			keyValuePair3.Deconstruct(out mongoID, out gclass);
			MongoID source5 = mongoID;
			GClass2227 source6 = gclass;
			completeProfileDescriptorClass.TaskConditionCounters[GClass3694.smethod_135(source5)] = GClass3694.smethod_118(source6);
		}
		List<QuestDataClass> questsData = source.QuestsData;
		completeProfileDescriptorClass.QuestsData = new List<QuestDataClass>(questsData.Count);
		foreach (QuestDataClass source7 in questsData)
		{
			completeProfileDescriptorClass.QuestsData.Add(GClass3694.smethod_93(source7));
		}
		Dictionary<MongoID, int> achievementsData = source.AchievementsData;
		completeProfileDescriptorClass.AchievementsData = new Dictionary<MongoID, int>(achievementsData.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair4 in achievementsData)
		{
			MongoID mongoID;
			int num2;
			keyValuePair4.Deconstruct(out mongoID, out num2);
			MongoID source8 = mongoID;
			int source9 = num2;
			completeProfileDescriptorClass.AchievementsData[GClass3694.smethod_135(source8)] = GClass3694.smethod_132<int>(source9);
		}
		Dictionary<MongoID, int> prestigeData = source.PrestigeData;
		completeProfileDescriptorClass.PrestigeData = new Dictionary<MongoID, int>(prestigeData.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair4 in prestigeData)
		{
			MongoID mongoID;
			int num2;
			keyValuePair4.Deconstruct(out mongoID, out num2);
			MongoID source10 = mongoID;
			int source11 = num2;
			completeProfileDescriptorClass.PrestigeData[GClass3694.smethod_135(source10)] = GClass3694.smethod_132<int>(source11);
		}
		Dictionary<MongoID, int> variableData = source.VariableData;
		completeProfileDescriptorClass.VariableData = new Dictionary<MongoID, int>(variableData.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair4 in variableData)
		{
			MongoID mongoID;
			int num2;
			keyValuePair4.Deconstruct(out mongoID, out num2);
			MongoID source12 = mongoID;
			int source13 = num2;
			completeProfileDescriptorClass.VariableData[GClass3694.smethod_135(source12)] = GClass3694.smethod_132<int>(source13);
		}
		completeProfileDescriptorClass.UnlockedRecipeInfo = GClass3694.smethod_82(source.UnlockedRecipeInfo);
		completeProfileDescriptorClass.TransferLimitData = GClass3694.smethod_81(source.TransferLimitData);
		ProfileBonusesClass[] bonuses = source.Bonuses;
		int num3 = bonuses.Length;
		completeProfileDescriptorClass.Bonuses = new ProfileBonusesClass[num3];
		for (int j = 0; j < num3; j++)
		{
			completeProfileDescriptorClass.Bonuses[j] = GClass3694.smethod_8(bonuses[j]);
		}
		Dictionary<MongoID, byte> wishList = source.WishList;
		completeProfileDescriptorClass.WishList = new Dictionary<MongoID, byte>(wishList.Count);
		foreach (KeyValuePair<MongoID, byte> keyValuePair5 in wishList)
		{
			MongoID mongoID;
			byte b;
			keyValuePair5.Deconstruct(out mongoID, out b);
			MongoID source14 = mongoID;
			byte source15 = b;
			completeProfileDescriptorClass.WishList[GClass3694.smethod_135(source14)] = GClass3694.smethod_132<byte>(source15);
		}
		completeProfileDescriptorClass.Stats = GClass3694.smethod_88(source.Stats);
		Dictionary<MongoID, int> checkedMagazines = source.CheckedMagazines;
		completeProfileDescriptorClass.CheckedMagazines = new Dictionary<MongoID, int>(checkedMagazines.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair4 in checkedMagazines)
		{
			MongoID mongoID;
			int num2;
			keyValuePair4.Deconstruct(out mongoID, out num2);
			MongoID source16 = mongoID;
			int source17 = num2;
			completeProfileDescriptorClass.CheckedMagazines[GClass3694.smethod_135(source16)] = GClass3694.smethod_132<int>(source17);
		}
		List<MongoID> checkedChambers = source.CheckedChambers;
		completeProfileDescriptorClass.CheckedChambers = new List<MongoID>(checkedChambers.Count);
		foreach (MongoID source18 in checkedChambers)
		{
			completeProfileDescriptorClass.CheckedChambers.Add(GClass3694.smethod_135(source18));
		}
		Dictionary<MongoID, TraderInfoClass> tradersInfo = source.TradersInfo;
		completeProfileDescriptorClass.TradersInfo = new Dictionary<MongoID, TraderInfoClass>(tradersInfo.Count);
		foreach (KeyValuePair<MongoID, TraderInfoClass> keyValuePair6 in tradersInfo)
		{
			MongoID mongoID;
			TraderInfoClass traderInfoClass;
			keyValuePair6.Deconstruct(out mongoID, out traderInfoClass);
			MongoID source19 = mongoID;
			TraderInfoClass source20 = traderInfoClass;
			completeProfileDescriptorClass.TradersInfo[GClass3694.smethod_135(source19)] = GClass3694.smethod_122(source20);
		}
		return completeProfileDescriptorClass;
	}

	// Token: 0x0600DEAC RID: 57004 RVA: 0x0020B794 File Offset: 0x00209994
	public static ProfileInfoClass Clone(this ProfileInfoClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_85(source);
	}

	// Token: 0x0600DEAD RID: 57005 RVA: 0x0058CDEC File Offset: 0x0058AFEC
	public static ProfileInfoClass smethod_85(ProfileInfoClass source)
	{
		ProfileInfoClass profileInfoClass = new ProfileInfoClass();
		profileInfoClass.Nickname = GClass3694.smethod_134(source.Nickname);
		profileInfoClass.MainProfileNickname = GClass3694.smethod_134(source.MainProfileNickname);
		profileInfoClass.Side = source.Side;
		profileInfoClass.PrestigeLevel = GClass3694.smethod_132<int>(source.PrestigeLevel);
		profileInfoClass.RegistrationDate = GClass3694.smethod_132<int>(source.RegistrationDate);
		profileInfoClass.SavageLockTime = GClass3694.smethod_132<double>(source.SavageLockTime);
		profileInfoClass.GroupId = GClass3694.smethod_134(source.GroupId);
		profileInfoClass.TeamId = GClass3694.smethod_134(source.TeamId);
		profileInfoClass.EntryPoint = GClass3694.smethod_134(source.EntryPoint);
		profileInfoClass.NicknameChangeDate = GClass3694.smethod_132<long>(source.NicknameChangeDate);
		profileInfoClass.GameVersion = GClass3694.smethod_134(source.GameVersion);
		profileInfoClass.Type = source.Type;
		profileInfoClass.HasCoopExtension = GClass3694.smethod_132<bool>(source.HasCoopExtension);
		profileInfoClass.HasPveGame = GClass3694.smethod_132<bool>(source.HasPveGame);
		profileInfoClass.IsStreamerModeAvailable = GClass3694.smethod_132<bool>(source.IsStreamerModeAvailable);
		profileInfoClass.GroupInviteRestriction = GClass3694.smethod_132<bool>(source.GroupInviteRestriction);
		List<GClass2222> bans = source.Bans;
		profileInfoClass.Bans = new List<GClass2222>(bans.Count);
		foreach (GClass2222 source2 in bans)
		{
			profileInfoClass.Bans.Add(GClass3694.smethod_83(source2));
		}
		profileInfoClass.Settings = GClass3694.smethod_86(source.Settings);
		profileInfoClass.MemberCategory = source.MemberCategory;
		profileInfoClass.SelectedMemberCategory = source.SelectedMemberCategory;
		profileInfoClass.Experience = GClass3694.smethod_132<int>(source.Experience);
		profileInfoClass.Level = GClass3694.smethod_132<int>(source.Level);
		profileInfoClass.LockedMoveCommands = GClass3694.smethod_132<bool>(source.LockedMoveCommands);
		return profileInfoClass;
	}

	// Token: 0x0600DEAE RID: 57006 RVA: 0x0020B7A1 File Offset: 0x002099A1
	public static ProfileInfoSettingsClass Clone(this ProfileInfoSettingsClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_86(source);
	}

	// Token: 0x0600DEAF RID: 57007 RVA: 0x0058CFC8 File Offset: 0x0058B1C8
	public static ProfileInfoSettingsClass smethod_86(ProfileInfoSettingsClass source)
	{
		return new ProfileInfoSettingsClass
		{
			Role = source.Role,
			BotDifficulty = source.BotDifficulty,
			Experience = GClass3694.smethod_132<int>(source.Experience),
			StandingForKill = GClass3694.smethod_132<double>(source.StandingForKill),
			AggressorBonus = GClass3694.smethod_132<double>(source.AggressorBonus),
			UseSimpleAnimator = GClass3694.smethod_132<bool>(source.UseSimpleAnimator)
		};
	}

	// Token: 0x0600DEB0 RID: 57008 RVA: 0x0020B7AE File Offset: 0x002099AE
	public static ProfileEftStatsClass Clone(this ProfileEftStatsClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_87(source);
	}

	// Token: 0x0600DEB1 RID: 57009 RVA: 0x0058D038 File Offset: 0x0058B238
	public static ProfileEftStatsClass smethod_87(ProfileEftStatsClass source)
	{
		ProfileEftStatsClass profileEftStatsClass = new ProfileEftStatsClass();
		profileEftStatsClass.SessionCounters = GClass3694.smethod_11(source.SessionCounters);
		profileEftStatsClass.OverallCounters = GClass3694.smethod_11(source.OverallCounters);
		profileEftStatsClass.SessionExperienceMult = GClass3694.smethod_132<float>(source.SessionExperienceMult);
		profileEftStatsClass.ExperienceBonusMult = GClass3694.smethod_132<float>(source.ExperienceBonusMult);
		profileEftStatsClass.TotalSessionExperience = GClass3694.smethod_132<int>(source.TotalSessionExperience);
		profileEftStatsClass.LastSessionDate = GClass3694.smethod_132<int>(source.LastSessionDate);
		if (source.Aggressor != null)
		{
			profileEftStatsClass.Aggressor = GClass3694.smethod_0(source.Aggressor);
		}
		List<GClass2185> droppedItems = source.DroppedItems;
		profileEftStatsClass.DroppedItems = new List<GClass2185>(droppedItems.Count);
		foreach (GClass2185 source2 in droppedItems)
		{
			profileEftStatsClass.DroppedItems.Add(GClass3694.smethod_22(source2));
		}
		List<GClass2186> foundInRaidItems = source.FoundInRaidItems;
		profileEftStatsClass.FoundInRaidItems = new List<GClass2186>(foundInRaidItems.Count);
		foreach (GClass2186 source3 in foundInRaidItems)
		{
			profileEftStatsClass.FoundInRaidItems.Add(GClass3694.smethod_34(source3));
		}
		List<GClass2201> victims = source.Victims;
		profileEftStatsClass.Victims = new List<GClass2201>(victims.Count);
		foreach (GClass2201 source4 in victims)
		{
			profileEftStatsClass.Victims.Add(GClass3694.smethod_127(source4));
		}
		List<MongoID> carriedQuestItems = source.CarriedQuestItems;
		profileEftStatsClass.CarriedQuestItems = new List<MongoID>(carriedQuestItems.Count);
		foreach (MongoID source5 in carriedQuestItems)
		{
			profileEftStatsClass.CarriedQuestItems.Add(GClass3694.smethod_135(source5));
		}
		if (source.DamageHistory != null)
		{
			profileEftStatsClass.DamageHistory = GClass3694.smethod_15(source.DamageHistory);
		}
		if (source.DeathCause != null)
		{
			profileEftStatsClass.DeathCause = GClass3694.smethod_17(source.DeathCause);
		}
		if (source.LastPlayerState != null)
		{
			profileEftStatsClass.LastPlayerState = GClass3694.smethod_74(source.LastPlayerState);
		}
		profileEftStatsClass.TotalInGameTime = GClass3694.smethod_132<long>(source.TotalInGameTime);
		profileEftStatsClass.SurvivorClass = source.SurvivorClass;
		return profileEftStatsClass;
	}

	// Token: 0x0600DEB2 RID: 57010 RVA: 0x0020B7BB File Offset: 0x002099BB
	public static ProfileStatsClass Clone(this ProfileStatsClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_88(source);
	}

	// Token: 0x0600DEB3 RID: 57011 RVA: 0x0058D2CC File Offset: 0x0058B4CC
	public static ProfileStatsClass smethod_88(ProfileStatsClass source)
	{
		ProfileStatsClass profileStatsClass = new ProfileStatsClass();
		if (source.Eft != null)
		{
			profileStatsClass.Eft = GClass3694.smethod_87(source.Eft);
		}
		if (source.Arena != null)
		{
			profileStatsClass.Arena = GClass3694.smethod_87(source.Arena);
		}
		return profileStatsClass;
	}

	// Token: 0x0600DEB4 RID: 57012 RVA: 0x0020B7C8 File Offset: 0x002099C8
	public static GClass1991 Clone(this GClass1991 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_89(source);
	}

	// Token: 0x0600DEB5 RID: 57013 RVA: 0x0020B7D5 File Offset: 0x002099D5
	public static GClass1991 smethod_89(GClass1991 source)
	{
		return new GClass1991
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			QuestId = GClass3694.smethod_135(source.QuestId)
		};
	}

	// Token: 0x0600DEB6 RID: 57014 RVA: 0x0020B80F File Offset: 0x00209A0F
	public static GClass1992 Clone(this GClass1992 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_90(source);
	}

	// Token: 0x0600DEB7 RID: 57015 RVA: 0x0020B81C File Offset: 0x00209A1C
	public static GClass1992 smethod_90(GClass1992 source)
	{
		return new GClass1992
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			QuestId = GClass3694.smethod_135(source.QuestId)
		};
	}

	// Token: 0x0600DEB8 RID: 57016 RVA: 0x0020B856 File Offset: 0x00209A56
	public static GClass1993 Clone(this GClass1993 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_91(source);
	}

	// Token: 0x0600DEB9 RID: 57017 RVA: 0x0058D314 File Offset: 0x0058B514
	public static GClass1993 smethod_91(GClass1993 source)
	{
		GClass1993 gclass = new GClass1993();
		gclass.OperationId = GClass3694.smethod_132<ushort>(source.OperationId);
		gclass.OwnerId = GClass3694.smethod_135(source.OwnerId);
		MongoID[] itemIds = source.ItemIds;
		int num = itemIds.Length;
		gclass.ItemIds = new MongoID[num];
		for (int i = 0; i < num; i++)
		{
			gclass.ItemIds[i] = GClass3694.smethod_135(itemIds[i]);
		}
		gclass.ConditionId = GClass3694.smethod_135(source.ConditionId);
		gclass.QuestId = GClass3694.smethod_135(source.QuestId);
		return gclass;
	}

	// Token: 0x0600DEBA RID: 57018 RVA: 0x0020B863 File Offset: 0x00209A63
	public static GClass1990 Clone(this GClass1990 source)
	{
		return GClass3694.smethod_92(source);
	}

	// Token: 0x0600DEBB RID: 57019 RVA: 0x0020B86B File Offset: 0x00209A6B
	public static GClass1990 smethod_92(GClass1990 source)
	{
		return GClass3694.ClonePolymorph<GClass1990>(source);
	}

	// Token: 0x0600DEBC RID: 57020 RVA: 0x0020B873 File Offset: 0x00209A73
	public static QuestDataClass Clone(this QuestDataClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_93(source);
	}

	// Token: 0x0600DEBD RID: 57021 RVA: 0x0058D3A8 File Offset: 0x0058B5A8
	public static QuestDataClass smethod_93(QuestDataClass source)
	{
		QuestDataClass questDataClass = new QuestDataClass();
		questDataClass.Id = GClass3694.smethod_134(source.Id);
		questDataClass.StartTime = GClass3694.smethod_132<int>(source.StartTime);
		questDataClass.Status = source.Status;
		Dictionary<EQuestStatus, double> statusStartTimestamps = source.StatusStartTimestamps;
		questDataClass.StatusStartTimestamps = new Dictionary<EQuestStatus, double>(statusStartTimestamps.Count);
		foreach (KeyValuePair<EQuestStatus, double> keyValuePair in statusStartTimestamps)
		{
			EQuestStatus equestStatus;
			double num;
			keyValuePair.Deconstruct(out equestStatus, out num);
			EQuestStatus key = equestStatus;
			double source2 = num;
			questDataClass.StatusStartTimestamps[key] = GClass3694.smethod_132<double>(source2);
		}
		HashSet<MongoID> completedConditions = source.CompletedConditions;
		questDataClass.CompletedConditions = new HashSet<MongoID>();
		foreach (MongoID source3 in completedConditions)
		{
			questDataClass.CompletedConditions.Add(GClass3694.smethod_135(source3));
		}
		questDataClass.AvailableAfter = GClass3694.smethod_132<int>(source.AvailableAfter);
		return questDataClass;
	}

	// Token: 0x0600DEBE RID: 57022 RVA: 0x0020B880 File Offset: 0x00209A80
	public static GClass1943 Clone(this GClass1943 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_94(source);
	}

	// Token: 0x0600DEBF RID: 57023 RVA: 0x0020B88D File Offset: 0x00209A8D
	public static GClass1943 smethod_94(GClass1943 source)
	{
		return new GClass1943
		{
			IsEncoded = GClass3694.smethod_132<bool>(source.IsEncoded)
		};
	}

	// Token: 0x0600DEC0 RID: 57024 RVA: 0x0020B8A5 File Offset: 0x00209AA5
	public static GClass1977 Clone(this GClass1977 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_95(source);
	}

	// Token: 0x0600DEC1 RID: 57025 RVA: 0x0020B8B2 File Offset: 0x00209AB2
	public static GClass1977 smethod_95(GClass1977 source)
	{
		return new GClass1977
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_135(source.ItemId)
		};
	}

	// Token: 0x0600DEC2 RID: 57026 RVA: 0x0020B8EC File Offset: 0x00209AEC
	public static GClass1932 Clone(this GClass1932 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_96(source);
	}

	// Token: 0x0600DEC3 RID: 57027 RVA: 0x0020B8F9 File Offset: 0x00209AF9
	public static GClass1932 smethod_96(GClass1932 source)
	{
		return new GClass1932
		{
			Durability = GClass3694.smethod_132<float>(source.Durability),
			MaxDurability = GClass3694.smethod_132<float>(source.MaxDurability)
		};
	}

	// Token: 0x0600DEC4 RID: 57028 RVA: 0x0020B922 File Offset: 0x00209B22
	public static GClass1942 Clone(this GClass1942 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_97(source);
	}

	// Token: 0x0600DEC5 RID: 57029 RVA: 0x0058D4D0 File Offset: 0x0058B6D0
	public static GClass1942 smethod_97(GClass1942 source)
	{
		GClass1942 gclass = new GClass1942();
		if (source.BuffType != null)
		{
			gclass.BuffType = source.BuffType;
		}
		if (source.BuffRarity != null)
		{
			gclass.BuffRarity = source.BuffRarity;
		}
		gclass.Value = GClass3694.smethod_132<float>(source.Value);
		gclass.ThresholdDurability = GClass3694.smethod_132<float>(source.ThresholdDurability);
		return gclass;
	}

	// Token: 0x0600DEC6 RID: 57030 RVA: 0x0020B92F File Offset: 0x00209B2F
	public static GClass1941 Clone(this GClass1941 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_98(source);
	}

	// Token: 0x0600DEC7 RID: 57031 RVA: 0x0020B93C File Offset: 0x00209B3C
	public static GClass1941 smethod_98(GClass1941 source)
	{
		return new GClass1941
		{
			Resource = GClass3694.smethod_132<float>(source.Resource)
		};
	}

	// Token: 0x0600DEC8 RID: 57032 RVA: 0x0020B954 File Offset: 0x00209B54
	public static GClass1927 Clone(this GClass1927 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_99(source);
	}

	// Token: 0x0600DEC9 RID: 57033 RVA: 0x0020B961 File Offset: 0x00209B61
	public static GClass1927 smethod_99(GClass1927 source)
	{
		return new GClass1927
		{
			Resource = GClass3694.smethod_132<float>(source.Resource)
		};
	}

	// Token: 0x0600DECA RID: 57034 RVA: 0x0020B979 File Offset: 0x00209B79
	public static SceneResourceKey Clone(this SceneResourceKey source)
	{
		if (!(source != null))
		{
			return null;
		}
		return GClass3694.smethod_100(source);
	}

	// Token: 0x0600DECB RID: 57035 RVA: 0x0058D538 File Offset: 0x0058B738
	public static SceneResourceKey smethod_100(SceneResourceKey source)
	{
		SceneResourceKey sceneResourceKey = new SceneResourceKey();
		if (source.path != null)
		{
			sceneResourceKey.path = GClass3694.smethod_134(source.path);
		}
		if (source.rcid != null)
		{
			sceneResourceKey.rcid = GClass3694.smethod_134(source.rcid);
		}
		return sceneResourceKey;
	}

	// Token: 0x0600DECC RID: 57036 RVA: 0x0020B98C File Offset: 0x00209B8C
	public static ResourceKey Clone(this ResourceKey source)
	{
		if (!(source != null))
		{
			return null;
		}
		return GClass3694.smethod_101(source);
	}

	// Token: 0x0600DECD RID: 57037 RVA: 0x0058D580 File Offset: 0x0058B780
	public static ResourceKey smethod_101(ResourceKey source)
	{
		ResourceKey resourceKey = new ResourceKey();
		if (source.path != null)
		{
			resourceKey.path = GClass3694.smethod_134(source.path);
		}
		if (source.rcid != null)
		{
			resourceKey.rcid = GClass3694.smethod_134(source.rcid);
		}
		return resourceKey;
	}

	// Token: 0x0600DECE RID: 57038 RVA: 0x0020B99F File Offset: 0x00209B9F
	public static GClass1978 Clone(this GClass1978 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_102(source);
	}

	// Token: 0x0600DECF RID: 57039 RVA: 0x0058D5C8 File Offset: 0x0058B7C8
	public static GClass1978 smethod_102(GClass1978 source)
	{
		return new GClass1978
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			TraderId = GClass3694.smethod_135(source.TraderId),
			DialogId = GClass3694.smethod_135(source.DialogId),
			LineId = GClass3694.smethod_135(source.LineId)
		};
	}

	// Token: 0x0600DED0 RID: 57040 RVA: 0x0020B9AC File Offset: 0x00209BAC
	public static GClass1979 Clone(this GClass1979 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_103(source);
	}

	// Token: 0x0600DED1 RID: 57041 RVA: 0x0058D630 File Offset: 0x0058B830
	public static GClass1979 smethod_103(GClass1979 source)
	{
		return new GClass1979
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			ZoneId = GClass3694.smethod_134(source.ZoneId),
			Position = GClass3694.smethod_3(source.Position),
			Rotation = GClass3694.smethod_1(source.Rotation),
			SetupTime = GClass3694.smethod_132<float>(source.SetupTime)
		};
	}

	// Token: 0x0600DED2 RID: 57042 RVA: 0x0020B9B9 File Offset: 0x00209BB9
	public static GClass1980 Clone(this GClass1980 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_104(source);
	}

	// Token: 0x0600DED3 RID: 57043 RVA: 0x0058D6BC File Offset: 0x0058B8BC
	public static GClass1980 smethod_104(GClass1980 source)
	{
		return new GClass1980
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			VariableId = GClass3694.smethod_135(source.VariableId),
			Value = GClass3694.smethod_132<int>(source.Value)
		};
	}

	// Token: 0x0600DED4 RID: 57044 RVA: 0x0020B9C6 File Offset: 0x00209BC6
	public static GClass1916 Clone(this GClass1916 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_105(source);
	}

	// Token: 0x0600DED5 RID: 57045 RVA: 0x0020B9D3 File Offset: 0x00209BD3
	public static GClass1916 smethod_105(GClass1916 source)
	{
		return new GClass1916
		{
			AmmoTemplateId = GClass3694.smethod_135(source.AmmoTemplateId)
		};
	}

	// Token: 0x0600DED6 RID: 57046 RVA: 0x0020B9EB File Offset: 0x00209BEB
	public static GClass1933 Clone(this GClass1933 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_106(source);
	}

	// Token: 0x0600DED7 RID: 57047 RVA: 0x0058D714 File Offset: 0x0058B914
	public static GClass1933 smethod_106(GClass1933 source)
	{
		GClass1933 gclass = new GClass1933();
		gclass.SelectedSightScope = GClass3694.smethod_132<int>(source.SelectedSightScope);
		int[] scopesSelectedModes = source.ScopesSelectedModes;
		int num = scopesSelectedModes.Length;
		gclass.ScopesSelectedModes = new int[num];
		for (int i = 0; i < num; i++)
		{
			gclass.ScopesSelectedModes[i] = GClass3694.smethod_132<int>(scopesSelectedModes[i]);
		}
		int[] scopesSelectedCalibPoints = source.ScopesSelectedCalibPoints;
		int num2 = scopesSelectedCalibPoints.Length;
		gclass.ScopesSelectedCalibPoints = new int[num2];
		for (int j = 0; j < num2; j++)
		{
			gclass.ScopesSelectedCalibPoints[j] = GClass3694.smethod_132<int>(scopesSelectedCalibPoints[j]);
		}
		gclass.ScopeZoomValue = GClass3694.smethod_132<float>(source.ScopeZoomValue);
		return gclass;
	}

	// Token: 0x0600DED8 RID: 57048 RVA: 0x0020B9F8 File Offset: 0x00209BF8
	public static SkillsDescriptorClass Clone(this SkillsDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_107(source);
	}

	// Token: 0x0600DED9 RID: 57049 RVA: 0x0058D7BC File Offset: 0x0058B9BC
	public static SkillsDescriptorClass smethod_107(SkillsDescriptorClass source)
	{
		SkillsDescriptorClass skillsDescriptorClass = new SkillsDescriptorClass();
		SkillsDescriptorClass.GClass2225[] common = source.Common;
		int num = common.Length;
		skillsDescriptorClass.Common = new SkillsDescriptorClass.GClass2225[num];
		for (int i = 0; i < num; i++)
		{
			skillsDescriptorClass.Common[i] = GClass3694.smethod_109(common[i]);
		}
		SkillsDescriptorClass.GClass2226[] mastering = source.Mastering;
		int num2 = mastering.Length;
		skillsDescriptorClass.Mastering = new SkillsDescriptorClass.GClass2226[num2];
		for (int j = 0; j < num2; j++)
		{
			skillsDescriptorClass.Mastering[j] = GClass3694.smethod_108(mastering[j]);
		}
		return skillsDescriptorClass;
	}

	// Token: 0x0600DEDA RID: 57050 RVA: 0x0020BA05 File Offset: 0x00209C05
	public static SkillsDescriptorClass.GClass2226 Clone(this SkillsDescriptorClass.GClass2226 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_108(source);
	}

	// Token: 0x0600DEDB RID: 57051 RVA: 0x0020BA12 File Offset: 0x00209C12
	public static SkillsDescriptorClass.GClass2226 smethod_108(SkillsDescriptorClass.GClass2226 source)
	{
		return new SkillsDescriptorClass.GClass2226
		{
			Id = GClass3694.smethod_134(source.Id),
			Progress = GClass3694.smethod_132<float>(source.Progress)
		};
	}

	// Token: 0x0600DEDC RID: 57052 RVA: 0x0020BA3B File Offset: 0x00209C3B
	public static SkillsDescriptorClass.GClass2225 Clone(this SkillsDescriptorClass.GClass2225 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_109(source);
	}

	// Token: 0x0600DEDD RID: 57053 RVA: 0x0058D844 File Offset: 0x0058BA44
	public static SkillsDescriptorClass.GClass2225 smethod_109(SkillsDescriptorClass.GClass2225 source)
	{
		return new SkillsDescriptorClass.GClass2225
		{
			Id = source.Id,
			Progress = GClass3694.smethod_132<float>(source.Progress),
			PointsEarnedDuringSession = GClass3694.smethod_132<float>(source.PointsEarnedDuringSession),
			LastAccess = GClass3694.smethod_132<int>(source.LastAccess)
		};
	}

	// Token: 0x0600DEDE RID: 57054 RVA: 0x0020BA48 File Offset: 0x00209C48
	public static GClass1915 Clone(this GClass1915 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_110(source);
	}

	// Token: 0x0600DEDF RID: 57055 RVA: 0x0020BA55 File Offset: 0x00209C55
	public static GClass1915 smethod_110(GClass1915 source)
	{
		return new GClass1915
		{
			SlotNumber = GClass3694.smethod_132<byte>(source.SlotNumber),
			ContainedItem = GClass3694.smethod_50(source.ContainedItem)
		};
	}

	// Token: 0x0600DEE0 RID: 57056 RVA: 0x0020BA7E File Offset: 0x00209C7E
	public static GClass1952 Clone(this GClass1952 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_111(source);
	}

	// Token: 0x0600DEE1 RID: 57057 RVA: 0x0020BA8B File Offset: 0x00209C8B
	public static GClass1952 smethod_111(GClass1952 source)
	{
		return new GClass1952
		{
			Container = GClass3694.smethod_10(source.Container)
		};
	}

	// Token: 0x0600DEE2 RID: 57058 RVA: 0x0020BAA3 File Offset: 0x00209CA3
	public static SplitDescriptorClass Clone(this SplitDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_112(source);
	}

	// Token: 0x0600DEE3 RID: 57059 RVA: 0x0058D898 File Offset: 0x0058BA98
	public static SplitDescriptorClass smethod_112(SplitDescriptorClass source)
	{
		return new SplitDescriptorClass
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			CloneId = GClass3694.smethod_134(source.CloneId),
			From = GClass3694.ClonePolymorph<GClass1950>(source.From),
			To = GClass3694.ClonePolymorph<GClass1950>(source.To),
			Count = GClass3694.smethod_132<int>(source.Count)
		};
	}

	// Token: 0x0600DEE4 RID: 57060 RVA: 0x0020BAB0 File Offset: 0x00209CB0
	public static GClass1920 Clone(this GClass1920 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_113(source);
	}

	// Token: 0x0600DEE5 RID: 57061 RVA: 0x0058D924 File Offset: 0x0058BB24
	public static GClass1920 smethod_113(GClass1920 source)
	{
		GClass1920 gclass = new GClass1920();
		gclass.SlotNumber = GClass3694.smethod_132<byte>(source.SlotNumber);
		List<InventoryDescriptorClass> containedItems = source.ContainedItems;
		gclass.ContainedItems = new List<InventoryDescriptorClass>(containedItems.Count);
		foreach (InventoryDescriptorClass source2 in containedItems)
		{
			gclass.ContainedItems.Add(GClass3694.smethod_50(source2));
		}
		return gclass;
	}

	// Token: 0x0600DEE6 RID: 57062 RVA: 0x0020BABD File Offset: 0x00209CBD
	public static GClass1953 Clone(this GClass1953 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_114(source);
	}

	// Token: 0x0600DEE7 RID: 57063 RVA: 0x0020BACA File Offset: 0x00209CCA
	public static GClass1953 smethod_114(GClass1953 source)
	{
		return new GClass1953
		{
			Container = GClass3694.smethod_10(source.Container)
		};
	}

	// Token: 0x0600DEE8 RID: 57064 RVA: 0x0020BAE2 File Offset: 0x00209CE2
	public static GClass1983 Clone(this GClass1983 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_115(source);
	}

	// Token: 0x0600DEE9 RID: 57065 RVA: 0x0058D9B0 File Offset: 0x0058BBB0
	public static GClass1983 smethod_115(GClass1983 source)
	{
		GClass1983 gclass = new GClass1983();
		gclass.OperationId = GClass3694.smethod_132<ushort>(source.OperationId);
		gclass.OwnerId = GClass3694.smethod_135(source.OwnerId);
		gclass.ItemId = GClass3694.smethod_134(source.ItemId);
		gclass.To = GClass3694.ClonePolymorph<GClass1950>(source.To);
		gclass.Item1Id = GClass3694.smethod_134(source.Item1Id);
		gclass.To1 = GClass3694.ClonePolymorph<GClass1950>(source.To1);
		if (source.DestroyedItems != null)
		{
			List<GClass1955> destroyedItems = source.DestroyedItems;
			gclass.DestroyedItems = new List<GClass1955>(destroyedItems.Count);
			foreach (GClass1955 source2 in destroyedItems)
			{
				gclass.DestroyedItems.Add(GClass3694.smethod_20(source2));
			}
		}
		return gclass;
	}

	// Token: 0x0600DEEA RID: 57066 RVA: 0x0020BAEF File Offset: 0x00209CEF
	public static GClass1939 Clone(this GClass1939 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_116(source);
	}

	// Token: 0x0600DEEB RID: 57067 RVA: 0x0020BAFC File Offset: 0x00209CFC
	public static GClass1939 smethod_116(GClass1939 source)
	{
		return new GClass1939
		{
			Name = GClass3694.smethod_134(source.Name),
			Color = GClass3694.smethod_132<int>(source.Color)
		};
	}

	// Token: 0x0600DEEC RID: 57068 RVA: 0x0020BB25 File Offset: 0x00209D25
	public static TagDescriptorClass Clone(this TagDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_117(source);
	}

	// Token: 0x0600DEED RID: 57069 RVA: 0x0058DA98 File Offset: 0x0058BC98
	public static TagDescriptorClass smethod_117(TagDescriptorClass source)
	{
		return new TagDescriptorClass
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			TagName = GClass3694.smethod_134(source.TagName),
			TagColor = GClass3694.smethod_132<int>(source.TagColor)
		};
	}

	// Token: 0x0600DEEE RID: 57070 RVA: 0x0020BB32 File Offset: 0x00209D32
	public static GClass2227 Clone(this GClass2227 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_118(source);
	}

	// Token: 0x0600DEEF RID: 57071 RVA: 0x0058DB00 File Offset: 0x0058BD00
	public static GClass2227 smethod_118(GClass2227 source)
	{
		return new GClass2227
		{
			Id = GClass3694.smethod_135(source.Id),
			Value = GClass3694.smethod_132<int>(source.Value),
			SourceId = GClass3694.smethod_134(source.SourceId),
			Type = GClass3694.smethod_134(source.Type)
		};
	}

	// Token: 0x0600DEF0 RID: 57072 RVA: 0x0020BB3F File Offset: 0x00209D3F
	public static ThrowDescriptorClass Clone(this ThrowDescriptorClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_119(source);
	}

	// Token: 0x0600DEF1 RID: 57073 RVA: 0x0058DB58 File Offset: 0x0058BD58
	public static ThrowDescriptorClass smethod_119(ThrowDescriptorClass source)
	{
		ThrowDescriptorClass throwDescriptorClass = new ThrowDescriptorClass();
		throwDescriptorClass.OperationId = GClass3694.smethod_132<ushort>(source.OperationId);
		throwDescriptorClass.OwnerId = GClass3694.smethod_135(source.OwnerId);
		throwDescriptorClass.ItemId = GClass3694.smethod_134(source.ItemId);
		throwDescriptorClass.DownDirection = GClass3694.smethod_132<bool>(source.DownDirection);
		if (source.DestroyedItems != null)
		{
			List<GClass1955> destroyedItems = source.DestroyedItems;
			throwDescriptorClass.DestroyedItems = new List<GClass1955>(destroyedItems.Count);
			foreach (GClass1955 source2 in destroyedItems)
			{
				throwDescriptorClass.DestroyedItems.Add(GClass3694.smethod_20(source2));
			}
		}
		return throwDescriptorClass;
	}

	// Token: 0x0600DEF2 RID: 57074 RVA: 0x0020BB4C File Offset: 0x00209D4C
	public static GClass1934 Clone(this GClass1934 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_120(source);
	}

	// Token: 0x0600DEF3 RID: 57075 RVA: 0x0020BB59 File Offset: 0x00209D59
	public static GClass1934 smethod_120(GClass1934 source)
	{
		return new GClass1934
		{
			IsOn = GClass3694.smethod_132<bool>(source.IsOn)
		};
	}

	// Token: 0x0600DEF4 RID: 57076 RVA: 0x0020BB71 File Offset: 0x00209D71
	public static GClass1986 Clone(this GClass1986 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_121(source);
	}

	// Token: 0x0600DEF5 RID: 57077 RVA: 0x0058DC1C File Offset: 0x0058BE1C
	public static GClass1986 smethod_121(GClass1986 source)
	{
		return new GClass1986
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			Value = GClass3694.smethod_132<bool>(source.Value)
		};
	}

	// Token: 0x0600DEF6 RID: 57078 RVA: 0x0020BB7E File Offset: 0x00209D7E
	public static TraderInfoClass Clone(this TraderInfoClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_122(source);
	}

	// Token: 0x0600DEF7 RID: 57079 RVA: 0x0058DC74 File Offset: 0x0058BE74
	public static TraderInfoClass smethod_122(TraderInfoClass source)
	{
		return new TraderInfoClass
		{
			Unlocked = GClass3694.smethod_132<bool>(source.Unlocked),
			LoyaltyLevel = GClass3694.smethod_132<int>(source.LoyaltyLevel),
			SalesSum = GClass3694.smethod_132<long>(source.SalesSum),
			Standing = GClass3694.smethod_132<double>(source.Standing),
			NextResupply = GClass3694.smethod_132<int>(source.NextResupply),
			Disabled = GClass3694.smethod_132<bool>(source.Disabled)
		};
	}

	// Token: 0x0600DEF8 RID: 57080 RVA: 0x0020BB8B File Offset: 0x00209D8B
	public static TraderServicesClass Clone(this TraderServicesClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_123(source);
	}

	// Token: 0x0600DEF9 RID: 57081 RVA: 0x0058DCEC File Offset: 0x0058BEEC
	public static TraderServicesClass smethod_123(TraderServicesClass source)
	{
		TraderServicesClass traderServicesClass = new TraderServicesClass();
		traderServicesClass.TraderId = GClass3694.smethod_135(source.TraderId);
		traderServicesClass.ServiceType = source.ServiceType;
		traderServicesClass.CanAfford = GClass3694.smethod_132<bool>(source.CanAfford);
		traderServicesClass.WasPurchasedInThisRaid = GClass3694.smethod_132<bool>(source.WasPurchasedInThisRaid);
		Dictionary<MongoID, int> itemsToPay = source.ItemsToPay;
		traderServicesClass.ItemsToPay = new Dictionary<MongoID, int>(itemsToPay.Count);
		foreach (KeyValuePair<MongoID, int> keyValuePair in itemsToPay)
		{
			MongoID mongoID;
			int num;
			keyValuePair.Deconstruct(out mongoID, out num);
			MongoID source2 = mongoID;
			int source3 = num;
			traderServicesClass.ItemsToPay[GClass3694.smethod_135(source2)] = GClass3694.smethod_132<int>(source3);
		}
		MongoID[] uniqueItems = source.UniqueItems;
		int num2 = uniqueItems.Length;
		traderServicesClass.UniqueItems = new MongoID[num2];
		for (int i = 0; i < num2; i++)
		{
			traderServicesClass.UniqueItems[i] = GClass3694.smethod_135(uniqueItems[i]);
		}
		Dictionary<string, int> subServices = source.SubServices;
		traderServicesClass.SubServices = new Dictionary<string, int>(subServices.Count);
		foreach (KeyValuePair<string, int> keyValuePair2 in subServices)
		{
			int num;
			string text;
			keyValuePair2.Deconstruct(out text, out num);
			string source4 = text;
			int source5 = num;
			traderServicesClass.SubServices[GClass3694.smethod_134(source4)] = GClass3694.smethod_132<int>(source5);
		}
		return traderServicesClass;
	}

	// Token: 0x0600DEFA RID: 57082 RVA: 0x0020BB98 File Offset: 0x00209D98
	public static GClass1987 Clone(this GClass1987 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_124(source);
	}

	// Token: 0x0600DEFB RID: 57083 RVA: 0x0058DE84 File Offset: 0x0058C084
	public static GClass1987 smethod_124(GClass1987 source)
	{
		return new GClass1987
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			Item1Id = GClass3694.smethod_134(source.Item1Id),
			Count = GClass3694.smethod_132<int>(source.Count)
		};
	}

	// Token: 0x0600DEFC RID: 57084 RVA: 0x0020BBA5 File Offset: 0x00209DA5
	public static GClass1988 Clone(this GClass1988 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_125(source);
	}

	// Token: 0x0600DEFD RID: 57085 RVA: 0x0058DEEC File Offset: 0x0058C0EC
	public static GClass1988 smethod_125(GClass1988 source)
	{
		return new GClass1988
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			ItemId = GClass3694.smethod_134(source.ItemId),
			Index = source.Index
		};
	}

	// Token: 0x0600DEFE RID: 57086 RVA: 0x0020BBB2 File Offset: 0x00209DB2
	public static GClass1973 Clone(this GClass1973 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_126(source);
	}

	// Token: 0x0600DEFF RID: 57087 RVA: 0x0020BBBF File Offset: 0x00209DBF
	public static GClass1973 smethod_126(GClass1973 source)
	{
		return new GClass1973
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			InternalOperationDescriptor = GClass3694.ClonePolymorph<BaseDescriptorClass>(source.InternalOperationDescriptor)
		};
	}

	// Token: 0x0600DF00 RID: 57088 RVA: 0x0020BBF9 File Offset: 0x00209DF9
	public static GClass2201 Clone(this GClass2201 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_127(source);
	}

	// Token: 0x0600DF01 RID: 57089 RVA: 0x0058DF40 File Offset: 0x0058C140
	public static GClass2201 smethod_127(GClass2201 source)
	{
		return new GClass2201
		{
			AccountId = GClass3694.smethod_134(source.AccountId),
			ProfileId = GClass3694.smethod_134(source.ProfileId),
			Name = GClass3694.smethod_134(source.Name),
			Side = source.Side,
			Time = GClass3694.smethod_132<TimeSpan>(source.Time),
			Level = GClass3694.smethod_132<int>(source.Level),
			PrestigeLevel = GClass3694.smethod_132<int>(source.PrestigeLevel),
			BodyPart = source.BodyPart,
			Weapon = GClass3694.smethod_134(source.Weapon),
			Distance = GClass3694.smethod_132<float>(source.Distance),
			Role = source.Role,
			Location = GClass3694.smethod_134(source.Location)
		};
	}

	// Token: 0x0600DF02 RID: 57090 RVA: 0x0020BC06 File Offset: 0x00209E06
	public static GClass1989 Clone(this GClass1989 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_128(source);
	}

	// Token: 0x0600DF03 RID: 57091 RVA: 0x0020BC13 File Offset: 0x00209E13
	public static GClass1989 smethod_128(GClass1989 source)
	{
		return new GClass1989
		{
			OperationId = GClass3694.smethod_132<ushort>(source.OperationId),
			OwnerId = GClass3694.smethod_135(source.OwnerId),
			WeaponId = GClass3694.smethod_134(source.WeaponId)
		};
	}

	// Token: 0x0600DF04 RID: 57092 RVA: 0x0020BC4D File Offset: 0x00209E4D
	public static InsuredItemClass Clone(this InsuredItemClass source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_129(source);
	}

	// Token: 0x0600DF05 RID: 57093 RVA: 0x0020BC5A File Offset: 0x00209E5A
	public static InsuredItemClass smethod_129(InsuredItemClass source)
	{
		return new InsuredItemClass
		{
			TraderId = GClass3694.smethod_134(source.TraderId),
			ItemId = GClass3694.smethod_134(source.ItemId)
		};
	}

	// Token: 0x0600DF06 RID: 57094 RVA: 0x0020BC83 File Offset: 0x00209E83
	public static GClass1410 Clone(this GClass1410 source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_130(source);
	}

	// Token: 0x0600DF07 RID: 57095 RVA: 0x0058E010 File Offset: 0x0058C210
	public static GClass1410 smethod_130(GClass1410 source)
	{
		return new GClass1410
		{
			Nickname = GClass3694.smethod_134(source.Nickname),
			Side = source.Side,
			Level = GClass3694.smethod_132<int>(source.Level),
			PrestigeLevel = GClass3694.smethod_132<int>(source.PrestigeLevel),
			MemberCategory = source.MemberCategory,
			SelectedMemberCategory = source.SelectedMemberCategory,
			SavageLockTime = GClass3694.smethod_132<double>(source.SavageLockTime),
			SavageNickname = GClass3694.smethod_134(source.SavageNickname),
			GameVersion = GClass3694.smethod_134(source.GameVersion),
			HasCoopExtension = GClass3694.smethod_132<bool>(source.HasCoopExtension),
			Health = GClass3694.smethod_77(source.Health)
		};
	}

	// Token: 0x0600DF08 RID: 57096 RVA: 0x0020BC90 File Offset: 0x00209E90
	public static WeightedLootPointSpawnPosition Clone(this WeightedLootPointSpawnPosition source)
	{
		if (source == null)
		{
			return null;
		}
		return GClass3694.smethod_131(source);
	}

	// Token: 0x0600DF09 RID: 57097 RVA: 0x0058E0D0 File Offset: 0x0058C2D0
	public static WeightedLootPointSpawnPosition smethod_131(WeightedLootPointSpawnPosition source)
	{
		return new WeightedLootPointSpawnPosition
		{
			Name = GClass3694.smethod_134(source.Name),
			Weight = GClass3694.smethod_132<float>(source.Weight),
			Position = GClass3694.smethod_3(source.Position),
			Rotation = GClass3694.smethod_3(source.Rotation)
		};
	}

	// Token: 0x0600DF0A RID: 57098 RVA: 0x0020BC9D File Offset: 0x00209E9D
	public static T smethod_132<T>(T source) where T : struct
	{
		return source;
	}

	// Token: 0x0600DF0B RID: 57099 RVA: 0x0020BCA0 File Offset: 0x00209EA0
	public static T? smethod_133<T>(T? source) where T : struct
	{
		return source;
	}

	// Token: 0x0600DF0C RID: 57100 RVA: 0x0020BCA3 File Offset: 0x00209EA3
	public static string smethod_134(string source)
	{
		return source;
	}

	// Token: 0x0600DF0D RID: 57101 RVA: 0x0020BCA6 File Offset: 0x00209EA6
	public static MongoID smethod_135(MongoID source)
	{
		return source;
	}

	// Token: 0x0600DF0E RID: 57102 RVA: 0x0020BCA9 File Offset: 0x00209EA9
	public static MongoID? smethod_136(MongoID? source)
	{
		return source;
	}
}
