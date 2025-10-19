using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Utils;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001AF0 RID: 6896
public abstract class BaseInventoryOperationClass : GInterface438, GInterface192
{
	// Token: 0x170023D3 RID: 9171
	// (get) Token: 0x0600D1F9 RID: 53753 RVA: 0x00202774 File Offset: 0x00200974
	public ushort Id { get; }

	// Token: 0x170023D4 RID: 9172
	// (get) Token: 0x0600D1FA RID: 53754 RVA: 0x0020277C File Offset: 0x0020097C
	// (set) Token: 0x0600D1FB RID: 53755 RVA: 0x00202784 File Offset: 0x00200984
	public EOperationStatus Status { get; set; }

	// Token: 0x170023D5 RID: 9173
	// (get) Token: 0x0600D1FC RID: 53756 RVA: 0x0020278D File Offset: 0x0020098D
	public MongoID OwnerId { get; }

	// Token: 0x170023D6 RID: 9174
	// (get) Token: 0x0600D1FD RID: 53757 RVA: 0x00202795 File Offset: 0x00200995
	public ushort OperationId
	{
		get
		{
			return this.Id;
		}
	}

	// Token: 0x170023D7 RID: 9175
	// (get) Token: 0x0600D1FE RID: 53758 RVA: 0x0056C004 File Offset: 0x0056A204
	public CommandStatus CommandStatus_0
	{
		get
		{
			EOperationStatus status = this.Status;
			if (status == EOperationStatus.Succeeded)
			{
				return CommandStatus.Succeed;
			}
			if (status != EOperationStatus.Failed)
			{
				throw new InvalidEnumArgumentException("DisposeEventStatus", (int)this.Status, typeof(EOperationStatus));
			}
			return CommandStatus.Failed;
		}
	}

	// Token: 0x0600D1FF RID: 53759 RVA: 0x0020279D File Offset: 0x0020099D
	public BaseInventoryOperationClass(ushort id, TraderControllerClass controller)
	{
		this.Id = id;
		this.TraderControllerClass = controller;
		this.OwnerId = ((controller != null) ? controller.ID : null);
	}

	// Token: 0x0600D200 RID: 53760 RVA: 0x0056C040 File Offset: 0x0056A240
	public void method_0(Callback callback)
	{
		BaseInventoryOperationClass.Class2501 @class = new BaseInventoryOperationClass.Class2501();
		@class.BaseInventoryOperationClass = this;
		@class.callback = callback;
		this.Status = EOperationStatus.Started;
		this.ExecuteInternal(new Callback(@class.method_0));
	}

	// Token: 0x0600D201 RID: 53761 RVA: 0x0056C07C File Offset: 0x0056A27C
	public void method_1(Callback callback)
	{
		BaseInventoryOperationClass.Class2503 @class = new BaseInventoryOperationClass.Class2503();
		@class.BaseInventoryOperationClass = this;
		@class.callback = callback;
		this.method_0(new Callback(@class.method_0));
	}

	// Token: 0x170023D8 RID: 9176
	// (get) Token: 0x0600D202 RID: 53762 RVA: 0x002027CA File Offset: 0x002009CA
	public IEnumerable<Item> IEnumerable_0
	{
		get
		{
			BaseInventoryOperationClass.Class2504 @class = new BaseInventoryOperationClass.Class2504(-2);
			@class.BaseInventoryOperationClass = this;
			return @class;
		}
	}

