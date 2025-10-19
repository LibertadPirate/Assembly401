using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;

namespace EFT.UI.Insurance
{
	// Token: 0x020020BB RID: 8379
	public class InsuredItemsScreen : UIElement
	{
		// Token: 0x060105D5 RID: 67029 RVA: 0x00627F30 File Offset: 0x00626130
		public void Show(InsuranceCompanyClass insurance)
		{
			base.ShowGameObject();
			this.insuranceCompanyClass = insurance;
			this.UI.AddDisposable(this.insuranceCompanyClass.InsuredItems.ItemsChanged.Bind(new Action(this.method_0)));
			GClass3823<ItemClass, InsuredItemPanel> gclass = this.gclass3823_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.gclass3823_0 = this.UI.AddDisposable<GClass3823<ItemClass, InsuredItemPanel>>(new GClass3823<ItemClass, InsuredItemPanel>(this.insuranceCompanyClass.InsuredItems, this._insuredItemPanel, this._insuredItemsContainer, new Action<ItemClass, InsuredItemPanel>(InsuredItemsScreen.Class3482.class3482_0.method_0)));
		}

		// Token: 0x060105D6 RID: 67030 RVA: 0x0022A1FC File Offset: 0x002283FC
		public void method_0()
		{
			this._insuredItemsCount.text = string.Format("{0} items insured".Localized(null), this.insuranceCompanyClass.InsuredItems.Count);
		}

		// Token: 0x0400C9AB RID: 51627
		[SerializeField]
		private TextMeshProUGUI _insuredItemsCount;

		// Token: 0x0400C9AC RID: 51628
		[SerializeField]
		private InsuredItemPanel _insuredItemPanel;

		// Token: 0x0400C9AD RID: 51629
		[SerializeField]
		private RectTransform _insuredItemsContainer;

		// Token: 0x0400C9AE RID: 51630
		private GClass3823<ItemClass, InsuredItemPanel> gclass3823_0;

		// Token: 0x0400C9AF RID: 51631
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0200381F RID: 14367
		[CompilerGenerated]
		[Serializable]
		public class Class3482
		{
			// Token: 0x060156EF RID: 87791 RVA: 0x0026139E File Offset: 0x0025F59E
			public void method_0(ItemClass item, InsuredItemPanel view)
			{
				view.Show(item.Name, Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[item.InsurerId].Nickname.Localized(null), ItemViewFactory.GetItemType(item.Type));
			}

			// Token: 0x040122D5 RID: 74453
			public static readonly InsuredItemsScreen.Class3482 class3482_0 = new InsuredItemsScreen.Class3482();

			// Token: 0x040122D6 RID: 74454
			public static Action<ItemClass, InsuredItemPanel> action_0;
		}
	}
}
