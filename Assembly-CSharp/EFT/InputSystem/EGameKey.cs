using System;

namespace EFT.InputSystem
{
	// Token: 0x02001374 RID: 4980
	public enum EGameKey
	{
		// Token: 0x04008151 RID: 33105
		None,
		// Token: 0x04008152 RID: 33106
		Shoot,
		// Token: 0x04008153 RID: 33107
		Aim,
		// Token: 0x04008154 RID: 33108
		WeaponPunch,
		// Token: 0x04008155 RID: 33109
		Next,
		// Token: 0x04008156 RID: 33110
		Previous,
		// Token: 0x04008157 RID: 33111
		Interact,
		// Token: 0x04008158 RID: 33112
		ThrowGrenade,
		// Token: 0x04008159 RID: 33113
		ReloadWeapon,
		// Token: 0x0400815A RID: 33114
		ShootingMode,
		// Token: 0x0400815B RID: 33115
		Prone,
		// Token: 0x0400815C RID: 33116
		Sprint,
		// Token: 0x0400815D RID: 33117
		Duck,
		// Token: 0x0400815E RID: 33118
		ExamineWeapon = 14,
		// Token: 0x0400815F RID: 33119
		Inventory,
		// Token: 0x04008160 RID: 33120
		Knife,
		// Token: 0x04008161 RID: 33121
		DropItem,
		// Token: 0x04008162 RID: 33122
		Jump = 19,
		// Token: 0x04008163 RID: 33123
		PrimaryWeaponFirst,
		// Token: 0x04008164 RID: 33124
		PrimaryWeaponSecond,
		// Token: 0x04008165 RID: 33125
		SecondaryWeapon,
		// Token: 0x04008166 RID: 33126
		ChangePointOfView,
		// Token: 0x04008167 RID: 33127
		Escape,
		// Token: 0x04008168 RID: 33128
		CheckAmmo,
		// Token: 0x04008169 RID: 33129
		Slot4,
		// Token: 0x0400816A RID: 33130
		Slot5,
		// Token: 0x0400816B RID: 33131
		Slot6,
		// Token: 0x0400816C RID: 33132
		Slot7,
		// Token: 0x0400816D RID: 33133
		Slot8,
		// Token: 0x0400816E RID: 33134
		Slot9,
		// Token: 0x0400816F RID: 33135
		Slot0,
		// Token: 0x04008170 RID: 33136
		QuickKnife,
		// Token: 0x04008171 RID: 33137
		ToggleLauncher,
		// Token: 0x04008172 RID: 33138
		WatchTime,
		// Token: 0x04008173 RID: 33139
		ToggleGoggles,
		// Token: 0x04008174 RID: 33140
		LeanLockLeft,
		// Token: 0x04008175 RID: 33141
		LeanLockRight,
		// Token: 0x04008176 RID: 33142
		CheckChamber,
		// Token: 0x04008177 RID: 33143
		Mumble,
		// Token: 0x04008178 RID: 33144
		Walk,
		// Token: 0x04008179 RID: 33145
		Tactical,
		// Token: 0x0400817A RID: 33146
		Nidnod,
		// Token: 0x0400817B RID: 33147
		F1,
		// Token: 0x0400817C RID: 33148
		F2,
		// Token: 0x0400817D RID: 33149
		F3,
		// Token: 0x0400817E RID: 33150
		F4,
		// Token: 0x0400817F RID: 33151
		F5,
		// Token: 0x04008180 RID: 33152
		F6,
		// Token: 0x04008181 RID: 33153
		F7,
		// Token: 0x04008182 RID: 33154
		F8,
		// Token: 0x04008183 RID: 33155
		F9,
		// Token: 0x04008184 RID: 33156
		F10,
		// Token: 0x04008185 RID: 33157
		F11,
		// Token: 0x04008186 RID: 33158
		F12,
		// Token: 0x04008187 RID: 33159
		OpticCalibrationSwitchUp,
		// Token: 0x04008188 RID: 33160
		OpticCalibrationSwitchDown,
		// Token: 0x04008189 RID: 33161
		ChangeAimScope,
		// Token: 0x0400818A RID: 33162
		ChangeAimScopeMagnification,
		// Token: 0x0400818B RID: 33163
		NextWalkPose,
		// Token: 0x0400818C RID: 33164
		PreviousWalkPose,
		// Token: 0x0400818D RID: 33165
		NextMagazine,
		// Token: 0x0400818E RID: 33166
		PreviousMagazine,
		// Token: 0x0400818F RID: 33167
		SpecialInteraction,
		// Token: 0x04008190 RID: 33168
		NextGrenadeStage,
		// Token: 0x04008191 RID: 33169
		QuickReloadWeapon,
		// Token: 0x04008192 RID: 33170
		CheckFireMode,
		// Token: 0x04008193 RID: 33171
		WatchTimerAndExits,
		// Token: 0x04008194 RID: 33172
		MumbleDropdown,
		// Token: 0x04008195 RID: 33173
		MumbleQuick,
		// Token: 0x04008196 RID: 33174
		NextTacticalDevice,
		// Token: 0x04008197 RID: 33175
		FoldStock,
		// Token: 0x04008198 RID: 33176
		StepRight,
		// Token: 0x04008199 RID: 33177
		StepLeft,
		// Token: 0x0400819A RID: 33178
		BlindShootAbove,
		// Token: 0x0400819B RID: 33179
		BlindShootRight,
		// Token: 0x0400819C RID: 33180
		MakeScreenshot,
		// Token: 0x0400819D RID: 33181
		Console,
		// Token: 0x0400819E RID: 33182
		ThrowItem,
		// Token: 0x0400819F RID: 33183
		Breath,
		// Token: 0x040081A0 RID: 33184
		Enter,
		// Token: 0x040081A1 RID: 33185
		ToggleInfo,
		// Token: 0x040081A2 RID: 33186
		DropBackpack = 84,
		// Token: 0x040081A3 RID: 33187
		ChamberUnload,
		// Token: 0x040081A4 RID: 33188
		UnloadMagazine,
		// Token: 0x040081A5 RID: 33189
		DoubleF1,
		// Token: 0x040081A6 RID: 33190
		DoubleF2,
		// Token: 0x040081A7 RID: 33191
		DoubleF3,
		// Token: 0x040081A8 RID: 33192
		DoubleF4,
		// Token: 0x040081A9 RID: 33193
		DoubleF5,
		// Token: 0x040081AA RID: 33194
		DoubleF6,
		// Token: 0x040081AB RID: 33195
		DoubleF7,
		// Token: 0x040081AC RID: 33196
		DoubleF8,
		// Token: 0x040081AD RID: 33197
		DoubleF9,
		// Token: 0x040081AE RID: 33198
		DoubleF10,
		// Token: 0x040081AF RID: 33199
		DoubleF11,
		// Token: 0x040081B0 RID: 33200
		DoubleF12,
		// Token: 0x040081B1 RID: 33201
		HighThrow,
		// Token: 0x040081B2 RID: 33202
		LowThrow,
		// Token: 0x040081B3 RID: 33203
		ForceAutoWeaponMode,
		// Token: 0x040081B4 RID: 33204
		PushToTalk,
		// Token: 0x040081B5 RID: 33205
		ToggleVoip,
		// Token: 0x040081B6 RID: 33206
		PressSlot4,
		// Token: 0x040081B7 RID: 33207
		PressSlot5,
		// Token: 0x040081B8 RID: 33208
		PressSlot6,
		// Token: 0x040081B9 RID: 33209
		PressSlot7,
		// Token: 0x040081BA RID: 33210
		PressSlot8,
		// Token: 0x040081BB RID: 33211
		PressSlot9,
		// Token: 0x040081BC RID: 33212
		PressSlot0,
		// Token: 0x040081BD RID: 33213
		ToggleHeadLight,
		// Token: 0x040081BE RID: 33214
		SwitchHeadLight,
		// Token: 0x040081BF RID: 33215
		QuickSecondaryWeapon,
		// Token: 0x040081C0 RID: 33216
		AnimBlindFireAbove,
		// Token: 0x040081C1 RID: 33217
		AnimBlindFireRight,
		// Token: 0x040081C2 RID: 33218
		LeftStance,
		// Token: 0x040081C3 RID: 33219
		Vaulting,
		// Token: 0x040081C4 RID: 33220
		WeaponMounting,
		// Token: 0x040081C5 RID: 33221
		ToggleBipods,
		// Token: 0x040081C6 RID: 33222
		PressThrowGrenade,
		// Token: 0x040081C7 RID: 33223
		ReleaseTactical,
		// Token: 0x040081C8 RID: 33224
		ToggleTacticalInteraction,
		// Token: 0x040081C9 RID: 33225
		ScopeZoomIn,
		// Token: 0x040081CA RID: 33226
		ScopeZoomOut,
		// Token: 0x040081CB RID: 33227
		TogglePinMode,
		// Token: 0x040081CC RID: 33228
		ToggleLockMode
	}
}