	// Token: 0x0600D203 RID: 53763 RVA: 0x0056C0B0 File Offset: 0x0056A2B0
	public bool WaitingForForeignEvents()
	{
		foreach (Item item in this.IEnumerable_0)
		{
			IItemOwner owner = item.Owner;
			if (owner != null && owner.HasForeignEvents(item, this.TraderControllerClass))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600D204 RID: 53764 RVA: 0x002027DA File Offset: 0x002009DA
	public virtual IResult CanExecute()
	{
		return SuccessfulResult.New;
	}

	// Token: 0x0600D205 RID: 53765
	public abstract void ExecuteInternal(Callback callback);

	// Token: 0x0600D206 RID: 53766
	public abstract BaseDescriptorClass ToDescriptor();

	// Token: 0x0600D207 RID: 53767
	public abstract GClass3471 ToBaseInventoryCommand(string ownerId);

	// Token: 0x0600D208 RID: 53768 RVA: 0x0056C11C File Offset: 0x0056A31C
	public static GClass3387.GClass3448 smethod_0(ItemAddress itemAddress)
	{
		GClass3387.GClass3448 gclass = new GClass3387.GClass3448();
		gclass.parentItem = itemAddress.Container.ParentItem.Id;
		gclass.container = itemAddress.Container.ID;
		GClass3393 gclass2 = itemAddress as GClass3393;
		gclass.location = ((gclass2 != null) ? gclass2.LocationInGrid : null);
		return gclass;
	}

	// Token: 0x0600D209 RID: 53769 RVA: 0x002027E1 File Offset: 0x002009E1
	public static IItemOwner smethod_1(ItemAddress itemAddress, [CanBeNull] ItemAddress originalAddress)
	{
		return (originalAddress ?? itemAddress).GetOwner();
	}

	// Token: 0x0600D20A RID: 53770 RVA: 0x002027EE File Offset: 0x002009EE
	[CanBeNull]
	public static OwnerInfo smethod_2(IItemOwner from, string mainProfile)
	{
		return BaseInventoryOperationClass.smethod_3(from.ID, from.OwnerType, mainProfile);
	}

	// Token: 0x0600D20B RID: 53771 RVA: 0x00202802 File Offset: 0x00200A02
	[CanBeNull]
	public OwnerInfo method_2(string mainProfile)
	{
		return BaseInventoryOperationClass.smethod_3(this.OwnerId, EOwnerType.Profile, mainProfile);
	}

	// Token: 0x0600D20C RID: 53772 RVA: 0x00202816 File Offset: 0x00200A16
	[CanBeNull]
	public static OwnerInfo smethod_3(string visitorId, EOwnerType visitorType, string mainProfile)
	{
		if (!(visitorId != mainProfile))
		{
			return null;
		}
		return new OwnerInfo(visitorId, visitorType);
	}

	// Token: 0x0600D20D RID: 53773
	public abstract void Dispose();

	// Token: 0x0600D20E RID: 53774 RVA: 0x0020282A File Offset: 0x00200A2A
	public override string ToString()
	{
		return string.Format("OperationType: {0}, Owner: {1}", base.GetType().Name, this.OwnerId);
	}

	// Token: 0x0400A2AB RID: 41643
	[CompilerGenerated]
	[NonSerialized]
	public ushort Ushort_0;

	// Token: 0x0400A2AC RID: 41644
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A2AD RID: 41645
	[CompilerGenerated]
	[NonSerialized]
	public EOperationStatus EoperationStatus_0;

	// Token: 0x0400A2AE RID: 41646
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x020031FA RID: 12794
	[CompilerGenerated]
	public class Class2501
	{
		// Token: 0x06014352 RID: 82770 RVA: 0x006E539C File Offset: 0x006E359C
		public void method_0(IResult result)
		{
			BaseInventoryOperationClass.Class2502 @class = new BaseInventoryOperationClass.Class2502();
			@class.class2501_0 = this;
			@class.result = result;
			this.BaseInventoryOperationClass.Status = (@class.result.Succeed ? EOperationStatus.Succeeded : EOperationStatus.Failed);
			AsyncWorker.RunInMainTread(new Action(@class.method_0));
		}

		// Token: 0x04010D5C RID: 68956
		public BaseInventoryOperationClass BaseInventoryOperationClass;

		// Token: 0x04010D5D RID: 68957
		public Callback callback;
	}

	// Token: 0x020031FB RID: 12795
	[CompilerGenerated]
	public class Class2502
	{
		// Token: 0x06014354 RID: 82772 RVA: 0x00253C24 File Offset: 0x00251E24
		public void method_0()
		{
			Callback callback = this.class2501_0.callback;
			if (callback == null)
			{
				return;
			}
			callback(this.result);
		}

		// Token: 0x04010D5E RID: 68958
		public IResult result;

		// Token: 0x04010D5F RID: 68959
		public BaseInventoryOperationClass.Class2501 class2501_0;
	}

	// Token: 0x020031FC RID: 12796
	[CompilerGenerated]
	public class Class2503
	{
		// Token: 0x06014356 RID: 82774 RVA: 0x00253C49 File Offset: 0x00251E49
		public void method_0(IResult result)
		{
			this.BaseInventoryOperationClass.Dispose();
			Callback callback = this.callback;
			if (callback == null)
			{
				return;
			}
			callback(result);
		}

		// Token: 0x04010D60 RID: 68960
		public BaseInventoryOperationClass BaseInventoryOperationClass;

		// Token: 0x04010D61 RID: 68961
		public Callback callback;
	}
}
