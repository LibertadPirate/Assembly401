using System;
using EFT.AssetsManager;

namespace EFT
{
	// Token: 0x02001121 RID: 4385
	public class MagazineInHandsVisualController : WeaponModPoolObject
	{
		// Token: 0x060088B7 RID: 34999 RVA: 0x001D30CB File Offset: 0x001D12CB
		public void InitializeMagazine(GClass2088 magazineInHandsVisual, MagazineItemClass magazine, bool isAnimated = false)
		{
			this.gclass2088_0 = magazineInHandsVisual;
			this.gclass2088_0.Init(base.gameObject, magazine, isAnimated);
		}

		// Token: 0x060088B8 RID: 35000 RVA: 0x001D30E7 File Offset: 0x001D12E7
		public override void ReturnToPool()
		{
			GClass2088 gclass = this.gclass2088_0;
			if (gclass != null)
			{
				gclass.OnReturnToPool();
			}
			base.ReturnToPool();
		}

		// Token: 0x060088B9 RID: 35001 RVA: 0x001D3100 File Offset: 0x001D1300
		public void Update()
		{
			GClass2088 gclass = this.gclass2088_0;
			if (gclass == null)
			{
				return;
			}
			gclass.Update();
		}

		// Token: 0x040071D6 RID: 29142
		private GClass2088 gclass2088_0;
	}
}
