using System;

namespace EFT.InputSystem
{
	// Token: 0x02001375 RID: 4981
	public enum ECommand
	{
		// Token: 0x040081CE RID: 33230
		None,
		// Token: 0x040081CF RID: 33231
		ToggleShooting,
		// Token: 0x040081D0 RID: 33232
		EndShooting,
		// Token: 0x040081D1 RID: 33233
		ToggleAlternativeShooting,
		// Token: 0x040081D2 RID: 33234
		ToggleSpeed,
		// Token: 0x040081D3 RID: 33235
		ChangeScope,
		// Token: 0x040081D4 RID: 33236
		ChangeScopeMagnification,
		// Token: 0x040081D5 RID: 33237
		CheckFireMode,
		// Token: 0x040081D6 RID: 33238
		DecreaseWalkSpeed,
		// Token: 0x040081D7 RID: 33239
		BeginInteracting,
		// Token: 0x040081D8 RID: 33240
		EndInteracting,
		// Token: 0x040081D9 RID: 33241
		BeginSpecialInteracting,
		// Token: 0x040081DA RID: 33242
		EndSpecialInteracting,
		// Token: 0x040081DB RID: 33243
		ThrowGrenade,
		// Token: 0x040081DC RID: 33244
		PressThrowGrenade,
		// Token: 0x040081DD RID: 33245
		NextGrenadeStage,
		// Token: 0x040081DE RID: 33246
		ReloadWeapon,
		// Token: 0x040081DF RID: 33247
		NextMagazine,
		// Token: 0x040081E0 RID: 33248
		PreviousMagazine,
		// Token: 0x040081E1 RID: 33249
		QuickReloadWeapon,
		// Token: 0x040081E2 RID: 33250
		ChangeWeaponMode,
		// Token: 0x040081E3 RID: 33251
		ForceAutoWeaponMode,
		// Token: 0x040081E4 RID: 33252
		ToggleDuck,
		// Token: 0x040081E5 RID: 33253
		ToggleSprinting,
		// Token: 0x040081E6 RID: 33254
		EndSprinting,
		// Token: 0x040081E7 RID: 33255
		ToggleBreathing,
		// Token: 0x040081E8 RID: 33256
		EndBreathing,
		// Token: 0x040081E9 RID: 33257
		ToggleProne,
		// Token: 0x040081EA RID: 33258
		ResetLookDirection,
		// Token: 0x040081EB RID: 33259
		NextWalkPose,
		// Token: 0x040081EC RID: 33260
		PreviousWalkPose,
		// Token: 0x040081ED RID: 33261
		ToggleStepLeft,
		// Token: 0x040081EE RID: 33262
		ToggleStepRight,
		// Token: 0x040081EF RID: 33263
		ReturnFromLeftStep,
		// Token: 0x040081F0 RID: 33264
		ReturnFromRightStep,
		// Token: 0x040081F1 RID: 33265
		ExamineWeapon,
		// Token: 0x040081F2 RID: 33266
		ToggleInventory,
		// Token: 0x040081F3 RID: 33267
		SelectKnife,
		// Token: 0x040081F4 RID: 33268
		ToggleTacticalDevice,
		// Token: 0x040081F5 RID: 33269
		Jump,
		// Token: 0x040081F6 RID: 33270
		SelectFirstPrimaryWeapon,
		// Token: 0x040081F7 RID: 33271
		SelectSecondPrimaryWeapon,
		// Token: 0x040081F8 RID: 33272
		SelectSecondaryWeapon,
		// Token: 0x040081F9 RID: 33273
		QuickSelectSecondaryWeapon,
		// Token: 0x040081FA RID: 33274
		LeftStanceToggle,
		// Token: 0x040081FB RID: 33275
		SetLeftStance,
		// Token: 0x040081FC RID: 33276
		SelectFastSlot4,
		// Token: 0x040081FD RID: 33277
		SelectFastSlot5,
		// Token: 0x040081FE RID: 33278
		SelectFastSlot6,
		// Token: 0x040081FF RID: 33279
		SelectFastSlot7,
		// Token: 0x04008200 RID: 33280
		SelectFastSlot8,
		// Token: 0x04008201 RID: 33281
		SelectFastSlot9,
		// Token: 0x04008202 RID: 33282
		SelectFastSlot0,
		// Token: 0x04008203 RID: 33283
		FoldStock,
		// Token: 0x04008204 RID: 33284
		ChangePointOfView,
		// Token: 0x04008205 RID: 33285
		Escape,
		// Token: 0x04008206 RID: 33286
		Enter,
		// Token: 0x04008207 RID: 33287
		CheckAmmo,
		// Token: 0x04008208 RID: 33288
		EndAlternativeShooting,
		// Token: 0x04008209 RID: 33289
		NextTacticalDevice,
		// Token: 0x0400820A RID: 33290
		QuickKnifeKick,
		// Token: 0x0400820B RID: 33291
		MumbleEnd,
		// Token: 0x0400820C RID: 33292
		DisplayTimer,
		// Token: 0x0400820D RID: 33293
		DisplayTimerAndExits,
		// Token: 0x0400820E RID: 33294
		ToggleGoggles,
		// Token: 0x0400820F RID: 33295
		ToggleLeanRight,
		// Token: 0x04008210 RID: 33296
		ToggleLeanLeft,
		// Token: 0x04008211 RID: 33297
		ToggleAnimBlindFireAbove,
		// Token: 0x04008212 RID: 33298
		ToggleAnimBlindFireRight,
		// Token: 0x04008213 RID: 33299
		EndAnimBlindFireAbove,
		// Token: 0x04008214 RID: 33300
		EndAnimBlindFireRight,
		// Token: 0x04008215 RID: 33301
		BlindShootEnd,
		// Token: 0x04008216 RID: 33302
		LeanLeftSlow,
		// Token: 0x04008217 RID: 33303
		CheckChamber,
		// Token: 0x04008218 RID: 33304
		MumbleToggle,
		// Token: 0x04008219 RID: 33305
		ToggleMumbleDropdown,
		// Token: 0x0400821A RID: 33306
		MumbleDropdownHide,
		// Token: 0x0400821B RID: 33307
		QuickMumbleStart,
		// Token: 0x0400821C RID: 33308
		ScrollNext,
		// Token: 0x0400821D RID: 33309
		ScrollPrevious,
		// Token: 0x0400821E RID: 33310
		ToggleWalk,
		// Token: 0x0400821F RID: 33311
		EndWalk,
		// Token: 0x04008220 RID: 33312
		EndLeanLeft,
		// Token: 0x04008221 RID: 33313
		EndLeanRight,
		// Token: 0x04008222 RID: 33314
		RestorePose,
		// Token: 0x04008223 RID: 33315
		OpticCalibrationSwitchUp,
		// Token: 0x04008224 RID: 33316
		OpticCalibrationSwitchDown,
		// Token: 0x04008225 RID: 33317
		MakeScreenshot,
		// Token: 0x04008226 RID: 33318
		ShowConsole,
		// Token: 0x04008227 RID: 33319
		ThrowItem,
		// Token: 0x04008228 RID: 33320
		ToggleInfo,
		// Token: 0x04008229 RID: 33321
		DropBackpack,
		// Token: 0x0400822A RID: 33322
		ChamberUnload,
		// Token: 0x0400822B RID: 33323
		UnloadMagazine,
		// Token: 0x0400822C RID: 33324
		TryHighThrow,
		// Token: 0x0400822D RID: 33325
		FinishHighThrow,
		// Token: 0x0400822E RID: 33326
		TryLowThrow,
		// Token: 0x0400822F RID: 33327
		FinishLowThrow,
		// Token: 0x04008230 RID: 33328
		F1,
		// Token: 0x04008231 RID: 33329
		F2,
		// Token: 0x04008232 RID: 33330
		F3,
		// Token: 0x04008233 RID: 33331
		F4,
		// Token: 0x04008234 RID: 33332
		F5,
		// Token: 0x04008235 RID: 33333
		F6,
		// Token: 0x04008236 RID: 33334
		F7,
		// Token: 0x04008237 RID: 33335
		F8,
		// Token: 0x04008238 RID: 33336
		F9,
		// Token: 0x04008239 RID: 33337
		F10,
		// Token: 0x0400823A RID: 33338
		F11,
		// Token: 0x0400823B RID: 33339
		F12,
		// Token: 0x0400823C RID: 33340
		DoubleF1,
		// Token: 0x0400823D RID: 33341
		DoubleF2,
		// Token: 0x0400823E RID: 33342
		DoubleF3,
		// Token: 0x0400823F RID: 33343
		DoubleF4,
		// Token: 0x04008240 RID: 33344
		DoubleF5,
		// Token: 0x04008241 RID: 33345
		DoubleF6,
		// Token: 0x04008242 RID: 33346
		DoubleF7,
		// Token: 0x04008243 RID: 33347
		DoubleF8,
		// Token: 0x04008244 RID: 33348
		DoubleF9,
		// Token: 0x04008245 RID: 33349
		DoubleF10,
		// Token: 0x04008246 RID: 33350
		DoubleF11,
		// Token: 0x04008247 RID: 33351
		DoubleF12,
		// Token: 0x04008248 RID: 33352
		ToggleTalk,
		// Token: 0x04008249 RID: 33353
		StopTalk,
		// Token: 0x0400824A RID: 33354
		ToggleVoip,
		// Token: 0x0400824B RID: 33355
		Vaulting,
		// Token: 0x0400824C RID: 33356
		VaultingEnd,
		// Token: 0x0400824D RID: 33357
		PressSlot4,
		// Token: 0x0400824E RID: 33358
		PressSlot5,
		// Token: 0x0400824F RID: 33359
		PressSlot6,
		// Token: 0x04008250 RID: 33360
		PressSlot7,
		// Token: 0x04008251 RID: 33361
		PressSlot8,
		// Token: 0x04008252 RID: 33362
		PressSlot9,
		// Token: 0x04008253 RID: 33363
		PressSlot0,
		// Token: 0x04008254 RID: 33364
		ToggleHeadLight,
		// Token: 0x04008255 RID: 33365
		SwitchHeadLight,
		// Token: 0x04008256 RID: 33366
		ToggleBlindAbove,
		// Token: 0x04008257 RID: 33367
		ToggleBlindRight,
		// Token: 0x04008258 RID: 33368
		ScopeZoomIn,
		// Token: 0x04008259 RID: 33369
		ScopeZoomOut,
		// Token: 0x0400825A RID: 33370
		WeaponMounting,
		// Token: 0x0400825B RID: 33371
		ToggleBipods,
		// Token: 0x0400825C RID: 33372
		ReleaseTactical,
		// Token: 0x0400825D RID: 33373
		ToggleTacticalInteraction,
		// Token: 0x0400825E RID: 33374
		TogglePinMode,
		// Token: 0x0400825F RID: 33375
		ToggleLockMode,
		// Token: 0x04008260 RID: 33376
		ExitPinLockMode
	}
}
