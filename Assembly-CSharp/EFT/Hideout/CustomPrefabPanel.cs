using System;
using System.Threading.Tasks;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001422 RID: 5154
	public class CustomPrefabPanel : AbstractPanel<UIElement>
	{
		// Token: 0x0600A584 RID: 42372 RVA: 0x004F1B8C File Offset: 0x004EFD8C
		public override Task ShowContents()
		{
			this.uielement_0 = UnityEngine.Object.Instantiate<UIElement>(base.Info, base.transform);
			EAreaType type = base.AreaData.Template.Type;
			if (type != EAreaType.RestSpace)
			{
				if (type != EAreaType.EquipmentPresetsStand)
				{
					if (type == EAreaType.CircleOfCultists)
					{
						((CircleOfCultistsPanel)this.uielement_0).Show(base.InventoryController, base.AreaData, base.Session);
					}
				}
				else
				{
					((EquipmentPresetsPanel)this.uielement_0).Show(base.InventoryController.Inventory, base.AreaData.StashController, base.Session);
				}
			}
			else
			{
				((RestSpaceGamePanel)this.uielement_0).Show(base.InventoryController, base.AreaData, base.Session);
			}
			return Task.CompletedTask;
		}

		// Token: 0x0600A585 RID: 42373 RVA: 0x001E5DC9 File Offset: 0x001E3FC9
		public override void SetInfo()
		{
		}

		// Token: 0x0600A586 RID: 42374 RVA: 0x001E5DCB File Offset: 0x001E3FCB
		public override void Close()
		{
			if (this.uielement_0)
			{
				this.uielement_0.Close();
			}
			base.Close();
		}

		// Token: 0x04008609 RID: 34313
		private UIElement uielement_0;
	}
}
