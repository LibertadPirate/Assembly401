using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using JetBrains.Annotations;

// Token: 0x02000E84 RID: 3716
public readonly struct GStruct155 : IInventoryEventResult
{
	// Token: 0x17001006 RID: 4102
	// (get) Token: 0x060072C2 RID: 29378 RVA: 0x001C5063 File Offset: 0x001C3263
	[CanBeNull]
	public Error Error { get; }

	// Token: 0x17001007 RID: 4103
	// (get) Token: 0x060072C3 RID: 29379 RVA: 0x001C506B File Offset: 0x001C326B
	public bool Succeeded
	{
		get
		{
			return !this.Failed;
		}
	}

	// Token: 0x17001008 RID: 4104
	// (get) Token: 0x060072C4 RID: 29380 RVA: 0x001C5076 File Offset: 0x001C3276
	public bool Failed { get; }

	// Token: 0x060072C5 RID: 29381 RVA: 0x001C507E File Offset: 0x001C327E
	public GStruct155(Error error)
	{
		this.Error = error;
		this.Failed = 1;
	}

	// Token: 0x060072C6 RID: 29382 RVA: 0x001C508E File Offset: 0x001C328E
	public static implicit operator GStruct155(Error error)
	{
		return new GStruct155(error);
	}

	// Token: 0x0400637E RID: 25470
	[CompilerGenerated]
	[NonSerialized]
	public Error Error_0;

	// Token: 0x0400637F RID: 25471
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
