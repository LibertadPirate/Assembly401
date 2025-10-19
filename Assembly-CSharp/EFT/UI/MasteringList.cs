using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using TMPro;

namespace EFT.UI
{
	// Token: 0x02001EAF RID: 7855
	public class MasteringList : MasteringContainer<MasteringPanel>
	{
		// Token: 0x0600F221 RID: 61985 RVA: 0x0021AB70 File Offset: 0x00218D70
		public void Show(KeyValuePair<string, MasterSkillClass>[] skills, DropDownBox sortMethod, DropDownBox filterMethod, TMP_InputField inputField, InventoryController inventoryController)
		{
			base.Show(skills, sortMethod, filterMethod, inputField, inventoryController, new Action<KeyValuePair<string, MasterSkillClass>, MasteringPanel>(MasteringList.Class3029.class3029_0.method_0));
		}

		// Token: 0x020035A0 RID: 13728
		[CompilerGenerated]
		[Serializable]
		public class Class3029
		{
			// Token: 0x06014F35 RID: 85813 RVA: 0x0025B741 File Offset: 0x00259941
			public void method_0(KeyValuePair<string, MasterSkillClass> skill, MasteringPanel skillView)
			{
				skillView.Show(skill);
			}

			// Token: 0x04011A9C RID: 72348
			public static readonly MasteringList.Class3029 class3029_0 = new MasteringList.Class3029();

			// Token: 0x04011A9D RID: 72349
			public static Action<KeyValuePair<string, MasterSkillClass>, MasteringPanel> action_0;
		}
	}
}
