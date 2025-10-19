using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E6E RID: 7790
	public class PlayerNamePanel : MonoBehaviour
	{
		// Token: 0x0600F047 RID: 61511 RVA: 0x005D2E1C File Offset: 0x005D101C
		public void Set(Profile profile)
		{
			InfoClass info = profile.Info;
			this.Set(info.Side != EPlayerSide.Savage, info.SelectedMemberCategory, profile.GetCorrectedNickname(), 23, info.PrestigeLevel);
		}

		// Token: 0x0600F048 RID: 61512 RVA: 0x005D2E58 File Offset: 0x005D1058
		public void Set(bool showDetails, EMemberCategory category, string nickname, int textSize = 23, int prestigeLevel = 0)
		{
			this._description.text = ((!showDetails) ? string.Empty : "YOUR MAIN CHARACTER".Localized(null));
			this._name.text = nickname;
			this._name.fontSize = (float)textSize;
			this._icon.Show(showDetails ? category : EMemberCategory.Default, null, true, prestigeLevel);
		}

		// Token: 0x0400B711 RID: 46865
		public const string MAIN_CHARACTER_DESCRIPTION = "YOUR MAIN CHARACTER";

		// Token: 0x0400B712 RID: 46866
		[SerializeField]
		private CustomTextMeshProUGUI _name;

		// Token: 0x0400B713 RID: 46867
		[SerializeField]
		private CustomTextMeshProUGUI _description;

		// Token: 0x0400B714 RID: 46868
		[SerializeField]
		private ChatSpecialIcon _icon;
	}
}
