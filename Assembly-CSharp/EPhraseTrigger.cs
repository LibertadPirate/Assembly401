using System;

// Token: 0x02000643 RID: 1603
public enum EPhraseTrigger
{
	// Token: 0x04002A50 RID: 10832
	None,
	// Token: 0x04002A51 RID: 10833
	Mooing,
	// Token: 0x04002A52 RID: 10834
	PhraseNone = 8,
	// Token: 0x04002A53 RID: 10835
	OnAgony,
	// Token: 0x04002A54 RID: 10836
	OnGoodWork,
	// Token: 0x04002A55 RID: 10837
	OnEnemyGrenade,
	// Token: 0x04002A56 RID: 10838
	OnFirstContact,
	// Token: 0x04002A57 RID: 10839
	OnLostVisual,
	// Token: 0x04002A58 RID: 10840
	OnFriendlyDown,
	// Token: 0x04002A59 RID: 10841
	OnBeingHurt,
	// Token: 0x04002A5A RID: 10842
	OnBeingHurtDissapoinment,
	// Token: 0x04002A5B RID: 10843
	OnEnemyConversation,
	// Token: 0x04002A5C RID: 10844
	OnEnemyDown,
	// Token: 0x04002A5D RID: 10845
	OnEnemyShot,
	// Token: 0x04002A5E RID: 10846
	OnOutOfAmmo,
	// Token: 0x04002A5F RID: 10847
	OnRepeatedContact,
	// Token: 0x04002A60 RID: 10848
	OnGrenade,
	// Token: 0x04002A61 RID: 10849
	OnWeaponReload,
	// Token: 0x04002A62 RID: 10850
	OnWeaponJammed,
	// Token: 0x04002A63 RID: 10851
	OnWeaponMisfired,
	// Token: 0x04002A64 RID: 10852
	OnDeath,
	// Token: 0x04002A65 RID: 10853
	OnFight,
	// Token: 0x04002A66 RID: 10854
	OnMutter,
	// Token: 0x04002A67 RID: 10855
	OnBreath,
	// Token: 0x04002A68 RID: 10856
	OnSwitchToMeleeWeapon = 115,
	// Token: 0x04002A69 RID: 10857
	CoverMe = 30,
	// Token: 0x04002A6A RID: 10858
	FollowMe,
	// Token: 0x04002A6B RID: 10859
	GetBack,
	// Token: 0x04002A6C RID: 10860
	GoForward,
	// Token: 0x04002A6D RID: 10861
	Gogogo,
	// Token: 0x04002A6E RID: 10862
	Look,
	// Token: 0x04002A6F RID: 10863
	HoldPosition,
	// Token: 0x04002A70 RID: 10864
	GoLoot,
	// Token: 0x04002A71 RID: 10865
	Stop,
	// Token: 0x04002A72 RID: 10866
	Silence,
	// Token: 0x04002A73 RID: 10867
	OnYourOwn,
	// Token: 0x04002A74 RID: 10868
	Fire,
	// Token: 0x04002A75 RID: 10869
	HoldFire,
	// Token: 0x04002A76 RID: 10870
	Suppress,
	// Token: 0x04002A77 RID: 10871
	Spreadout,
	// Token: 0x04002A78 RID: 10872
	GetInCover,
	// Token: 0x04002A79 RID: 10873
	KnifesOnly,
	// Token: 0x04002A7A RID: 10874
	Regroup,
	// Token: 0x04002A7B RID: 10875
	LocateHostiles = 114,
	// Token: 0x04002A7C RID: 10876
	HandBroken = 48,
	// Token: 0x04002A7D RID: 10877
	LegBroken,
	// Token: 0x04002A7E RID: 10878
	Bleeding,
	// Token: 0x04002A7F RID: 10879
	Dehydrated,
	// Token: 0x04002A80 RID: 10880
	Exhausted,
	// Token: 0x04002A81 RID: 10881
	HurtLight,
	// Token: 0x04002A82 RID: 10882
	HurtMedium,
	// Token: 0x04002A83 RID: 10883
	HurtHeavy,
	// Token: 0x04002A84 RID: 10884
	HurtNearDeath,
	// Token: 0x04002A85 RID: 10885
	StartHeal = 106,
	// Token: 0x04002A86 RID: 10886
	DontKnow = 57,
	// Token: 0x04002A87 RID: 10887
	Clear,
	// Token: 0x04002A88 RID: 10888
	Going,
	// Token: 0x04002A89 RID: 10889
	Covering,
	// Token: 0x04002A8A RID: 10890
	BadWork,
	// Token: 0x04002A8B RID: 10891
	Negative,
	// Token: 0x04002A8C RID: 10892
	Ready,
	// Token: 0x04002A8D RID: 10893
	OnPosition,
	// Token: 0x04002A8E RID: 10894
	OnLoot,
	// Token: 0x04002A8F RID: 10895
	GoodWork,
	// Token: 0x04002A90 RID: 10896
	Roger,
	// Token: 0x04002A91 RID: 10897
	Repeat,
	// Token: 0x04002A92 RID: 10898
	Toxic = 107,
	// Token: 0x04002A93 RID: 10899
	Greetings,
	// Token: 0x04002A94 RID: 10900
	Warning = 111,
	// Token: 0x04002A95 RID: 10901
	Mine,
	// Token: 0x04002A96 RID: 10902
	LeftFlank = 69,
	// Token: 0x04002A97 RID: 10903
	Scav,
	// Token: 0x04002A98 RID: 10904
	SniperPhrase,
	// Token: 0x04002A99 RID: 10905
	RightFlank,
	// Token: 0x04002A9A RID: 10906
	InTheFront,
	// Token: 0x04002A9B RID: 10907
	OnSix,
	// Token: 0x04002A9C RID: 10908
	UnderFire = 105,
	// Token: 0x04002A9D RID: 10909
	EnemyDown = 75,
	// Token: 0x04002A9E RID: 10910
	ScavDown,
	// Token: 0x04002A9F RID: 10911
	LostVisual,
	// Token: 0x04002AA0 RID: 10912
	EnemyHit,
	// Token: 0x04002AA1 RID: 10913
	KnifeKill,
	// Token: 0x04002AA2 RID: 10914
	NoisePhrase,
	// Token: 0x04002AA3 RID: 10915
	LowKarmaAttack = 109,
	// Token: 0x04002AA4 RID: 10916
	Provocation,
	// Token: 0x04002AA5 RID: 10917
	FriendlyFire = 81,
	// Token: 0x04002AA6 RID: 10918
	Rat,
	// Token: 0x04002AA7 RID: 10919
	Down,
	// Token: 0x04002AA8 RID: 10920
	Hit,
	// Token: 0x04002AA9 RID: 10921
	NeedFrag,
	// Token: 0x04002AAA RID: 10922
	NeedSniper,
	// Token: 0x04002AAB RID: 10923
	NeedAmmo,
	// Token: 0x04002AAC RID: 10924
	NeedHelp,
	// Token: 0x04002AAD RID: 10925
	NeedWeapon,
	// Token: 0x04002AAE RID: 10926
	NeedMedkit,
	// Token: 0x04002AAF RID: 10927
	ExitLocated,
	// Token: 0x04002AB0 RID: 10928
	LootKey,
	// Token: 0x04002AB1 RID: 10929
	LockedDoor,
	// Token: 0x04002AB2 RID: 10930
	LootBody,
	// Token: 0x04002AB3 RID: 10931
	LootContainer,
	// Token: 0x04002AB4 RID: 10932
	LootGeneric,
	// Token: 0x04002AB5 RID: 10933
	LootMoney,
	// Token: 0x04002AB6 RID: 10934
	LootWeapon,
	// Token: 0x04002AB7 RID: 10935
	Cooperation,
	// Token: 0x04002AB8 RID: 10936
	LootNothing,
	// Token: 0x04002AB9 RID: 10937
	WeaponBroken,
	// Token: 0x04002ABA RID: 10938
	OpenDoor,
	// Token: 0x04002ABB RID: 10939
	CheckHim,
	// Token: 0x04002ABC RID: 10940
	MumblePhrase,
	// Token: 0x04002ABD RID: 10941
	Frozen = 113
}
