using System;

namespace EFT.NextObservedPlayer
{
	// Token: 0x020016F3 RID: 5875
	public enum CommandMessageType
	{
		// Token: 0x040094A8 RID: 38056
		None,
		// Token: 0x040094A9 RID: 38057
		Phrase,
		// Token: 0x040094AA RID: 38058
		SkillParameters,
		// Token: 0x040094AB RID: 38059
		Temperature,
		// Token: 0x040094AC RID: 38060
		HealthStatus,
		// Token: 0x040094AD RID: 38061
		MedEffectStatus,
		// Token: 0x040094AE RID: 38062
		MedEffectResource,
		// Token: 0x040094AF RID: 38063
		PhysicalParameters,
		// Token: 0x040094B0 RID: 38064
		VoIP,
		// Token: 0x040094B1 RID: 38065
		SoundDamageInfo,
		// Token: 0x040094B2 RID: 38066
		HeadDeviceInfo,
		// Token: 0x040094B3 RID: 38067
		EffectOnPlayer,
		// Token: 0x040094B4 RID: 38068
		SetAnimationLayerWeight,
		// Token: 0x040094B5 RID: 38069
		SetHands,
		// Token: 0x040094B6 RID: 38070
		ShotFirearm,
		// Token: 0x040094B7 RID: 38071
		DryShotFirearm,
		// Token: 0x040094B8 RID: 38072
		FlareShotFirearm,
		// Token: 0x040094B9 RID: 38073
		SwingGrenade,
		// Token: 0x040094BA RID: 38074
		ThrowGrenade,
		// Token: 0x040094BB RID: 38075
		Gesture,
		// Token: 0x040094BC RID: 38076
		ArmorChangedInfo,
		// Token: 0x040094BD RID: 38077
		ArmorDurabilityChanged,
		// Token: 0x040094BE RID: 38078
		EquipChanged,
		// Token: 0x040094BF RID: 38079
		Fold,
		// Token: 0x040094C0 RID: 38080
		ExamineWeapon,
		// Token: 0x040094C1 RID: 38081
		ChangeFireMode,
		// Token: 0x040094C2 RID: 38082
		HeadGearToggle,
		// Token: 0x040094C3 RID: 38083
		TacticalModeToggle,
		// Token: 0x040094C4 RID: 38084
		ScopeModeToggle,
		// Token: 0x040094C5 RID: 38085
		ModChanged,
		// Token: 0x040094C6 RID: 38086
		SingleBarrelReloadStart,
		// Token: 0x040094C7 RID: 38087
		SetChamberState,
		// Token: 0x040094C8 RID: 38088
		Malfunction,
		// Token: 0x040094C9 RID: 38089
		RepairMalfunction,
		// Token: 0x040094CA RID: 38090
		ReloadExternalMagazine,
		// Token: 0x040094CB RID: 38091
		SetExternalMagazineState,
		// Token: 0x040094CC RID: 38092
		ReloadInternalMagazine,
		// Token: 0x040094CD RID: 38093
		ReloadCylinderMagazine,
		// Token: 0x040094CE RID: 38094
		AbortReloadCylinderMagazine,
		// Token: 0x040094CF RID: 38095
		SyncCylinderMagazine,
		// Token: 0x040094D0 RID: 38096
		RollCylinder,
		// Token: 0x040094D1 RID: 38097
		CylinderCamoraIndex,
		// Token: 0x040094D2 RID: 38098
		Rechamber,
		// Token: 0x040094D3 RID: 38099
		LoadAmmoToChamber,
		// Token: 0x040094D4 RID: 38100
		DischargeChamber,
		// Token: 0x040094D5 RID: 38101
		LoadAmmoToCamora,
		// Token: 0x040094D6 RID: 38102
		DischargeAmmoFromCamora,
		// Token: 0x040094D7 RID: 38103
		ToggleUnderbarrel,
		// Token: 0x040094D8 RID: 38104
		UnderbarrelShot,
		// Token: 0x040094D9 RID: 38105
		UnderbarrelReload,
		// Token: 0x040094DA RID: 38106
		UnderbarrelRangeValue,
		// Token: 0x040094DB RID: 38107
		LoadAmmoToUnderbarrel,
		// Token: 0x040094DC RID: 38108
		DischargeAmmoFromUnderbarrel,
		// Token: 0x040094DD RID: 38109
		BoltActionReloadAfterFire,
		// Token: 0x040094DE RID: 38110
		Interact,
		// Token: 0x040094DF RID: 38111
		DoorUnlockInteraction,
		// Token: 0x040094E0 RID: 38112
		DoorBreachInteraction,
		// Token: 0x040094E1 RID: 38113
		BtrGoInInteraction,
		// Token: 0x040094E2 RID: 38114
		BtrGoOutInteraction,
		// Token: 0x040094E3 RID: 38115
		InventoryOpenStatus,
		// Token: 0x040094E4 RID: 38116
		Aiming,
		// Token: 0x040094E5 RID: 38117
		CompassState,
		// Token: 0x040094E6 RID: 38118
		MeleeAttack,
		// Token: 0x040094E7 RID: 38119
		BreakMeleeCombo,
		// Token: 0x040094E8 RID: 38120
		IdleStateSync,
		// Token: 0x040094E9 RID: 38121
		RadioTransmitterStatus,
		// Token: 0x040094EA RID: 38122
		SetStationaryWeapon,
		// Token: 0x040094EB RID: 38123
		SyncStationaryMagazine,
		// Token: 0x040094EC RID: 38124
		InsertMagazine,
		// Token: 0x040094ED RID: 38125
		PullOutMagazine,
		// Token: 0x040094EE RID: 38126
		MagAndChamberState,
		// Token: 0x040094EF RID: 38127
		ThrowPatronAsLoot,
		// Token: 0x040094F0 RID: 38128
		ReloadInternalMagWithOpenBolt,
		// Token: 0x040094F1 RID: 38129
		SetAbortReloadInternalMagWithOpenBolt,
		// Token: 0x040094F2 RID: 38130
		SetFinishReloadInternalMagWithOpenBolt,
		// Token: 0x040094F3 RID: 38131
		ReloadMultiBarrelWeapon,
		// Token: 0x040094F4 RID: 38132
		Pickup,
		// Token: 0x040094F5 RID: 38133
		StartSearchContent,
		// Token: 0x040094F6 RID: 38134
		StopSearchContent,
		// Token: 0x040094F7 RID: 38135
		SetLeftStance,
		// Token: 0x040094F8 RID: 38136
		SetVoiceMuffledStatus,
		// Token: 0x040094F9 RID: 38137
		SetUnderRoofStatus,
		// Token: 0x040094FA RID: 38138
		Vaulting,
		// Token: 0x040094FB RID: 38139
		Interaction,
		// Token: 0x040094FC RID: 38140
		InventoryInteraction,
		// Token: 0x040094FD RID: 38141
		Mounting,
		// Token: 0x040094FE RID: 38142
		ToggleBipod,
		// Token: 0x040094FF RID: 38143
		TripwireSoundInteraction,
		// Token: 0x04009500 RID: 38144
		ZombieAlert,
		// Token: 0x04009501 RID: 38145
		ZombieLost,
		// Token: 0x04009502 RID: 38146
		ZombieMeleeAttack,
		// Token: 0x04009503 RID: 38147
		ZombieSetTurnDelta,
		// Token: 0x04009504 RID: 38148
		LaunchRocket,
		// Token: 0x04009505 RID: 38149
		LeftHandInfo
	}
}
