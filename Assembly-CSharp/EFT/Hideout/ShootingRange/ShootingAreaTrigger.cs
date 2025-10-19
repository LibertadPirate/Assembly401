using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001484 RID: 5252
	public class ShootingAreaTrigger : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x0600A83A RID: 43066 RVA: 0x004F8DF8 File Offset: 0x004F6FF8
		public void OnTriggerEnter(Collider collider)
		{
			InteractiveShootingRange[] targetControllers = this._targetControllers;
			for (int i = 0; i < targetControllers.Length; i++)
			{
				targetControllers[i].Enable();
			}
		}

		// Token: 0x0600A83B RID: 43067 RVA: 0x004F8E24 File Offset: 0x004F7024
		public void OnTriggerExit(Collider collider)
		{
			InteractiveShootingRange[] targetControllers = this._targetControllers;
			for (int i = 0; i < targetControllers.Length; i++)
			{
				targetControllers[i].Disable();
			}
		}

		// Token: 0x17001941 RID: 6465
		// (get) Token: 0x0600A83C RID: 43068 RVA: 0x001E7E80 File Offset: 0x001E6080
		public string Description { get; } = "ShootingAreaTrigger";

		// Token: 0x17001942 RID: 6466
		// (get) Token: 0x0600A83E RID: 43070 RVA: 0x001E7E9B File Offset: 0x001E609B
		// (set) Token: 0x0600A83F RID: 43071 RVA: 0x001E7EA3 File Offset: 0x001E60A3
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x04008823 RID: 34851
		[SerializeField]
		private InteractiveShootingRange[] _targetControllers;

		// Token: 0x04008824 RID: 34852
		[CompilerGenerated]
		private readonly string string_0;
	}
}
