using System;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E0A RID: 7690
	public class CharacteristicPanel : CompactCharacteristicPanel
	{
		// Token: 0x0600EBED RID: 60397 RVA: 0x00215D58 File Offset: 0x00213F58
		public void Show(Item item)
		{
		}

		// Token: 0x0600EBEE RID: 60398 RVA: 0x005BFA2C File Offset: 0x005BDC2C
		public override void SetValues()
		{
			base.SetValues();
			if (this.Current == null || this.Delta == null)
			{
				return;
			}
			GClass3378 gclass = this.ItemAttribute as GClass3378;
			if (gclass == null)
			{
				return;
			}
			GClass3378 gclass2 = this.CompareItemAttribute as GClass3378;
			float num = this.Examined ? gclass.Base() : 0f;
			float num2 = this.Examined ? (num * gclass.Delta()) : 0f;
			float num3 = this.Examined ? (num + num2) : 0f;
			float num4 = this.Examined ? gclass2.Base() : 0f;
			float num5 = this.Examined ? (num4 * gclass2.Delta()) : 0f;
			float num6 = this.Examined ? (num4 + num5) : 0f;
			float num7 = num6 - num3;
			float num8 = Mathf.InverseLerp(gclass.Range.x, gclass.Range.y, num3);
			float num9 = Mathf.InverseLerp(gclass.Range.x, gclass.Range.y, num);
			float num10 = Mathf.Min(num8, num9);
			float x = Mathf.Max(num8, num9);
			float num11 = Mathf.InverseLerp(gclass.Range.x, gclass.Range.y, num6);
			float b = Mathf.InverseLerp(gclass.Range.x, gclass.Range.y, num4);
			float b2 = Mathf.Min(num11, b);
			float num12 = Mathf.Abs(num11 - num8);
			this.Delta.sprite = this.AddSprite;
			if ((num2 < 0f && !gclass.RangeIsInverted) || (num2 > 0f && gclass.RangeIsInverted))
			{
				this.Delta.sprite = this.SubSprite;
			}
			this.Delta.color = (this.ItemAttribute.LessIsGood ? ((num2 > 0f) ? this.SubColor : this.AddColor) : ((num2 > 0f) ? this.AddColor : this.SubColor));
			if (!num7.IsZero() && this.CompareDelta != null)
			{
				this.CompareDelta.gameObject.SetActive(true);
				this.CompareDelta.sprite = this.AddSprite;
				this.color_0 = (this.ItemAttribute.LessIsGood ? ((num7 > 0f) ? this.SubColor : this.AddColor) : ((num7 > 0f) ? this.AddColor : this.SubColor));
				this.color_0.a = this.float_5;
				this.CompareDelta.color = this.color_0;
				if (num7.IsZero())
				{
					this.Current.rectTransform.anchorMax = new Vector2(Mathf.Min(num9, b), 0.5f);
					this.Delta.rectTransform.anchorMin = new Vector2(Mathf.Min(num9, b), 0.5f);
					this.Delta.rectTransform.anchorMax = new Vector2(Mathf.Min(num9, b), 0.5f);
					this.CompareDelta.rectTransform.anchorMin = new Vector2(Mathf.Min(num9, b), 0.5f);
					this.CompareDelta.rectTransform.anchorMax = new Vector2(Mathf.Max(num9, b), 0.5f);
				}
				else if (num7 > 0f)
				{
					this.Current.rectTransform.anchorMax = new Vector2(Mathf.Min(num10, b2), 0.5f);
					this.Delta.rectTransform.anchorMin = new Vector2(Mathf.Min(num10, b2), 0.5f);
					this.Delta.rectTransform.anchorMax = new Vector2(Mathf.Min(num8, num11), 0.5f);
					this.CompareDelta.rectTransform.anchorMin = new Vector2(Mathf.Min(num8, num11), 0.5f);
					this.CompareDelta.rectTransform.anchorMax = new Vector2(Mathf.Max(num8, num11), 0.5f);
				}
				else
				{
					this.Current.rectTransform.anchorMax = new Vector2(Mathf.Min(num10, b2), 0.5f);
					if (num6 < num)
					{
						this.CompareDelta.rectTransform.anchorMin = new Vector2(Mathf.Min(num10, b2), 0.5f);
						this.CompareDelta.rectTransform.anchorMax = new Vector2(Mathf.Min(num10, b2) + num12, 0.5f);
						this.Delta.rectTransform.anchorMin = new Vector2(Mathf.Min(num10, b2) + num12, 0.5f);
						this.Delta.rectTransform.anchorMax = new Vector2(Mathf.Max(num8, num11), 0.5f);
					}
					else
					{
						this.Delta.rectTransform.anchorMin = new Vector2(Mathf.Min(num10, b2), 0.5f);
						this.Delta.rectTransform.anchorMax = new Vector2(Mathf.Max(num8, num11) - num12, 0.5f);
						this.CompareDelta.rectTransform.anchorMin = new Vector2(Mathf.Max(num8, num11) - num12, 0.5f);
						this.CompareDelta.rectTransform.anchorMax = new Vector2(Mathf.Max(num8, num11), 0.5f);
					}
				}
			}
			else
			{
				Image compareDelta = this.CompareDelta;
				if (compareDelta != null)
				{
					compareDelta.gameObject.SetActive(false);
				}
				this.Current.rectTransform.anchorMax = new Vector2(num10, 0.5f);
				this.Delta.rectTransform.anchorMin = new Vector2(num10, 0.5f);
				this.Delta.rectTransform.anchorMax = new Vector2(x, 0.5f);
			}
			float num13 = num5 - num2;
			if (Math.Abs(num13) > Mathf.Epsilon)
			{
				TextMeshProUGUI valueText = this.ValueText;
				valueText.text = string.Concat(new string[]
				{
					valueText.text,
					"(",
					(num13 > 0f) ? "+" : string.Empty,
					Mathf.RoundToInt(num13).ToString(),
					")"
				});
			}
		}

		// Token: 0x0600EBEF RID: 60399 RVA: 0x005C00AC File Offset: 0x005BE2AC
		public void Update()
		{
			this.float_6 += Time.deltaTime / 0.5f * 0.40000004f;
			this.float_5 = 0.2f + Mathf.PingPong(this.float_6, 0.40000004f);
			this.color_0.a = this.float_5;
			if (this.CompareDelta != null)
			{
				this.CompareDelta.color = this.color_0;
			}
		}

		// Token: 0x0400B387 RID: 45959
		private const float float_1 = 0.5f;

		// Token: 0x0400B388 RID: 45960
		private const float float_2 = 0.2f;

		// Token: 0x0400B389 RID: 45961
		private const float float_3 = 0.6f;

		// Token: 0x0400B38A RID: 45962
		private const float float_4 = 0.40000004f;

		// Token: 0x0400B38B RID: 45963
		[SerializeField]
		protected Image Border;

		// Token: 0x0400B38C RID: 45964
		[SerializeField]
		protected Image Current;

		// Token: 0x0400B38D RID: 45965
		[SerializeField]
		protected Image Delta;

		// Token: 0x0400B38E RID: 45966
		[SerializeField]
		protected Image CompareDelta;

		// Token: 0x0400B38F RID: 45967
		[SerializeField]
		protected Color CurrentColor = new Color32(92, 98, 105, byte.MaxValue);

		// Token: 0x0400B390 RID: 45968
		[SerializeField]
		protected Color LowColor = new Color32(92, 98, 105, byte.MaxValue);

		// Token: 0x0400B391 RID: 45969
		[SerializeField]
		protected Color SubColor = new Color32(92, 0, 0, byte.MaxValue);

		// Token: 0x0400B392 RID: 45970
		[SerializeField]
		protected Color AddColor = new Color32(0, 0, 133, byte.MaxValue);

		// Token: 0x0400B393 RID: 45971
		[SerializeField]
		protected Sprite AddSprite;

		// Token: 0x0400B394 RID: 45972
		[SerializeField]
		protected Sprite SubSprite;

		// Token: 0x0400B395 RID: 45973
		private Color color_0;

		// Token: 0x0400B396 RID: 45974
		private float float_5;

		// Token: 0x0400B397 RID: 45975
		private float float_6;
	}
}
