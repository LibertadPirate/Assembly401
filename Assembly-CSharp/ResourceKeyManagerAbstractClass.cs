using System;
using System.Collections.Generic;
using EFT;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x02000F89 RID: 3977
public abstract class ResourceKeyManagerAbstractClass
{
	// Token: 0x17001240 RID: 4672
	// (get) Token: 0x06007C6A RID: 31850 RVA: 0x001CB193 File Offset: 0x001C9393
	public static ResourceKey PLAYER_BUNDLE_NAME
	{
		get
		{
			return ResourceKeyManagerAbstractClass.ResourceKey_0;
		}
	}

	// Token: 0x17001241 RID: 4673
	// (get) Token: 0x06007C6B RID: 31851 RVA: 0x001CB19A File Offset: 0x001C939A
	public static ResourceKey ZOMBIE_BUNDLE_NAME
	{
		get
		{
			return ResourceKeyManagerAbstractClass.ResourceKey_4;
		}
	}

	// Token: 0x17001242 RID: 4674
	// (get) Token: 0x06007C6C RID: 31852 RVA: 0x001CB1A1 File Offset: 0x001C93A1
	public static ResourceKey PLAYER_DEFAULT_ANIMATOR_CONTROLLER
	{
		get
		{
			return ResourceKeyManagerAbstractClass.ResourceKey_5;
		}
	}

	// Token: 0x17001243 RID: 4675
	// (get) Token: 0x06007C6D RID: 31853 RVA: 0x001CB1A8 File Offset: 0x001C93A8
	public static ResourceKey BOSS_KABAN_ANIMATOR_CONTROLLER
	{
		get
		{
			return ResourceKeyManagerAbstractClass.ResourceKey_6;
		}
	}

	// Token: 0x17001244 RID: 4676
	// (get) Token: 0x06007C6E RID: 31854 RVA: 0x001CB1AF File Offset: 0x001C93AF
	public static ResourceKey ZOMBIE_ANIMATOR_CONTROLLER
	{
		get
		{
			return ResourceKeyManagerAbstractClass.ResourceKey_7;
		}
	}

	// Token: 0x17001245 RID: 4677
	// (get) Token: 0x06007C6F RID: 31855 RVA: 0x001CB1B6 File Offset: 0x001C93B6
	public static ICollection<string> AvailableVoices
	{
		get
		{
			return ResourceKeyManagerAbstractClass.Dictionary_0.Keys;
		}
	}

	// Token: 0x06007C70 RID: 31856 RVA: 0x0046AF14 File Offset: 0x00469114
	public static string TakePhrasePath(string name)
	{
		string result;
		if (ResourceKeyManagerAbstractClass.Dictionary_0.TryGetValue(name, out result))
		{
			return result;
		}
		Debug.LogError("No bundle found for voice " + name);
		return string.Empty;
	}

	// Token: 0x0400692A RID: 26922
	public const string DEFAULT_BALLISTIC_COLLIDER = "assets/content/commonprefabs/defaultballisticcollider.bundle";

	// Token: 0x0400692B RID: 26923
	public const string EFFECTS_BUNDLE_NAME = "assets/systems/effects/particlesystems/effects.bundle";

	// Token: 0x0400692C RID: 26924
	public const string PLAYER_SPRING_BUNDLE_NAME = "assets/commonassets/player/playerspring.bundle";

	// Token: 0x0400692D RID: 26925
	public const string PLAYER_SIMPLE_BUNDLE_NAME = "assets/content/commonprefabs/playersimple.bundle";

	// Token: 0x0400692E RID: 26926
	public const string ZOMBIE_SIMPLE_BUNDLE_NAME = "assets/content/commonprefabs/playerzombie_simple.bundle";

	// Token: 0x0400692F RID: 26927
	[NonSerialized]
	public static ResourceKey ResourceKey_0 = new ResourceKey
	{
		path = "assets/content/commonprefabs/playersuperior.bundle"
	};

	// Token: 0x04006930 RID: 26928
	[NonSerialized]
	public static ResourceKey ResourceKey_1 = new ResourceKey
	{
		path = "assets/content/location_objects/lootable/prefab/scontainer_crate.bundle"
	};

	// Token: 0x04006931 RID: 26929
	[NonSerialized]
	public static ResourceKey ResourceKey_2 = new ResourceKey
	{
		path = "assets/content/location_objects/lootable/prefab/il76md-90.prefab"
	};

	// Token: 0x04006932 RID: 26930
	[NonSerialized]
	public static ResourceKey ResourceKey_3 = new ResourceKey
	{
		path = "assets/content/location_objects/lootable/prefab/tripwire.bundle"
	};

	// Token: 0x04006933 RID: 26931
	[NonSerialized]
	public static ResourceKey ResourceKey_4 = new ResourceKey
	{
		path = "assets/content/commonprefabs/playerzombie_superior.bundle"
	};

