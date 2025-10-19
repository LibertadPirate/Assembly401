using System;
using Comfort.Common;
using EFT.MovingPlatforms;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000472 RID: 1138
[RequireComponent(typeof(NavMeshObstacle))]
public class TrainNavMeshCutter : MonoBehaviour
{
	// Token: 0x0600252E RID: 9518 RVA: 0x0018FA26 File Offset: 0x0018DC26
	public void Awake()
	{
		this.navMeshObstacle_0 = base.GetComponent<NavMeshObstacle>();
		this.navMeshObstacle_0.carving = false;
	}

	// Token: 0x0600252F RID: 9519 RVA: 0x0018FA40 File Offset: 0x0018DC40
	public void Start()
	{
		if (!Singleton<BotEventHandler>.Instantiated)
		{
			Singleton<BotEventHandler>.Instance = new BotEventHandler();
		}
		this.botEventHandler = Singleton<BotEventHandler>.Instance;
		this.botEventHandler.OnTrainCome += this.method_0;
	}

	// Token: 0x06002530 RID: 9520 RVA: 0x0018FA75 File Offset: 0x0018DC75
	public void OnDestroy()
	{
		this.botEventHandler.OnTrainCome -= this.method_0;
	}

	// Token: 0x06002531 RID: 9521 RVA: 0x0018FA8E File Offset: 0x0018DC8E
	public void method_0(Locomotive.ETravelState obj)
	{
		if (obj == this.CarvingOn)
		{
			this.navMeshObstacle_0.carving = true;
			return;
		}
		if (obj == this.CarvingOff)
		{
			this.navMeshObstacle_0.carving = false;
		}
	}

	// Token: 0x04001A54 RID: 6740
	public Locomotive.ETravelState CarvingOn = Locomotive.ETravelState.OnRouteToDestination;

	// Token: 0x04001A55 RID: 6741
	public Locomotive.ETravelState CarvingOff = Locomotive.ETravelState.OnRouteToDestination;

	// Token: 0x04001A56 RID: 6742
	private BotEventHandler botEventHandler;

	// Token: 0x04001A57 RID: 6743
	private NavMeshObstacle navMeshObstacle_0;
}
