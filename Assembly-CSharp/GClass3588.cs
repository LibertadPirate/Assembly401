using System;
using EFT.Game.Spawning;
using Unity.AI.Navigation;
using UnityEngine;

// Token: 0x02001BDC RID: 7132
public abstract class GClass3588
{
	// Token: 0x0600D845 RID: 55365 RVA: 0x005796C8 File Offset: 0x005778C8
	public static SpawnPointMarker TryAddSpawnPointMarker(this GameObject go, SpawnPointParams @params)
	{
		SpawnPointMarker spawnPointMarker = go.GetComponent<SpawnPointMarker>();
		if (spawnPointMarker == null)
		{
			spawnPointMarker = SpawnPointMarker.Create(@params, go);
		}
		else
		{
			go.TryAddSpawnCollider(@params.ColliderParams);
		}
		return spawnPointMarker;
	}

	// Token: 0x0600D846 RID: 55366 RVA: 0x00579700 File Offset: 0x00577900
	public static Collider TryAddSpawnCollider(this GameObject go, ISpawnColliderParams spawnColliderParams)
	{
		Collider collider = go.GetComponent<Collider>();
		if (collider != null)
		{
			go.TryAddNavMeshModifier();
			return collider;
		}
		collider = go.AddSpawnCollider(spawnColliderParams);
		if (collider != null)
		{
			go.TryAddNavMeshModifier();
		}
		return collider;
	}

	// Token: 0x0600D847 RID: 55367 RVA: 0x00579740 File Offset: 0x00577940
	public static Collider AddSpawnCollider(this GameObject go, ISpawnColliderParams spawnColliderParams)
	{
		if (spawnColliderParams is SpawnBoxParams)
		{
			SpawnBoxParams spawnBoxParams = (SpawnBoxParams)spawnColliderParams;
			BoxCollider boxCollider = go.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.center = spawnBoxParams.Center;
			boxCollider.size = spawnBoxParams.Size;
			return boxCollider;
		}
		if (spawnColliderParams is SpawnSphereParams)
		{
			SpawnSphereParams spawnSphereParams = (SpawnSphereParams)spawnColliderParams;
			SphereCollider sphereCollider = go.AddComponent<SphereCollider>();
			sphereCollider.isTrigger = true;
			sphereCollider.center = spawnSphereParams.Center;
			sphereCollider.radius = spawnSphereParams.Radius;
			return sphereCollider;
		}
		Debug.LogError(string.Format("Invalid spawn collider params:{0}", spawnColliderParams));
		return null;
	}

	// Token: 0x0600D848 RID: 55368 RVA: 0x005797C8 File Offset: 0x005779C8
	public static void TryAddNavMeshModifier(this GameObject go)
	{
		NavMeshModifier navMeshModifier = go.GetComponent<NavMeshModifier>();
		if (navMeshModifier == null)
		{
			navMeshModifier = go.AddComponent<NavMeshModifier>();
		}
		navMeshModifier.ignoreFromBuild = true;
	}

	// Token: 0x0600D849 RID: 55369 RVA: 0x005797F4 File Offset: 0x005779F4
	public static ISpawnColliderParams GetSpawnColliderParams(this GameObject go)
	{
		BoxCollider component = go.GetComponent<BoxCollider>();
		if (component != null)
		{
			return new SpawnBoxParams
			{
				Center = component.center,
				Size = component.size
			};
		}
		SphereCollider component2 = go.GetComponent<SphereCollider>();
		if (component2 != null)
		{
			return new SpawnSphereParams
			{
				Center = component2.center,
				Radius = component2.radius
			};
		}
		Debug.LogError("No spawn collider on GameObject:" + go.name);
		return null;
	}
}
