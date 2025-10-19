using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001463 RID: 5219
	public class UnitReadyPanel : AbstractPanel<EAreaStatus>
	{
		// Token: 0x0600A732 RID: 42802 RVA: 0x004F5CE0 File Offset: 0x004F3EE0
		public override Task ShowContents()
		{
			UnitReadyPanel.Struct691 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.unitReadyPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<UnitReadyPanel.Struct691>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A733 RID: 42803 RVA: 0x004F5D24 File Offset: 0x004F3F24
		public override void SetInfo()
		{
			this._statusLabel.text = base.AreaData.Status.ToString().Localized(null).ToUpper();
			this._descriptionLabel.text = "Unit is ready to be installed".Localized(null).ToUpper();
		}

		// Token: 0x04008725 RID: 34597
		private const string string_0 = "Unit is ready to be installed";

		// Token: 0x04008726 RID: 34598
		[SerializeField]
		private CustomTextMeshProUGUI _statusLabel;

		// Token: 0x04008727 RID: 34599
		[SerializeField]
		private CustomTextMeshProUGUI _descriptionLabel;
	}
}
