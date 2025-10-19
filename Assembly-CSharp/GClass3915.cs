using System;
using EFT.InventoryLogic;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;

// Token: 0x02001FF7 RID: 8183
public class GClass3915 : GClass3912<GClass3915, MatchmakerKeyAccessScreen>
{
	// Token: 0x17002A38 RID: 10808
	// (get) Token: 0x0600FD58 RID: 64856 RVA: 0x002234E3 File Offset: 0x002216E3
	public override EEftScreenType ScreenType
	{
		get
		{
			return EEftScreenType.KeyAccess;
		}
	}

	// Token: 0x17002A39 RID: 10809
	// (get) Token: 0x0600FD59 RID: 64857 RVA: 0x002234E7 File Offset: 0x002216E7
	public override bool KeyScreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600FD5A RID: 64858 RVA: 0x002234EA File Offset: 0x002216EA
	public GClass3915(InventoryController itemController, string[] requiredKeys, MatchmakerPlayerControllerClass matchmakerPlayersController, ESessionMode sessionMode) : base(matchmakerPlayersController, sessionMode)
	{
		this.ItemController = itemController;
		this.RequiredKeys = requiredKeys;
	}

	// Token: 0x0400C282 RID: 49794
	public readonly InventoryController ItemController;

	// Token: 0x0400C283 RID: 49795
	public readonly string[] RequiredKeys;
}
