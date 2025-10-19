using System;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DA4 RID: 7588
	[RequireComponent(typeof(BattleUIComponentAnimation))]
	public class AmmoCountPanel : UIElement
	{
		// Token: 0x0600E85C RID: 59484 RVA: 0x00212FDD File Offset: 0x002111DD
		public void ShowFireMode(Weapon.EFireMode fireMode)
		{
			this.Show(fireMode.ToString().Localized(null), null);
		}

		// Token: 0x0600E85D RID: 59485 RVA: 0x005B2CB4 File Offset: 0x005B0EB4
		public void Show(string message, string details = null)
		{
			base.ShowGameObject();
			if (this.battleUIComponentAnimation_0 == null)
			{
				this.battleUIComponentAnimation_0 = base.gameObject.GetComponent<BattleUIComponentAnimation>();
			}
			this._ammoCount.text = message;
			this._ammoDetails.gameObject.SetActive(details != null);
			this._ammoDetails.text = details;
			this.battleUIComponentAnimation_0.Show(true, 0f).HandleExceptions();
		}

		// Token: 0x0600E85E RID: 59486 RVA: 0x005B2D28 File Offset: 0x005B0F28
		public static string GetAmmoCountByLevel(int ammoCount, int maxAmmoCount, int level)
		{
			if (ammoCount >= maxAmmoCount - 1)
			{
				return "Full".Localized(null);
			}
			if (ammoCount == 0)
			{
				return "Empty".Localized(null);
			}
			if (level == 0)
			{
				return AmmoCountPanel.string_0[(int)(3.33f * (float)ammoCount / (float)maxAmmoCount + 0.5f)].Localized(null);
			}
			if (level != 1)
			{
				return ammoCount.ToString();
			}
			if (maxAmmoCount <= 10)
			{
				return ammoCount.ToString();
			}
			if (ammoCount >= 5)
			{
				return "Approx.".Localized(null) + " " + ((int)((float)ammoCount / 5f + 0.5f) * 5).ToString();
			}
			return "Less than 5".Localized(null);
		}

		// Token: 0x0600E85F RID: 59487 RVA: 0x00212FF9 File Offset: 0x002111F9
		public static string GetAmmoCountByLevelForFoldingMechanismWeapon(int ammoCount, int maxAmmoCount)
		{
			if (ammoCount >= maxAmmoCount)
			{
				return "Full".Localized(null);
			}
			if (ammoCount == 0)
			{
				return "Empty".Localized(null);
			}
			return ammoCount.ToString();
		}

		// Token: 0x0600E860 RID: 59488 RVA: 0x00213021 File Offset: 0x00211221
		public void Hide()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Hide(0f).HandleExceptions();
			}
		}

		// Token: 0x0600E861 RID: 59489 RVA: 0x00213046 File Offset: 0x00211246
		public override void Close()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Close();
			}
			base.Close();
		}

		// Token: 0x0400B005 RID: 45061
		[SerializeField]
		private CustomTextMeshProUGUI _ammoCount;

		// Token: 0x0400B006 RID: 45062
		[SerializeField]
		private CustomTextMeshProUGUI _ammoDetails;

		// Token: 0x0400B007 RID: 45063
		private BattleUIComponentAnimation battleUIComponentAnimation_0;

		// Token: 0x0400B008 RID: 45064
		private static readonly string[] string_0 = new string[]
		{
			"Almost empty",
			"Less than half",
			"About half",
			"Almost full"
		};
	}
}
