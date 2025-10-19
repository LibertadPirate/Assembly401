using System;

namespace EFT.Hideout
{
	// Token: 0x020013F2 RID: 5106
	public class EquipmentPresetsStandBehaviour : GClass2447, GInterface254
	{
		// Token: 0x0600A432 RID: 42034 RVA: 0x001E4F3C File Offset: 0x001E313C
		public bool TryGetTooltipText(out string tooltip)
		{
			tooltip = string.Format("EAreaType/{0}/Tooltip", base.HideoutArea_0.AreaTemplate.Type).Localized(null);
			return !tooltip.IsNullOrEmpty();
		}
	}
}
