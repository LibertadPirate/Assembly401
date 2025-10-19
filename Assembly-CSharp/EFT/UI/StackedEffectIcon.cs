using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DBA RID: 7610
	public class StackedEffectIcon : EffectIcon
	{
		// Token: 0x0600E921 RID: 59681 RVA: 0x005B5450 File Offset: 0x005B3650
		public void Show(GClass1654<GClass3056> variation, Func<GClass3056, bool> counterVisibility, bool blinking = false)
		{
			StackedEffectIcon.Class2792 @class = new StackedEffectIcon.Class2792();
			@class.stackedEffectIcon_0 = this;
			@class.counterVisibility = counterVisibility;
			@class.variation = variation;
			base.Show(@class.variation.Value, null, blinking);
			this.UI.AddDisposable(@class.variation.Count.Bind(new Action<int>(@class.method_0)));
		}

		// Token: 0x0600E922 RID: 59682 RVA: 0x00213A4B File Offset: 0x00211C4B
		public override void Close()
		{
			base.Close();
			this.UI.Dispose();
			base.HideGameObject();
		}

		// Token: 0x0400B0AF RID: 45231
		[SerializeField]
		private TextMeshProUGUI _stackCount;

		// Token: 0x0200340A RID: 13322
		[CompilerGenerated]
		public class Class2792
		{
			// Token: 0x06014A64 RID: 84580 RVA: 0x006F6640 File Offset: 0x006F4840
			public void method_0(int count)
			{
				this.stackedEffectIcon_0._stackCount.gameObject.SetActive(count > 1 && this.counterVisibility(this.variation.Value));
				if (count > 1)
				{
					this.stackedEffectIcon_0._stackCount.text = count.ToString();
				}
			}

			// Token: 0x04011539 RID: 70969
			public StackedEffectIcon stackedEffectIcon_0;

			// Token: 0x0401153A RID: 70970
			public Func<GClass3056, bool> counterVisibility;

			// Token: 0x0401153B RID: 70971
			public GClass1654<GClass3056> variation;
		}
	}
}