	// Token: 0x04006934 RID: 26932
	public static Dictionary<SynchronizableObjectType, ResourceKey> SynchronizableObjectPath = new Dictionary<SynchronizableObjectType, ResourceKey>
	{
		{
			SynchronizableObjectType.AirDrop,
			ResourceKeyManagerAbstractClass.ResourceKey_1
		},
		{
			SynchronizableObjectType.AirPlane,
			ResourceKeyManagerAbstractClass.ResourceKey_2
		},
		{
			SynchronizableObjectType.Tripwire,
			ResourceKeyManagerAbstractClass.ResourceKey_3
		}
	};

	// Token: 0x04006935 RID: 26933
	public static readonly ResourceKey PLAYER_SPIRIT_RESOURCE_KEY = new ResourceKey
	{
		path = "assets/commonassets/prefabs/playerspirit.bundle",
		rcid = "PlayerSpirit"
	};

	// Token: 0x04006936 RID: 26934
	public static readonly ResourceKey ZOMBIE_SPIRIT_RESOURCE_KEY = new ResourceKey
	{
		path = "assets/content/commonprefabs/playerzombie_spirit.bundle",
		rcid = "PlayerZombie_Spirit"
	};

	// Token: 0x04006937 RID: 26935
	public const string ControllersBundle = "assets/content/characters/controllers/player_anim_controller.bundle";

	// Token: 0x04006938 RID: 26936
	public const string FastControllersBundle = "assets/content/characters/controllers/player_anim_controller.animatorcontrollerdata.bundle";

	// Token: 0x04006939 RID: 26937
	public const string PlayerRootMotionBundle = "assets/content/characters/rootmotiontable/playerrootmotiontable.asset.bundle";

	// Token: 0x0400693A RID: 26938
	public const string CharacterAnimationsBundle = "assets/content/characters/animations/character_animations.bundle";

	// Token: 0x0400693B RID: 26939
	public const string SimpleCharacterAnimationsBundle = "assets/content/characters/animations/simple_character_animations.bundle";

	// Token: 0x0400693C RID: 26940
	public const string SpiritCharacterAnimationsBundle = "assets/content/characters/animations/spirit_character_animations.bundle";

	// Token: 0x0400693D RID: 26941
	public const string WeaponAnimationsBundle = "/client_assets.bundle";

	// Token: 0x0400693E RID: 26942
	public const string SimpleWeaponAnimationsBundle = "assets/content/weapons/animations/simple_animations.bundle";

	// Token: 0x0400693F RID: 26943
	public const string SpiritWeaponAnimationsBundle = "assets/content/weapons/animations/spirit_animations.bundle";

	// Token: 0x04006940 RID: 26944
	public const string ZombieSimpleControllersBundle = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean_simple.generated.bundle";

	// Token: 0x04006941 RID: 26945
	public const string ZombieSpiritControllersBundle = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean_spirit.generated.bundle";

	// Token: 0x04006942 RID: 26946
	public const string ZombieControllersBundle = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean.bundle";

	// Token: 0x04006943 RID: 26947
	public const string ZombieRootMotionBundle = "assets/content/characters/rootmotiontable/zombierootmotiontable.bundle";

	// Token: 0x04006944 RID: 26948
	public const string ZombieFastControllersBundle = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean.animatorcontrollerdata.bundle";

	// Token: 0x04006945 RID: 26949
	public const string BossKabanControllersBundle = "assets/content/characters/controllers/kaban_anim_controller/kaban_anim_controller.bundle";

	// Token: 0x04006946 RID: 26950
	public const string KabanRootMotionBundle = "assets/content/characters/rootmotiontable/kabanrootmotiontable.asset.bundle";

	// Token: 0x04006947 RID: 26951
	[NonSerialized]
	public static ResourceKey ResourceKey_5 = new ResourceKey
	{
		path = "assets/content/characters/controllers/player_anim_controller.bundle",
		rcid = "Player_anim_controller"
	};

	// Token: 0x04006948 RID: 26952
	[NonSerialized]
	public static ResourceKey ResourceKey_6 = new ResourceKey
	{
		path = "assets/content/characters/controllers/kaban_anim_controller/kaban_anim_controller.bundle",
		rcid = "Kaban_anim_controller"
	};

	// Token: 0x04006949 RID: 26953
	[NonSerialized]
	public static ResourceKey ResourceKey_7 = new ResourceKey
	{
		path = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean.bundle",
		rcid = "Zombie_anim_controller_clean"
	};

	// Token: 0x0400694A RID: 26954
	public static readonly ResourceKey PLAYER_FAST_ANIMATOR_CONTROLLER = new ResourceKey
	{
		path = "assets/content/characters/controllers/player_anim_controller.animatorcontrollerdata.bundle",
		rcid = "Player_anim_controller.animatorcontrollerdata"
	};

	// Token: 0x0400694B RID: 26955
	public static readonly ResourceKey ZOMBIE_FAST_ANIMATOR_CONTROLLER = new ResourceKey
	{
		path = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean.animatorcontrollerdata.bundle",
		rcid = "Zombie_anim_controller_clean.animatorcontrollerdata"
	};

