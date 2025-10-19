using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using JetBrains.Annotations;

// Token: 0x02000E83 RID: 3715
public readonly struct GStruct154<T> : IInventoryEventResult where T : IRaiseEvents
{
	// Token: 0x17001003 RID: 4099
	// (get) Token: 0x060072BA RID: 29370 RVA: 0x001C4FE8 File Offset: 0x001C31E8
	[CanBeNull]
	public Error Error { get; }

	// Token: 0x17001004 RID: 4100
	// (get) Token: 0x060072BB RID: 29371 RVA: 0x001C4FF0 File Offset: 0x001C31F0
	public bool Succeeded
	{
		get
		{
			return this.Error == null;
		}
	}

	// Token: 0x17001005 RID: 4101
	// (get) Token: 0x060072BC RID: 29372 RVA: 0x001C4FFB File Offset: 0x001C31FB
	public bool Failed
	{
		get
		{
			return this.Error != null;
		}
	}

	// Token: 0x060072BD RID: 29373 RVA: 0x001C5006 File Offset: 0x001C3206
	public GStruct154(T value)
	{
		this.Value = value;
		this.Error = null;
	}

	// Token: 0x060072BE RID: 29374 RVA: 0x001C5016 File Offset: 0x001C3216
	public GStruct154(Error error)
	{
		this.Value = default(T);
		this.Error = error;
	}

	// Token: 0x060072BF RID: 29375 RVA: 0x001C502B File Offset: 0x001C322B
	public static implicit operator GStruct154<T>(Error error)
	{
		return new GStruct154<T>(error);
	}

	// Token: 0x060072C0 RID: 29376 RVA: 0x001C5033 File Offset: 0x001C3233
	public static implicit operator GStruct154<T>(T value)
	{
		return new GStruct154<T>(value);
	}

	// Token: 0x060072C1 RID: 29377 RVA: 0x001C503B File Offset: 0x001C323B
	public static implicit operator GStruct153(GStruct154<T> value)
	{
		if (!value.Succeeded)
		{
			return new GStruct153(value.Error);
		}
		return new GStruct153(value.Value);
	}

	// Token: 0x0400637C RID: 25468
	public readonly T Value;

	// Token: 0x0400637D RID: 25469
	[CompilerGenerated]
	[NonSerialized]
	public Error Error_0;
}
