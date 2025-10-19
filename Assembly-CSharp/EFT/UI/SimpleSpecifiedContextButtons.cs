using System;
using EFT.InventoryLogic;
using EFT.UI.Chat;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E8C RID: 7820
	public class SimpleSpecifiedContextButtons : MonoBehaviour
	{
		// Token: 0x0600F138 RID: 61752 RVA: 0x005D6A84 File Offset: 0x005D4C84
		public SimpleContextMenuButton GetSpecifiedButton<T>(T key, SimpleContextMenuButton defaultButton)
		{
			if (key is EItemInfoButton)
			{
				EItemInfoButton key2 = key as EItemInfoButton;
				return this._itemInfoButtons.GetTemplate(key2, defaultButton);
			}
			if (key is EFriendInteractionButton)
			{
				EFriendInteractionButton key3 = key as EFriendInteractionButton;
				return this._friendInteractionButtons.GetTemplate(key3, defaultButton);
			}
			if (key is GClass3782.EWishlistInteractions)
			{
				GClass3782.EWishlistInteractions key4 = key as GClass3782.EWishlistInteractions;
				return this._wishlistInteractions.GetTemplate(key4, defaultButton);
			}
			return defaultButton;
		}

		// Token: 0x0400B7EF RID: 47087
		[SerializeField]
		private SimpleSpecifiedContextButtons.ItemInfoButtonDictionary _itemInfoButtons;

		// Token: 0x0400B7F0 RID: 47088
		[SerializeField]
		private SimpleSpecifiedContextButtons.FriendInteractionButtonDictionary _friendInteractionButtons;

		// Token: 0x0400B7F1 RID: 47089
		[SerializeField]
		private SimpleSpecifiedContextButtons.WishlistInteractionsDictionary _wishlistInteractions;

		// Token: 0x0200357D RID: 13693
		[Serializable]
		public class ButtonTemplateDictionary<TEnum> : SerializableEnumDictionary<TEnum, SimpleContextMenuButton> where TEnum : struct, Enum
		{
			// Token: 0x06014EDD RID: 85725 RVA: 0x00702A10 File Offset: 0x00700C10
			public SimpleContextMenuButton GetTemplate(TEnum key, SimpleContextMenuButton defaultButton)
			{
				SimpleContextMenuButton simpleContextMenuButton;
				if (base.TryGetValue(key, out simpleContextMenuButton) && !(simpleContextMenuButton == null))
				{
					return simpleContextMenuButton;
				}
				return defaultButton;
			}
		}

		// Token: 0x0200357E RID: 13694
		[Serializable]
		public class ItemInfoButtonDictionary : SimpleSpecifiedContextButtons.ButtonTemplateDictionary<EItemInfoButton>
		{
		}

		// Token: 0x0200357F RID: 13695
		[Serializable]
		public class FriendInteractionButtonDictionary : SimpleSpecifiedContextButtons.ButtonTemplateDictionary<EFriendInteractionButton>
		{
		}

		// Token: 0x02003580 RID: 13696
		[Serializable]
		public class WishlistInteractionsDictionary : SimpleSpecifiedContextButtons.ButtonTemplateDictionary<GClass3782.EWishlistInteractions>
		{
		}
	}
}
