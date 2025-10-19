using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001119 RID: 4377
	public class Shell : BouncingObject
	{
		// Token: 0x0600887B RID: 34939 RVA: 0x001D2DD2 File Offset: 0x001D0FD2
		public void Awake()
		{
			base.enabled = false;
		}

		// Token: 0x0600887C RID: 34940 RVA: 0x0049521C File Offset: 0x0049341C
		public void ActivatePhysics(Vector3 beginPoint, Vector3 velocity, Vector3 rotationVector, Vector3 weaponForward)
		{
			this.vector3_2 = rotationVector;
			EFTHardSettings.ShellsSettings shells = EFTHardSettings.Instance.Shells;
			if (shells.velocityRotation > 0f)
			{
				velocity = Quaternion.AngleAxis(shells.velocityRotation, weaponForward) * velocity;
			}
			base.Init(beginPoint, velocity * EFTHardSettings.Instance.Shells.velocityMult, EFTHardSettings.Instance.Shells.radius, EFTHardSettings.Instance.Shells.playMult, LayerMaskClass.ShellsCollisionsMask, EFTHardSettings.Instance.Shells.maxCastCount, EFTHardSettings.Instance.Shells.deltaTimeStep, EFTHardSettings.Instance.Shells.randomReboundSpread, EFTHardSettings.Instance.Shells.bounceSpeedMult, EFTHardSettings.Instance.Shells.showDebug);
			base.enabled = true;
		}

		// Token: 0x0600887D RID: 34941 RVA: 0x001D2DDB File Offset: 0x001D0FDB
		public void DisablePhysics()
		{
			base.enabled = false;
		}

		// Token: 0x0600887E RID: 34942 RVA: 0x001D2DE4 File Offset: 0x001D0FE4
		public void SetCaliber(ECaliber caliber)
		{
			this._caliber = caliber;
		}

		// Token: 0x0600887F RID: 34943 RVA: 0x004952F0 File Offset: 0x004934F0
		public override void OnBounce(Collider collider)
		{
			base.OnBounce(collider);
			this.vector3_2 = base.VelocitySqrMagnitude * new Vector3(EFTHardSettings.Instance.Shells.ReboundRotationX.Random(true), EFTHardSettings.Instance.Shells.ReboundRotationY.Random(true), 0f);
			if (this.CollisionListener == null)
			{
				return;
			}
			BallisticCollider component = collider.gameObject.GetComponent<BallisticCollider>();
			if (component != null)
			{
				this.CollisionListener.InvokeShellCollision(base.transform.position, component.GetSurfaceSound(base.transform.position), this._caliber);
				return;
			}
			this.CollisionListener.InvokeShellCollision(base.transform.position, BaseBallistic.ESurfaceSound.Soil, this._caliber);
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06008880 RID: 34944 RVA: 0x001D2DED File Offset: 0x001D0FED
		// (set) Token: 0x06008881 RID: 34945 RVA: 0x001D2DF5 File Offset: 0x001D0FF5
		public GInterface210 CollisionListener { get; set; }

		// Token: 0x06008882 RID: 34946 RVA: 0x001D2DFE File Offset: 0x001D0FFE
		public override void Update()
		{
			base.Update();
			base.transform.localRotation *= Quaternion.Euler(this.vector3_2 * (Time.deltaTime * 100f));
		}

		// Token: 0x040071A5 RID: 29093
		private const float float_5 = 100f;

		// Token: 0x040071A6 RID: 29094
		[SerializeField]
		private ECaliber _caliber;

		// Token: 0x040071A7 RID: 29095
		private Vector3 vector3_2;

		// Token: 0x040071A8 RID: 29096
		[CompilerGenerated]
		private GInterface210 ginterface210_0;
	}
}
