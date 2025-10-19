using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001EB2 RID: 7858
	public class MasteringThumbs : MasteringContainer<MasteringIcon>
	{
		// Token: 0x0600F22C RID: 61996 RVA: 0x0021AC37 File Offset: 0x00218E37
		public void Show(KeyValuePair<string, MasterSkillClass>[] skills, DropDownBox sortMethod, DropDownBox filterMethod, TMP_InputField inputField, InventoryController inventoryController)
		{
			this.masteringTooltip_0 = ItemUiContext.Instance.MasteringTooltip;
			base.Show(skills, sortMethod, filterMethod, inputField, inventoryController, new Action<KeyValuePair<string, MasterSkillClass>, MasteringIcon>(this.method_0));
		}

		// Token: 0x0600F22E RID: 61998 RVA: 0x005D9C84 File Offset: 0x005D7E84
		[CompilerGenerated]
		public void method_0(KeyValuePair<string, MasterSkillClass> skill, MasteringIcon skillIcon)
		{
			MasteringThumbs.Class3035 @class = new MasteringThumbs.Class3035();
			@class.masteringThumbs_0 = this;
			@class.skill = skill;
			skillIcon.Show(@class.skill, new Action<bool, PointerEventData>(@class.method_0));
		}

		// Token: 0x0400B8D2 RID: 47314
		private MasteringTooltip masteringTooltip_0;

		// Token: 0x020035A6 RID: 13734
		[CompilerGenerated]
		public class Class3035
		{
			// Token: 0x06014F47 RID: 85831 RVA: 0x0025B894 File Offset: 0x00259A94
			public void method_0(bool hover, PointerEventData eventData)
			{
				if (hover)
				{
					this.masteringThumbs_0.masteringTooltip_0.Show(this.skill);
					return;
				}
				this.masteringThumbs_0.masteringTooltip_0.Close();
			}

			// Token: 0x04011AA8 RID: 72360
			public KeyValuePair<string, MasterSkillClass> skill;

			// Token: 0x04011AA9 RID: 72361
			public MasteringThumbs masteringThumbs_0;
		}
	}
}
