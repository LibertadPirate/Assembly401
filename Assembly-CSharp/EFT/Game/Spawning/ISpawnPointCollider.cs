using System;
using UnityEngine;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BCE RID: 7118
	public interface ISpawnPointCollider
	{
		// Token: 0x0600D7E2 RID: 55266
		bool Contains(Vector3 point);

		// Token: 0x0600D7E3 RID: 55267
		string DebugInfo();
	}
}
