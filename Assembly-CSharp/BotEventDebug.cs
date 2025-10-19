using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

// Token: 0x0200056C RID: 1388
public class BotEventDebug : MonoBehaviour
{
	// Token: 0x06002CCE RID: 11470 RVA: 0x00328510 File Offset: 0x00326710
	public void PlaySound()
	{
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.PlaySound(null, base.transform.position, this.Power, AISoundType.gun);
		}
	}

	// Token: 0x06002CCF RID: 11471 RVA: 0x00328540 File Offset: 0x00326740
	public void ArtilleryStart()
	{
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.ArtilleryStart(base.transform.position, this.Power, this.ArtilleryDuration);
		}
	}

	// Token: 0x06002CD0 RID: 11472 RVA: 0x00194857 File Offset: 0x00192A57
	public void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, this.Power);
	}

	// Token: 0x06002CD1 RID: 11473 RVA: 0x00328574 File Offset: 0x00326774
	public void DoTest()
	{
		List<Transform> list = new List<Transform>();
		foreach (object obj in base.transform)
		{
			Transform item = (Transform)obj;
			list.Add(item);
		}
		if (list.Count < 2)
		{
			return;
		}
		Transform transform = list[0];
		Transform transform2 = list[1];
		Debug.Log("Magnitude is:" + (transform.position - transform2.position).magnitude.ToString());
	}

	// Token: 0x06002CD2 RID: 11474 RVA: 0x00328628 File Offset: 0x00326828
	public void FindClosestsPoint()
	{
		AICoversData aicoversData = AICoversData.CreateOrFind(false);
		if (aicoversData.RestoreData())
		{
			this.Selected = aicoversData.GetClosest(base.transform.position);
		}
	}

	// Token: 0x06002CD3 RID: 11475 RVA: 0x0032865C File Offset: 0x0032685C
	public void DrawRecursieveConnects(int maxDeep)
	{
		if (this.Selected == null)
		{
			Debug.LogError("seelcted null");
			return;
		}
		HashSet<GroupPoint> hashSet = new HashSet<GroupPoint>();
		hashSet.Add(this.Selected);
		this.method_0(this.Selected, hashSet, 0, maxDeep);
	}

	// Token: 0x06002CD4 RID: 11476 RVA: 0x003286A0 File Offset: 0x003268A0
	public void method_0(GroupPoint selected, HashSet<GroupPoint> drawed, int deep, int maxDeep)
	{
		if (deep >= maxDeep)
		{
			return;
		}
		foreach (GroupPointWay groupPointWay in selected.NeighbourhoodsWays)
		{
			GroupPoint target = groupPointWay.Target;
			if (!drawed.Contains(target))
			{
				drawed.Add(target);
				Debug.DrawLine(selected.Position + this.vector3_0, target.Position + this.vector3_1, Color.green, 4f);
				this.method_0(target, drawed, deep + 1, maxDeep);
			}
		}
	}

	// Token: 0x040023F4 RID: 9204
	public float Power = 10f;

	// Token: 0x040023F5 RID: 9205
	public float ArtilleryDuration = 10f;

	// Token: 0x040023F6 RID: 9206
	public bool CanBeUsed = true;

	// Token: 0x040023F7 RID: 9207
	public GroupPoint Selected;

	// Token: 0x040023F8 RID: 9208
	private Vector3 vector3_0 = new Vector3(0f, 0.5f);

	// Token: 0x040023F9 RID: 9209
	private Vector3 vector3_1 = new Vector3(0f, 0.3f);
}
