using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004F9 RID: 1273
[RequireComponent(typeof(NavMeshObstacle))]
public class NavMeshObstacleWrap : MonoBehaviour
{
	// Token: 0x17000720 RID: 1824
	// (get) Token: 0x06002A0B RID: 10763 RVA: 0x0019296E File Offset: 0x00190B6E
	// (set) Token: 0x06002A0C RID: 10764 RVA: 0x0019297B File Offset: 0x00190B7B
	public bool Carving
	{
		get
		{
			return this.NavMeshObstacle;
		}
		set
		{
			this.NavMeshObstacle.carving = value;
		}
	}

	// Token: 0x04002192 RID: 8594
	public ENavMeshObstacleType Type;

	// Token: 0x04002193 RID: 8595
	public NavMeshObstacle NavMeshObstacle;
}
