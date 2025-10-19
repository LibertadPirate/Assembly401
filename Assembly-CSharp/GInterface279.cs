using System;
using EFT.Airdrop;
using EFT.InventoryLogic;

// Token: 0x020015BD RID: 5565
public interface GInterface279
{
	// Token: 0x0600AFDB RID: 45019
	void SendAirdropContainerData(EAirdropType containerType, Item item, int ObjectId);

	// Token: 0x0600AFDC RID: 45020
	void SendFlareSuccessEvent(string profileId, bool canSendAirdrop);
}
