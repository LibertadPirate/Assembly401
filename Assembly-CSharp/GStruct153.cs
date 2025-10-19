using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using JetBrains.Annotations;

// Token: 0x02000E82 RID: 3714
public readonly struct GStruct153 : IInventoryEventResult
{
	// Token: 0x17001000 RID: 4096
	// (get) Token: 0x060072B4 RID: 29364 RVA: 0x001C4FA2 File Offset: 0x001C31A2
	[CanBeNull]
	public Error Error { get; }

	// Token: 0x17001001 RID: 4097
	// (get) Token: 0x060072B5 RID: 29365 RVA: 0x001C4FAA File Offset: 0x001C31AA
	public bool Succeeded
	{
		get
		{
			return this.Error == null;
		}
	}

	// Token: 0x17001002 RID: 4098
	// (get) Token: 0x060072B6 RID: 29366 RVA: 0x001C4FB5 File Offset: 0x001C31B5
	public bool Failed
	{
		get
		{
			return this.Error != null;
		}
	}

	// Token: 0x060072B7 RID: 29367 RVA: 0x001C4FC0 File Offset: 0x001C31C0
	public GStruct153(IRaiseEvents value)
	{
		this.Value = value;
		this.Error = null;
	}

	// Token: 0x060072B8 RID: 29368 RVA: 0x001C4FD0 File Offset: 0x001C31D0
	public GStruct153(Error error)
	{
		this.Value = null;
		this.Error = error;
	}

	// Token: 0x060072B9 RID: 29369 RVA: 0x001C4FE0 File Offset: 0x001C31E0
	public static implicit operator GStruct153(Error error)
	{
		return new GStruct153(error);
	}

	// Token: 0x0400637A RID: 25466
	public readonly IRaiseEvents Value;

	// Token: 0x0400637B RID: 25467
	[CompilerGenerated]
	[NonSerialized]
	public Error Error_0;
}
