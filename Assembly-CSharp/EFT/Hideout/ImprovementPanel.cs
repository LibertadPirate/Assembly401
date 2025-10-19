using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013C2 RID: 5058
	public class ImprovementPanel : AbstractPanel<bool>
	{
		// Token: 0x0600A1F3 RID: 41459 RVA: 0x004E7560 File Offset: 0x004E5760
		public override Task ShowContents()
		{
			ImprovementPanel.Struct644 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.improvementPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ImprovementPanel.Struct644>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A1F4 RID: 41460 RVA: 0x001E3966 File Offset: 0x001E1B66
		public override void SetInfo()
		{
		}

		// Token: 0x0600A1F6 RID: 41462 RVA: 0x001E3970 File Offset: 0x001E1B70
		[CompilerGenerated]
		public ImprovementView method_1(GClass2427 arg)
		{
			return this._improvementViewTemplate;
		}

		// Token: 0x0600A1F7 RID: 41463 RVA: 0x001E3978 File Offset: 0x001E1B78
		[CompilerGenerated]
		public Transform method_2(GClass2427 arg)
		{
			return this._container;
		}

		// Token: 0x0600A1F8 RID: 41464 RVA: 0x001E3980 File Offset: 0x001E1B80
		[CompilerGenerated]
		public void method_3(GClass2427 improvement, ImprovementView view)
		{
			view.Show(ItemUiContext.Instance, base.InventoryController, improvement, base.AreaData);
		}

		// Token: 0x040083F1 RID: 33777
		[SerializeField]
		private ImprovementView _improvementViewTemplate;

		// Token: 0x040083F2 RID: 33778
		[SerializeField]
		private RectTransform _container;

		// Token: 0x040083F3 RID: 33779
		private Dictionary<ProductionBuildAbstractClass, GInterface251> dictionary_0;

		// Token: 0x040083F4 RID: 33780
		private GClass3820<GClass2440, ProduceView> gclass3820_0;
	}
}
