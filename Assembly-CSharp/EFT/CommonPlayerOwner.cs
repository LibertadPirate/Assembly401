using System;
using EFT.UI;
using JetBrains.Annotations;

namespace EFT
{
	// Token: 0x020012B3 RID: 4787
	public abstract class CommonPlayerOwner<TSession> : GamePlayerOwner where TSession : IBackEndSession
	{
		// Token: 0x06009998 RID: 39320 RVA: 0x001DDED7 File Offset: 0x001DC0D7
		public static T smethod_3<T>(Player player, IInputTree inputTree, InsuranceCompanyClass insurance, IBackEndSession session, GameUI gameUI, GameDateTime gameDateTime, [CanBeNull] LocationSettingsClass.Location location) where T : CommonPlayerOwner<TSession>
		{
			return GamePlayerOwner.smethod_2<T>(player, inputTree, insurance, session, gameUI, gameDateTime, location);
		}

		// Token: 0x06009999 RID: 39321 RVA: 0x001DDEE8 File Offset: 0x001DC0E8
		public CommonPlayerOwner()
		{
		}

		// Token: 0x04007D66 RID: 32102
		protected new TSession Session;
	}
}