	// Token: 0x0400694C RID: 26956
	public static readonly ResourceKey PLAYER_DEFAULT_ANIMATOR_CONTROLLER_SPIRIT = new ResourceKey
	{
		path = "assets/content/characters/controllers/player_anim_controller.bundle",
		rcid = "Player_anim_controller_spirit.generated"
	};

	// Token: 0x0400694D RID: 26957
	public static readonly ResourceKey ZOMBIE_ANIMATOR_CONTROLLER_SPIRIT = new ResourceKey
	{
		path = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean_spirit.generated.bundle"
	};

	// Token: 0x0400694E RID: 26958
	public static readonly ResourceKey PLAYER_ANIMATION_CLIPS_KEEPER = new ResourceKey
	{
		path = "assets/content/characters/controllers/player_anim_controller.bundle",
		rcid = "Player_anim_clips_keeper"
	};

	// Token: 0x0400694F RID: 26959
	public static readonly ResourceKey ZOMBIE_ANIMATION_CLIPS_KEEPER = new ResourceKey
	{
		path = "assets/content/characters/controllers/zombies/zombie_anim_controller_clean.bundle",
		rcid = "Zombie_anim_clips_keeper"
	};

	// Token: 0x04006950 RID: 26960
	public static readonly ResourceKey PLAYER_ROOTMOTION_TABLE = new ResourceKey
	{
		path = "assets/content/characters/rootmotiontable/playerrootmotiontable.asset.bundle",
		rcid = "PlayerRootMotionTable"
	};

	// Token: 0x04006951 RID: 26961
	public static readonly ResourceKey ZOMBIE_ROOTMOTION_TABLE = new ResourceKey
	{
		path = "assets/content/characters/rootmotiontable/zombierootmotiontable.bundle",
		rcid = "ZombieRootMotionTable"
	};

	// Token: 0x04006952 RID: 26962
	public static readonly ResourceKey KABAN_ROOTMOTION_TABLE = new ResourceKey
	{
		path = "assets/content/characters/rootmotiontable/kabanrootmotiontable.asset.bundle",
		rcid = "KabanRootMotionTable"
	};

	// Token: 0x04006953 RID: 26963
	public static readonly ResourceKey BOSS_KABAN_ANIMATOR_CONTROLLER_SPIRIT = new ResourceKey
	{
		path = "assets/content/characters/controllers/kaban_anim_controller/kaban_anim_controller.bundle",
		rcid = "Kaban_anim_controller_spirit.generated"
	};

	// Token: 0x04006954 RID: 26964
	public static readonly ResourceKey BOSS_KABAN_ROOTMOTION_TABLE = new ResourceKey
	{
		path = "assets/content/characters/controllers/kaban_anim_controller/kaban_anim_controller.bundle",
		rcid = "BossKabanRootMotionTable"
	};

	// Token: 0x04006955 RID: 26965
	public const string CAMERA_CONTAINER_BUNDLE_NAME = "assets/commonassets/player/cameracontainer.bundle";

	// Token: 0x04006956 RID: 26966
	public const string USEC_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/usec_head.bundle";

	// Token: 0x04006957 RID: 26967
	public const string USEC_HEAD_1_BUNDLE_NAME = "assets/content/characters/character/prefabs/usec_head_1.bundle";

	// Token: 0x04006958 RID: 26968
	public const string USEC_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/usec_body.bundle";

	// Token: 0x04006959 RID: 26969
	public const string USEC_BODY_FEET_NAME = "assets/content/characters/character/prefabs/usec_feet.bundle";

	// Token: 0x0400695A RID: 26970
	public const string USEC_HANDS_BUNDLE_NAME = "assets/content/hands/usec/usec_hands_skin.bundle";

	// Token: 0x0400695B RID: 26971
	public const string BEAR_HEAD_0_BUNDLE_NAME = "assets/content/characters/character/prefabs/bear_head.bundle";

	// Token: 0x0400695C RID: 26972
	public const string BEAR_HEAD_1_BUNDLE_NAME = "assets/content/characters/character/prefabs/bear_head_1.bundle";

	// Token: 0x0400695D RID: 26973
	public const string BEAR_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/bear_body.bundle";

	// Token: 0x0400695E RID: 26974
	public const string BEAR_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/bear_feet.bundle";

	// Token: 0x0400695F RID: 26975
	public const string BEAR_HANDS_BUNDLE_NAME = "assets/content/hands/bear/bear_hands_skin.bundle";

	// Token: 0x04006960 RID: 26976
	public const string WILD_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_head.bundle";

	// Token: 0x04006961 RID: 26977
	public const string WILD_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_body.bundle";

	// Token: 0x04006962 RID: 26978
	public const string WILD_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_feet.bundle";

	// Token: 0x04006963 RID: 26979
	public const string WILD1_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_head_1.bundle";

	// Token: 0x04006964 RID: 26980
	public const string WILD1_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_body_1.bundle";

	// Token: 0x04006965 RID: 26981
	public const string WILD1_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_feet_1.bundle";

