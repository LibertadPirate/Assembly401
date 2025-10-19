using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Ballistics
{
	// Token: 0x02001D38 RID: 7480
	public class BallisticCalculatorPrewarmer : MonoBehaviour
	{
		// Token: 0x0600E4EB RID: 58603 RVA: 0x005A6C98 File Offset: 0x005A4E98
		public EftBulletClass SimulateShot()
		{
			this.ballisticsCalculator_0 = BallisticsCalculator.Create(base.gameObject, 0, new GDelegate64(BallisticCalculatorPrewarmer.Class2721.class2721_0.method_0), true);
			EftBulletClass eftBulletClass = this.ballisticsCalculator_0.CreateShot(new AmmoItemClass(string.Empty, new AmmoTemplate
			{
				casingSounds = string.Empty
			}), base.transform.position, base.transform.forward, 1, null, null, 1f, 0);
			this.ballisticsCalculator_0.PreWarmerSimulateShotNoPool(eftBulletClass, 1f, 1f);
			return eftBulletClass;
		}

		// Token: 0x0600E4EC RID: 58604 RVA: 0x002103D3 File Offset: 0x0020E5D3
		public void OnDestroy()
		{
			UnityEngine.Object.Destroy(this.ballisticsCalculator_0);
			this.ballisticsCalculator_0 = null;
		}

		// Token: 0x0400ACD4 RID: 44244
		private const float float_0 = 1f;

		// Token: 0x0400ACD5 RID: 44245
		private const float float_1 = 1f;

		// Token: 0x0400ACD6 RID: 44246
		private BallisticsCalculator ballisticsCalculator_0;

		// Token: 0x02003396 RID: 13206
		[CompilerGenerated]
		[Serializable]
		public class Class2721
		{
			// Token: 0x060148BA RID: 84154 RVA: 0x0025708B File Offset: 0x0025528B
			public void method_0(EftBulletClass x)
			{
			}

			// Token: 0x0401135B RID: 70491
			public static readonly BallisticCalculatorPrewarmer.Class2721 class2721_0 = new BallisticCalculatorPrewarmer.Class2721();

			// Token: 0x0401135C RID: 70492
			public static GDelegate64 gdelegate64_0;
		}
	}
}
