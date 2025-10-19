using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E30 RID: 7728
	public class ExamineCharacteristicPanel : UIElement
	{
		// Token: 0x0600ED11 RID: 60689 RVA: 0x005C372C File Offset: 0x005C192C
		public void Show(Item item, TraderControllerClass itemController)
		{
			ExamineCharacteristicPanel.Class2880 @class = new ExamineCharacteristicPanel.Class2880();
			@class.itemController = itemController;
			@class.examineCharacteristicPanel_0 = this;
			this.UI.Dispose();
			this.item_0 = item;
			this._examineLabel.text = "ITEM IS NOT EXAMINED!".Localized(null);
			this._examineLabel.color = this.color32_0;
			this._examineProgressSlider.maxValue = 1f;
			@class.itemController.ExamineEvent += this.method_0;
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600ED12 RID: 60690 RVA: 0x00216BD0 File Offset: 0x00214DD0
		public void method_0(GEventArgs6 examineArgs)
		{
			if (this.item_0 != examineArgs.Item)
			{
				return;
			}
			this.bool_0 = (examineArgs.Status == CommandStatus.Begin);
			if (this.bool_0)
			{
				this.dateTime_0 = EFTDateTimeClass.Now;
				this.float_0 = examineArgs.ExamineTime;
			}
		}

		// Token: 0x0600ED13 RID: 60691 RVA: 0x005C37CC File Offset: 0x005C19CC
		public void Update()
		{
			if (!this.bool_0)
			{
				return;
			}
			double num = (EFTDateTimeClass.Now - this.dateTime_0).TotalSeconds / (double)this.float_0;
			int num2 = Mathf.Clamp((int)(num * 100.0), 0, 100);
			this._examineProgressSlider.value = (float)num;
			this._examineLabel.text = "EXAMINE IN PROGRESS".Localized(null) + " (" + num2.ToString() + "%)";
			if (this._examineLabel.color != this.color32_1)
			{
				this._examineLabel.color = this.color32_1;
			}
		}

		// Token: 0x0400B402 RID: 46082
		[SerializeField]
		private Slider _examineProgressSlider;

		// Token: 0x0400B403 RID: 46083
		[SerializeField]
		private CustomTextMeshProUGUI _examineLabel;

		// Token: 0x0400B404 RID: 46084
		private readonly Color32 color32_0 = Color.red;

		// Token: 0x0400B405 RID: 46085
		private readonly Color32 color32_1 = new Color32(84, 193, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400B406 RID: 46086
		private Item item_0;

		// Token: 0x0400B407 RID: 46087
		private bool bool_0;

		// Token: 0x0400B408 RID: 46088
		private DateTime dateTime_0;

		// Token: 0x0400B409 RID: 46089
		private float float_0;

		// Token: 0x020034B3 RID: 13491
		[CompilerGenerated]
		public class Class2880
		{
			// Token: 0x06014C5B RID: 85083 RVA: 0x00259740 File Offset: 0x00257940
			public void method_0()
			{
				this.itemController.ExamineEvent -= this.examineCharacteristicPanel_0.method_0;
			}

			// Token: 0x04011771 RID: 71537
			public TraderControllerClass itemController;

			// Token: 0x04011772 RID: 71538
			public ExamineCharacteristicPanel examineCharacteristicPanel_0;
		}
	}
}
