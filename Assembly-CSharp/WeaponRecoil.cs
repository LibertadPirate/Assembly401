using System;
using UnityEngine;

// Token: 0x0200050E RID: 1294
[Serializable]
public class WeaponRecoil
{
	// Token: 0x06002AC2 RID: 10946 RVA: 0x001931C6 File Offset: 0x001913C6
	public WeaponRecoil()
	{
	}

	// Token: 0x06002AC3 RID: 10947 RVA: 0x001931CE File Offset: 0x001913CE
	public WeaponRecoil(bool enable)
	{
		this.Enable = enable;
	}

	// Token: 0x06002AC4 RID: 10948 RVA: 0x00321800 File Offset: 0x0031FA00
	public void Initialize(WeaponRecoilValue[] values)
	{
		this.Values = new WeaponRecoilValue[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			this.Values[i] = new WeaponRecoilValue();
			this.Values[i].Enable = values[i].Enable;
			this.Values[i].Target = values[i].Target;
			this.Values[i].Process = new WeaponRecoilProcessBase(values[i].Process.ComponentType, values[i].Process.CurveTimeMultiply, values[i].Process.CurveValueMultiply, values[i].Process.CurveAimingValueMultiply, values[i].Process.TransformationCurve);
		}
	}

	// Token: 0x06002AC5 RID: 10949 RVA: 0x003218BC File Offset: 0x0031FABC
	public void OnShoot()
	{
		foreach (WeaponRecoilValue weaponRecoilValue in this.Values)
		{
			if (weaponRecoilValue.Enable)
			{
				weaponRecoilValue.Process.OnShoot();
			}
		}
	}

	// Token: 0x06002AC6 RID: 10950 RVA: 0x001931DD File Offset: 0x001913DD
	public void SetAiming(bool value)
	{
		this.IsAiming = value;
	}

	// Token: 0x06002AC7 RID: 10951 RVA: 0x003218F8 File Offset: 0x0031FAF8
	public void CalculateRecoil(float deltaTime)
	{
		if (!this.Enable)
		{
			return;
		}
		foreach (WeaponRecoilValue weaponRecoilValue in this.Values)
		{
			if (weaponRecoilValue.Enable)
			{
				weaponRecoilValue.Process.CalculateRecoil(deltaTime, this.IsAiming);
			}
		}
	}

	// Token: 0x06002AC8 RID: 10952 RVA: 0x00321944 File Offset: 0x0031FB44
	public Vector3 GetPositionRecoil()
	{
		Vector3 vector = Vector3.zero;
		foreach (WeaponRecoilValue weaponRecoilValue in this.Values)
		{
			if (weaponRecoilValue.Target == Target.HandsPosition && weaponRecoilValue.Enable)
			{
				vector += weaponRecoilValue.Process.GetRecoil();
			}
		}
		return vector;
	}

	// Token: 0x06002AC9 RID: 10953 RVA: 0x00321994 File Offset: 0x0031FB94
	public Vector3 GetRotationRecoil()
	{
		Vector3 vector = Vector3.zero;
		foreach (WeaponRecoilValue weaponRecoilValue in this.Values)
		{
			if (weaponRecoilValue.Target == Target.HandsRotation && weaponRecoilValue.Enable)
			{
				vector += weaponRecoilValue.Process.GetRecoil();
			}
		}
		return vector;
	}

	// Token: 0x06002ACA RID: 10954 RVA: 0x003219E4 File Offset: 0x0031FBE4
	public Vector3 GetCameraRotationRecoil()
	{
		Vector3 vector = Vector3.zero;
		foreach (WeaponRecoilValue weaponRecoilValue in this.Values)
		{
			if (weaponRecoilValue.Target == Target.CameraRotation && weaponRecoilValue.Enable)
			{
				vector += weaponRecoilValue.Process.GetRecoil();
			}
		}
		return vector;
	}

	// Token: 0x0400220C RID: 8716
	public bool Enable;

	// Token: 0x0400220D RID: 8717
	public WeaponRecoilValue[] Values;

	// Token: 0x0400220E RID: 8718
	[NonSerialized]
	public bool IsAiming;
}