	// Token: 0x04006966 RID: 26982
	public const string WILD2_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_head_2.bundle";

	// Token: 0x04006967 RID: 26983
	public const string WILD2_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_body_2.bundle";

	// Token: 0x04006968 RID: 26984
	public const string WILD2_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_feet_2.bundle";

	// Token: 0x04006969 RID: 26985
	public const string WILD_DEALMAKER_HEAD = "assets/content/characters/character/prefabs/wild_dealmaker_head.bundle";

	// Token: 0x0400696A RID: 26986
	public const string WILD_DEALMAKER_BODY = "assets/content/characters/character/prefabs/wild_dealmaker_body.bundle";

	// Token: 0x0400696B RID: 26987
	public const string WILD_DEALMAKER_FEET = "assets/content/characters/character/prefabs/wild_dealmaker_feet.bundle";

	// Token: 0x0400696C RID: 26988
	public const string BEAR_TSHIRT_BLACK_HANDS = "assets/content/hands/hands_tshirt_bear_black/hands_tshirt_bear_black.skin.bundle";

	// Token: 0x0400696D RID: 26989
	public const string BEAR_BLACK_LYNX_HANDS = "assets/content/hands/hand_bear_blacklynx/hand_bear_blacklynx.skin.bundle";

	// Token: 0x0400696E RID: 26990
	public const string BEAR_GHOSTMARKSMAN_HANDS = "assets/content/hands/hands_bear_ghostmarksman/hands_bear_ghostmarksman.skin.bundle";

	// Token: 0x0400696F RID: 26991
	public const string BEAR_POLEVOI_HANDS = "assets/content/hands/hands_bear_polevoi/hands_bear_polevoi.skin.bundle";

	// Token: 0x04006970 RID: 26992
	public const string BEAR_FSB_FAST_RESPONSE_HANDS = "assets/content/hands/hands_bear_fsbfastresponse/hands_bear_fsbfastresponse.skin.bundle";

	// Token: 0x04006971 RID: 26993
	public const string USEC_AGRESSOR_PARKA_HANDS = "assets/content/hands/hands_usec_aggressor_parka/hands_usec_aggressor_parka.skin.bundle";

	// Token: 0x04006972 RID: 26994
	public const string USEC_COMBATSHIRT_HANDS = "assets/content/hands/hands_usec_combatshirt/hands_usec_combatshirt.skin.bundle";

	// Token: 0x04006973 RID: 26995
	public const string USEC_ORC_PCU_HANDS = "assets/content/hands/hands_usec_orc_pcu/hands_usec_orc_pcu.skin.bundle";

	// Token: 0x04006974 RID: 26996
	public const string USEC_SOFTSHELL_HANDS = "assets/content/hands/hands_usec_softshell/hands_usec_softshell.skin.bundle";

	// Token: 0x04006975 RID: 26997
	public const string USEC_COMMANDO_HANDS = "assets/content/hands/hands_usec_commando/hands_usec_commando.skin.bundle";

	// Token: 0x04006976 RID: 26998
	public const string BOSS_KILLA_FEET = "assets/content/characters/character/prefabs/pant_boss_killa.bundle";

	// Token: 0x04006977 RID: 26999
	public const string BOSS_KILLA_BODY = "assets/content/characters/character/prefabs/top_boss_killa.bundle";

	// Token: 0x04006978 RID: 27000
	public const string BOSS_KILLA_HEAD = "assets/content/characters/character/prefabs/head_boss_killa.bundle";

	// Token: 0x04006979 RID: 27001
	public const string SCAV_ELITE_FEET = "assets/content/characters/character/prefabs/pants_wild_scavelite.bundle";

	// Token: 0x0400697A RID: 27002
	public const string SCAV_ELITE_BODY = "assets/content/characters/character/prefabs/top_wild_scavelite.bundle";

	// Token: 0x0400697B RID: 27003
	public const string WILD3_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_body_3.bundle";

	// Token: 0x0400697C RID: 27004
	public const string WILD3_HEAD_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_head_3.bundle";

	// Token: 0x0400697D RID: 27005
	public const string WILD_SECURITY1_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_security_body_1.bundle";

	// Token: 0x0400697E RID: 27006
	public const string WILD_SECURITY_FEET_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_security_feet_1.bundle";

	// Token: 0x0400697F RID: 27007
	public const string WILD_SECURITY2_BODY_BUNDLE_NAME = "assets/content/characters/character/prefabs/wild_security_body_2.bundle";

	// Token: 0x04006980 RID: 27008
	public const string WILD_BODY_FIRSTHANDS_BUNDLE_NAME = "assets/content/hands/wild/wild_body_firsthands.bundle";

	// Token: 0x04006981 RID: 27009
	public const string WILD_BODY_FIRSTHANDS_1_BUNDLE_NAME = "assets/content/hands/wild/wild_body_1_firsthands.bundle";

	// Token: 0x04006982 RID: 27010
	public const string WILD_BODY_FIRSTHANDS_2_BUNDLE_NAME = "assets/content/hands/wild/wild_body_2_firsthands.bundle";

