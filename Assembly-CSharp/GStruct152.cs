using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using JetBrains.Annotations;

// Token: 0x02000E81 RID: 3713
public readonly struct GStruct152<T> : IInventoryEventResult where T : BaseInventoryOperationClass
{
	// Token: 0x17000FFD RID: 4093
	// (get) Token: 0x060072AC RID: 29356 RVA: 0x001C4F31 File Offset: 0x001C3131
	[CanBeNull]
	public Error Error { get; }

	// Token: 0x17000FFE RID: 4094
	// (get) Token: 0x060072AD RID: 29357 RVA: 0x001C4F39 File Offset: 0x001C3139
	public bool Succeeded
	{
		get
		{
			return this.Error == null;
		}
	}

	// Token: 0x17000FFF RID: 4095
	// (get) Token: 0x060072AE RID: 29358 RVA: 0x001C4F44 File Offset: 0x001C3144
	public bool Failed
	{
		get
		{
			return this.Error != null;
		}
	}

	// Token: 0x060072AF RID: 29359 RVA: 0x001C4F4F File Offset: 0x001C314F
	public GStruct152(BaseInventoryOperationClass value)
	{
		this.Value = value;
		this.Error = null;
	}

	// Token: 0x060072B0 RID: 29360 RVA: 0x001C4F5F File Offset: 0x001C315F
	public GStruct152(Error error)
	{
		this.Value = null;
		this.Error = error;
	}

	// Token: 0x060072B1 RID: 29361 RVA: 0x001C4F6F File Offset: 0x001C316F
	public static implicit operator GStruct152<T>(BaseInventoryOperationClass value)
	{
		return new GStruct152<T>(value);
	}

	// Token: 0x060072B2 RID: 29362 RVA: 0x001C4F77 File Offset: 0x001C3177
	public static implicit operator OperationDataStruct(GStruct152<T> value)
	{
		if (!value.Succeeded)
		{
			return new OperationDataStruct(value.Error);
		}
		return new OperationDataStruct(value.Value);
	}

	// Token: 0x060072B3 RID: 29363 RVA: 0x001C4F9A File Offset: 0x001C319A
	public static implicit operator GStruct152<T>(Error error)
	{
		return new GStruct152<T>(error);
	}

	// Token: 0x04006378 RID: 25464
	public readonly BaseInventoryOperationClass Value;

	// Token: 0x04006379 RID: 25465
	[CompilerGenerated]
	[NonSerialized]
	public Error Error_0;
}
