using System;
using Comfort.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DB5 RID: 7605
	public class LocationTimeUIPanel : UIElement
	{
		// Token: 0x0600E8F3 RID: 59635 RVA: 0x005B4804 File Offset: 0x005B2A04
		public void Initialize()
		{
			if (!Singleton<GameWorld>.Instantiated)
			{
				return;
			}
			string locationId = Singleton<GameWorld>.Instance.LocationId;
			if (string.IsNullOrEmpty(locationId))
			{
				return;
			}
			bool flag = locationId.ToLower().Contains("factory");
			this._timePanel.gameObject.SetActive(!flag);
		}

		// Token: 0x0600E8F4 RID: 59636 RVA: 0x005B4854 File Offset: 0x005B2A54
		public void Show()
		{
			base.ShowGameObject();
			if (this.battleUIComponentAnimation_0 == null)
			{
				this.battleUIComponentAnimation_0 = base.gameObject.GetComponent<BattleUIComponentAnimation>();
			}
			this.method_0(this.DateTime_0);
			this.battleUIComponentAnimation_0.Show(true, 0f).HandleExceptions();
		}

		// Token: 0x0600E8F5 RID: 59637 RVA: 0x002138D5 File Offset: 0x00211AD5
		public void Hide()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Hide(0f).HandleExceptions();
			}
		}

		// Token: 0x0600E8F6 RID: 59638 RVA: 0x002138FA File Offset: 0x00211AFA
		public override void Close()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Close();
			}
			base.Close();
		}

		// Token: 0x0600E8F7 RID: 59639 RVA: 0x005B48A8 File Offset: 0x005B2AA8
		public void method_0(DateTime timeOfDay)
		{
			int hour = timeOfDay.Hour;
			Image icon = this._icon;
			Sprite sprite;
			if (hour >= 19)
			{
				if (hour >= 23)
				{
					goto IL_35;
				}
			}
			else
			{
				if (hour < 6)
				{
					goto IL_35;
				}
				if (hour >= 10)
				{
					sprite = this._dayIcon;
					goto IL_3C;
				}
			}
			sprite = this._sunriseIcon;
			goto IL_3C;
			IL_35:
			sprite = this._nightIcon;
			IL_3C:
			icon.sprite = sprite;
			string text = timeOfDay.ToString("HH:mm");
			this._timePanel.SetText(text ?? "", true);
		}

		// Token: 0x17002803 RID: 10243
		// (get) Token: 0x0600E8F8 RID: 59640 RVA: 0x0021391B File Offset: 0x00211B1B
		public DateTime DateTime_0
		{
			get
			{
				return Singleton<GameWorld>.Instance.GameDateTime.Calculate();
			}
		}

		// Token: 0x0400B088 RID: 45192
		[SerializeField]
		private TextMeshProUGUI _timePanel;

		// Token: 0x0400B089 RID: 45193
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B08A RID: 45194
		[SerializeField]
		private Sprite _sunriseIcon;

		// Token: 0x0400B08B RID: 45195
		[SerializeField]
		private Sprite _dayIcon;

		// Token: 0x0400B08C RID: 45196
		[SerializeField]
		private Sprite _nightIcon;

		// Token: 0x0400B08D RID: 45197
		private BattleUIComponentAnimation battleUIComponentAnimation_0;
	}
}
