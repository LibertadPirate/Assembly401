using System;
using Audio.Data;
using EFT.Weapons.Data;
using UnityEngine;

namespace Audio.Weapons.Data
{
	// Token: 0x02000A48 RID: 2632
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/WeaponAimingSoundsSO", fileName = "WeaponAimingSounds")]
	[Serializable]
	public class WeaponAimingSoundsSO : ScriptableObject
	{
		// Token: 0x060054EB RID: 21739 RVA: 0x001B0CC4 File Offset: 0x001AEEC4
		public bool TryGetAimingBank(ESoundWeaponType soundWeaponType, out SoundBankWithSettings bank)
		{
			return this._aimingSounds.TryGetValue(soundWeaponType, out bank);
		}

		// Token: 0x04004ADC RID: 19164
		[SerializeField]
		private AimingSounds _aimingSounds = new AimingSounds();
	}
}
