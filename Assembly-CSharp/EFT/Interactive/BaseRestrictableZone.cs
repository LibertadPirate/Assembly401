using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CEF RID: 7407
	public abstract class BaseRestrictableZone : MonoBehaviour
	{
		// Token: 0x0600E283 RID: 57987
		public abstract bool IsAllowedPlayer(Player player);

		// Token: 0x0600E284 RID: 57988
		public abstract void AddPlayer(Player player);

		// Token: 0x0600E285 RID: 57989
		public abstract void RemovePlayer(Player player);

		// Token: 0x0600E286 RID: 57990 RVA: 0x0020EAEB File Offset: 0x0020CCEB
		public BaseRestrictableZone()
		{
		}

		// Token: 0x0400AB2B RID: 43819
		protected List<Player> allPlayersInZone = new List<Player>(40);

		// Token: 0x0400AB2C RID: 43820
		protected List<Player> allowedPlayers = new List<Player>(40);

		// Token: 0x0400AB2D RID: 43821
		protected List<Player> unallowedPlayers = new List<Player>(40);
	}
}
