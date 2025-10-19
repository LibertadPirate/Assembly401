using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001D3F RID: 7487
public abstract class LayerMasksDataAbstractClass
{
	// Token: 0x0600E52B RID: 58667 RVA: 0x005A76BC File Offset: 0x005A58BC
	public static LayerMask smethod_0(string[] layers)
	{
		int num = 0;
		foreach (string layerName in layers)
		{
			num |= 1 << LayerMask.NameToLayer(layerName);
		}
		return num;
	}

	// Token: 0x0600E52D RID: 58669 RVA: 0x0021062E File Offset: 0x0020E82E
	public static void Warmup()
	{
		RuntimeHelpers.RunClassConstructor(typeof(LayerMasksDataAbstractClass).TypeHandle);
	}

	// Token: 0x0400ACF4 RID: 44276
	public const float PENETRATION_RICOCHET_PENALTY = 0.5f;

	// Token: 0x0400ACF5 RID: 44277
	public const float DAMAGE_RICOCHET_PENALTY = 0.5f;

	// Token: 0x0400ACF6 RID: 44278
	public const float CHANCE_RICOCHET_PENALTY = 0.2f;

	// Token: 0x0400ACF7 RID: 44279
	public const float SPEED_RICOCHET_PENALTY = 0.7f;

	// Token: 0x0400ACF8 RID: 44280
	public const float PENETRATION_FRAGMENTATION_PENALTY = 0.5f;

	// Token: 0x0400ACF9 RID: 44281
	public const float DAMAGE_FRAGMENTATION_PENALTY = 0.5f;

	// Token: 0x0400ACFA RID: 44282
	public const float CHANCE_FRAGMENTATION_PENALTY = 0.2f;

	// Token: 0x0400ACFB RID: 44283
	public const float SPEED_FRAGMENTATION_PENALTY = 0.7f;

	// Token: 0x0400ACFC RID: 44284
	public const float CHANCE_PENETRATION_PENALTY = 0.2f;

	// Token: 0x0400ACFD RID: 44285
	public const float CHANCE_DEVIATION_PENALTY = 0.08f;

	// Token: 0x0400ACFE RID: 44286
	public const float SPEED_PENETRATION_PENALTY = 0.8f;

	// Token: 0x0400ACFF RID: 44287
	[NonSerialized]
	public static string[] String_0 = new string[]
	{
		"Water",
		"Terrain",
		"HighPolyCollider",
		"TransparentCollider"
	};

	// Token: 0x0400AD00 RID: 44288
	[NonSerialized]
	public static string[] String_1 = new string[]
	{
		"Deadbody"
	};

	// Token: 0x0400AD01 RID: 44289
	[NonSerialized]
	public static string[] String_2 = new string[]
	{
		"HitCollider"
	};

	// Token: 0x0400AD02 RID: 44290
	[NonSerialized]
	public static string[] String_3 = new string[]
	{
		"PlayerSpiritAura"
	};

	// Token: 0x0400AD03 RID: 44291
	public static LayerMask StaticObjectsHitMask = LayerMasksDataAbstractClass.smethod_0(LayerMasksDataAbstractClass.String_0);

	// Token: 0x0400AD04 RID: 44292
	public static LayerMask HitMask = LayerMasksDataAbstractClass.smethod_0(LayerMasksDataAbstractClass.String_0.Concat(LayerMasksDataAbstractClass.String_1.Concat(LayerMasksDataAbstractClass.String_2)).ToArray<string>());

	// Token: 0x0400AD05 RID: 44293
	public static LayerMask SpiritHitMask = LayerMasksDataAbstractClass.smethod_0(LayerMasksDataAbstractClass.String_3);

	// Token: 0x0400AD06 RID: 44294
	public static LayerMask SpiritHitMaskSecondPass = LayerMasksDataAbstractClass.smethod_0(LayerMasksDataAbstractClass.String_2);

	// Token: 0x0400AD07 RID: 44295
	public static LayerMask PlayerLayer = LayerMask.NameToLayer("Player");

	// Token: 0x0400AD08 RID: 44296
	public static LayerMask PlayerSpiritAuraLayer = LayerMask.NameToLayer("PlayerSpiritAura");

	// Token: 0x0400AD09 RID: 44297
	public static LayerMask PlayerSpiritAuraLayerMask = 1 << LayerMasksDataAbstractClass.PlayerSpiritAuraLayer;

	// Token: 0x0400AD0A RID: 44298
	public static LayerMask PlayerMask = LayerMasksDataAbstractClass.smethod_0(new string[]
	{
		"Player"
	});
}
