using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.SynchronizableObjects;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200024B RID: 587
public class DebugMinePlanter : MonoBehaviour
{
	// Token: 0x06000E7A RID: 3706 RVA: 0x0017F617 File Offset: 0x0017D817
	public void DoPlant()
	{
		this.method_0(base.transform.position);
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x002A210C File Offset: 0x002A030C
	public void method_0(Vector3 pos)
	{
		NavMeshHit navMeshHit;
		if (Singleton<BotEventHandler>.Instance != null && NavMesh.SamplePosition(pos, out navMeshHit, 3f, -1))
		{
			Vector3 position = navMeshHit.position;
			GameWorld instance = Singleton<GameWorld>.Instance;
			if (instance != null)
			{
				TripwireSynchronizableObject throwWeap = (TripwireSynchronizableObject)instance.SynchronizableObjectLogicProcessor.TakeFromPool(SynchronizableObjectType.Tripwire);
				Singleton<BotEventHandler>.Instance.PlantTripwire(throwWeap, position);
				Debug.DrawLine(position, position + Vector3.up * 20f, Color.green, 10f);
				return;
			}
		}
		Debug.DrawLine(pos, pos + Vector3.up * 20f, Color.red, 10f);
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x002A21B0 File Offset: 0x002A03B0
	public void MassRndPlant()
	{
		Vector3 position = base.transform.position;
		for (int i = 0; i < this.MassPlantCount; i++)
		{
			float b = this.MassPlantRad * 0.5f;
			float num = GClass856.Random(0f, b) * (float)GClass856.RandomSing();
			float num2 = GClass856.Random(0f, b) * (float)GClass856.RandomSing();
			position = new Vector3(num + position.x, 0f, num2 + position.z);
			this.method_0(position);
		}
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x0017F62A File Offset: 0x0017D82A
	public void Awake()
	{
		this.ibotGame_0 = null;
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x002A2234 File Offset: 0x002A0434
	public void Update()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.ibotGame_0 != null)
		{
			return;
		}
		this.ibotGame_0 = Singleton<IBotGame>.Instance;
		if (this.ibotGame_0 != null)
		{
			this.ibotGame_0.BotsController.PlantedMines.OnAdd += this.method_2;
			this.ibotGame_0.BotsController.PlantedMines.OnRemove += this.method_1;
		}
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x0017F633 File Offset: 0x0017D833
	public void method_1(TripwireSynchronizableObject objmine, PlantedMineAIInfo aimineinfo)
	{
		this.dictionary_0.Remove(objmine);
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x0017F642 File Offset: 0x0017D842
	public void method_2(TripwireSynchronizableObject objmine, PlantedMineAIInfo aimineinfo)
	{
		this.dictionary_0.Add(objmine, aimineinfo);
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x0017F651 File Offset: 0x0017D851
	public void Clear()
	{
		this.dictionary_0 = new Dictionary<TripwireSynchronizableObject, PlantedMineAIInfo>();
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x002A22A8 File Offset: 0x002A04A8
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(base.transform.position, Vector3.one * 1f);
		Gizmos.DrawWireSphere(base.transform.position, this.MassPlantRad);
		Gizmos.color = Color.white;
		foreach (KeyValuePair<TripwireSynchronizableObject, PlantedMineAIInfo> keyValuePair in this.dictionary_0)
		{
			Vector3 pos = keyValuePair.Value.Pos;
			Gizmos.DrawSphere(pos, 0.1f);
			Gizmos.DrawWireSphere(pos, 0.12f);
			Gizmos.DrawWireSphere(pos, 0.13f);
		}
	}

	// Token: 0x04000C5E RID: 3166
	private IBotGame ibotGame_0;

	// Token: 0x04000C5F RID: 3167
	public int MassPlantCount = 10;

	// Token: 0x04000C60 RID: 3168
	public float MassPlantRad = 20f;

	// Token: 0x04000C61 RID: 3169
	private Dictionary<TripwireSynchronizableObject, PlantedMineAIInfo> dictionary_0 = new Dictionary<TripwireSynchronizableObject, PlantedMineAIInfo>();
}
