using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E0C RID: 7692
	public class CompactCharacteristicPanel : UIElement
	{
		// Token: 0x1700284A RID: 10314
		// (get) Token: 0x0600EBF9 RID: 60409 RVA: 0x00215E0C File Offset: 0x0021400C
		// (set) Token: 0x0600EBFA RID: 60410 RVA: 0x00215E14 File Offset: 0x00214014
		public float TextWidth { get; set; }

		// Token: 0x140003D2 RID: 978
		// (add) Token: 0x0600EBFB RID: 60411 RVA: 0x005C026C File Offset: 0x005BE46C
		// (remove) Token: 0x0600EBFC RID: 60412 RVA: 0x005C02A4 File Offset: 0x005BE4A4
		public event EventHandler OnTextWidthCalculated
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.eventHandler_0;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.eventHandler_0;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x0600EBFD RID: 60413 RVA: 0x00215E1D File Offset: 0x0021401D
		public virtual void Awake()
		{
			HoverTrigger orAddComponent = this.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_1;
			orAddComponent.OnHoverEnd += this.method_2;
		}

		// Token: 0x0600EBFE RID: 60414 RVA: 0x00215E48 File Offset: 0x00214048
		public virtual void OnDisable()
		{
			if (this.Tooltip != null && this.Tooltip.isActiveAndEnabled)
			{
				this.Tooltip.Close();
			}
		}

		// Token: 0x0600EBFF RID: 60415 RVA: 0x005C02DC File Offset: 0x005BE4DC
		public void Show(ItemAttributeClass itemAttribute, SimpleTooltip tooltip, bool examined = true, int peakDurability = 100)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.ItemAttribute = itemAttribute;
			this.CompareItemAttribute = this.ItemAttribute;
			this.string_0 = itemAttribute.FullStringValue();
			this.PeakDurability = peakDurability;
			this.Examined = examined;
			this.Tooltip = tooltip;
			if (itemAttribute is GClass3376 && !this.Examined)
			{
				base.HideGameObject();
				return;
			}
			if (this.NameText != null)
			{
				this.NameText.text = this.ItemAttribute.DisplayName;
			}
			else
			{
				Debug.LogError("Name text is null in " + base.gameObject.name);
			}
			Sprite attributeIcon = EFTHardSettings.Instance.StaticIcons.GetAttributeIcon(this.ItemAttribute.Id);
			this.Icon.sprite = attributeIcon;
			this.Icon.gameObject.SetActive(attributeIcon != null);
			this.Icon.SetNativeSize();
			this.ItemAttribute.OnUpdate += this.SetValues;
			this.UI.AddDisposable(new Action(this.method_3));
			this.UI.AddDisposable<AddViewListClass>(this.addViewListClass);
			if (!string.IsNullOrEmpty(this.ItemAttribute.Tooltip()) && this.Examined)
			{
				this.ValueText.GetOrAddComponent<HoverTooltipArea>().SetMessageText(this.ItemAttribute.Tooltip);
			}
			if (this.ItemAttribute.Enhancement != null && this.Examined)
			{
				this.ValueText.color = new Color32(84, 193, byte.MaxValue, byte.MaxValue);
			}
			this.WaitOneFrame(new Action(this.method_0));
		}

		// Token: 0x0600EC00 RID: 60416 RVA: 0x005C04A0 File Offset: 0x005BE6A0
		public virtual void CompareWith(ItemAttributeClass attribute)
		{
			this.addViewListClass.Dispose();
			if (attribute != null && attribute != this.ItemAttribute)
			{
				this.CompareItemAttribute = attribute;
				this.CompareItemAttribute.OnUpdate += this.SetValues;
				this.addViewListClass.AddDisposable(new Action(this.method_4));
			}
			else
			{
				this.CompareItemAttribute = this.ItemAttribute;
			}
			this.SetValues();
		}

		// Token: 0x0600EC01 RID: 60417 RVA: 0x005C0510 File Offset: 0x005BE710
		public virtual void SetValues()
		{
			if (this.ValueText == null)
			{
				return;
			}
			this.ValueText.gameObject.SetActive(this.ItemAttribute.IsTextValueDisplayable);
			if (!this.ItemAttribute.IsTextValueDisplayable)
			{
				return;
			}
			if (this.Examined)
			{
				string str = string.Empty;
				float num = this.ItemAttribute.Base();
				float num2 = this.CompareItemAttribute.Base() - num;
				string text = this.ItemAttribute.StringValue();
				if (this.ItemAttribute.LabelVariations == EItemAttributeLabelVariations.Colored)
				{
					if (num < 0f)
					{
						this.ValueText.color = (this.ItemAttribute.LessIsGood ? this._increasingColor : this._decreasingColor);
						if (!text.Contains("-"))
						{
							str = "-";
						}
					}
					else if (num > 0f)
					{
						this.ValueText.color = (this.ItemAttribute.LessIsGood ? this._decreasingColor : this._increasingColor);
						str = "+";
					}
				}
				this.ValueText.text = str + text;
				if (!num2.IsZero())
				{
					TextMeshProUGUI valueText = this.ValueText;
					valueText.text = string.Concat(new string[]
					{
						valueText.text,
						"(",
						(num2 > 0f) ? "+" : string.Empty,
						num2.ToString("F2"),
						")"
					});
				}
			}
			else
			{
				this.ValueText.text = "?";
			}
			this.WaitOneFrame(new Action(this.method_0));
		}

		// Token: 0x0600EC02 RID: 60418 RVA: 0x005C06BC File Offset: 0x005BE8BC
		public void method_0()
		{
			if (this.NameText == null)
			{
				return;
			}
			if (!this.NameText.IsActive())
			{
				return;
			}
			float num = this.NameText.preferredWidth;
			if (this.ValueText != null && this.ValueText.gameObject.activeSelf && !string.IsNullOrEmpty(this.ValueText.text))
			{
				num += this.ValueText.preferredWidth + 5f;
			}
			this.TextWidth = num;
			EventHandler eventHandler = this.eventHandler_0;
			if (eventHandler == null)
			{
				return;
			}
			eventHandler(this, EventArgs.Empty);
		}

		// Token: 0x0600EC04 RID: 60420 RVA: 0x005C07B4 File Offset: 0x005BE9B4
		[CompilerGenerated]
		public void method_1(PointerEventData arg)
		{
			if (!string.IsNullOrEmpty(this.string_0))
			{
				this.Tooltip.Show(this.string_0, null, 0f, null);
			}
		}

		// Token: 0x0600EC05 RID: 60421 RVA: 0x00215E70 File Offset: 0x00214070
		[CompilerGenerated]
		public void method_2(PointerEventData arg)
		{
			if (this.Tooltip != null && this.Tooltip.isActiveAndEnabled)
			{
				this.Tooltip.Close();
			}
		}

		// Token: 0x0600EC06 RID: 60422 RVA: 0x00215E98 File Offset: 0x00214098
		[CompilerGenerated]
		public void method_3()
		{
			this.ItemAttribute.OnUpdate -= this.SetValues;
		}

		// Token: 0x0600EC07 RID: 60423 RVA: 0x00215EB2 File Offset: 0x002140B2
		[CompilerGenerated]
		public void method_4()
		{
			this.CompareItemAttribute.OnUpdate -= this.SetValues;
		}

		// Token: 0x0400B39B RID: 45979
		[SerializeField]
		protected Image Icon;

		// Token: 0x0400B39C RID: 45980
		[SerializeField]
		protected TextMeshProUGUI NameText;

		// Token: 0x0400B39D RID: 45981
		[SerializeField]
		protected TextMeshProUGUI ValueText;

		// Token: 0x0400B39E RID: 45982
		[SerializeField]
		protected Color _increasingColor = new Color(84f, 193f, 255f, 255f);

		// Token: 0x0400B39F RID: 45983
		[SerializeField]
		protected Color _decreasingColor = new Color(196f, 0f, 0f, 255f);

		// Token: 0x0400B3A0 RID: 45984
		protected SimpleTooltip Tooltip;

		// Token: 0x0400B3A1 RID: 45985
		protected ItemAttributeClass ItemAttribute;

		// Token: 0x0400B3A2 RID: 45986
		protected ItemAttributeClass CompareItemAttribute;

		// Token: 0x0400B3A3 RID: 45987
		protected int PeakDurability;

		// Token: 0x0400B3A4 RID: 45988
		protected bool Examined;

		// Token: 0x0400B3A5 RID: 45989
		[CompilerGenerated]
		private float float_0;

		// Token: 0x0400B3A6 RID: 45990
		[CompilerGenerated]
		private EventHandler eventHandler_0;

		// Token: 0x0400B3A7 RID: 45991
		private string string_0;

		// Token: 0x0400B3A8 RID: 45992
		private AddViewListClass addViewListClass = new AddViewListClass();
	}
}
