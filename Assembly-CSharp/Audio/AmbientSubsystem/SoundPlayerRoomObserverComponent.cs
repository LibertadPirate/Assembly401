using System;
using System.Collections.Generic;
using Audio.SpatialSystem.Data;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B28 RID: 2856
	[RequireComponent(typeof(BaseAmbientSoundPlayer))]
	public class SoundPlayerRoomObserverComponent : MonoBehaviour
	{
		// Token: 0x06005AB2 RID: 23218 RVA: 0x001B4B89 File Offset: 0x001B2D89
		public void Awake()
		{
			this.isoundPlayer_0 = base.GetComponent<ISoundPlayer>();
			this.method_0();
			this.method_1();
		}

		// Token: 0x06005AB3 RID: 23219 RVA: 0x003EF2C4 File Offset: 0x003ED4C4
		public void method_0()
		{
			for (int i = 0; i < this._observedRooms.Count; i++)
			{
				SpatialAudioRoom spatialAudioRoom = this._observedRooms[i];
				if (spatialAudioRoom == null)
				{
					this._observedRooms.Remove(spatialAudioRoom);
				}
				else
				{
					this.hashSet_0.Add((int)spatialAudioRoom.ID);
				}
			}
		}

		// Token: 0x06005AB4 RID: 23220 RVA: 0x003EF320 File Offset: 0x003ED520
		public void method_1()
		{
			if (this._observedRooms.Count == 0)
			{
				Debug.LogError("Observed Rooms List Is Empty!");
				return;
			}
			GlobalEventHandlerClass instance = GlobalEventHandlerClass.Instance;
			this.action_0 = instance.SubscribeOnEvent<GClass3573>(new Action<GClass3573>(this.method_3));
			this.action_0 = (Action)Delegate.Combine(this.action_0, instance.SubscribeOnEvent<GClass3566>(new Action<GClass3566>(this.method_2)));
		}

		// Token: 0x06005AB5 RID: 23221 RVA: 0x001B4BA3 File Offset: 0x001B2DA3
		public void method_2(GClass3566 ambientAudioSystemInitializedEvent)
		{
			this.method_4(this.int_1);
		}

		// Token: 0x06005AB6 RID: 23222 RVA: 0x003EF38C File Offset: 0x003ED58C
		public void method_3(GClass3573 changedEvent)
		{
			if (changedEvent.InteractionState == EPlayerRoomInteractionState.Exit)
			{
				return;
			}
			int currentRoomID = changedEvent.CurrentRoomID;
			this.method_4(currentRoomID);
			this.int_1 = currentRoomID;
		}

		// Token: 0x06005AB7 RID: 23223 RVA: 0x001B4BB1 File Offset: 0x001B2DB1
		public void method_4(int roomID)
		{
			if (roomID == -1)
			{
				return;
			}
			if (this.hashSet_0.Contains(roomID))
			{
				if (!this.isoundPlayer_0.IsPlaying)
				{
					this.isoundPlayer_0.Play();
					return;
				}
			}
			else
			{
				this.isoundPlayer_0.Stop(false);
			}
		}

		// Token: 0x06005AB8 RID: 23224 RVA: 0x001B4BEB File Offset: 0x001B2DEB
		public void OnDestroy()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x04005035 RID: 20533
		private const int int_0 = -1;

		// Token: 0x04005036 RID: 20534
		[SerializeField]
		private List<SpatialAudioRoom> _observedRooms;

		// Token: 0x04005037 RID: 20535
		private ISoundPlayer isoundPlayer_0;

		// Token: 0x04005038 RID: 20536
		private readonly HashSet<int> hashSet_0 = new HashSet<int>();

		// Token: 0x04005039 RID: 20537
		private Action action_0;

		// Token: 0x0400503A RID: 20538
		private int int_1 = -1;
	}
}
