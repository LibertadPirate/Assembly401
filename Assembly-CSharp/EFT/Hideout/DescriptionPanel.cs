using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001423 RID: 5155
	public class DescriptionPanel : AbstractPanel<string>
	{
		// Token: 0x0600A588 RID: 42376 RVA: 0x004F1C4C File Offset: 0x004EFE4C
		public override Task ShowContents()
		{
			DescriptionPanel.Struct674 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.descriptionPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<DescriptionPanel.Struct674>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A589 RID: 42377 RVA: 0x004F1C90 File Offset: 0x004EFE90
		public override void SetInfo()
		{
			this._descriptionLabel.text = string.Format("hideout_area_{0}_stage_{1}_description", (int)base.AreaData.Template.Type, base.Stage.Level).Localized(null);
		}

		// Token: 0x0400860A RID: 34314
		[SerializeField]
		private CustomTextMeshProUGUI _descriptionLabel;
	}
}
