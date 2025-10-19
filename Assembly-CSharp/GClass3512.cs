using System;
using System.Runtime.CompilerServices;
using Comfort.Common;

// Token: 0x02001B16 RID: 6934
public abstract class GClass3512<T> : BaseInventoryOperationClass, GInterface440, GInterface438, GInterface446, GInterface192 where T : GClass1971, new()
{
	// Token: 0x170023F3 RID: 9203
	// (get) Token: 0x0600D2A1 RID: 53921 RVA: 0x00203208 File Offset: 0x00201408
	public BaseInventoryOperationClass InternalOperation { get; }

	// Token: 0x0600D2A2 RID: 53922 RVA: 0x00203210 File Offset: 0x00201410
	public GClass3512(ushort id, TraderControllerClass controller, BaseInventoryOperationClass internalOperation) : base(id, controller)
	{
		this.InternalOperation = internalOperation;
	}

	// Token: 0x0600D2A3 RID: 53923 RVA: 0x0056D0AC File Offset: 0x0056B2AC
	public override void ExecuteInternal(Callback callback)
	{
		GClass3512<T>.Class2507 @class = new GClass3512<T>.Class2507();
		@class.gclass3512_0 = this;
		@class.callback = callback;
		this.InternalOperation.method_0(new Callback(@class.method_0));
	}

	// Token: 0x0600D2A4 RID: 53924
	public abstract void SucceedAmmoManipulationHandler();

	// Token: 0x0600D2A5 RID: 53925 RVA: 0x00203221 File Offset: 0x00201421
	public override void Dispose()
	{
		this.InternalOperation.Dispose();
	}

	// Token: 0x0600D2A6 RID: 53926 RVA: 0x0020322E File Offset: 0x0020142E
	public override string ToString()
	{
		return string.Format("{0}, \r\nInternalOperation: {1}", base.ToString(), this.InternalOperation);
	}

	// Token: 0x0600D2A7 RID: 53927 RVA: 0x00203246 File Offset: 0x00201446
	public sealed override BaseDescriptorClass ToDescriptor()
	{
		T t = Activator.CreateInstance<T>();
		t.Operation = this;
		t.InternalOperationDescriptor = this.InternalOperation.ToDescriptor();
		return t;
	}

	// Token: 0x0600D2A8 RID: 53928 RVA: 0x00203274 File Offset: 0x00201474
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return this.InternalOperation.ToBaseInventoryCommand(ownerId);
	}

	// Token: 0x0400A2F4 RID: 41716
	[CompilerGenerated]
	[NonSerialized]
	public BaseInventoryOperationClass BaseInventoryOperationClass;

	// Token: 0x02003214 RID: 12820
	[CompilerGenerated]
	public class Class2507
	{
		// Token: 0x06014386 RID: 82822 RVA: 0x00253E97 File Offset: 0x00252097
		public void method_0(IResult result)
		{
			if (result.Succeed)
			{
				this.gclass3512_0.SucceedAmmoManipulationHandler();
			}
			this.callback(result);
		}

		// Token: 0x04010DB1 RID: 69041
		public GClass3512<T> gclass3512_0;

		// Token: 0x04010DB2 RID: 69042
		public Callback callback;
	}
}
