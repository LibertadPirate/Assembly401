using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020002A5 RID: 677
public class BotNearDoorData : GClass429
{
	// Token: 0x060012A7 RID: 4775 RVA: 0x001822F3 File Offset: 0x001804F3
	public BotNearDoorData([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x00182307 File Offset: 0x00180507
	public void Activate()
	{
		this.Update();
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x0018230F File Offset: 0x0018050F
	public void Update()
	{
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x00182311 File Offset: 0x00180511
	public List<NavMeshDoorLink> CurrentDoorLinks()
	{
		if (this.BotOwner_0.VoxelesPersonalData.CurVoxel == null)
		{
			return this.StubLinks;
		}
		return this.BotOwner_0.VoxelesPersonalData.CurVoxel.DoorLinks;
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x002B389C File Offset: 0x002B1A9C
	public NavMeshDoorLink GetNearestDoor()
	{
		List<NavMeshDoorLink> list = this.CurrentDoorLinks();
		NavMeshDoorLink result = null;
		float num = 4f;
		for (int i = 0; i < list.Count; i++)
		{
			NavMeshDoorLink navMeshDoorLink = list[i];
			float sqrMagnitude = (navMeshDoorLink.transform.position - this.BotOwner_0.Transform.position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = navMeshDoorLink;
			}
		}
		return result;
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x002B390C File Offset: 0x002B1B0C
	public void DrawGizmosSelected()
	{
		foreach (NavMeshDoorLink navMeshDoorLink in this.CurrentDoorLinks())
		{
			Gizmos.color = Color.white;
			Gizmos.DrawLine(navMeshDoorLink.MidClose, this.BotOwner_0.MyHead.position);
		}
	}

	// Token: 0x04000E95 RID: 3733
	public float RecentlyClosedDoorCheckTime;

	// Token: 0x04000E96 RID: 3734
	[NonSerialized]
	public List<NavMeshDoorLink> StubLinks = new List<NavMeshDoorLink>();
}