	// Token: 0x04006983 RID: 27011
	public const string WILD_BODY_FIRSTHANDS_3_BUNDLE_NAME = "assets/content/hands/wild/wild_body_3_firsthands.bundle";

	// Token: 0x04006984 RID: 27012
	public const string WEAPON_EMPTY_HANDS_BUNDLE_NAME = "assets/content/weapons/empty hands/weapon_empty_hands_container.bundle";

	// Token: 0x04006985 RID: 27013
	public const string AUDIO_SHOT_BUNDLE_NAME = "assets/content/audio/audioshot.bundle";

	// Token: 0x04006986 RID: 27014
	public const string PLAYER_MOVEMENT_SOUNDS_BUNDLE = "assets/content/audio/prefabs/movement/sounds.bundle";

	// Token: 0x04006987 RID: 27015
	public const string FIRST_PERSON_PLAYER_HEARING_SETTINGS = "assets/content/audio/prefabs/character/firstpersonplayerhearingsettings.bundle";

	// Token: 0x04006988 RID: 27016
	public const string PLAYER_WEAPON_SOUNDS_BUNDLE = "assets/content/audio/prefabs/shells/weaponsounds.bundle";

	// Token: 0x04006989 RID: 27017
	public const string ITEM_DROP_SOUNDS_BUNDLE = "assets/content/audio/prefabs/items/itemdropsounds.bundle";

	// Token: 0x0400698A RID: 27018
	public const string AIRDROP_LANDING_SOUNDS_BUNDLE = "assets/content/audio/prefabs/airdrop/airdropsounds.bundle";

	// Token: 0x0400698B RID: 27019
	public const string item_equipment_backpack = "assets/content/items/equipment/backpack/item_equipment_backpack.bundle";

	// Token: 0x0400698C RID: 27020
	public const string item_equipment_usec_vest = "assets/content/items/equipment/usec_vest/item_equipment_usec_vest.bundle";

	// Token: 0x0400698D RID: 27021
	public const string weapon_colt_m4a1_556x45_container = "assets/content/weapons/m4a1/weapon_colt_m4a1_556x45_container.bundle";

	// Token: 0x0400698E RID: 27022
	public const string PATRON_RSP_GREEN = "assets/content/items/ammo/patrons/patron_rsp_green.bundle";

	// Token: 0x0400698F RID: 27023
	public const string PATRON_RSP_RED = "assets/content/items/ammo/patrons/patron_rsp_red.bundle";

	// Token: 0x04006990 RID: 27024
	public const string PATRON_RSP_YELLOW = "assets/content/items/ammo/patrons/patron_rsp_yellow.bundle";

	// Token: 0x04006991 RID: 27025
	public const string PATRON_RSP_WHITE = "assets/content/items/ammo/patrons/patron_rsp_white.bundle";

	// Token: 0x04006992 RID: 27026
	public const string PATRON_RSP_BLUE = "assets/content/items/ammo/patrons/patron_26x75_blue.bundle";

	// Token: 0x04006993 RID: 27027
	public const string PATRON_RSP_NY = "assets/content/items/ammo/patrons/patron_rsp_newyear.bundle";

	// Token: 0x04006994 RID: 27028
	public const string PHRASES = "assets/content/audio/phrases/allphrases.bundle";

	// Token: 0x04006995 RID: 27029
	public const string ITEM_SOUNDS = "assets/content/audio/itemsounds/itemsounds.bundle";

	// Token: 0x04006996 RID: 27030
	public const string BEAR_1 = "assets/content/audio/phrases/bear_1_voice.bundle";

	// Token: 0x04006997 RID: 27031
	public const string BEAR_1_ENG = "assets/content/audio/phrases/bear_1_eng_voice.bundle";

	// Token: 0x04006998 RID: 27032
	public const string BEAR_2 = "assets/content/audio/phrases/bear_2_voice.bundle";

	// Token: 0x04006999 RID: 27033
	public const string BEAR_2_ENG = "assets/content/audio/phrases/bear_2_eng_voice.bundle";

	// Token: 0x0400699A RID: 27034
	public const string BEAR_3 = "assets/content/audio/phrases/bear_3_voice.bundle";

	// Token: 0x0400699B RID: 27035
	public const string BEAR_4 = "assets/content/audio/phrases/bear_vitaly_voice.bundle";

	// Token: 0x0400699C RID: 27036
	public const string USEC_1 = "assets/content/audio/phrases/usec_1_voice.bundle";

	// Token: 0x0400699D RID: 27037
	public const string USEC_2 = "assets/content/audio/phrases/usec_2_voice.bundle";

	// Token: 0x0400699E RID: 27038
	public const string USEC_3 = "assets/content/audio/phrases/usec_3_voice.bundle";

	// Token: 0x0400699F RID: 27039
	public const string USEC_4 = "assets/content/audio/phrases/usec_4_voice.bundle";

	// Token: 0x040069A0 RID: 27040
	public const string USEC_5 = "assets/content/audio/phrases/usec_5_voice.bundle";

