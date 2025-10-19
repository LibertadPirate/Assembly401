using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000FFA RID: 4090
	public class EndByTimerScenario : MonoBehaviour
	{
		// Token: 0x06007EE7 RID: 32487 RVA: 0x001CCA25 File Offset: 0x001CAC25
		public static EndByTimerScenario smethod_0(EndByTimerScenario.Interface8 game)
		{
			EndByTimerScenario endByTimerScenario = game.gameObject.AddComponent<EndByTimerScenario>();
			endByTimerScenario.interface8_0 = game;
			endByTimerScenario.gameTimerClass = game.GameTimer;
			return endByTimerScenario;
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x06007EE8 RID: 32488 RVA: 0x001CCA45 File Offset: 0x001CAC45
		// (set) Token: 0x06007EE9 RID: 32489 RVA: 0x001CCA4D File Offset: 0x001CAC4D
		public GameStatus GameStatus_0 { get; set; } = GameStatus.Started;

		// Token: 0x06007EEA RID: 32490 RVA: 0x00472A90 File Offset: 0x00470C90
		public void Update()
		{
			if (this.interface8_0.Status == this.GameStatus_0 && this.gameTimerClass.SessionTime != null && this.gameTimerClass.PastTime >= this.gameTimerClass.SessionTime)
			{
				this.interface8_0.StopGame();
				base.enabled = false;
			}
		}

		// Token: 0x04006B5C RID: 27484
		private EndByTimerScenario.Interface8 interface8_0;

		// Token: 0x04006B5D RID: 27485
		private GameTimerClass gameTimerClass;

		// Token: 0x04006B5E RID: 27486
		[CompilerGenerated]
		private GameStatus gameStatus_0;

		// Token: 0x02002954 RID: 10580
		public interface Interface8 : IGame
		{
			// Token: 0x06012285 RID: 74373
			void StopGame();
		}
	}
}
