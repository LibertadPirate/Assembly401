using System;
using EFT.Vehicle;

// Token: 0x020005A9 RID: 1449
public interface GInterface25
{
	// Token: 0x170007F9 RID: 2041
	// (get) Token: 0x06002F7D RID: 12157
	// (set) Token: 0x06002F7E RID: 12158
	PathConfig CurrentPathConfig { get; set; }

	// Token: 0x170007FA RID: 2042
	// (get) Token: 0x06002F7F RID: 12159
	// (set) Token: 0x06002F80 RID: 12160
	MoveByPathType MoveByPathType { get; set; }

	// Token: 0x06002F81 RID: 12161
	void Initialization(MapPathConfig mapPathsConfig);

	// Token: 0x06002F82 RID: 12162
	void SpawnInPoint(int index);

	// Token: 0x06002F83 RID: 12163
	void MoveEnable();

	// Token: 0x06002F84 RID: 12164
	void MoveDisable();

	// Token: 0x06002F85 RID: 12165
	void MoveToDestination(string destinationID);

	// Token: 0x06002F86 RID: 12166
	void MovePauseOn(float pauseDuration);

	// Token: 0x06002F87 RID: 12167
	void MovePauseOff();

	// Token: 0x06002F88 RID: 12168
	void MoveProcess();

	// Token: 0x06002F89 RID: 12169
	void PauseProcess();

	// Token: 0x06002F8A RID: 12170
	void Reset();
}
