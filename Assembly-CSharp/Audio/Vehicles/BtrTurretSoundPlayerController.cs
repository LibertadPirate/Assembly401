using System;
using Audio.Vehicles.BTR;
using UnityEngine;

namespace Audio.Vehicles
{
	// Token: 0x02000A4A RID: 2634
	public class BtrTurretSoundPlayerController : MonoBehaviour
	{
		// Token: 0x060054EE RID: 21742 RVA: 0x003DB4AC File Offset: 0x003D96AC
		public void Awake()
		{
			if (!(this._turretTransform == null) && this._turretHorizontalRotationPlayers.Length != 0)
			{
				foreach (VehicleRotationSoundPlayer vehicleRotationSoundPlayer in this._turretHorizontalRotationPlayers)
				{
					vehicleRotationSoundPlayer.transform.SetParent(this._turretTransform, false);
					vehicleRotationSoundPlayer.transform.localRotation = Quaternion.identity;
					vehicleRotationSoundPlayer.transform.localPosition = Vector3.zero;
					vehicleRotationSoundPlayer.UpdateRotation(this._turretTransform.localRotation.y);
				}
				this.bool_0 = true;
				return;
			}
			Debug.LogError("Btr Turret Sound Controller not initialized correct!");
		}

		// Token: 0x060054EF RID: 21743 RVA: 0x003DB544 File Offset: 0x003D9744
		public void Update()
		{
			if (!this.bool_0)
			{
				return;
			}
			VehicleRotationSoundPlayer[] turretHorizontalRotationPlayers = this._turretHorizontalRotationPlayers;
			for (int i = 0; i < turretHorizontalRotationPlayers.Length; i++)
			{
				turretHorizontalRotationPlayers[i].UpdateRotation(this._turretTransform.localRotation.y);
			}
		}

		// Token: 0x04004ADD RID: 19165
		[SerializeField]
		private Transform _turretTransform;

		// Token: 0x04004ADE RID: 19166
		[SerializeField]
		private VehicleRotationSoundPlayer[] _turretHorizontalRotationPlayers = Array.Empty<VehicleRotationSoundPlayer>();

		// Token: 0x04004ADF RID: 19167
		private bool bool_0;
	}
}
