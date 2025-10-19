using System;

namespace EFT
{
	// Token: 0x020011DD RID: 4573
	public enum ESkillId : byte
	{
		// Token: 0x0400786F RID: 30831
		[GAttribute24("Endurance")]
		Endurance,
		// Token: 0x04007870 RID: 30832
		[GAttribute24("Strength")]
		Strength,
		// Token: 0x04007871 RID: 30833
		[GAttribute24("Vitality")]
		Vitality,
		// Token: 0x04007872 RID: 30834
		[GAttribute24("Health")]
		Health,
		// Token: 0x04007873 RID: 30835
		[GAttribute24("StressResistance")]
		StressResistance,
		// Token: 0x04007874 RID: 30836
		[GAttribute24("Metabolism")]
		Metabolism,
		// Token: 0x04007875 RID: 30837
		[GAttribute24("Immunity")]
		Immunity,
		// Token: 0x04007876 RID: 30838
		[GAttribute24("Perception")]
		Perception,
		// Token: 0x04007877 RID: 30839
		[GAttribute24("Intellect")]
		Intellect,
		// Token: 0x04007878 RID: 30840
		[GAttribute24("Attention")]
		Attention,
		// Token: 0x04007879 RID: 30841
		[GAttribute24("Charisma")]
		Charisma,
		// Token: 0x0400787A RID: 30842
		[GAttribute24("Memory")]
		Memory,
		// Token: 0x0400787B RID: 30843
		[GAttribute24("MagDrills")]
		MagDrills,
		// Token: 0x0400787C RID: 30844
		[GAttribute24("Pistol")]
		Pistol,
		// Token: 0x0400787D RID: 30845
		[GAttribute24("Revolver")]
		Revolver,
		// Token: 0x0400787E RID: 30846
		[GAttribute24("SMG")]
		SMG,
		// Token: 0x0400787F RID: 30847
		[GAttribute24("Assault")]
		Assault,
		// Token: 0x04007880 RID: 30848
		[GAttribute24("Shotgun")]
		Shotgun,
		// Token: 0x04007881 RID: 30849
		[GAttribute24("Sniper")]
		Sniper,
		// Token: 0x04007882 RID: 30850
		[GAttribute24("LMG")]
		LMG,
		// Token: 0x04007883 RID: 30851
		[GAttribute24("HMG")]
		HMG,
		// Token: 0x04007884 RID: 30852
		[GAttribute24("Launcher")]
		Launcher,
		// Token: 0x04007885 RID: 30853
		[GAttribute24("AttachedLauncher")]
		AttachedLauncher,
		// Token: 0x04007886 RID: 30854
		[GAttribute24("Throwing")]
		Throwing,
		// Token: 0x04007887 RID: 30855
		[GAttribute24("Misc")]
		Misc,
		// Token: 0x04007888 RID: 30856
		[GAttribute24("Melee")]
		Melee,
		// Token: 0x04007889 RID: 30857
		[GAttribute24("DMR")]
		DMR,
		// Token: 0x0400788A RID: 30858
		[GAttribute24("DrawMaster")]
		DrawMaster,
		// Token: 0x0400788B RID: 30859
		[GAttribute24("AimMaster")]
		AimMaster,
		// Token: 0x0400788C RID: 30860
		[GAttribute24("RecoilControl")]
		RecoilControl,
		// Token: 0x0400788D RID: 30861
		[GAttribute24("TroubleShooting")]
		TroubleShooting,
		// Token: 0x0400788E RID: 30862
		[GAttribute24("Sniping")]
		Sniping,
		// Token: 0x0400788F RID: 30863
		[GAttribute24("CovertMovement")]
		CovertMovement,
		// Token: 0x04007890 RID: 30864
		[GAttribute24("ProneMovement")]
		ProneMovement,
		// Token: 0x04007891 RID: 30865
		[GAttribute24("FirstAid")]
		FirstAid,
		// Token: 0x04007892 RID: 30866
		[GAttribute24("FieldMedicine")]
		FieldMedicine,
		// Token: 0x04007893 RID: 30867
		[GAttribute24("Surgery")]
		Surgery,
		// Token: 0x04007894 RID: 30868
		[GAttribute24("LightVests")]
		LightVests,
		// Token: 0x04007895 RID: 30869
		[GAttribute24("HeavyVests")]
		HeavyVests,
		// Token: 0x04007896 RID: 30870
		[GAttribute24("WeaponModding")]
		WeaponModding,
		// Token: 0x04007897 RID: 30871
		[GAttribute24("AdvancedModding")]
		AdvancedModding,
		// Token: 0x04007898 RID: 30872
		[GAttribute24("NightOps")]
		NightOps,
		// Token: 0x04007899 RID: 30873
		[GAttribute24("SilentOps")]
		SilentOps,
		// Token: 0x0400789A RID: 30874
		[GAttribute24("Lockpicking")]
		Lockpicking,
		// Token: 0x0400789B RID: 30875
		[GAttribute24("Search")]
		Search,
		// Token: 0x0400789C RID: 30876
		[GAttribute24("WeaponTreatment")]
		WeaponTreatment,
		// Token: 0x0400789D RID: 30877
		[GAttribute24("Freetrading")]
		Freetrading,
		// Token: 0x0400789E RID: 30878
		[GAttribute24("Auctions")]
		Auctions,
		// Token: 0x0400789F RID: 30879
		[GAttribute24("Cleanoperations")]
		Cleanoperations,
		// Token: 0x040078A0 RID: 30880
		[GAttribute24("Barter")]
		Barter,
		// Token: 0x040078A1 RID: 30881
		[GAttribute24("Shadowconnections")]
		Shadowconnections,
		// Token: 0x040078A2 RID: 30882
		[GAttribute24("Taskperformance")]
		Taskperformance,
		// Token: 0x040078A3 RID: 30883
		[GAttribute24("BearAssaultoperations")]
		BearAssaultoperations,
		// Token: 0x040078A4 RID: 30884
		[GAttribute24("BearAuthority")]
		BearAuthority,
		// Token: 0x040078A5 RID: 30885
		[GAttribute24("BearAksystems")]
		BearAksystems,
		// Token: 0x040078A6 RID: 30886
		[GAttribute24("BearHeavycaliber")]
		BearHeavycaliber,
		// Token: 0x040078A7 RID: 30887
		[GAttribute24("BearRawpower")]
		BearRawpower,
		// Token: 0x040078A8 RID: 30888
		[GAttribute24("UsecArsystems")]
		UsecArsystems,
		// Token: 0x040078A9 RID: 30889
		[GAttribute24("UsecDeepweaponmodding")]
		UsecDeepweaponmodding,
		// Token: 0x040078AA RID: 30890
		[GAttribute24("UsecLongrangeoptics")]
		UsecLongrangeoptics,
		// Token: 0x040078AB RID: 30891
		[GAttribute24("UsecNegotiations")]
		UsecNegotiations,
		// Token: 0x040078AC RID: 30892
		[GAttribute24("UsecTactics")]
		UsecTactics,
		// Token: 0x040078AD RID: 30893
		[GAttribute24("BotReload")]
		BotReload,
		// Token: 0x040078AE RID: 30894
		[GAttribute24("BotSound")]
		BotSound,
		// Token: 0x040078AF RID: 30895
		[GAttribute24("AimDrills")]
		AimDrills,
		// Token: 0x040078B0 RID: 30896
		[GAttribute24("HideoutManagement")]
		HideoutManagement,
		// Token: 0x040078B1 RID: 30897
		[GAttribute24("Crafting")]
		Crafting
	}
}
