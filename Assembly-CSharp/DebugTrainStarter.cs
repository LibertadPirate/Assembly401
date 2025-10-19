using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.MovingPlatforms;
using UnityEngine;

// Token: 0x020001F3 RID: 499
public class DebugTrainStarter : MonoBehaviour, IPhysicsTrigger
{
	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0017D712 File Offset: 0x0017B912
	public string Description { get; }

	// Token: 0x06000BBA RID: 3002 RVA: 0x0017D71A File Offset: 0x0017B91A
	public void Awake()
	{
		this.GameObject.SetActive(this.TrainComeAction);
		base.gameObject.layer = LayerMask.NameToLayer("Triggers");
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x002968C8 File Offset: 0x00294AC8
	public void OnTriggerEnter(Collider other)
	{
		Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(other);
		if (playerByCollider == null)
		{
			return;
		}
		if (playerByCollider.AIData == null)
		{
			return;
		}
		if (!playerByCollider.AIData.IsAI)
		{
			BotEventHandler instance = Singleton<BotEventHandler>.Instance;
			if (instance != null)
			{
				Debug.LogError("DEBUG EVENT: TrainCome:" + this.TrainComeAction.ToString());
				Locomotive.ETravelState val = this.TrainComeAction ? Locomotive.ETravelState.OnRouteToDestination : Locomotive.ETravelState.OnRouteBack;
				instance.TrainCome(val);
				this.TrainEffect.SetActive(!this.TrainEffect.activeInHierarchy);
			}
		}
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x0017D742 File Offset: 0x0017B942
	public void OnTriggerExit(Collider col)
	{
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0017D753 File Offset: 0x0017B953
	// (set) Token: 0x06000BBF RID: 3007 RVA: 0x0017D75B File Offset: 0x0017B95B
	public bool enabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	// Token: 0x04000A56 RID: 2646
	public bool TrainComeAction = true;

	// Token: 0x04000A57 RID: 2647
	public GameObject GameObject;

	// Token: 0x04000A58 RID: 2648
	public GameObject TrainEffect;

	// Token: 0x04000A59 RID: 2649
	[CompilerGenerated]
	private readonly string string_0;
}
