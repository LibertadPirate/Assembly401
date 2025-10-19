using System;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DF1 RID: 7665
	[UsedImplicitly]
	public class GameUI : MonoBehaviourSingleton<GameUI>
	{
		// Token: 0x0600EAED RID: 60141 RVA: 0x00214FBF File Offset: 0x002131BF
		public override void OnDestroy()
		{
			this.BattleUiBtrSeatsCount.Close();
			base.OnDestroy();
		}

		// Token: 0x0400B285 RID: 45701
		[SerializeField]
		public ExtractionTimersPanel TimerPanel;

		// Token: 0x0400B286 RID: 45702
		[SerializeField]
		public BattleUIPanelDeath BattleUiPanelDeath;

		// Token: 0x0400B287 RID: 45703
		[SerializeField]
		public GameObject BattleUiInvalidEPPanel;

		// Token: 0x0400B288 RID: 45704
		[SerializeField]
		public BattleUIPanelExitTrigger BattleUiPanelExitTrigger;

		// Token: 0x0400B289 RID: 45705
		[SerializeField]
		public BattleUIPanelExtraction BattleUiPanelExtraction;

		// Token: 0x0400B28A RID: 45706
		[SerializeField]
		public BattleUIPmcCount BattleUiPmcCount;

		// Token: 0x0400B28B RID: 45707
		[SerializeField]
		public UsingPanel UsingPanel;

		// Token: 0x0400B28C RID: 45708
		[SerializeField]
		public BattleUIBtrSeatsCount BattleUiBtrSeatsCount;

		// Token: 0x0400B28D RID: 45709
		[SerializeField]
		public PostFXPreviewScreen PostFXPreview;

		// Token: 0x0400B28E RID: 45710
		[SerializeField]
		public LocationTransitGroupSize LocationTransitGroupSize;

		// Token: 0x0400B28F RID: 45711
		[SerializeField]
		public LocationTransitTimerPanel LocationTransitTimerPanel;

		// Token: 0x0400B290 RID: 45712
		[SerializeField]
		public EventStatePanel EventStatePanel;
	}
}
