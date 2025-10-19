using System;

namespace EFT
{
	// Token: 0x020011D6 RID: 4566
	public enum EBuffId
	{
		// Token: 0x040077DA RID: 30682
		[GAttribute24("None")]
		None,
		// Token: 0x040077DB RID: 30683
		[GAttribute24("EnduranceBuffEnduranceInc")]
		EnduranceBuffEnduranceInc,
		// Token: 0x040077DC RID: 30684
		[GAttribute24("EnduranceBuffJumpCostRed")]
		EnduranceBuffJumpCostRed,
		// Token: 0x040077DD RID: 30685
		[GAttribute24("EnduranceBuffBreathTimeInc")]
		EnduranceBuffBreathTimeInc,
		// Token: 0x040077DE RID: 30686
		[GAttribute24("EnduranceBuffRestorationTimeRed")]
		EnduranceBuffRestorationTimeRed,
		// Token: 0x040077DF RID: 30687
		[GAttribute24("EnduranceBreathElite")]
		EnduranceBreathElite,
		// Token: 0x040077E0 RID: 30688
		[GAttribute24("EnduranceHands")]
		EnduranceHands,
		// Token: 0x040077E1 RID: 30689
		[GAttribute24("StrengthBuffLiftWeightInc")]
		StrengthBuffLiftWeightInc,
		// Token: 0x040077E2 RID: 30690
		[GAttribute24("StrengthBuffSprintSpeedInc")]
		StrengthBuffSprintSpeedInc,
		// Token: 0x040077E3 RID: 30691
		[GAttribute24("StrengthBuffJumpHeightInc")]
		StrengthBuffJumpHeightInc,
		// Token: 0x040077E4 RID: 30692
		[GAttribute24("StrengthBuffThrowDistanceInc")]
		StrengthBuffThrowDistanceInc,
		// Token: 0x040077E5 RID: 30693
		[GAttribute24("StrengthBuffMeleePowerInc")]
		StrengthBuffMeleePowerInc,
		// Token: 0x040077E6 RID: 30694
		[GAttribute24("StrengthBuffElite")]
		StrengthBuffElite,
		// Token: 0x040077E7 RID: 30695
		[GAttribute24("StrengthBuffMeleeCrits")]
		StrengthBuffMeleeCrits,
		// Token: 0x040077E8 RID: 30696
		[GAttribute24("StrengthBuffAim")]
		StrengthBuffAim,
		// Token: 0x040077E9 RID: 30697
		[GAttribute24("VitalityBuffBleedChanceRed")]
		VitalityBuffBleedChanceRed,
		// Token: 0x040077EA RID: 30698
		[GAttribute24("VitalityBuffSurviobilityInc")]
		VitalityBuffSurviobilityInc,
		// Token: 0x040077EB RID: 30699
		[GAttribute24("VitalityBuffRegeneration")]
		VitalityBuffRegeneration,
		// Token: 0x040077EC RID: 30700
		[GAttribute24("VitalityBuffBleedStop")]
		VitalityBuffBleedStop,
		// Token: 0x040077ED RID: 30701
		[GAttribute24("HealthBreakChanceRed")]
		HealthBreakChanceRed,
		// Token: 0x040077EE RID: 30702
		[GAttribute24("HealthOfflineRegenerationInc")]
		HealthOfflineRegenerationInc,
		// Token: 0x040077EF RID: 30703
		[GAttribute24("HealthEnergy")]
		HealthEnergy,
		// Token: 0x040077F0 RID: 30704
		[GAttribute24("HealthHydration")]
		HealthHydration,
		// Token: 0x040077F1 RID: 30705
		[GAttribute24("HealthEliteAbsorbDamage")]
		HealthEliteAbsorbDamage,
		// Token: 0x040077F2 RID: 30706
		[GAttribute24("HealthElitePosion")]
		HealthElitePosion,
		// Token: 0x040077F3 RID: 30707
		[GAttribute24("StressPainChance")]
		StressPainChance,
		// Token: 0x040077F4 RID: 30708
		[GAttribute24("StressTremor")]
		StressTremor,
		// Token: 0x040077F5 RID: 30709
		[GAttribute24("StressBerserk")]
		StressBerserk,
		// Token: 0x040077F6 RID: 30710
		[GAttribute24("MetabolismRatioPlus")]
		MetabolismRatioPlus,
		// Token: 0x040077F7 RID: 30711
		[GAttribute24("MetabolismEnergyExpenses")]
		MetabolismEnergyExpenses,
		// Token: 0x040077F8 RID: 30712
		[GAttribute24("MetabolismPhysicsForget")]
		MetabolismPhysicsForget,
		// Token: 0x040077F9 RID: 30713
		[GAttribute24("MetabolismPhysicsForget2")]
		MetabolismPhysicsForget2,
		// Token: 0x040077FA RID: 30714
		[GAttribute24("MetabolismEliteBuffNoDyhydration")]
		MetabolismEliteBuffNoDyhydration,
		// Token: 0x040077FB RID: 30715
		[GAttribute24("MetabolismEliteNoForget")]
		MetabolismEliteNoForget,
		// Token: 0x040077FC RID: 30716
		[GAttribute24("PerceptionHearing")]
		PerceptionHearing,
		// Token: 0x040077FD RID: 30717
		[GAttribute24("PerceptionFov")]
		PerceptionFov,
		// Token: 0x040077FE RID: 30718
		[GAttribute24("PerceptionLootDot")]
		PerceptionLootDot,
		// Token: 0x040077FF RID: 30719
		[GAttribute24("PerceptionmEliteNoIdea")]
		PerceptionmEliteNoIdea,
		// Token: 0x04007800 RID: 30720
		[GAttribute24("IntellectLearningSpeed")]
		IntellectLearningSpeed,
		// Token: 0x04007801 RID: 30721
		[GAttribute24("IntellectWeaponMaintance")]
		IntellectWeaponMaintance,
		// Token: 0x04007802 RID: 30722
		[GAttribute24("IntellectEliteNaturalLearner")]
		IntellectEliteNaturalLearner,
		// Token: 0x04007803 RID: 30723
		[GAttribute24("IntellectEliteAmmoCounter")]
		IntellectEliteAmmoCounter,
		// Token: 0x04007804 RID: 30724
		[GAttribute24("IntellectEliteContainerScope")]
		IntellectEliteContainerScope,
		// Token: 0x04007805 RID: 30725
		[GAttribute24("IntellectRepairPointsCostReduction")]
		IntellectRepairPointsCostReduction,
		// Token: 0x04007806 RID: 30726
		[GAttribute24("AttentionLootSpeed")]
		AttentionLootSpeed,
		// Token: 0x04007807 RID: 30727
		[GAttribute24("AttentionRareLoot")]
		AttentionRareLoot,
		// Token: 0x04007808 RID: 30728
		[GAttribute24("AttentionEliteLuckySearch")]
		AttentionEliteLuckySearch,
		// Token: 0x04007809 RID: 30729
		[GAttribute24("AttentionEliteExtraLootExp")]
		AttentionEliteExtraLootExp,
		// Token: 0x0400780A RID: 30730
		[GAttribute24("MagDrillsLoadSpeed")]
		MagDrillsLoadSpeed,
		// Token: 0x0400780B RID: 30731
		[GAttribute24("MagDrillsUnloadSpeed")]
		MagDrillsUnloadSpeed,
		// Token: 0x0400780C RID: 30732
		[GAttribute24("MagDrillsInventoryCheckSpeed")]
		MagDrillsInventoryCheckSpeed,
		// Token: 0x0400780D RID: 30733
		[GAttribute24("MagDrillsInventoryCheckAccuracy")]
		MagDrillsInventoryCheckAccuracy,
		// Token: 0x0400780E RID: 30734
		[GAttribute24("MagDrillsInstantCheck")]
		MagDrillsInstantCheck,
		// Token: 0x0400780F RID: 30735
		[GAttribute24("MagDrillsLoadProgression")]
		MagDrillsLoadProgression,
		// Token: 0x04007810 RID: 30736
		[GAttribute24("CharismaBuff1")]
		CharismaBuff1,
		// Token: 0x04007811 RID: 30737
		[GAttribute24("CharismaBuff2")]
		CharismaBuff2,
		// Token: 0x04007812 RID: 30738
		[GAttribute24("CharismaEliteBuff1")]
		CharismaEliteBuff1,
		// Token: 0x04007813 RID: 30739
		[GAttribute24("CharismaEliteBuff2")]
		CharismaEliteBuff2,
		// Token: 0x04007814 RID: 30740
		[GAttribute24("CharismaDailyQuestsRerollDiscount")]
		CharismaDailyQuestsRerollDiscount,
		// Token: 0x04007815 RID: 30741
		[GAttribute24("CharismaHealingDiscount")]
		CharismaHealingDiscount,
		// Token: 0x04007816 RID: 30742
		[GAttribute24("CharismaInsuranceDiscount")]
		CharismaInsuranceDiscount,
		// Token: 0x04007817 RID: 30743
		[GAttribute24("CharismaExfiltrationDiscount")]
		CharismaExfiltrationDiscount,
		// Token: 0x04007818 RID: 30744
		[GAttribute24("CharismaScavCaseDiscount")]
		CharismaScavCaseDiscount,
		// Token: 0x04007819 RID: 30745
		[GAttribute24("CharismaFenceReducePenalty")]
		CharismaFenceRepPenaltyReduction,
		// Token: 0x0400781A RID: 30746
		[GAttribute24("CharismaAdditionalDailyQuests")]
		CharismaAdditionalDailyQuests,
		// Token: 0x0400781B RID: 30747
		[GAttribute24("WeaponReloadBuff")]
		WeaponReloadBuff,
		// Token: 0x0400781C RID: 30748
		[GAttribute24("WeaponRecoilBuff")]
		WeaponRecoilBuff,
		// Token: 0x0400781D RID: 30749
		[GAttribute24("WeaponSwapBuff")]
		WeaponSwapBuff,
		// Token: 0x0400781E RID: 30750
		[GAttribute24("DrawSpeed")]
		DrawSpeed,
		// Token: 0x0400781F RID: 30751
		[GAttribute24("DrawElite")]
		DrawElite,
		// Token: 0x04007820 RID: 30752
		[GAttribute24("DrawTremor")]
		DrawTremor,
		// Token: 0x04007821 RID: 30753
		[GAttribute24("DrawSound")]
		DrawSound,
		// Token: 0x04007822 RID: 30754
		[GAttribute24("AimMasterElite")]
		AimMasterElite,
		// Token: 0x04007823 RID: 30755
		[GAttribute24("AimMasterWiggle")]
		AimMasterWiggle,
		// Token: 0x04007824 RID: 30756
		[GAttribute24("AimMasterSpeed")]
		AimMasterSpeed,
		// Token: 0x04007825 RID: 30757
		[GAttribute24("RecoilControlImprove")]
		RecoilControlImprove,
		// Token: 0x04007826 RID: 30758
		[GAttribute24("RecoilControlElite")]
		RecoilControlElite,
		// Token: 0x04007827 RID: 30759
		[GAttribute24("CovertMovementSoundVolume")]
		CovertMovementSoundVolume,
		// Token: 0x04007828 RID: 30760
		[GAttribute24("ProneMovementSpeed")]
		ProneMovementSpeed,
		// Token: 0x04007829 RID: 30761
		[GAttribute24("ProneMovementVolume")]
		ProneMovementVolume,
		// Token: 0x0400782A RID: 30762
		[GAttribute24("ProneMovementElite")]
		ProneMovementElite,
		// Token: 0x0400782B RID: 30763
		[GAttribute24("TroubleFixing")]
		TroubleFixing,
		// Token: 0x0400782C RID: 30764
		[GAttribute24("TroubleFixingAmmoElite")]
		TroubleFixingAmmoElite,
		// Token: 0x0400782D RID: 30765
		[GAttribute24("TroubleFixingExamineMalfElite")]
		TroubleFixingExamineMalfElite,
		// Token: 0x0400782E RID: 30766
		[GAttribute24("WeaponErgonomicsBuff")]
		WeaponErgonomicsBuff,
		// Token: 0x0400782F RID: 30767
		[GAttribute24("WeaponDoubleMastering")]
		WeaponDoubleMastering,
		// Token: 0x04007830 RID: 30768
		[GAttribute24("WeaponDoubleActionRecoilReduceBuff")]
		WeaponDoubleActionRecoilReduceBuff,
		// Token: 0x04007831 RID: 30769
		[GAttribute24("WeaponStiffHands")]
		WeaponStiffHands,
		// Token: 0x04007832 RID: 30770
		[GAttribute24("ThrowingStrengthBuff")]
		ThrowingStrengthBuff,
		// Token: 0x04007833 RID: 30771
		[GAttribute24("ThrowingEnergyExpenses")]
		ThrowingEnergyExpenses,
		// Token: 0x04007834 RID: 30772
		[GAttribute24("ThrowingWeaponsBuffElite")]
		ThrowingWeaponsBuffElite,
		// Token: 0x04007835 RID: 30773
		[GAttribute24("CovertMovementSpeed")]
		CovertMovementSpeed,
		// Token: 0x04007836 RID: 30774
		[GAttribute24("CovertMovementElite")]
		CovertMovementElite,
		// Token: 0x04007837 RID: 30775
		[GAttribute24("CovertMovementLoud")]
		CovertMovementLoud,
		// Token: 0x04007838 RID: 30776
		[GAttribute24("CovertMovementEquipment")]
		CovertMovementEquipment,
		// Token: 0x04007839 RID: 30777
		[GAttribute24("SearchSpeed")]
		SearchSpeed,
		// Token: 0x0400783A RID: 30778
		[GAttribute24("SearchDouble")]
		SearchDouble,
		// Token: 0x0400783B RID: 30779
		[GAttribute24("SurgeryReducePenalty")]
		SurgeryReducePenalty,
		// Token: 0x0400783C RID: 30780
		[GAttribute24("SurgerySpeed")]
		SurgerySpeed,
		// Token: 0x0400783D RID: 30781
		[GAttribute24("HideoutResourceConsumption")]
		HideoutResourceConsumption,
		// Token: 0x0400783E RID: 30782
		[GAttribute24("HideoutZoneBonusBoost")]
		HideoutZoneBonusBoost,
		// Token: 0x0400783F RID: 30783
		[GAttribute24("HideoutExtraSlots")]
		HideoutExtraSlots,
		// Token: 0x04007840 RID: 30784
		[GAttribute24("CraftingElite")]
		CraftingElite,
		// Token: 0x04007841 RID: 30785
		[GAttribute24("CraftingSingleTimeReduce")]
		CraftingSingleTimeReduce,
		// Token: 0x04007842 RID: 30786
		[GAttribute24("CraftingContinueTimeReduce")]
		CraftingContinueTimeReduce,
		// Token: 0x04007843 RID: 30787
		[GAttribute24("MetabolismPoisonTime")]
		MetabolismPoisonTime,
		// Token: 0x04007844 RID: 30788
		[GAttribute24("MetabolismMiscDebuffTime")]
		MetabolismMiscDebuffTime,
		// Token: 0x04007845 RID: 30789
		[GAttribute24("ImmunityMiscEffects")]
		ImmunityMiscEffects,
		// Token: 0x04007846 RID: 30790
		[GAttribute24("ImmunityPoisonBuff")]
		ImmunityPoisonBuff,
		// Token: 0x04007847 RID: 30791
		[GAttribute24("ImmunityPainKiller")]
		ImmunityPainKiller,
		// Token: 0x04007848 RID: 30792
		[GAttribute24("ImmunityPoisonChance")]
		ImmunityPoisonChance,
		// Token: 0x04007849 RID: 30793
		[GAttribute24("ImmunityMiscEffectsChance")]
		ImmunityMiscEffectsChance,
		// Token: 0x0400784A RID: 30794
		[GAttribute24("WeaponDurabilityLossOnShotReduce")]
		WeaponDurabilityLossOnShotReduce,
		// Token: 0x0400784B RID: 30795
		[GAttribute24("WearAmountRepairGunsReducePerLevel")]
		WearAmountRepairGunsReducePerLevel,
		// Token: 0x0400784C RID: 30796
		[GAttribute24("WearChanceRepairGunsReduceEliteLevel")]
		WearChanceRepairGunsReduceEliteLevel,
		// Token: 0x0400784D RID: 30797
		[GAttribute24("TroubleFixingMagElite")]
		TroubleFixingMagElite,
		// Token: 0x0400784E RID: 30798
		[GAttribute24("TroubleFixingDurElite")]
		TroubleFixingDurElite,
		// Token: 0x0400784F RID: 30799
		[GAttribute24("LightVestMoveSpeedPenaltyReduction")]
		LightVestMoveSpeedPenaltyReduction,
		// Token: 0x04007850 RID: 30800
		[GAttribute24("LightVestMeleeWeaponDamageReduction")]
		LightVestMeleeWeaponDamageReduction,
		// Token: 0x04007851 RID: 30801
		[GAttribute24("LightVestRepairDegradationReduction")]
		LightVestRepairDegradationReduction,
		// Token: 0x04007852 RID: 30802
		[GAttribute24("LightVestBleedingProtection")]
		LightVestBleedingProtection,
		// Token: 0x04007853 RID: 30803
		[GAttribute24("LightVestDeteriorationChanceOnRepairReduce")]
		LightVestDeteriorationChanceOnRepairReduce,
		// Token: 0x04007854 RID: 30804
		[GAttribute24("HeavyVestMoveSpeedPenaltyReduction")]
		HeavyVestMoveSpeedPenaltyReduction,
		// Token: 0x04007855 RID: 30805
		[GAttribute24("HeavyVestBluntThroughputDamageReduction")]
		HeavyVestBluntThroughputDamageReduction,
		// Token: 0x04007856 RID: 30806
		[GAttribute24("HeavyVestRepairDegradationReduction")]
		HeavyVestRepairDegradationReduction,
		// Token: 0x04007857 RID: 30807
		[GAttribute24("HeavyVestNoBodyDamageDeflectChance")]
		HeavyVestNoBodyDamageDeflectChance,
		// Token: 0x04007858 RID: 30808
		[GAttribute24("HeavyVestDeteriorationChanceOnRepairReduce")]
		HeavyVestDeteriorationChanceOnRepairReduce,
		// Token: 0x04007859 RID: 30809
		[GAttribute24("MountingErgonomicsGainPerLevel")]
		MountingErgonomicsGainPerLevel,
		// Token: 0x0400785A RID: 30810
		[GAttribute24("BipodErgonomicsGainPerLevel")]
		BipodErgonomicsGainPerLevel
	}
}