	// Token: 0x040069A1 RID: 27041
	public const string USEC_6 = "assets/content/audio/phrases/usec_6_voice.bundle";

	// Token: 0x040069A2 RID: 27042
	public const string USEC_7 = "assets/content/audio/phrases/usec_rob_voice.bundle";

	// Token: 0x040069A3 RID: 27043
	public const string SCAV_1 = "assets/content/audio/phrases/scav_1_voice.bundle";

	// Token: 0x040069A4 RID: 27044
	public const string SCAV_2 = "assets/content/audio/phrases/scav_2_voice.bundle";

	// Token: 0x040069A5 RID: 27045
	public const string SCAV_3 = "assets/content/audio/phrases/scav_3_voice.bundle";

	// Token: 0x040069A6 RID: 27046
	public const string SCAV_4 = "assets/content/audio/phrases/scav_4_voice.bundle";

	// Token: 0x040069A7 RID: 27047
	public const string SCAV_5 = "assets/content/audio/phrases/scav_5_voice.bundle";

	// Token: 0x040069A8 RID: 27048
	public const string SCAV_6 = "assets/content/audio/phrases/scav_6_voice.bundle";

	// Token: 0x040069A9 RID: 27049
	public const string BOSSSANITAR = "assets/content/audio/phrases/bosssanitar_voice.bundle";

	// Token: 0x040069AA RID: 27050
	public const string BOSSBULLY = "assets/content/audio/phrases/bossbully_voice.bundle";

	// Token: 0x040069AB RID: 27051
	public const string BOSSGLUHAR = "assets/content/audio/phrases/bossgluhar_voice.bundle";

	// Token: 0x040069AC RID: 27052
	public const string BOSSPRIEST = "assets/content/audio/phrases/sectantpriest.bundle";

	// Token: 0x040069AD RID: 27053
	public const string BOSSWARRIOR = "assets/content/audio/phrases/sectantwarrior_voice.bundle";

	// Token: 0x040069AE RID: 27054
	public const string BOSS_BIG_PIPE = "assets/content/audio/phrases/bossbigpipe_voice.bundle";

	// Token: 0x040069AF RID: 27055
	public const string BOSS_BIRD_EYE = "assets/content/audio/phrases/bossbirdeye_voice.bundle";

	// Token: 0x040069B0 RID: 27056
	public const string BOSS_KNIGHT = "assets/content/audio/phrases/bossknight_voice.bundle";

	// Token: 0x040069B1 RID: 27057
	public const string BOSS_KILLA = "assets/content/audio/phrases/bosskilla_voice.bundle";

	// Token: 0x040069B2 RID: 27058
	public const string BOSS_TAGILLA = "assets/content/audio/phrases/bosstagilla_voice.bundle";

	// Token: 0x040069B3 RID: 27059
	public const string ARENA_GUARD_1 = "assets/content/audio/phrases/arena_guard_1_voice.bundle";

	// Token: 0x040069B4 RID: 27060
	public const string ARENA_GUARD_2 = "assets/content/audio/phrases/arena_guard_2_voice.bundle";

	// Token: 0x040069B5 RID: 27061
	public const string BOSS_KABAN = "assets/content/audio/phrases/boss_kaban_voice.bundle";

	// Token: 0x040069B6 RID: 27062
	public const string BOSS_KOLLONTAY = "assets/content/audio/phrases/boss_kollontay_voice.bundle";

	// Token: 0x040069B7 RID: 27063
	public const string BOSS_STURMAN = "assets/content/audio/phrases/boss_sturman_voice.bundle";

	// Token: 0x040069B8 RID: 27064
	public const string BOSS_PARTIZAN = "assets/content/audio/phrases/boss_partizan_voice.bundle";

	// Token: 0x040069B9 RID: 27065
	public const string ZOMBIE_GENERIC = "assets/content/audio/phrases/zombie_generic.bundle";

	// Token: 0x040069BA RID: 27066
	public const string ZOMBIE_FAST = "assets/content/audio/phrases/zombie_fast.bundle";

	// Token: 0x040069BB RID: 27067
	public const string ZOMBIE_MEDIUM = "assets/content/audio/phrases/zombie_medium.bundle";

	// Token: 0x040069BC RID: 27068
	public const string BOSS_ZOMBIE_TAGILLA = "assets/content/audio/phrases/bosszombietagilla_voice.bundle";

	// Token: 0x040069BD RID: 27069
	public const string BOSS_AGRO_TAGILLA = "assets/content/audio/phrases/bossagrotagilla_voice.bundle";

	// Token: 0x040069BE RID: 27070
	public const string PRECIPITATION_SOUND_STORAGE_SO_BUNDLE = "assets/content/audio/data/soundcontainers/precipitationsoundstorageso.bundle";

	// Token: 0x040069BF RID: 27071
	public const string TRIPWIRE_SOUND_STORAGE_SO_BUNDLE = "assets/content/audio/data/soundcontainers/tripwiresoundstorage.bundle";

