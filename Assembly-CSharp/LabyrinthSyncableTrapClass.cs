using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game.LabyrinthEvent;
using UnityEngine;

// Token: 0x02000E41 RID: 3649
public abstract class LabyrinthSyncableTrapClass
{
	// Token: 0x0600718F RID: 29071 RVA: 0x0044D388 File Offset: 0x0044B588
	public static void InitLabyrinthSyncableTraps(LabyrinthSyncableTrapDataClass trapsData)
	{
		TrapSyncable[] source = LocationScene.GetAllObjects<ISyncAble>(false).OfType<TrapSyncable>().ToArray<TrapSyncable>();
		TrapSyncable[] traps = source.Where(new Func<TrapSyncable, bool>(LabyrinthSyncableTrapClass.Class996.class996_0.method_0)).ToArray<TrapSyncable>();
		TrapSyncable[] traps2 = source.Where(new Func<TrapSyncable, bool>(LabyrinthSyncableTrapClass.Class996.class996_0.method_1)).ToArray<TrapSyncable>();
		LabyrinthSyncableTrapClass.smethod_0(trapsData.MinTrapDoors, trapsData.MaxTrapDoors, traps2, true);
		LabyrinthSyncableTrapClass.smethod_0(trapsData.MinBarbedWires, trapsData.MaxBarbedWires, traps, false);
	}

	// Token: 0x06007190 RID: 29072 RVA: 0x0044D420 File Offset: 0x0044B620
	public static void smethod_0(int minTraps, int maxTraps, TrapSyncable[] traps, bool inverseActive = false)
	{
		int minInclusive = Mathf.Min(minTraps, traps.Length);
		int maxExclusive = Mathf.Min(maxTraps, traps.Length);
		int num = UnityEngine.Random.Range(minInclusive, maxExclusive);
		TrapSyncable[] array = traps.Randomize<TrapSyncable>().ToArray<TrapSyncable>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(inverseActive ? (i >= num) : (i < num));
		}
	}

	// Token: 0x0200281D RID: 10269
	[CompilerGenerated]
	[Serializable]
	public class Class996
	{
		// Token: 0x06011EF9 RID: 73465 RVA: 0x0023AF91 File Offset: 0x00239191
		public bool method_0(TrapSyncable x)
		{
			return x.TrapType == ETrapType.BarbedWire;
		}

		// Token: 0x06011EFA RID: 73466 RVA: 0x0023AF9C File Offset: 0x0023919C
		public bool method_1(TrapSyncable x)
		{
			return x.TrapType == ETrapType.TrapDoor;
		}

		// Token: 0x0400E743 RID: 59203
		public static readonly LabyrinthSyncableTrapClass.Class996 class996_0 = new LabyrinthSyncableTrapClass.Class996();

		// Token: 0x0400E744 RID: 59204
		public static Func<TrapSyncable, bool> func_0;

		// Token: 0x0400E745 RID: 59205
		public static Func<TrapSyncable, bool> func_1;
	}
}
