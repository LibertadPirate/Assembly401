using System;

namespace EFT.AssetsManager
{
	// Token: 0x020020E7 RID: 8423
	[Serializable]
	public class PlayerRigidbodySleepHierarchy
	{
		// Token: 0x17002B7E RID: 11134
		// (get) Token: 0x0601075D RID: 67421 RVA: 0x0062D3C8 File Offset: 0x0062B5C8
		public bool CanSleep
		{
			get
			{
				return this.MustBeSleeping || ((this.Parent == null || this.Parent.MustBeSleeping) && this.RigidbodySpawner.Rigidbody.GetMassNormalizedKineticEnergy() < EFTHardSettings.Instance.CorpseEnergyToSleep);
			}
		}

		// Token: 0x0601075E RID: 67422 RVA: 0x0022B420 File Offset: 0x00229620
		public bool TryPutToSleep()
		{
			if (this.CanSleep)
			{
				this.RigidbodySpawner.Rigidbody.Sleep();
				this.MustBeSleeping = true;
				return true;
			}
			return false;
		}

		// Token: 0x0601075F RID: 67423 RVA: 0x0022B444 File Offset: 0x00229644
		public void Reset()
		{
			this.MustBeSleeping = false;
		}

		// Token: 0x06010760 RID: 67424 RVA: 0x0022B44D File Offset: 0x0022964D
		public void WakeUp()
		{
			this.RigidbodySpawner.Rigidbody.WakeUp();
			this.MustBeSleeping = false;
		}

		// Token: 0x0400CACE RID: 51918
		public EBodyPartColliderType BodyPart;

		// Token: 0x0400CACF RID: 51919
		public RigidbodySpawner RigidbodySpawner;

		// Token: 0x0400CAD0 RID: 51920
		public PlayerRigidbodySleepHierarchy Parent;

		// Token: 0x0400CAD1 RID: 51921
		public bool MustBeSleeping;
	}
}
