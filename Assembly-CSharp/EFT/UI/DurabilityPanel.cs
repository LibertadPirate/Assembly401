using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E2B RID: 7723
	public class DurabilityPanel : CharacteristicPanel
	{
		// Token: 0x0600ECF6 RID: 60662 RVA: 0x005C3094 File Offset: 0x005C1294
		public override void SetValues()
		{
			GClass3378 gclass = this.ItemAttribute as GClass3378;
			if (gclass == null)
			{
				return;
			}
			if (this.ValueText == null)
			{
				Debug.LogError("Value text is null in " + base.gameObject.name);
				return;
			}
			float num = gclass.Base();
			float num2 = gclass.Delta();
			Vector2 range = gclass.Range;
			this.ValueText.text = string.Format("{0}/<color=\"{1}\">{2}</color> ({3})", new object[]
			{
				Math.Round((double)num, 1),
				(num + num2 < 10f) ? "red" : "white",
				Math.Round((double)(num + num2), 1),
				this.PeakDurability
			});
			float num3 = num / range.y;
			Color color = (num3 > 0.15f) ? this.CurrentColor : this.LowColor;
			this.Current.color = color;
			this.Border.color = color;
			float x = Mathf.InverseLerp(range.x, range.y, num + num2);
			this.Current.rectTransform.anchorMax = new Vector2(num3, 0.5f);
			this.Delta.rectTransform.anchorMax = new Vector2(x, 0.5f);
			Image compareDelta = this.CompareDelta;
			if (compareDelta == null)
			{
				return;
			}
			compareDelta.gameObject.SetActive(false);
		}
	}
}
