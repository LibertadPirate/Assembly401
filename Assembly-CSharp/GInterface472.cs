using System;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.Gestures;
using EFT.UI.Screens;

// Token: 0x02001D90 RID: 7568
public interface GInterface472
{
	// Token: 0x170027E9 RID: 10217
	// (get) Token: 0x0600E7C8 RID: 59336
	GamePlayerOwner Owner { get; }

	// Token: 0x170027EA RID: 10218
	// (get) Token: 0x0600E7C9 RID: 59337
	GesturesQuickPanel GesturesQuickPanel { get; }

	// Token: 0x170027EB RID: 10219
	// (get) Token: 0x0600E7CA RID: 59338
	InsuranceCompanyClass Insurance { get; }

	// Token: 0x170027EC RID: 10220
	// (get) Token: 0x0600E7CB RID: 59339
	bool AzimuthActive { get; }

	// Token: 0x0600E7CC RID: 59340
	void SubscribeOnMalfunctions(Action<Weapon> func);

	// Token: 0x0600E7CD RID: 59341
	void UnsubscribeFromMalfunctions(Action<Weapon> func);

	// Token: 0x0600E7CE RID: 59342
	void ShowAzimuthPanel(Func<int> valueGetter);

	// Token: 0x0600E7CF RID: 59343
	void HideAzimuthPanel();

	// Token: 0x0600E7D0 RID: 59344
	void ShowAmmoDetails(int ammoCount, int maxAmmoCount, int mastering, string details, bool foldingMechanimWeapon);

	// Token: 0x0600E7D1 RID: 59345
	void ShowFireMode(Weapon.EFireMode fireMode);

	// Token: 0x0600E7D2 RID: 59346
	void ShowAmmoCountZeroingPanel(string message);

	// Token: 0x170027ED RID: 10221
	// (get) Token: 0x0600E7D3 RID: 59347
	bool AllowQuickPanel { get; }

	// Token: 0x170027EE RID: 10222
	// (get) Token: 0x0600E7D4 RID: 59348
	bool AllowHealthPanel { get; }

	// Token: 0x170027EF RID: 10223
	// (get) Token: 0x0600E7D5 RID: 59349
	bool AllowStancePanel { get; }

	// Token: 0x170027F0 RID: 10224
	// (get) Token: 0x0600E7D6 RID: 59350
	bool AmmoSelectorAvailable { get; }

	// Token: 0x140003BB RID: 955
	// (add) Token: 0x0600E7D7 RID: 59351
	// (remove) Token: 0x0600E7D8 RID: 59352
	event Action OnShow;

	// Token: 0x140003BC RID: 956
	// (add) Token: 0x0600E7D9 RID: 59353
	// (remove) Token: 0x0600E7DA RID: 59354
	event Action OnClose;

	// Token: 0x0600E7DB RID: 59355
	void ShowScreen(EScreenState screenState);

	// Token: 0x0600E7DC RID: 59356
	void CloseScreen();

	// Token: 0x170027F1 RID: 10225
	// (get) Token: 0x0600E7DD RID: 59357
	bool Closed { get; }

	// Token: 0x0600E7DE RID: 59358
	void ShowRaidTime();
}
