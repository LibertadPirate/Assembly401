using System;

namespace EFT.UI
{
	// Token: 0x02001EDF RID: 7903
	public class ToggleSelectableTab : Tab
	{
		// Token: 0x17002901 RID: 10497
		// (get) Token: 0x0600F327 RID: 62247 RVA: 0x0021B742 File Offset: 0x00219942
		public override bool CanHandlePointerClick
		{
			get
			{
				return this.Interactable;
			}
		}

		// Token: 0x0600F328 RID: 62248 RVA: 0x0021B74A File Offset: 0x0021994A
		public override void HandlePointerClick(bool isSelectedNow)
		{
			base.HandlePointerClick(isSelectedNow);
			if (isSelectedNow)
			{
				this.Deselect().HandleExceptions();
				return;
			}
			this.Select(true, false);
		}
	}
}
