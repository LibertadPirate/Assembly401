using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Communications;
using Sirenix.Utilities;

// Token: 0x020014C3 RID: 5315
public class GClass2493 : GClass2482
{
	// Token: 0x1700197B RID: 6523
	// (get) Token: 0x0600AA3B RID: 43579 RVA: 0x001E942D File Offset: 0x001E762D
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.ReturnToMainMenu;
		}
	}

	// Token: 0x0600AA3C RID: 43580 RVA: 0x001E9430 File Offset: 0x001E7630
	public override void ApplySingleChange(ISession session, string _, double? __)
	{
		IEnumerable<TraderClass> traders = session.Traders;
		if (traders == null)
		{
			return;
		}
		traders.ForEach(new Action<TraderClass>(GClass2493.Class2057.class2057_0.method_0));
	}

	// Token: 0x02002EA1 RID: 11937
	[CompilerGenerated]
	[Serializable]
	public class Class2057
	{
		// Token: 0x060136C1 RID: 79553 RVA: 0x0024AE6B File Offset: 0x0024906B
		public void method_0(TraderClass trader)
		{
			trader.ResetAssortmentTimeout();
		}

		// Token: 0x04010281 RID: 66177
		public static readonly GClass2493.Class2057 class2057_0 = new GClass2493.Class2057();

		// Token: 0x04010282 RID: 66178
		public static Action<TraderClass> action_0;
	}
}
