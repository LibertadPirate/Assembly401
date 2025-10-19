using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EF4 RID: 7924
	public class QuestProgressView : UIElement
	{
		// Token: 0x0600F3B4 RID: 62388 RVA: 0x005E1178 File Offset: 0x005DF378
		public void Show(QuestClass quest)
		{
			ValueTuple<double, double> progress = quest.Progress;
			double item = progress.Item1;
			double item2 = progress.Item2;
			if (item.ApproxEquals(0.0))
			{
				this._progress.fillAmount = 1f;
				this._percentages.text = "100";
				return;
			}
			float num = (float)(item2 / item);
			this._progress.fillAmount = num;
			this._percentages.text = Mathf.FloorToInt(num * 100f).ToString("0");
		}

		// Token: 0x0400BA9F RID: 47775
		[SerializeField]
		private CustomTextMeshProUGUI _percentages;

		// Token: 0x0400BAA0 RID: 47776
		[SerializeField]
		private Image _progress;
	}
}
