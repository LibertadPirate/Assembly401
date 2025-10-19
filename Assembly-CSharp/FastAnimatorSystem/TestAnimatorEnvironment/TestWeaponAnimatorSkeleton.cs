using System;
using UnityEngine;

namespace FastAnimatorSystem.TestAnimatorEnvironment
{
	// Token: 0x02000CF0 RID: 3312
	public class TestWeaponAnimatorSkeleton : MonoBehaviour
	{
		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x060066C0 RID: 26304 RVA: 0x001BCB8D File Offset: 0x001BAD8D
		public IAnimator Animator
		{
			get
			{
				return this.ianimator_0;
			}
		}

		// Token: 0x060066C1 RID: 26305 RVA: 0x004254A4 File Offset: 0x004236A4
		public void Start()
		{
			FastAnimatorControllerClass fastAnimatorController = GClass1346.Deserialize(this.fastAnimatorJson.bytes);
			this.ianimator_0 = GClass1445.CreateAnimator(fastAnimatorController, null, null, null);
			this.ianimator_0.SetBool("Active", true);
			this.ianimator_0.SetBool("Armed", true);
			this.ianimator_0.SetBool("MagInWeapon", true);
			this.ianimator_0.SetBool("Inventory", true);
			this.ianimator_0.SetFloat("AmmoInChamber", 1f);
		}

		// Token: 0x060066C2 RID: 26306 RVA: 0x001BCB95 File Offset: 0x001BAD95
		public void Update()
		{
			if (Input.GetKeyDown(KeyCode.U))
			{
				this.ianimator_0.SetTrigger("MagOutFromInv");
			}
			this.ianimator_0.Update(Time.deltaTime);
		}

		// Token: 0x04005A43 RID: 23107
		public TextAsset fastAnimatorJson;

		// Token: 0x04005A44 RID: 23108
		private IAnimator ianimator_0;
	}
}
