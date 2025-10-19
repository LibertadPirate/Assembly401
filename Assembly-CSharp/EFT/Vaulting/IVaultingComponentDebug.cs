using System;
using EFT.Vaulting.Controllers;
using EFT.Vaulting.Models;
using UnityEngine;

namespace EFT.Vaulting
{
	// Token: 0x02001600 RID: 5632
	public interface IVaultingComponentDebug
	{
		// Token: 0x17001BB7 RID: 7095
		// (get) Token: 0x0600B258 RID: 45656
		IVaultingModelDebug VaultingModelDebug { get; }

		// Token: 0x17001BB8 RID: 7096
		// (get) Token: 0x0600B259 RID: 45657
		VaultingController VaultingController { get; }

		// Token: 0x0600B25A RID: 45658
		void SetCurrentMove(Vector3? move);
	}
}
