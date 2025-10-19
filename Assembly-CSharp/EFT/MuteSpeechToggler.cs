using System;
using Comfort.Common;
using EFT.GlobalEvents;
using EFT.NextObservedPlayer;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200129B RID: 4763
	public class MuteSpeechToggler : MonoBehaviour
	{
		// Token: 0x0600985C RID: 39004 RVA: 0x001DD181 File Offset: 0x001DB381
		public void Awake()
		{
			this._muteSpeechEventFilter.OnFilterPassed += this.method_0;
			this._unmuteSpeechEventFilter.OnFilterPassed += this.method_1;
		}

		// Token: 0x0600985D RID: 39005 RVA: 0x004C4860 File Offset: 0x004C2A60
		public void method_0(BaseEventFilter filter, GClass3542 passedEvent)
		{
			foreach (IPlayer player in Singleton<GameWorld>.Instance.RegisteredPlayers)
			{
				Player player2 = player as Player;
				if (player2 == null)
				{
					ObservedPlayerView observedPlayerView = player as ObservedPlayerView;
					if (observedPlayerView != null)
					{
						observedPlayerView.ObservedPlayerController.AudioController.ToggleMuteSpeechSource(true);
					}
				}
				else
				{
					player2.ToggleMuteSpeechSource(true);
				}
			}
		}

		// Token: 0x0600985E RID: 39006 RVA: 0x004C48E0 File Offset: 0x004C2AE0
		public void method_1(BaseEventFilter filter, GClass3542 passedEvent)
		{
			foreach (IPlayer player in Singleton<GameWorld>.Instance.RegisteredPlayers)
			{
				Player player2 = player as Player;
				if (player2 == null)
				{
					ObservedPlayerView observedPlayerView = player as ObservedPlayerView;
					if (observedPlayerView != null)
					{
						observedPlayerView.ObservedPlayerController.AudioController.ToggleMuteSpeechSource(false);
					}
				}
				else
				{
					player2.ToggleMuteSpeechSource(false);
				}
			}
		}

		// Token: 0x04007CD1 RID: 31953
		[SerializeField]
		private BaseEventFilter _muteSpeechEventFilter;

		// Token: 0x04007CD2 RID: 31954
		[SerializeField]
		private BaseEventFilter _unmuteSpeechEventFilter;
	}
}
