using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using JetBrains.Annotations;

// Token: 0x02000E85 RID: 3717
public readonly struct GStruct156<T> : IInventoryEventResult
{
	// Token: 0x17001009 RID: 4105
	// (get) Token: 0x060072C7 RID: 29383 RVA: 0x001C5096 File Offset: 0x001C3296
	[CanBeNull]
	public Error Error { get; }

	// Token: 0x1700100A RID: 4106
	// (get) Token: 0x060072C8 RID: 29384 RVA: 0x001C509E File Offset: 0x001C329E
	public bool Succeeded
	{
		get
		{
			return this.Error == null;
		}
	}

	// Token: 0x1700100B RID: 4107
	// (get) Token: 0x060072C9 RID: 29385 RVA: 0x001C50A9 File Offset: 0x001C32A9
	public bool Failed
	{
		get
		{
			return this.Error != null;
		}
	}

	// Token: 0x060072CA RID: 29386 RVA: 0x001C50B4 File Offset: 0x001C32B4
	public GStruct156(T value)
	{
		this.Value = value;
		this.Error = null;
	}

	// Token: 0x060072CB RID: 29387 RVA: 0x001C50C4 File Offset: 0x001C32C4
	public GStruct156(Error error)
	{
		this.Value = default(T);
		this.Error = error;
	}

	// Token: 0x060072CC RID: 29388 RVA: 0x001C50D9 File Offset: 0x001C32D9
	public static implicit operator GStruct156<T>(Error error)
	{
		return new GStruct156<T>(error);
	}

	// Token: 0x060072CD RID: 29389 RVA: 0x001C50E1 File Offset: 0x001C32E1
	public static implicit operator GStruct156<T>(T value)
	{
		return new GStruct156<T>(value);
	}

	// Token: 0x060072CE RID: 29390 RVA: 0x00450748 File Offset: 0x0044E948
	public GStruct156<TOut> Cast<TOut>(Func<T, TOut> selector)
	{
		Error error = this.Error;
		if (error == null)
		{
			return new GStruct156<TOut>(selector(this.Value));
		}
		return error;
	}

	// Token: 0x04006380 RID: 25472
	public readonly T Value;

	// Token: 0x04006381 RID: 25473
	[CompilerGenerated]
	[NonSerialized]
	public Error Error_0;
}