	// Token: 0x040069C0 RID: 27072
	public const string ARTILLERY_SHELLING_SOUNDS_SO_BUNDLE = "assets/content/audio/data/soundcontainers/artilleryshellingsounds.bundle";

	// Token: 0x040069C1 RID: 27073
	[NonSerialized]
	public static Dictionary<string, string> Dictionary_0 = new Dictionary<string, string>
	{
		{
			"Bear_1",
			"assets/content/audio/phrases/bear_1_voice.bundle"
		},
		{
			"Bear_2",
			"assets/content/audio/phrases/bear_2_voice.bundle"
		},
		{
			"Bear_3",
			"assets/content/audio/phrases/bear_3_voice.bundle"
		},
		{
			"Bear_4",
			"assets/content/audio/phrases/bear_vitaly_voice.bundle"
		},
		{
			"Bear_1_Eng",
			"assets/content/audio/phrases/bear_1_eng_voice.bundle"
		},
		{
			"Bear_2_Eng",
			"assets/content/audio/phrases/bear_2_eng_voice.bundle"
		},
		{
			"Usec_1",
			"assets/content/audio/phrases/usec_1_voice.bundle"
		},
		{
			"Usec_2",
			"assets/content/audio/phrases/usec_2_voice.bundle"
		},
		{
			"Usec_3",
			"assets/content/audio/phrases/usec_3_voice.bundle"
		},
		{
			"Usec_4",
			"assets/content/audio/phrases/usec_4_voice.bundle"
		},
		{
			"Usec_5",
			"assets/content/audio/phrases/usec_5_voice.bundle"
		},
		{
			"Usec_6",
			"assets/content/audio/phrases/usec_6_voice.bundle"
		},
		{
			"Usec_7",
			"assets/content/audio/phrases/usec_rob_voice.bundle"
		},
		{
			"Scav_1",
			"assets/content/audio/phrases/scav_1_voice.bundle"
		},
		{
			"Scav_2",
			"assets/content/audio/phrases/scav_2_voice.bundle"
		},
		{
			"Scav_3",
			"assets/content/audio/phrases/scav_3_voice.bundle"
		},
		{
			"Scav_4",
			"assets/content/audio/phrases/scav_4_voice.bundle"
		},
		{
			"Scav_5",
			"assets/content/audio/phrases/scav_5_voice.bundle"
		},
		{
			"Scav_6",
			"assets/content/audio/phrases/scav_6_voice.bundle"
		},
		{
			"BossSanitar",
			"assets/content/audio/phrases/bosssanitar_voice.bundle"
		},
		{
			"BossBully",
			"assets/content/audio/phrases/bossbully_voice.bundle"
		},
		{
			"BossGluhar",
			"assets/content/audio/phrases/bossgluhar_voice.bundle"
		},
		{
			"SectantPriest",
			"assets/content/audio/phrases/sectantpriest.bundle"
		},
		{
			"SectantWarrior",
			"assets/content/audio/phrases/sectantwarrior_voice.bundle"
		},
		{
			"BossKilla",
			"assets/content/audio/phrases/bosskilla_voice.bundle"
		},
		{
			"BossTagilla",
			"assets/content/audio/phrases/bosstagilla_voice.bundle"
		},
		{
			"Boss_Partizan",
			"assets/content/audio/phrases/boss_partizan_voice.bundle"
		},
		{
			"BossBigPipe",
			"assets/content/audio/phrases/bossbigpipe_voice.bundle"
		},
		{
			"BossBirdEye",
			"assets/content/audio/phrases/bossbirdeye_voice.bundle"
		},
		{
			"BossKnight",
			"assets/content/audio/phrases/bossknight_voice.bundle"
		},
		{
			"Arena_Guard_1",
			"assets/content/audio/phrases/arena_guard_1_voice.bundle"
		},
		{
			"Arena_Guard_2",
			"assets/content/audio/phrases/arena_guard_2_voice.bundle"
		},
		{
			"Boss_Kaban",
			"assets/content/audio/phrases/boss_kaban_voice.bundle"
		},
		{
			"Boss_Kollontay",
			"assets/content/audio/phrases/boss_kollontay_voice.bundle"
		},
		{
			"Boss_Sturman",
			"assets/content/audio/phrases/boss_sturman_voice.bundle"
		},
		{
			"Zombie_Generic",
			"assets/content/audio/phrases/zombie_generic.bundle"
		},
		{
			"BossZombieTagilla",
			"assets/content/audio/phrases/bosszombietagilla_voice.bundle"
		},
		{
			"Zombie_Fast",
			"assets/content/audio/phrases/zombie_fast.bundle"
		},
		{
			"Zombie_Medium",
			"assets/content/audio/phrases/zombie_medium.bundle"
		},
		{
			"BossAgroTagilla",
			"assets/content/audio/phrases/bossagrotagilla_voice.bundle"
		}
	};

