using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002098 RID: 8344
	public class ItemMarketPricesPanel : UIElement
	{
		// Token: 0x14000451 RID: 1105
		// (add) Token: 0x0601046D RID: 66669 RVA: 0x0062079C File Offset: 0x0061E99C
		// (remove) Token: 0x0601046E RID: 66670 RVA: 0x006207D4 File Offset: 0x0061E9D4
		public event Action<float> OnPriceClick
		{
			[CompilerGenerated]
			add
			{
				Action<float> action = this.action_0;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<float> action = this.action_0;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002B16 RID: 11030
		// (get) Token: 0x0601046F RID: 66671 RVA: 0x0022911D File Offset: 0x0022731D
		// (set) Token: 0x06010470 RID: 66672 RVA: 0x00229125 File Offset: 0x00227325
		public float Minimum { get; set; }

		// Token: 0x17002B17 RID: 11031
		// (get) Token: 0x06010471 RID: 66673 RVA: 0x0022912E File Offset: 0x0022732E
		// (set) Token: 0x06010472 RID: 66674 RVA: 0x00229136 File Offset: 0x00227336
		public float Average { get; set; }

		// Token: 0x17002B18 RID: 11032
		// (get) Token: 0x06010473 RID: 66675 RVA: 0x0022913F File Offset: 0x0022733F
		// (set) Token: 0x06010474 RID: 66676 RVA: 0x00229147 File Offset: 0x00227347
		public float Maximum { get; set; }

		// Token: 0x06010475 RID: 66677 RVA: 0x00229150 File Offset: 0x00227350
		public void Show(RagFairClass ragfair)
		{
			this.ragFairClass = ragfair;
		}

		// Token: 0x06010476 RID: 66678 RVA: 0x00229159 File Offset: 0x00227359
		public void UpdatePrices(string templateId)
		{
			this._loader.SetActive(true);
			this._pricesPanel.SetActive(false);
			this.ragFairClass.GetMarketPrices(templateId, new Action<ItemMarketPrices>(this.method_1));
		}

		// Token: 0x06010477 RID: 66679 RVA: 0x0022918B File Offset: 0x0022738B
		public void method_0(float value)
		{
			Action<float> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(value);
		}

		// Token: 0x06010478 RID: 66680 RVA: 0x0062080C File Offset: 0x0061EA0C
		public static string smethod_0(float value)
		{
			int num = Mathf.RoundToInt(value);
			if (num <= 0)
			{
				return "--";
			}
			string text = num.FormatSeparate(" ");
			return string.Concat(new string[]
			{
				"<u><link=",
				text,
				">",
				text,
				"</link></u>"
			});
		}

		// Token: 0x0601047A RID: 66682 RVA: 0x00620864 File Offset: 0x0061EA64
		[CompilerGenerated]
		public void method_1(ItemMarketPrices result)
		{
			this.Minimum = result.min;
			this.Average = result.avg;
			this.Maximum = result.max;
			this._lowestLabel.SetText("ragfair/LOW.".Localized(null) + " <color=#ecead5>" + ItemMarketPricesPanel.smethod_0(this.Minimum) + "</color>", null, new Action<string>(this.method_2));
			this._averageLabel.SetText("ragfair/AVG. EST".Localized(null) + " <color=#ecead5>" + ItemMarketPricesPanel.smethod_0(this.Average) + "</color>", null, new Action<string>(this.method_3));
			this._maximumLabel.SetText("ragfair/MAX.".Localized(null) + " <color=#ecead5>" + ItemMarketPricesPanel.smethod_0(this.Maximum) + "</color>", null, new Action<string>(this.method_4));
			this._loader.SetActive(false);
			this._pricesPanel.SetActive(true);
		}

		// Token: 0x0601047B RID: 66683 RVA: 0x002291A6 File Offset: 0x002273A6
		[CompilerGenerated]
		public void method_2(string _)
		{
			this.method_0(this.Minimum);
		}

		// Token: 0x0601047C RID: 66684 RVA: 0x002291B4 File Offset: 0x002273B4
		[CompilerGenerated]
		public void method_3(string _)
		{
			this.method_0(this.Average);
		}

		// Token: 0x0601047D RID: 66685 RVA: 0x002291C2 File Offset: 0x002273C2
		[CompilerGenerated]
		public void method_4(string _)
		{
			this.method_0(this.Maximum);
		}

		// Token: 0x0400C833 RID: 51251
		[SerializeField]
		private ClickableUIText _lowestLabel;

		// Token: 0x0400C834 RID: 51252
		[SerializeField]
		private ClickableUIText _averageLabel;

		// Token: 0x0400C835 RID: 51253
		[SerializeField]
		private ClickableUIText _maximumLabel;

		// Token: 0x0400C836 RID: 51254
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C837 RID: 51255
		[SerializeField]
		private GameObject _pricesPanel;

		// Token: 0x0400C838 RID: 51256
		private RagFairClass ragFairClass;

		// Token: 0x0400C839 RID: 51257
		[CompilerGenerated]
		private Action<float> action_0;

		// Token: 0x0400C83A RID: 51258
		[CompilerGenerated]
		private float float_0;

		// Token: 0x0400C83B RID: 51259
		[CompilerGenerated]
		private float float_1;

		// Token: 0x0400C83C RID: 51260
		[CompilerGenerated]
		private float float_2;
	}
}
