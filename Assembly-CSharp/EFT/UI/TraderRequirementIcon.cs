using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Hideout;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001ED2 RID: 7890
	public class TraderRequirementIcon : UIElement
	{
		// Token: 0x0600F2DA RID: 62170 RVA: 0x005DD928 File Offset: 0x005DBB28
		public void Show(GClass2455 requirement)
		{
			TraderLoyaltyRequirement traderLoyaltyRequirement = requirement as TraderLoyaltyRequirement;
			if (traderLoyaltyRequirement != null)
			{
				this._rankPanel.Show(traderLoyaltyRequirement.LoyaltyLevel, requirement.Trader.MaxLoyaltyLevel);
			}
			else
			{
				this._rankPanel.Close();
			}
			base.ShowGameObject();
			this.method_0(requirement.Trader.Settings).HandleExceptions();
		}

		// Token: 0x0600F2DB RID: 62171 RVA: 0x005DD984 File Offset: 0x005DBB84
		public Task method_0(BackendConfigSettingsClass.TraderSettings traderSettings)
		{
			TraderRequirementIcon.Struct1120 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.traderRequirementIcon_0 = this;
			@struct.traderSettings = traderSettings;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TraderRequirementIcon.Struct1120>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400B9BE RID: 47550
		[SerializeField]
		private Image _avatar;

		// Token: 0x0400B9BF RID: 47551
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B9C0 RID: 47552
		[SerializeField]
		private RankPanel _rankPanel;
	}
}
