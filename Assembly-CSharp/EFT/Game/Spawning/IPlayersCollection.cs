using System;
using System.Collections;
using System.Collections.Generic;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BCB RID: 7115
	public interface IPlayersCollection : IEnumerable<IPlayer>, IEnumerable
	{
		// Token: 0x14000392 RID: 914
		// (add) Token: 0x0600D7C9 RID: 55241
		// (remove) Token: 0x0600D7CA RID: 55242
		event Action<IPlayer> OnPersonAdd;
	}
}
