using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E2F RID: 7727
	public class TagColorsPanel : MonoBehaviour
	{
		// Token: 0x0600ED0D RID: 60685 RVA: 0x005C356C File Offset: 0x005C176C
		public void Show(Color[] colors, int selectedIndex, Action<ColorView, int> OnSelected)
		{
			if (colors != null && colors.Length != 0)
			{
				if (this.colorView_0 != null)
				{
					for (int i = 0; i < this.colorView_0.Length; i++)
					{
						this.colorView_0[i].OnSelected -= this.method_0;
						if (i >= colors.Length)
						{
							UnityEngine.Object.Destroy(this.colorView_0[i].gameObject);
						}
					}
					if (this.colorView_0.Length != colors.Length)
					{
						Array.Resize<ColorView>(ref this.colorView_0, colors.Length);
					}
				}
				else
				{
					this.colorView_0 = new ColorView[colors.Length];
				}
				for (int j = 0; j < colors.Length; j++)
				{
					this.colorView_0[j] = (this.colorView_0[j] ?? UnityEngine.Object.Instantiate<GameObject>(this._cellTemplate, base.transform).GetComponent<ColorView>());
					this.colorView_0[j].gameObject.SetActive(true);
					this.colorView_0[j].Show(colors[j]);
					this.colorView_0[j].SelectionChanged(j == selectedIndex);
					this.colorView_0[j].OnSelected += this.method_0;
				}
				this.action_0 = OnSelected;
				if (this.action_0 != null)
				{
					this.action_0(this.colorView_0[selectedIndex], selectedIndex);
				}
				return;
			}
		}

		// Token: 0x0600ED0E RID: 60686 RVA: 0x005C36B0 File Offset: 0x005C18B0
		public void Hide()
		{
			for (int i = 0; i < this.colorView_0.Length; i++)
			{
				this.colorView_0[i].OnSelected -= this.method_0;
			}
		}

		// Token: 0x0600ED0F RID: 60687 RVA: 0x005C36EC File Offset: 0x005C18EC
		public void method_0(object sender, EventArgs e)
		{
			ColorView colorView = sender as ColorView;
			if (colorView == null)
			{
				return;
			}
			if (this.action_0 != null)
			{
				this.action_0(colorView, Array.IndexOf<ColorView>(this.colorView_0, colorView));
			}
		}

		// Token: 0x0400B3FF RID: 46079
		[SerializeField]
		private GameObject _cellTemplate;

		// Token: 0x0400B400 RID: 46080
		private ColorView[] colorView_0;

		// Token: 0x0400B401 RID: 46081
		private Action<ColorView, int> action_0;
	}
}
