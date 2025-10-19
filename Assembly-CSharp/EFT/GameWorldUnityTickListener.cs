using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F73 RID: 3955
	public class GameWorldUnityTickListener : MonoBehaviour
	{
		// Token: 0x06007C30 RID: 31792 RVA: 0x001CAF2A File Offset: 0x001C912A
		public static GameWorldUnityTickListener Create(GameObject gameObject, GameWorld gameWorld)
		{
			GameWorldUnityTickListener gameWorldUnityTickListener = gameObject.AddComponent<GameWorldUnityTickListener>();
			gameWorldUnityTickListener.gameWorld_0 = gameWorld;
			return gameWorldUnityTickListener;
		}

		// Token: 0x06007C31 RID: 31793 RVA: 0x0046A8E4 File Offset: 0x00468AE4
		public void Update()
		{
			if (CameraClass.Instance.Camera == null)
			{
				return;
			}
			if (this.gameWorld_0.UpdateQueue == EUpdateQueue.Update)
			{
				this.gameWorld_0.DoWorldTick(this.gameWorld_0.DeltaTime);
				return;
			}
			this.gameWorld_0.DoOtherWorldTick(this.gameWorld_0.DeltaTime);
		}

		// Token: 0x06007C32 RID: 31794 RVA: 0x0046A940 File Offset: 0x00468B40
		public void FixedUpdate()
		{
			if (CameraClass.Instance.Camera == null)
			{
				return;
			}
			if (this.gameWorld_0.UpdateQueue == EUpdateQueue.FixedUpdate)
			{
				this.gameWorld_0.DoWorldTick(Time.fixedDeltaTime);
				return;
			}
			this.gameWorld_0.DoOtherWorldTick(Time.fixedDeltaTime);
		}

		// Token: 0x06007C33 RID: 31795 RVA: 0x001CAF39 File Offset: 0x001C9139
		public void LateUpdate()
		{
			this.gameWorld_0.LateUpdateWorld(Time.deltaTime);
		}

		// Token: 0x04006876 RID: 26742
		private GameWorld gameWorld_0;
	}
}
