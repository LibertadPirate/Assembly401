using System;
using EFT;
using UnityEngine;

// Token: 0x020002F0 RID: 752
public interface GInterface8
{
	// Token: 0x06001686 RID: 5766
	bool WantSuppress();

	// Token: 0x06001687 RID: 5767
	void SetWantSuppress();

	// Token: 0x06001688 RID: 5768
	void ReportEnemy(IPlayer enemy, Vector3 enemypos, EEnemyPartVisibleType visibleType);
}