	// Token: 0x040069C2 RID: 27074
	public static readonly string[] ADDITIONAL_BUNDLES_TO_PRELOAD = new string[]
	{
		"assets/content/characters/character/prefabs/usec_head.bundle",
		"assets/content/characters/character/prefabs/usec_head_1.bundle",
		"assets/content/characters/character/prefabs/usec_body.bundle",
		"assets/content/characters/character/prefabs/usec_feet.bundle",
		"assets/content/hands/usec/usec_hands_skin.bundle",
		"assets/content/characters/character/prefabs/bear_head.bundle",
		"assets/content/characters/character/prefabs/bear_head_1.bundle",
		"assets/content/characters/character/prefabs/bear_body.bundle",
		"assets/content/characters/character/prefabs/bear_feet.bundle",
		"assets/content/hands/bear/bear_hands_skin.bundle",
		"assets/content/characters/character/prefabs/wild_head.bundle",
		"assets/content/characters/character/prefabs/wild_body.bundle",
		"assets/content/characters/character/prefabs/wild_feet.bundle",
		"assets/content/characters/character/prefabs/wild_head_1.bundle",
		"assets/content/characters/character/prefabs/wild_body_1.bundle",
		"assets/content/characters/character/prefabs/wild_feet_1.bundle",
		"assets/content/characters/character/prefabs/wild_head_2.bundle",
		"assets/content/characters/character/prefabs/wild_body_2.bundle",
		"assets/content/characters/character/prefabs/wild_feet_2.bundle",
		"assets/content/characters/character/prefabs/wild_body_3.bundle",
		"assets/content/characters/character/prefabs/wild_head_3.bundle",
		"assets/content/hands/wild/wild_body_firsthands.bundle",
		"assets/content/hands/wild/wild_body_1_firsthands.bundle",
		"assets/content/hands/wild/wild_body_2_firsthands.bundle",
		"assets/content/hands/wild/wild_body_3_firsthands.bundle"
	};

	// Token: 0x040069C3 RID: 27075
	public static readonly string[] BUNDLES_TO_PRELOAD = new string[]
	{
		"assets/content/commonprefabs/defaultballisticcollider.bundle",
		ResourceKeyManagerAbstractClass.PLAYER_BUNDLE_NAME.path,
		ResourceKeyManagerAbstractClass.PLAYER_DEFAULT_ANIMATOR_CONTROLLER.path,
		ResourceKeyManagerAbstractClass.PLAYER_FAST_ANIMATOR_CONTROLLER.path,
		ResourceKeyManagerAbstractClass.BOSS_KABAN_ANIMATOR_CONTROLLER.path,
		ResourceKeyManagerAbstractClass.ZOMBIE_BUNDLE_NAME.path,
		ResourceKeyManagerAbstractClass.ZOMBIE_ANIMATOR_CONTROLLER.path,
		ResourceKeyManagerAbstractClass.ZOMBIE_FAST_ANIMATOR_CONTROLLER.path,
		ResourceKeyManagerAbstractClass.ZOMBIE_ANIMATOR_CONTROLLER_SPIRIT.path,
		"assets/content/weapons/empty hands/weapon_empty_hands_container.bundle",
		"assets/content/items/ammo/patrons/patron_rsp_red.bundle",
		"assets/content/items/ammo/patrons/patron_rsp_green.bundle",
		"assets/content/items/ammo/patrons/patron_rsp_yellow.bundle",
		"assets/content/items/ammo/patrons/patron_rsp_white.bundle",
		"assets/content/items/ammo/patrons/patron_26x75_blue.bundle",
		"assets/content/items/ammo/patrons/patron_rsp_newyear.bundle",
		"assets/content/weapons/mp18/weapon_izhmash_mp18_multi_container.bundle",
		"assets/content/items/mods/handguards/handguard_mp18_izhmash_wood.bundle",
		"assets/content/items/mods/stocks/stock_mp18_izhmash_wood.bundle",
		"assets/content/items/mods/barrels/barrel_mp18_600mm_762x54r.bundle",
		"assets/content/weapons/kiba_axe/weapon_kiba_arms_axe_container.bundle",
		"assets/content/audio/phrases/usec_1_voice.bundle",
		"assets/content/weapons/m67/weapon_grenade_m67_container.bundle",
		"assets/content/characters/character/prefabs/usec_head_6.bundle",
		"assets/content/characters/character/prefabs/tshirt_usec_cryeac.bundle",
		"assets/content/characters/character/prefabs/pants_usec_cryeac.bundle",
		"assets/content/audio/audioshot.bundle",
		"assets/content/audio/prefabs/movement/sounds.bundle",
		"assets/content/audio/prefabs/shells/weaponsounds.bundle",
		"assets/content/audio/prefabs/items/itemdropsounds.bundle",
		"assets/content/audio/itemsounds/itemsounds.bundle",
		"assets/content/audio/prefabs/airdrop/airdropsounds.bundle",
		"assets/content/audio/data/soundcontainers/precipitationsoundstorageso.bundle",
		"assets/content/audio/data/soundcontainers/tripwiresoundstorage.bundle",
		"assets/content/audio/prefabs/character/firstpersonplayerhearingsettings.bundle"
	};
}
