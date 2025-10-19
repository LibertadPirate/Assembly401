using System;
using UnityEngine;

// Token: 0x0200063B RID: 1595
public interface ICharacterController
{
	// Token: 0x170008C5 RID: 2245
	// (get) Token: 0x060035DE RID: 13790
	// (set) Token: 0x060035DF RID: 13791
	bool isEnabled { get; set; }

	// Token: 0x170008C6 RID: 2246
	// (get) Token: 0x060035E0 RID: 13792
	// (set) Token: 0x060035E1 RID: 13793
	Vector3 center { get; set; }

	// Token: 0x170008C7 RID: 2247
	// (get) Token: 0x060035E2 RID: 13794
	CollisionFlags collisionFlags { get; }

	// Token: 0x170008C8 RID: 2248
	// (get) Token: 0x060035E3 RID: 13795
	// (set) Token: 0x060035E4 RID: 13796
	bool detectCollisions { get; set; }

	// Token: 0x170008C9 RID: 2249
	// (get) Token: 0x060035E5 RID: 13797
	// (set) Token: 0x060035E6 RID: 13798
	float height { get; set; }

	// Token: 0x170008CA RID: 2250
	// (get) Token: 0x060035E7 RID: 13799
	bool isGrounded { get; }

	// Token: 0x170008CB RID: 2251
	// (get) Token: 0x060035E8 RID: 13800
	// (set) Token: 0x060035E9 RID: 13801
	float skinWidth { get; set; }

	// Token: 0x170008CC RID: 2252
	// (get) Token: 0x060035EA RID: 13802
	// (set) Token: 0x060035EB RID: 13803
	float radius { get; set; }

	// Token: 0x170008CD RID: 2253
	// (get) Token: 0x060035EC RID: 13804
	// (set) Token: 0x060035ED RID: 13805
	float slopeLimit { get; set; }

	// Token: 0x170008CE RID: 2254
	// (get) Token: 0x060035EE RID: 13806
	// (set) Token: 0x060035EF RID: 13807
	float stepOffset { get; set; }

	// Token: 0x170008CF RID: 2255
	// (get) Token: 0x060035F0 RID: 13808
	Vector3 velocity { get; }

	// Token: 0x170008D0 RID: 2256
	// (get) Token: 0x060035F1 RID: 13809
	Rigidbody attachedRigidbody { get; }

	// Token: 0x170008D1 RID: 2257
	// (get) Token: 0x060035F2 RID: 13810
	Bounds bounds { get; }

	// Token: 0x170008D2 RID: 2258
	// (get) Token: 0x060035F3 RID: 13811
	// (set) Token: 0x060035F4 RID: 13812
	float contactOffset { get; set; }

	// Token: 0x060035F5 RID: 13813
	CollisionFlags Move(Vector3 motion, float deltaTime);

	// Token: 0x060035F6 RID: 13814
	bool SimpleMove(Vector3 motion);

	// Token: 0x060035F7 RID: 13815
	void CopyFields(ICharacterController characterController);

	// Token: 0x060035F8 RID: 13816
	void CopyFields(CharacterStruct footprint);

	// Token: 0x060035F9 RID: 13817
	CharacterStruct GetFootprint();

	// Token: 0x060035FA RID: 13818
	Collider GetCollider();

	// Token: 0x170008D3 RID: 2259
	// (get) Token: 0x060035FB RID: 13819
	bool ShouldStickToGround { get; }

	// Token: 0x170008D4 RID: 2260
	// (get) Token: 0x060035FC RID: 13820
	bool SupportDepenetration { get; }

	// Token: 0x060035FD RID: 13821
	void SetSteerDirection(Vector3 steerDirection);

	// Token: 0x170008D5 RID: 2261
	// (get) Token: 0x060035FE RID: 13822
	// (set) Token: 0x060035FF RID: 13823
	float SpeedLimit { get; set; }

	// Token: 0x170008D6 RID: 2262
	// (get) Token: 0x06003600 RID: 13824
	// (set) Token: 0x06003601 RID: 13825
	bool IsSpeedLimitWasEnabledAtTheFrame { get; set; }

	// Token: 0x140000AE RID: 174
	// (add) Token: 0x06003602 RID: 13826
	// (remove) Token: 0x06003603 RID: 13827
	event Action<float> OnHeightChanged;

	// Token: 0x06003604 RID: 13828
	void SetEnableVerticalDepenetration(bool enable);
}
