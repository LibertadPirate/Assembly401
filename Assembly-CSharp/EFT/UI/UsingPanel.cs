using System;
using System.Collections;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DC3 RID: 7619
	public class UsingPanel : UIElement
	{
		// Token: 0x0600E988 RID: 59784 RVA: 0x005B6FFC File Offset: 0x005B51FC
		public void Init(IHealthController healthController, InventoryController itemController)
		{
			healthController.EffectStartedEvent -= this.method_1;
			healthController.EffectRemovedEvent -= this.method_2;
			healthController.EffectStartedEvent += this.method_1;
			healthController.EffectRemovedEvent += this.method_2;
			itemController.PlayerExamineEvent -= this.method_3;
			itemController.PlayerExamineEvent += this.method_3;
		}

		// Token: 0x0600E989 RID: 59785 RVA: 0x0021407C File Offset: 0x0021227C
		public void method_0(string itemName, float useTime)
		{
			base.ShowGameObject();
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
			this._itemName.text = itemName;
			this.coroutine_0 = base.StartCoroutine(this.method_4(useTime));
		}

		// Token: 0x0600E98A RID: 59786 RVA: 0x005B7078 File Offset: 0x005B5278
		public void method_1(IEffect effect)
		{
			this._caption.text = "USING".Localized(null);
			this._progressBarImage.color = this._defaultColor;
			if (effect is GInterface376 && EFTHardSettings.Instance.MED_EFFECT_USING_PANEL)
			{
				this.iEffect = effect;
				Item medItem = ((GInterface376)effect).MedItem;
				this.method_0(medItem.Name.Localized(null), effect.WorkStateTime);
				return;
			}
		}

		// Token: 0x0600E98B RID: 59787 RVA: 0x002140B7 File Offset: 0x002122B7
		public void method_2(IEffect effect)
		{
			if (this.iEffect != effect)
			{
				return;
			}
			this.iEffect = null;
			this.Close();
		}

		// Token: 0x0600E98C RID: 59788 RVA: 0x005B70EC File Offset: 0x005B52EC
		public void method_3(GEventArgs6 args)
		{
			if (args.Status != CommandStatus.Begin)
			{
				return;
			}
			this._caption.text = "EXAMINING".Localized(null);
			this._progressBarImage.color = this._examineColor;
			this.method_0(args.Item.Name.Localized(null), args.ExamineTime);
		}

		// Token: 0x0600E98D RID: 59789 RVA: 0x002140D0 File Offset: 0x002122D0
		public IEnumerator method_4(float duration)
		{
			UsingPanel.Class2805 @class = new UsingPanel.Class2805(0);
			@class.usingPanel_0 = this;
			@class.duration = duration;
			return @class;
		}

		// Token: 0x0600E98E RID: 59790 RVA: 0x002140E6 File Offset: 0x002122E6
		public void method_5()
		{
			this.coroutine_0 = null;
		}

		// Token: 0x0600E98F RID: 59791 RVA: 0x002140EF File Offset: 0x002122EF
		public override void Close()
		{
			base.Close();
			this.method_5();
		}

		// Token: 0x0400B141 RID: 45377
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x0400B142 RID: 45378
		[SerializeField]
		private CustomTextMeshProUGUI _itemName;

		// Token: 0x0400B143 RID: 45379
		[SerializeField]
		private Image _progressBarImage;

		// Token: 0x0400B144 RID: 45380
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400B145 RID: 45381
		[SerializeField]
		private Color _examineColor;

		// Token: 0x0400B146 RID: 45382
		private DateTime dateTime_0;

		// Token: 0x0400B147 RID: 45383
		private DateTime dateTime_1;

		// Token: 0x0400B148 RID: 45384
		private Coroutine coroutine_0;

		// Token: 0x0400B149 RID: 45385
		private IEffect iEffect;
	}
}
