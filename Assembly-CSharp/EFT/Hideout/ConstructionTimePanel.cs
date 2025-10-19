using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001421 RID: 5153
	public class ConstructionTimePanel : AbstractPanel<float>
	{
		// Token: 0x0600A581 RID: 42369 RVA: 0x004F1AD4 File Offset: 0x004EFCD4
		public override Task ShowContents()
		{
			ConstructionTimePanel.Struct673 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.constructionTimePanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ConstructionTimePanel.Struct673>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A582 RID: 42370 RVA: 0x004F1B18 File Offset: 0x004EFD18
		public override void SetInfo()
		{
			if (base.Info <= 0f)
			{
				this._constructTimeLabel.text = "INSTANT".Localized(null).ToUpper();
				return;
			}
			this._constructTimeLabel.text = Mathf.RoundToInt(base.Info / 3600f).ToString(CultureInfo.InvariantCulture) + " " + "HOURS".Localized(null);
		}

		// Token: 0x04008606 RID: 34310
		private const string string_0 = "HOURS";

		// Token: 0x04008607 RID: 34311
		private const string string_1 = "INSTANT";

		// Token: 0x04008608 RID: 34312
		[SerializeField]
		private CustomTextMeshProUGUI _constructTimeLabel;
	}
}
