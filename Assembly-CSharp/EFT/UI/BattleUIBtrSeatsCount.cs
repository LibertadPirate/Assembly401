using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D83 RID: 7555
	public class BattleUIBtrSeatsCount : BattleUIPanel
	{
		// Token: 0x0600E76A RID: 59242 RVA: 0x005B0598 File Offset: 0x005AE798
		public void Show(bool[][] sidesInfo)
		{
			this.UI.Dispose();
			if (!this.bool_0)
			{
				int num = sidesInfo.Length;
				for (int i = 0; i < num; i++)
				{
					bool[] array = sidesInfo[i];
					for (int j = 0; j < array.Length; j++)
					{
						Image image = UnityEngine.Object.Instantiate<Image>(this._iconTemplate, this._container);
						image.gameObject.SetActive(true);
						image.color = this._offColor;
						this.list_0.Add(image);
					}
					if (num > 1 && i != num - 1)
					{
						UnityEngine.Object.Instantiate<Image>(this._dividerTemplate, this._container).gameObject.SetActive(true);
					}
				}
				this.bool_0 = true;
			}
			int num2 = 0;
			foreach (bool[] array in sidesInfo)
			{
				bool[] array;
				foreach (bool flag in array)
				{
					this.list_0[num2].color = ((!flag) ? this._onColor : this._offColor);
					num2++;
				}
			}
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.OnScreenChanged += this.method_0;
			base.AddDisposable(new Action(this.method_1));
			this.method_0(instance.CurrentScreenController.ScreenType);
		}

		// Token: 0x0600E76B RID: 59243 RVA: 0x0021225D File Offset: 0x0021045D
		public void method_0(EEftScreenType screenType)
		{
			if (screenType == EEftScreenType.BattleUI)
			{
				base.ShowGameObject();
				return;
			}
			base.HideGameObject();
		}

		// Token: 0x0600E76D RID: 59245 RVA: 0x00212271 File Offset: 0x00210471
		[CompilerGenerated]
		public void method_1()
		{
			CurrentScreenSingletonClass.Instance.OnScreenChanged -= this.method_0;
		}

		// Token: 0x0400AF3C RID: 44860
		[SerializeField]
		private Image _iconTemplate;

		// Token: 0x0400AF3D RID: 44861
		[SerializeField]
		private Image _dividerTemplate;

		// Token: 0x0400AF3E RID: 44862
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400AF3F RID: 44863
		[SerializeField]
		private Color _onColor = new Color(0.592f, 0.886f, 0.027f, 1f);

		// Token: 0x0400AF40 RID: 44864
		[SerializeField]
		private Color _offColor = new Color(0.345f, 0.349f, 0.376f, 1f);

		// Token: 0x0400AF41 RID: 44865
		private readonly List<Image> list_0 = new List<Image>();

		// Token: 0x0400AF42 RID: 44866
		private bool bool_0;
	}
}
