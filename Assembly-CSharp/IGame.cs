using System;
using EFT;
using UnityEngine;

// Token: 0x02000FE1 RID: 4065
public interface IGame
{
	// Token: 0x170012A0 RID: 4768
	// (get) Token: 0x06007DD2 RID: 32210
	GameObject gameObject { get; }

	// Token: 0x170012A1 RID: 4769
	// (get) Token: 0x06007DD3 RID: 32211
	GameStatus Status { get; }

	// Token: 0x170012A2 RID: 4770
	// (get) Token: 0x06007DD4 RID: 32212
	GameTimerClass GameTimer { get; }

	// Token: 0x170012A3 RID: 4771
	// (get) Token: 0x06007DD5 RID: 32213
	float PastTime { get; }
}
