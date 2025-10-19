using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DA1 RID: 7585
	public class ClientWatermark : UIElement
	{
		// Token: 0x0600E843 RID: 59459 RVA: 0x00212E1C File Offset: 0x0021101C
		public void Show(Profile profile)
		{
			this.profile_0 = profile;
			this.Stop();
			base.ShowGameObject();
			this.method_0();
		}

		// Token: 0x0600E844 RID: 59460 RVA: 0x00212E37 File Offset: 0x00211037
		public void Stop()
		{
			base.HideGameObject();
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
		}

		// Token: 0x0600E845 RID: 59461 RVA: 0x005B24C8 File Offset: 0x005B06C8
		public void method_0()
		{
			RectTransform rectTransform = (RectTransform)base.transform;
			Rect rect = rectTransform.rect;
			int hours = EFTDateTimeClass.Now.TimeOfDay.Hours;
			bool flag = hours >= 13 && (hours <= 24 || hours <= 0);
			rectTransform.anchoredPosition = ClientWatermark.smethod_0(Screen.height, Screen.width, (int)rect.height, (int)rect.width);
			this._label.text = string.Concat(new string[]
			{
				this.profile_0.AccountId,
				"  ",
				this.profile_0.Nickname,
				"\n",
				EFTDateTimeClass.Now.ToString("dd/MM/yy  " + EFTDateTimeClass.Now.ToString("HH:mm:ss")),
				" ",
				flag ? "PM" : "AM"
			});
			this.coroutine_0 = this.WaitSeconds(4f, new Action(this.method_0));
		}

		// Token: 0x0600E846 RID: 59462 RVA: 0x005B25E0 File Offset: 0x005B07E0
		public static Vector2 smethod_0(int screenHeight, int screenWidth, int rectHeight, int rectWidth)
		{
			System.Random random = new System.Random();
			int num = screenWidth / 2 - rectWidth / 2;
			int num2 = screenHeight / 2 - rectHeight / 2;
			float num3 = (float)((-num < num) ? random.Next(-num, num) : random.Next(num, -num));
			int num4 = (-num2 < num2) ? random.Next(-num2, num2) : random.Next(num2, -num2);
			return new Vector2(num3, (float)num4);
		}

		// Token: 0x0400AFE0 RID: 45024
		private const float float_0 = 4f;

		// Token: 0x0400AFE1 RID: 45025
		[SerializeField]
		private TextMeshProUGUI _label;

		// Token: 0x0400AFE2 RID: 45026
		private Profile profile_0;

		// Token: 0x0400AFE3 RID: 45027
		private Coroutine coroutine_0;
	}
}
