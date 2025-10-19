using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D87 RID: 7559
	public class BattleUIPanelDeath : BattleUIPanel
	{
		// Token: 0x0600E779 RID: 59257 RVA: 0x005B0914 File Offset: 0x005AEB14
		public void Show(Profile activeProfile, ExitStatus exitStatus, TimeSpan playTime)
		{
			using (CounterCreatorAbstractClass.StartWithToken("BattleUIPanelDeath.Show"))
			{
				base.ShowGameObject();
				this._battleUiPanelExitTrigger.Close();
				if (base.gameObject.activeInHierarchy)
				{
					this.coroutine_0 = base.StartCoroutine(base.Co_ShowInfoPanel(1f, 0.8f));
				}
				this._nickname.text = activeProfile.GetCorrectedNickname();
				this._time.text = string.Format("{0:D2}:{1:D2}", playTime.Minutes, playTime.Seconds);
				this._survivedPanel.SetActive(exitStatus == ExitStatus.Survived);
				this._leftPanel.SetActive(exitStatus == ExitStatus.Left);
				this._missingPanel.SetActive(exitStatus == ExitStatus.MissingInAction);
				this._killedPanel.SetActive(exitStatus == ExitStatus.Killed);
				this._runnerPanel.SetActive(exitStatus == ExitStatus.Runner);
			}
		}

		// Token: 0x0600E77A RID: 59258 RVA: 0x00212316 File Offset: 0x00210516
		public void StopShowingPanel()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
		}

		// Token: 0x0600E77B RID: 59259 RVA: 0x0021232C File Offset: 0x0021052C
		public override void Close()
		{
			base.Close();
			this.StopShowingPanel();
		}

		// Token: 0x0400AF4F RID: 44879
		[SerializeField]
		private CustomTextMeshProUGUI _nickname;

		// Token: 0x0400AF50 RID: 44880
		[SerializeField]
		private CustomTextMeshProUGUI _time;

		// Token: 0x0400AF51 RID: 44881
		[SerializeField]
		private GameObject _survivedPanel;

		// Token: 0x0400AF52 RID: 44882
		[SerializeField]
		private GameObject _leftPanel;

		// Token: 0x0400AF53 RID: 44883
		[SerializeField]
		private GameObject _missingPanel;

		// Token: 0x0400AF54 RID: 44884
		[SerializeField]
		private GameObject _killedPanel;

		// Token: 0x0400AF55 RID: 44885
		[SerializeField]
		private GameObject _runnerPanel;

		// Token: 0x0400AF56 RID: 44886
		[SerializeField]
		private BattleUIPanelExitTrigger _battleUiPanelExitTrigger;

		// Token: 0x0400AF57 RID: 44887
		private Coroutine coroutine_0;
	}
}
