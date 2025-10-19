using System;
using System.Collections.Generic;
using EFT.NextObservedPlayer;
using JetBrains.Annotations;

// Token: 0x0200175C RID: 5980
public class GClass2900 : List<ICommandMessage>, GInterface382
{
	// Token: 0x0600BBFF RID: 48127 RVA: 0x001F47E3 File Offset: 0x001F29E3
	public static GClass2900 CreateInstance()
	{
		return new GClass2900(128);
	}

	// Token: 0x0600BC00 RID: 48128 RVA: 0x001F47EF File Offset: 0x001F29EF
	public GClass2900()
	{
	}

	// Token: 0x0600BC01 RID: 48129 RVA: 0x001F47F7 File Offset: 0x001F29F7
	public GClass2900([NotNull] IEnumerable<ICommandMessage> collection) : base(collection)
	{
	}

	// Token: 0x0600BC02 RID: 48130 RVA: 0x001F4800 File Offset: 0x001F2A00
	public GClass2900(int capacity) : base(capacity)
	{
	}

	// Token: 0x0600BC03 RID: 48131 RVA: 0x0052D994 File Offset: 0x0052BB94
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)base.Count);
		foreach (ICommandMessage commandMessage in this)
		{
			writer.WriteByte((byte)commandMessage.Type);
			commandMessage.Serialize(writer);
		}
	}

	// Token: 0x0600BC04 RID: 48132 RVA: 0x0052DA00 File Offset: 0x0052BC00
	public void Deserialize(EFTReaderClass reader)
	{
		byte b = reader.ReadByte();
		for (int i = 0; i < (int)b; i++)
		{
			ICommandMessage command = GClass2902.GetCommand((CommandMessageType)reader.ReadByte());
			command.Deserialize(reader);
			base.Add(command);
		}
	}

	// Token: 0x0600BC05 RID: 48133 RVA: 0x0052DA3C File Offset: 0x0052BC3C
	public GClass2900 Clone()
	{
		GClass2900 instance = GClass2901.GetInstance();
		foreach (ICommandMessage commandMessage in this)
		{
			instance.Add(commandMessage.CloneCommand());
		}
		return instance;
	}

	// Token: 0x04009641 RID: 38465
	[NonSerialized]
	public const int Int_0 = 128;

	// Token: 0x04009642 RID: 38466
	public static Dictionary<CommandMessageType, Func<ICommandMessage>> CommandsCreationFuncs = new Dictionary<CommandMessageType, Func<ICommandMessage>>
	{
		{
			CommandMessageType.Phrase,
			new Func<ICommandMessage>(GClass2824.CreateInstance)
		},
		{
			CommandMessageType.SkillParameters,
			new Func<ICommandMessage>(GClass2836.CreateInstance)
		},
		{
			CommandMessageType.Temperature,
			new Func<ICommandMessage>(GClass2843.CreateInstance)
		},
		{
			CommandMessageType.HealthStatus,
			new Func<ICommandMessage>(GClass2816.CreateInstance)
		},
		{
			CommandMessageType.MedEffectStatus,
			new Func<ICommandMessage>(GClass2822.CreateInstance)
		},
		{
			CommandMessageType.MedEffectResource,
			new Func<ICommandMessage>(GClass2821.CreateInstance)
		},
		{
			CommandMessageType.PhysicalParameters,
			new Func<ICommandMessage>(GClass2825.CreateInstance)
		},
		{
			CommandMessageType.VoIP,
			new Func<ICommandMessage>(GClass2849.CreateInstance)
		},
		{
			CommandMessageType.SoundDamageInfo,
			new Func<ICommandMessage>(GClass2837.CreateInstance)
		},
		{
			CommandMessageType.HeadDeviceInfo,
			new Func<ICommandMessage>(GClass2814.CreateInstance)
		},
		{
			CommandMessageType.EffectOnPlayer,
			new Func<ICommandMessage>(GClass2810.CreateInstance)
		},
		{
			CommandMessageType.DoorUnlockInteraction,
			new Func<ICommandMessage>(GClass2808.CreateInstance)
		},
		{
			CommandMessageType.DoorBreachInteraction,
			new Func<ICommandMessage>(GClass2807.CreateInstance)
		},
		{
			CommandMessageType.BtrGoInInteraction,
			new Func<ICommandMessage>(GClass2801.CreateInstance)
		},
		{
			CommandMessageType.BtrGoOutInteraction,
			new Func<ICommandMessage>(GClass2802.CreateInstance)
		},
		{
			CommandMessageType.SetHands,
			new Func<ICommandMessage>(GClass2830.CreateInstance)
		},
		{
			CommandMessageType.ShotFirearm,
			new Func<ICommandMessage>(GClass2835.CreateInstance)
		},
		{
			CommandMessageType.DryShotFirearm,
			new Func<ICommandMessage>(GClass2809.CreateInstance)
		},
		{
			CommandMessageType.FlareShotFirearm,
			new Func<ICommandMessage>(GClass2811.CreateInstance)
		},
		{
			CommandMessageType.SwingGrenade,
			new Func<ICommandMessage>(GClass2840.CreateInstance)
		},
		{
			CommandMessageType.ThrowGrenade,
			new Func<ICommandMessage>(GClass2841.CreateInstance)
		},
		{
			CommandMessageType.Gesture,
			new Func<ICommandMessage>(GClass2813.CreateInstance)
		},
		{
			CommandMessageType.Pickup,
			new Func<ICommandMessage>(GClass2826.CreateInstance)
		},
		{
			CommandMessageType.ArmorChangedInfo,
			new Func<ICommandMessage>(GClass2800.CreateInstance)
		},
		{
			CommandMessageType.ArmorDurabilityChanged,
			new Func<ICommandMessage>(GClass2799.CreateInstance)
		},
		{
			CommandMessageType.EquipChanged,
			new Func<ICommandMessage>(GClass2803.CreateInstance)
		},
		{
			CommandMessageType.Fold,
			new Func<ICommandMessage>(GClass2812.CreateInstance)
		},
		{
			CommandMessageType.SingleBarrelReloadStart,
			new Func<ICommandMessage>(GClass2886.CreateInstance)
		},
		{
			CommandMessageType.SetChamberState,
			new Func<ICommandMessage>(GClass2883.CreateInstance)
		},
		{
			CommandMessageType.ExamineWeapon,
			new Func<ICommandMessage>(GClass2862.CreateInstance)
		},
		{
			CommandMessageType.ChangeFireMode,
			new Func<ICommandMessage>(GClass2857.CreateInstance)
		},
		{
			CommandMessageType.ReloadExternalMagazine,
			new Func<ICommandMessage>(GClass2876.CreateInstance)
		},
		{
			CommandMessageType.SetExternalMagazineState,
			new Func<ICommandMessage>(GClass2884.CreateInstance)
		},
		{
			CommandMessageType.Rechamber,
			new Func<ICommandMessage>(GClass2874.CreateInstance)
		},
		{
			CommandMessageType.LoadAmmoToChamber,
			new Func<ICommandMessage>(GClass2867.CreateInstance)
		},
		{
			CommandMessageType.LoadAmmoToCamora,
			new Func<ICommandMessage>(GClass2866.CreateInstance)
		},
		{
			CommandMessageType.Malfunction,
			new Func<ICommandMessage>(GClass2870.CreateInstance)
		},
		{
			CommandMessageType.RepairMalfunction,
			new Func<ICommandMessage>(GClass2880.CreateInstance)
		},
		{
			CommandMessageType.DischargeChamber,
			new Func<ICommandMessage>(GClass2860.CreateInstance)
		},
		{
			CommandMessageType.DischargeAmmoFromCamora,
			new Func<ICommandMessage>(GClass2859.CreateInstance)
		},
		{
			CommandMessageType.ReloadInternalMagazine,
			new Func<ICommandMessage>(GClass2877.CreateInstance)
		},
		{
			CommandMessageType.IdleStateSync,
			new Func<ICommandMessage>(GClass2863.CreateInstance)
		},
		{
			CommandMessageType.InventoryOpenStatus,
			new Func<ICommandMessage>(GClass2865.CreateInstance)
		},
		{
			CommandMessageType.Aiming,
			new Func<ICommandMessage>(GClass2854.CreateInstance)
		},
		{
			CommandMessageType.BoltActionReloadAfterFire,
			new Func<ICommandMessage>(GClass2855.CreateInstance)
		},
		{
			CommandMessageType.SetAnimationLayerWeight,
			new Func<ICommandMessage>(GClass2829.CreateInstance)
		},
		{
			CommandMessageType.Interact,
			new Func<ICommandMessage>(GClass2817.CreateInstance)
		},
		{
			CommandMessageType.MeleeAttack,
			new Func<ICommandMessage>(GClass2871.CreateInstance)
		},
		{
			CommandMessageType.BreakMeleeCombo,
			new Func<ICommandMessage>(GClass2856.CreateInstance)
		},
		{
			CommandMessageType.CompassState,
			new Func<ICommandMessage>(GClass2805.CreateInstance)
		},
		{
			CommandMessageType.RadioTransmitterStatus,
			new Func<ICommandMessage>(GClass2873.CreateInstance)
		},
		{
			CommandMessageType.HeadGearToggle,
			new Func<ICommandMessage>(GClass2815.CreateInstance)
		},
		{
			CommandMessageType.TacticalModeToggle,
			new Func<ICommandMessage>(GClass2842.CreateInstance)
		},
		{
			CommandMessageType.ScopeModeToggle,
			new Func<ICommandMessage>(GClass2828.CreateInstance)
		},
		{
			CommandMessageType.ModChanged,
			new Func<ICommandMessage>(GClass2804.CreateInstance)
		},
		{
			CommandMessageType.SetStationaryWeapon,
			new Func<ICommandMessage>(GClass2832.CreateInstance)
		},
		{
			CommandMessageType.ReloadCylinderMagazine,
			new Func<ICommandMessage>(GClass2875.CreateInstance)
		},
		{
			CommandMessageType.AbortReloadCylinderMagazine,
			new Func<ICommandMessage>(GClass2853.CreateInstance)
		},
		{
			CommandMessageType.SyncCylinderMagazine,
			new Func<ICommandMessage>(GClass2887.CreateInstance)
		},
		{
			CommandMessageType.CylinderCamoraIndex,
			new Func<ICommandMessage>(GClass2858.CreateInstance)
		},
		{
			CommandMessageType.RollCylinder,
			new Func<ICommandMessage>(GClass2881.CreateInstance)
		},
		{
			CommandMessageType.InsertMagazine,
			new Func<ICommandMessage>(GClass2864.CreateInstance)
		},
		{
			CommandMessageType.SyncStationaryMagazine,
			new Func<ICommandMessage>(GClass2888.CreateInstance)
		},
		{
			CommandMessageType.PullOutMagazine,
			new Func<ICommandMessage>(GClass2872.CreateInstance)
		},
		{
			CommandMessageType.MagAndChamberState,
			new Func<ICommandMessage>(GClass2869.CreateInstance)
		},
		{
			CommandMessageType.ToggleUnderbarrel,
			new Func<ICommandMessage>(GClass2889.CreateInstance)
		},
		{
			CommandMessageType.UnderbarrelShot,
			new Func<ICommandMessage>(GClass2847.CreateInstance)
		},
		{
			CommandMessageType.UnderbarrelReload,
			new Func<ICommandMessage>(GClass2891.CreateInstance)
		},
		{
			CommandMessageType.UnderbarrelRangeValue,
			new Func<ICommandMessage>(GClass2890.CreateInstance)
		},
		{
			CommandMessageType.LoadAmmoToUnderbarrel,
			new Func<ICommandMessage>(GClass2868.CreateInstance)
		},
		{
			CommandMessageType.DischargeAmmoFromUnderbarrel,
			new Func<ICommandMessage>(GClass2861.CreateInstance)
		},
		{
			CommandMessageType.ThrowPatronAsLoot,
			new Func<ICommandMessage>(GClass2844.CreateInstance)
		},
		{
			CommandMessageType.ReloadInternalMagWithOpenBolt,
			new Func<ICommandMessage>(GClass2878.CreateInstance)
		},
		{
			CommandMessageType.SetAbortReloadInternalMagWithOpenBolt,
			new Func<ICommandMessage>(GClass2882.CreateInstance)
		},
		{
			CommandMessageType.SetFinishReloadInternalMagWithOpenBolt,
			new Func<ICommandMessage>(GClass2885.CreateInstance)
		},
		{
			CommandMessageType.ReloadMultiBarrelWeapon,
			new Func<ICommandMessage>(GClass2879.CreateInstance)
		},
		{
			CommandMessageType.StartSearchContent,
			new Func<ICommandMessage>(GClass2838.CreateInstance)
		},
		{
			CommandMessageType.StopSearchContent,
			new Func<ICommandMessage>(GClass2839.CreateInstance)
		},
		{
			CommandMessageType.SetVoiceMuffledStatus,
			new Func<ICommandMessage>(GClass2834.CreateInstance)
		},
		{
			CommandMessageType.SetLeftStance,
			new Func<ICommandMessage>(GClass2831.CreateInstance)
		},
		{
			CommandMessageType.SetUnderRoofStatus,
			new Func<ICommandMessage>(GClass2833.CreateInstance)
		},
		{
			CommandMessageType.Vaulting,
			new Func<ICommandMessage>(GClass2848.CreateInstance)
		},
		{
			CommandMessageType.Interaction,
			new Func<ICommandMessage>(GClass2818.CreateInstance)
		},
		{
			CommandMessageType.InventoryInteraction,
			new Func<ICommandMessage>(GClass2819.CreateInstance)
		},
		{
			CommandMessageType.Mounting,
			new Func<ICommandMessage>(GClass2823.CreateInstance)
		},
		{
			CommandMessageType.ToggleBipod,
			new Func<ICommandMessage>(GClass2845.CreateInstance)
		},
		{
			CommandMessageType.TripwireSoundInteraction,
			new Func<ICommandMessage>(GClass2846.CreateInstance)
		},
		{
			CommandMessageType.ZombieAlert,
			new Func<ICommandMessage>(GClass2850.CreateInstance)
		},
		{
			CommandMessageType.ZombieLost,
			new Func<ICommandMessage>(GClass2851.CreateInstance)
		},
		{
			CommandMessageType.ZombieMeleeAttack,
			new Func<ICommandMessage>(GClass2892.CreateInstance)
		},
		{
			CommandMessageType.ZombieSetTurnDelta,
			new Func<ICommandMessage>(GClass2852.CreateInstance)
		},
		{
			CommandMessageType.LaunchRocket,
			new Func<ICommandMessage>(GClass2827.CreateInstance)
		},
		{
			CommandMessageType.LeftHandInfo,
			new Func<ICommandMessage>(GClass2820.CreateInstance)
		}
	};
}
