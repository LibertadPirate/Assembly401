using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000498 RID: 1176
public interface IBotAiming
{
	// Token: 0x170006C0 RID: 1728
	// (get) Token: 0x0600279B RID: 10139
	Vector3 EndTargetPoint { get; }

	// Token: 0x170006C1 RID: 1729
	// (get) Token: 0x0600279C RID: 10140
	bool IsReady { get; }

	// Token: 0x170006C2 RID: 1730
	// (get) Token: 0x0600279D RID: 10141
	bool AlwaysTurnOnLight { get; }

	// Token: 0x170006C3 RID: 1731
	// (get) Token: 0x0600279E RID: 10142
	Vector3 RealTargetPoint { get; }

	// Token: 0x170006C4 RID: 1732
	// (get) Token: 0x0600279F RID: 10143
	float LastDist2Target { get; }

	// Token: 0x170006C5 RID: 1733
	// (get) Token: 0x060027A0 RID: 10144
	bool HardAim { get; }

	// Token: 0x060027A1 RID: 10145
	void LoseTarget();

	// Token: 0x060027A2 RID: 10146
	void SetTarget(Vector3 trg);

	// Token: 0x060027A3 RID: 10147
	void SetNextAimingDelay(float nextAimingDelay);

	// Token: 0x060027A4 RID: 10148
	void TriggerPressedDone();

	// Token: 0x060027A5 RID: 10149
	void ShootDone(Weapon weapon);

	// Token: 0x060027A6 RID: 10150
	void NodeUpdate();

	// Token: 0x060027A7 RID: 10151
	void Activate();

	// Token: 0x060027A8 RID: 10152
	void GetHit(DamageInfoStruct damageInfo);

	// Token: 0x060027A9 RID: 10153
	void DrawGizmosSelected();

	// Token: 0x060027AA RID: 10154
	void ManualUpdate();

	// Token: 0x060027AB RID: 10155
	void RotateX(float angToRotate);

	// Token: 0x060027AC RID: 10156
	void RotateY(float deltaAngle);

	// Token: 0x060027AD RID: 10157
	void SetWeapon(Weapon weapon);

	// Token: 0x060027AE RID: 10158
	void SetTracers(bool isTracers);

	// Token: 0x060027AF RID: 10159
	void Move(float delta = 0f);

	// Token: 0x060027B0 RID: 10160
	void NextShotMiss(int missCount);

	// Token: 0x060027B1 RID: 10161
	void OnDrawGizmos();

	// Token: 0x060027B2 RID: 10162
	void DebugDraw();

	// Token: 0x060027B3 RID: 10163
	void Dispose();

	// Token: 0x14000064 RID: 100
	// (add) Token: 0x060027B4 RID: 10164
	// (remove) Token: 0x060027B5 RID: 10165
	event Action<Vector3> OnSettingsTarget;
}
