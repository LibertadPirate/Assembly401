using System;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000EBC RID: 3772
public interface IEasyBundle : GInterface161
{
	// Token: 0x1700103B RID: 4155
	// (get) Token: 0x06007446 RID: 29766
	[CanBeNull]
	UnityEngine.Object[] Assets { get; }

	// Token: 0x1700103C RID: 4156
	// (get) Token: 0x06007447 RID: 29767
	[CanBeNull]
	UnityEngine.Object SameNameAsset { get; }
}
