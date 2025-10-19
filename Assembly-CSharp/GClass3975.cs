using System;
using System.Collections.Generic;
using EFT;
using EFT.AssetsManager;
using EFT.Interactive;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020020F0 RID: 8432
public class GClass3975
{
	// Token: 0x060107CD RID: 67533 RVA: 0x0062E938 File Offset: 0x0062CB38
	public static Type GetAssetPoolObjectType(ResourceType resourceType)
	{
		Type typeFromHandle;
		if (!GClass3975.AssetPoolObjectTypes.TryGetValue(resourceType, out typeFromHandle))
		{
			Debug.LogErrorFormat("AssetPoolObjectTypes doesn't contain {0}", new object[]
			{
				resourceType
			});
			typeFromHandle = typeof(AssetPoolObject);
		}
		return typeFromHandle;
	}

	// Token: 0x060107CE RID: 67534 RVA: 0x0062E97C File Offset: 0x0062CB7C
	public static bool IsGameObjectActiveInPool(Type poolObjectType)
	{
		return poolObjectType == typeof(PlayerPoolObject) || poolObjectType.IsSubclassOf(typeof(PlayerPoolObject)) || poolObjectType == typeof(WeaponPrefab) || poolObjectType.IsSubclassOf(typeof(WeaponPrefab));
	}

	// Token: 0x0400CB05 RID: 51973
	public static GClass3975.GStruct454[] ComponentsToAdd = new GClass3975.GStruct454[]
	{
		new GClass3975.GStruct454
		{
			Type = typeof(ObservedLootItem),
			ResourseTypeMask = (ResourceType.Ammo | ResourceType.Weapon | ResourceType.Magazine | ResourceType.Item | ResourceType.WeaponModItem | ResourceType.StationaryWeaponMagazine),
			AddInLocalGame = true,
			AddInOnlineGame = true
		}
	};

	// Token: 0x0400CB06 RID: 51974
	public static Dictionary<ResourceType, Type> AssetPoolObjectTypes = new Dictionary<ResourceType, Type>
	{
		{
			ResourceType.Ammo,
			typeof(AmmoPoolObject)
		},
		{
			ResourceType.Weapon,
			typeof(WeaponPrefab)
		},
		{
			ResourceType.Magazine,
			typeof(MagazineInHandsVisualController)
		},
		{
			ResourceType.StationaryWeaponMagazine,
			typeof(MagVisualController)
		},
		{
			ResourceType.UsablePrefab,
			typeof(UsableHandsPrefab)
		},
		{
			ResourceType.Player,
			typeof(PlayerPoolObject)
		},
		{
			ResourceType.SynchronizableObject,
			typeof(SynchronizableObject)
		},
		{
			ResourceType.Item,
			typeof(AssetPoolObject)
		},
		{
			ResourceType.WeaponModItem,
			typeof(WeaponModPoolObject)
		},
		{
			ResourceType.Other,
			typeof(AssetPoolObject)
		}
	};

	// Token: 0x02003871 RID: 14449
	public struct GStruct454
	{
		// Token: 0x060157E8 RID: 88040 RVA: 0x00261EA2 File Offset: 0x002600A2
		public bool Suited(ResourceType type, PoolManagerClass.AssemblyType assemblyType)
		{
			return (this.ResourseTypeMask & type) != (ResourceType)0 && ((assemblyType == PoolManagerClass.AssemblyType.Local && this.AddInLocalGame) || (assemblyType == PoolManagerClass.AssemblyType.Online && this.AddInOnlineGame) || assemblyType == PoolManagerClass.AssemblyType.Nevermind);
		}

		// Token: 0x0401241E RID: 74782
		public Type Type;

		// Token: 0x0401241F RID: 74783
		public ResourceType ResourseTypeMask;

		// Token: 0x04012420 RID: 74784
		public bool AddInLocalGame;

		// Token: 0x04012421 RID: 74785
		public bool AddInOnlineGame;
	}
}
